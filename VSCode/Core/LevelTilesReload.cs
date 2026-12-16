using System.Reflection;
using Monocle;
using TowerFall;

namespace TFModFortRiseGameModeSoccer;

/// <summary>
/// <c>LevelTiles.ReloadTiles()</c>, que FortRise 5.3.4 ajoutait (patch_LevelTiles) et que
/// FortRise 5.5.0 a retire : le mod ne compilait plus, et l'ancienne dll levait
/// MissingMethodException en creusant les buts.
///
/// Meme service qu'avant : retuiler tout le canvas depuis bitData par la methode du jeu,
/// <c>LoadTiles(tilemap)</c>. Le champ <c>tilemap</c> est prive : lu par reflexion.
/// </summary>
internal static class LevelTilesReload
{
  private static readonly FieldInfo TilemapField =
      typeof(LevelTiles).GetField("tilemap", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

  public static void ReloadTiles(this LevelTiles tiles)
  {
    if (tiles == null || TilemapField?.GetValue(tiles) is not Tilemap tilemap)
    {
      return;
    }
    tiles.LoadTiles(tilemap);
  }
}

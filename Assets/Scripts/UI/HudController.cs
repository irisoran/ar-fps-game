using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class HudController : MonoBehaviour {
  Rect Btn(float x) => new Rect(Screen.width * x, Screen.height * .82f, Screen.width * .3f, Screen.height * .1f);
  void Update() {
    var g = GameManager.Instance;
    if (Touchscreen.current == null) return;
    foreach (var t in Touchscreen.current.touches) {
      if (!t.press.isPressed) continue;
      var p = t.position.ReadValue(); p.y = Screen.height - p.y;
      bool tap = t.press.wasPressedThisFrame;
      if (g.Result != null) { if (tap) SceneManager.LoadScene(0); return; }
      if (g.countdown > 0) return;
      if (Btn(.68f).Contains(p)) g.weapon.Fire();
      else if (tap && Btn(.35f).Contains(p)) g.weapon.Reload();
      else if (tap && Btn(.02f).Contains(p)) g.weapon.Switch();
    }
  }
  void OnGUI() {
    var g = GameManager.Instance; var w = g.weapon.Current;
    GUI.skin.label.fontSize = GUI.skin.box.fontSize = Screen.width / 22;
    GUI.skin.label.alignment = GUI.skin.box.alignment = TextAnchor.MiddleCenter;
    if (g.damageFlash > 0) { GUI.color = new Color(1, 0, 0, g.damageFlash); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white; }
    GUI.Box(new Rect(0, Screen.height * .05f, Screen.width, Screen.height * .08f),
      $"HP {g.player.currentHealth:0}   TIME {g.timeLeft:0}   KILLS {g.kills}/{g.goal}");
    GUI.Label(new Rect(Screen.width / 2 - 50, Screen.height / 2 - 50 - g.weapon.Kick * 5, 100, 100), "+");
    GUI.Box(Btn(.02f), w.name);
    GUI.Box(Btn(.35f), g.weapon.Reloading ? "..." : $"{w.ammo} | {w.mags}");
    GUI.Box(Btn(.68f), "FIRE");
    var mid = new Rect(0, Screen.height * .3f, Screen.width, Screen.height * .12f);
    if (g.Result != null) GUI.Box(mid, $"{g.Result}\nHits {g.weapon.Hits}/{g.weapon.Shots} - tap to restart");
    else if (g.countdown > 0) GUI.Box(mid, Mathf.CeilToInt(g.countdown).ToString());
  }
}

using UnityEngine;
public class WeaponController : MonoBehaviour {
  [System.Serializable] public class Weapon {
    public string name; public float damage, delay, reload, recoil; public int size, ammo, mags;
    public Weapon(string n, float d, float dl, float r, float rc, int s) {
      name = n; damage = d; delay = dl; reload = r; recoil = rc; size = ammo = s; mags = 2; }
  }
  public Weapon[] weapons = {
    new Weapon("PISTOL", 25, .3f, 1.2f, 8, 17),
    new Weapon("RIFLE", 15, .12f, 2f, 5, 30),
    new Weapon("ENERGY", 70, .9f, 2.5f, 18, 5) };
  int index; float nextShot, reloadEnd;
  public float Kick { get; private set; }
  public int Shots { get; private set; }
  public int Hits { get; private set; }
  public Weapon Current => weapons[index];
  public bool Reloading => reloadEnd > 0;
  void Update() {
    Kick = Mathf.MoveTowards(Kick, 0, 60 * Time.deltaTime);
    if (Reloading && Time.time >= reloadEnd) { Current.ammo = Current.size; Current.mags--; reloadEnd = 0; }
  }
  public void Switch() { index = (index + 1) % weapons.Length; reloadEnd = 0; }
  public void Reload() {
    if (!Reloading && Current.ammo < Current.size && Current.mags > 0) reloadEnd = Time.time + Current.reload;
  }
  public void Fire() {
    if (Reloading || Time.time < nextShot || Current.ammo <= 0) return;
    nextShot = Time.time + Current.delay;
    Current.ammo--; Shots++; Kick = Current.recoil;
    var t = Camera.main.transform;
    if (Physics.Raycast(t.position, t.forward, out var hit, 50)) {
      var hp = hit.collider.GetComponentInParent<PlayerHealth>();
      if (hp) { Hits++; hp.TakeDamage(Current.damage); }
    }
  }
  public void AddMagazine() { foreach (var w in weapons) w.mags++; }
}

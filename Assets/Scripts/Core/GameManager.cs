using UnityEngine;
public class GameManager : MonoBehaviour {
  public static GameManager Instance { get; private set; }
  public Material droneMat, ammoMat;
  public WeaponController weapon;
  public PlayerHealth player;
  public float timeLeft = 120, countdown = 3, damageFlash;
  public int kills, goal = 10;
  public string Result { get; private set; }
  float nextDrone, nextAmmo = 10;
  void Awake() => Instance = this;
  void Update() {
    damageFlash = Mathf.Max(0, damageFlash - Time.deltaTime);
    if (Result != null) return;
    if (countdown > 0) { countdown -= Time.deltaTime; return; }
    timeLeft -= Time.deltaTime;
    if (timeLeft <= 20) player.suddenDeathNoHealing = true;
    if (timeLeft <= 0) { Result = "TIME UP - YOU LOSE"; return; }
    if ((nextDrone -= Time.deltaTime) <= 0) { nextDrone = 4; Spawn(PrimitiveType.Sphere, droneMat, .3f).AddComponent<Drone>(); }
    if ((nextAmmo -= Time.deltaTime) <= 0) { nextAmmo = 15; Spawn(PrimitiveType.Cube, ammoMat, .15f).AddComponent<AmmoPickup>(); }
  }
  GameObject Spawn(PrimitiveType type, Material mat, float size) {
    var g = GameObject.CreatePrimitive(type);
    var c = Camera.main.transform.position;
    var dir = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * Vector3.forward;
    g.transform.position = c + dir * Random.Range(1.5f, 3f);
    g.transform.localScale = Vector3.one * size;
    g.GetComponent<Renderer>().sharedMaterial = mat;
    if (type == PrimitiveType.Sphere) { var hp = g.AddComponent<PlayerHealth>(); hp.maxHealth = hp.currentHealth = 50; }
    return g;
  }
  public void HitPlayer(float d) { damageFlash = .4f; player.TakeDamage(d); }
  public void OnEliminated(GameObject who) {
    if (who == player.gameObject) { Result = "YOU LOSE"; return; }
    Destroy(who);
    if (++kills >= goal) Result = "YOU WIN";
  }
}

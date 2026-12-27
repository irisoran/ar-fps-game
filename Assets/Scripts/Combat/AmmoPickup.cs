using UnityEngine;
public class AmmoPickup : MonoBehaviour {
  void Update() {
    transform.Rotate(0, 90 * Time.deltaTime, 0);
    var c = Camera.main.transform.position;
    var d = transform.position - c; d.y = 0;
    if (d.magnitude < .6f) { GameManager.Instance.weapon.AddMagazine(); Destroy(gameObject); }
  }
}

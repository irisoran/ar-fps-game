using UnityEngine;
public class Drone : MonoBehaviour {
  float next;
  void Start() => next = Time.time + 3;
  void Update() {
    if (GameManager.Instance.Result != null) return;
    var cam = Camera.main.transform.position;
    transform.RotateAround(cam, Vector3.up, 12 * Time.deltaTime);
    if (Time.time > next) { next = Time.time + 3; GameManager.Instance.HitPlayer(7); }
  }
}

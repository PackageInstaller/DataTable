using System.Collections.Generic;
using UnityEngine;

namespace BoxCourt;

[RequireComponent(typeof(BoxCollider))]
public class DoorMark : MonoBehaviour
{
	public List<GameObject> roomRoots = new List<GameObject>();
}

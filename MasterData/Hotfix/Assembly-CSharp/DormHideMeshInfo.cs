using System.Collections.Generic;
using UnityEngine;

public class DormHideMeshInfo : MonoBehaviour
{
	public List<Transform> DormHideNodes;

	[HideInInspector]
	public bool LobbyHideEnable = true;

	public List<Transform> LobbyHideNodes;

	public List<Transform> LobbyShowNodes;
}

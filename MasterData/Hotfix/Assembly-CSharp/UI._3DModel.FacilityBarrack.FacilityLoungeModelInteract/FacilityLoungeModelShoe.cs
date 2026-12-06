using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

public class FacilityLoungeModelShoe : MonoBehaviour
{
	public bool ShowShoe = true;

	public bool ShowCoat = true;

	public bool LobbyHideEnable = true;

	[Tooltip("Timeline强制显示指定节点")]
	public string[] ShowNodesList;

	[Tooltip("Timeline强制隐藏指定节点")]
	public string[] HideNodesList;
}

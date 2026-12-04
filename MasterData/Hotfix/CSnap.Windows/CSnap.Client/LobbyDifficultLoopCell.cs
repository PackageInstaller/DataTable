using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class LobbyDifficultLoopCell : AUISelectLoopCell
{
	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public GameObject goCheckMark;

	[SerializeField]
	public UITextMeshPro txtDifficult;
}

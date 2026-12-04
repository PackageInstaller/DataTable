using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class LobbyGameModeLoopCell : AUISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public Image imgCurSelect;

	[SerializeField]
	public UITextMeshPro txtGameMode;

	[SerializeField]
	public UITextMeshPro txtGameMode2;

	[SerializeField]
	public GameObject goUnOpen;

	[SerializeField]
	public GameObject goSelect;

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		goSelect.SetActive(isSelect);
		button.interactable = !isSelect;
	}
}

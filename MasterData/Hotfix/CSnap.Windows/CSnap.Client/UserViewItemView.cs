using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UserViewItemView : UISelectLoopCell
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goAll;

	[SerializeField]
	public GameObject goRole;

	[SerializeField]
	public Image imgRoleHead;

	[SerializeField]
	public UITextMeshPro txtName;

	[SerializeField]
	public GameObject goSelect;

	public override void OnSelected(bool isSelect)
	{
		goSelect.SetActive(isSelect);
		button.interactable = !isSelect;
	}
}

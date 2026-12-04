using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UITroopListTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public GameObject group_unselect;

	[SerializeField]
	public GameObject group_select;

	[SerializeField]
	public UITextMeshPro txt_troopnumber;

	[SerializeField]
	public UITextMeshPro txt_troopname;

	[SerializeField]
	public Button btn_changename;

	[SerializeField]
	public Image img_changename;

	[SerializeField]
	public UITextMeshPro txt_curselect;

	[SerializeField]
	public UIList list_role;
}

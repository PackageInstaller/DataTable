using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListTroopRoleItemView : UIListTemplateBase
{
	[SerializeField]
	public GameObject content_empty;

	[SerializeField]
	public GameObject content;

	[SerializeField]
	public Image img_role;

	[SerializeField]
	public Image img_type_back;

	[SerializeField]
	public Image img_type;

	[SerializeField]
	public Image img_teamindex;

	[SerializeField]
	public UITextMeshPro txt_teamindex;

	[SerializeField]
	public Image img_cap;

	[SerializeField]
	public UITextMeshPro txt_lv;

	[SerializeField]
	public Image img_bg;

	[SerializeField]
	public Image img_checkmark;
}

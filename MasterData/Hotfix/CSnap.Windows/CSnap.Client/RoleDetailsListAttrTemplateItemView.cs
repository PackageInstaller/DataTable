using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class RoleDetailsListAttrTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public Image img_AttIcon;

	[SerializeField]
	public UITextMeshPro text_attr;

	[SerializeField]
	public UITextMeshPro text_attr_num;

	[SerializeField]
	public Slider slider_attr;
}

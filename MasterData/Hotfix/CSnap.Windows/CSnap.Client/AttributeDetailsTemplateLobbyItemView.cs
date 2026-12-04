using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class AttributeDetailsTemplateLobbyItemView : UIListTemplateBase
{
	[SerializeField]
	public RectTransform rootRectTrans;

	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public RectTransform grpTxt;

	[SerializeField]
	public UITextMeshPro txt_attr;

	[SerializeField]
	public UITextMeshPro txt_attr_number;

	[SerializeField]
	public UITextMeshPro txt_attribute_describe;

	[SerializeField]
	public RectTransform content_attrubute_title;

	[SerializeField]
	public RectTransform img_layout;

	[SerializeField]
	public Image imgIcon;

	[SerializeField]
	public RectTransform grpAttributeUp;

	[SerializeField]
	public UITextMeshPro txt_AttributeBefore;

	[SerializeField]
	public UITextMeshPro txt_AttributeAfter;

	[SerializeField]
	public Image arrow;
}

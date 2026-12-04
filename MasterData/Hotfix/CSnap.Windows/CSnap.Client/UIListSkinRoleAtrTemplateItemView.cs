using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListSkinRoleAtrTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public int propId;

	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public Image img_AtrIcon1;

	[SerializeField]
	public UITextMeshPro txt_AtrName1;

	[SerializeField]
	public Image img_AtrIcon2;

	[SerializeField]
	public UITextMeshPro txt_AtrName2;
}

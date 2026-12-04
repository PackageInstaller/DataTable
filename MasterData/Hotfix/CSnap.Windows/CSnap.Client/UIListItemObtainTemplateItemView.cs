using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListItemObtainTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public Animation anim;

	[SerializeField]
	public UITextMeshPro txt_prompt;

	[SerializeField]
	public Image img_item;

	[SerializeField]
	public Image img_item_quality;
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIListJopGroupTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	public int iUserDataNumber;

	[SerializeField]
	public Toggle toggle;

	[SerializeField]
	public UITextMeshPro text_name;
}

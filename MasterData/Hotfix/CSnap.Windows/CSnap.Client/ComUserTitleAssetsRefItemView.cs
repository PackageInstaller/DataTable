using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class ComUserTitleAssetsRefItemView : AUIItemView
{
	[SerializeField]
	public UITextMeshPro txtTitle;

	public void SetTitleText(int? id)
	{
		if (txtTitle != null)
		{
			txtTitle.SetTBText(id);
		}
	}
}

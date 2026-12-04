using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ProgressBarItemView : AUIItemView
{
	[SerializeField]
	public Image img_fill;

	[SerializeField]
	public UITextMeshPro txt_dec;
}

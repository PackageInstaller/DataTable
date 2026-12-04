using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class AccountTemplateBtnItemView : AUIItemView
{
	[SerializeField]
	public UIButton button;

	[SerializeField]
	public UITextMeshPro text;

	[SerializeField]
	public RedDotItem redDot;
}

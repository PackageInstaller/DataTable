using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIRoleListLoopCell : AUILoopCell
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public Image image_unselect;

	[SerializeField]
	public Image image_select;

	[SerializeField]
	public Image image_head_unselect;

	[SerializeField]
	public Image image_head_select;

	[SerializeField]
	public UITextMeshPro text_grade_unselect;

	[SerializeField]
	public UITextMeshPro text_grade_select;

	[SerializeField]
	public Image image_lock;

	[SerializeField]
	public Image image_lock_select;

	[SerializeField]
	public RedDotItem redDotItem;
}

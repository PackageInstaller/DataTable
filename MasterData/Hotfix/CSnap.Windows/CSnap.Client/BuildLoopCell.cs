using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class BuildLoopCell : UILoopCell
{
	[SerializeField]
	public Button button;

	[SerializeField]
	public Image image_icon;

	[SerializeField]
	public UITextMeshPro text_name;

	[SerializeField]
	public UITextMeshPro text_describe;

	[SerializeField]
	public GameObject group_new;

	[SerializeField]
	public Button button_lock;
}

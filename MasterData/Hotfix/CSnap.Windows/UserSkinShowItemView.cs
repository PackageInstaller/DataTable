using CSnap.Client;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

public class UserSkinShowItemView : AUIItemView
{
	[SerializeField]
	public int index;

	[SerializeField]
	public UIButton button;

	[SerializeField]
	public GameObject goEmpty;

	[SerializeField]
	public GameObject goRole;

	[SerializeField]
	public RawImage rawimgRole;

	[SerializeField]
	public Transform transFrame;
}

using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoChatEmojiItem : UIMonoBase
{
	public Image imgIcon;

	public GameObject goGif;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		goGif = GetUIObjectByIndex<Transform>(1).gameObject;
	}
}

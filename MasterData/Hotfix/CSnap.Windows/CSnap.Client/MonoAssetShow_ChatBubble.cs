using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAssetShow_ChatBubble : UIMonoBase
{
	public Transform transBubble;

	public Image imgRank;

	public UITextMeshPro txtUsername;

	public Transform UserHeadItemView;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transBubble = GetUIObjectByIndex<Transform>(0);
		imgRank = GetUIObjectByIndex<Image>(1);
		txtUsername = GetUIObjectByIndex<UITextMeshPro>(2);
		UserHeadItemView = GetUIObjectByIndex<Transform>(3);
	}
}

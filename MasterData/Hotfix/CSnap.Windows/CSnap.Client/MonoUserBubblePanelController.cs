using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserBubblePanelController : UIMonoBase
{
	public UISelectScrollView scrollBubble;

	public Transform UserHeadItemView;

	public Image imgRank;

	public UITextMeshPro txtUsername;

	public Transform transBubble;

	public Transform transAccountBtnItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollBubble = GetUIObjectByIndex<UISelectScrollView>(0);
		UserHeadItemView = GetUIObjectByIndex<Transform>(1);
		imgRank = GetUIObjectByIndex<Image>(2);
		txtUsername = GetUIObjectByIndex<UITextMeshPro>(3);
		transBubble = GetUIObjectByIndex<Transform>(4);
		transAccountBtnItem = GetUIObjectByIndex<Transform>(5);
	}
}

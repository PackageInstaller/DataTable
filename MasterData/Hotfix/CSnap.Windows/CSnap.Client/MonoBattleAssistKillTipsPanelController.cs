using UnityEngine;

namespace CSnap.Client;

public class MonoBattleAssistKillTipsPanelController : UIMonoBase
{
	public Animation aniPlay;

	public UITextMeshPro txtInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		aniPlay = GetUIObjectByIndex<Animation>(0);
		txtInfo = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}

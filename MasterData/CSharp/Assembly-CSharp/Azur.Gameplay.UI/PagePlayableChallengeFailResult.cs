using Azur.Gameplay.Core;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableChallengeFailResult")]
public class PagePlayableChallengeFailResult : Page
{
	private const string MODULE_CHALLENGE_FAIL_RESULT = "ModuleChallengeFailResult";

	private RectTransform m_moduleChallengeFailResult;

	public ModuleMainPlayableChallengeFailResult TargetModule { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleChallengeFailResult = bind.GetComponent<RectTransform>("ModuleChallengeFailResult");
	}

	public override void Created()
	{
		TargetModule = AddModule<ModuleMainPlayableChallengeFailResult, GameObject>(this, bind.GetComponent<RectTransform>("ModuleChallengeFailResult").gameObject);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnCoolRunningFailUiClose, VarList.Get());
	}
}

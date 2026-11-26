using Gameplay.Manager.UIManager;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayableChallengeResult")]
public class PagePlayableChallengeResult : Page
{
	private const string MODULE_CHALLENGE_RESULT = "ModuleChallengeResult";

	private RectTransform m_moduleChallengeResult;

	public ModuleMainPlayableChallengeResult TargetModule { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleChallengeResult = bind.GetComponent<RectTransform>("ModuleChallengeResult");
	}

	public override void Created()
	{
		TargetModule = AddModule<ModuleMainPlayableChallengeResult, GameObject>(this, bind.GetComponent<RectTransform>("ModuleChallengeResult").gameObject);
	}

	private void OnClickCancel()
	{
		UIManager.Close(UIPageName.pageChallengeResult);
	}
}

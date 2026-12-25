using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectTeamPlayerItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./HeroBg", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./HeroFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_frameRoot;

	[AutoBind("./Level/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	private TeamPlayerContext m_context;

	private bool m_isEmpty;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(TeamPlayerContext p1)
	{
		m_context = p1;
		m_levelText.text = p1.level.ToString();
		UIUtility.SetPlayerHeadIcon(p1.headIconId, m_iconImage, m_bgImage, m_frameRoot.transform, p5: false, !p1.isHeadFrameSet);
		SetEmptyInternal(p1: false);
	}

	public void SetEmpty()
	{
		SetEmptyInternal(p1: true);
	}

	private void SetEmptyInternal(bool p1)
	{
		m_isEmpty = p1;
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Empty" : "Hero");
	}
}

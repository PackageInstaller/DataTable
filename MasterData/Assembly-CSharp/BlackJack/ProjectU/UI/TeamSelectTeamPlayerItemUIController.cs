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

	public void UpdateView(TeamPlayerContext _1)
	{
		m_context = _1;
		m_levelText.text = _1.level.ToString();
		UIUtility.SetPlayerHeadIcon(_1.headIconId, m_iconImage, m_bgImage, m_frameRoot.transform, _1: false, !_1.isHeadFrameSet);
		SetEmptyInternal(_1: false);
	}

	public void SetEmpty()
	{
		SetEmptyInternal(_1: true);
	}

	private void SetEmptyInternal(bool _1)
	{
		m_isEmpty = _1;
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Empty" : "Hero");
	}
}

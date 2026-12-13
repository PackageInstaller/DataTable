using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeRankCompleteTeamHeroUICtrl : UIControllerBase
{
	public Action<int> ActionOnHeroHeadClick;

	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroHeadBtn;

	[AutoBind("./RarityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./CharImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_charImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroHeadBtn.AddClickListener(OnHeroHeadClick);
	}

	public void UpdateView(CharSimpleInfo _1, bool _1)
	{
		m_charId = _1.CharId;
		m_stateCtrl.SetToUIStateExtra(_1 ? "SP" : "Normal");
		UIUtility.SetSmallHeadIconWithCharSimpleInfo(m_charImage, m_rarityImage, _1);
	}

	private void OnHeroHeadClick()
	{
		ActionOnHeroHeadClick?.Invoke(m_charId);
	}
}

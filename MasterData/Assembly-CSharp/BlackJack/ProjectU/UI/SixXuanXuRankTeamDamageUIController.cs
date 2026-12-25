using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankTeamDamageUIController : UIControllerBase
{
	private SixXuanXuRankTeamDamageItemUIController m_firstTeamCtrl;

	private SixXuanXuRankTeamDamageItemUIController m_secondTeamCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_panelRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_detailCtrl;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_blackButton;

	[AutoBind("./Detail/List/TeamItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_firstTeamItem;

	[AutoBind("./Detail/List/TeamItem (1)", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_secondTeamItem;

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_firstTeamCtrl = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageItemUIController>(m_firstTeamItem);
		m_secondTeamCtrl = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageItemUIController>(m_secondTeamItem);
		m_firstTeamCtrl.EventOnHeroItemClick += OnHeroItemClick;
		m_secondTeamCtrl.EventOnHeroItemClick += OnHeroItemClick;
		if (m_blackButton != null)
		{
			m_blackButton.onClick.AddListener(OnCloseButtonClick);
		}
	}

	public override void Clear()
	{
		if (m_firstTeamCtrl != null)
		{
			m_firstTeamCtrl.EventOnHeroItemClick -= OnHeroItemClick;
		}
		if (m_secondTeamCtrl != null)
		{
			m_secondTeamCtrl.EventOnHeroItemClick -= OnHeroItemClick;
		}
		if (m_blackButton != null)
		{
			m_blackButton.onClick.RemoveListener(OnCloseButtonClick);
		}
		EventOnHeroItemClick = null;
		m_firstTeamCtrl = null;
		m_secondTeamCtrl = null;
		base.Clear();
	}

	public void ShowPanel(SixXuanXuRankDetailInfo p1, ConfigDataSixXuanXuEntryInfo p2)
	{
		m_panelRoot.SetActiveSafely(p2: true);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		int p3 = p2?.ID ?? p1?.EntryId ?? 0;
		ConfigDataSixXuanXuLevelInfo levelConfig = SixXuanXuUtil.GetLevelConfig(p3, SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle);
		ConfigDataSixXuanXuLevelInfo levelConfig2 = SixXuanXuUtil.GetLevelConfig(p3, SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE);
		bool flag = UpdateTeamItem(m_firstTeamCtrl, levelConfig, p1);
		bool flag2 = UpdateTeamItem(m_secondTeamCtrl, levelConfig2, p1);
		m_detailCtrl.SetToUIStateExtra((flag | flag2) ? "Normal" : "None");
	}

	public void HidePanel(bool p1 = false)
	{
		if (!p1 && m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
			{
				m_panelRoot.SetActiveSafely(p2: false);
			});
		}
		else
		{
			m_panelRoot.SetActiveSafely(p2: false);
		}
	}

	private bool UpdateTeamItem(SixXuanXuRankTeamDamageItemUIController p1, ConfigDataSixXuanXuLevelInfo p2, SixXuanXuRankDetailInfo p3)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == null || p3 == null || p3.ChallengeRecords == null)
		{
			p1.SetActiveSafely(p2: false);
			return false;
		}
		SixXuanXuChallengeRecordInfo value = null;
		p3.ChallengeRecords.TryGetValue(p2.ID, out value);
		if (value == null)
		{
			p1.SetActiveSafely(p2: false);
			return false;
		}
		p1.SetActiveSafely(p2: true);
		p1.UpdateView(p2, value);
		return true;
	}

	private void OnCloseButtonClick()
	{
		HidePanel();
	}

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(p1);
		}
	}
}

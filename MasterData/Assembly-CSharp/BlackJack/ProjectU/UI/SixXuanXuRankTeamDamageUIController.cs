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

	public void ShowPanel(SixXuanXuRankDetailInfo _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		m_panelRoot.SetActiveSafely(_1: true);
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show");
		}
		int num = _1?.ID ?? _1?.EntryId ?? 0;
		ConfigDataSixXuanXuLevelInfo levelConfig = SixXuanXuUtil.GetLevelConfig(num, SixXuanXuLevelType.SixXuanXuLevelType_ChallengeSingle);
		ConfigDataSixXuanXuLevelInfo levelConfig2 = SixXuanXuUtil.GetLevelConfig(num, SixXuanXuLevelType.SixXuanXuLevelType_ChallengeAOE);
		bool flag = UpdateTeamItem(m_firstTeamCtrl, levelConfig, _1);
		bool flag2 = UpdateTeamItem(m_secondTeamCtrl, levelConfig2, _1);
		m_detailCtrl.SetToUIStateExtra((flag | flag2) ? "Normal" : "None");
	}

	public void HidePanel(bool _1 = false)
	{
		if (!_1 && m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
			{
				m_panelRoot.SetActiveSafely(_1: false);
			});
		}
		else
		{
			m_panelRoot.SetActiveSafely(_1: false);
		}
	}

	private bool UpdateTeamItem(SixXuanXuRankTeamDamageItemUIController _1, ConfigDataSixXuanXuLevelInfo _1, SixXuanXuRankDetailInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null || _1 == null || _1.ChallengeRecords == null)
		{
			_1.SetActiveSafely(_1: false);
			return false;
		}
		SixXuanXuChallengeRecordInfo value = null;
		_1.ChallengeRecords.TryGetValue(_1.ID, out value);
		if (value == null)
		{
			_1.SetActiveSafely(_1: false);
			return false;
		}
		_1.SetActiveSafely(_1: true);
		_1.UpdateView(_1, value);
		return true;
	}

	private void OnCloseButtonClick()
	{
		HidePanel();
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1);
		}
	}
}

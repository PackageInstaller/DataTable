using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryHallOfFameUICtrl : UIControllerBase
{
	private RankingListInfo m_palyerInfo;

	private List<CelebrityStoryBattleCompletedInfo> m_rankListInfo;

	private CelebrifyStoryOriginPropType m_type;

	public GameObjectPool<CelebrifyStoryPlayerItemUICtrl> m_playerIetmPool = new GameObjectPool<CelebrifyStoryPlayerItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Root/PaiHangGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backRankBtn;

	[AutoBind("./Root/PaiHangGroup/TopGroup/TextGroup ", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankTitleState;

	[AutoBind("./Root/PaiHangGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankListState;

	[AutoBind("./Root/PaiHangGroup/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankListContent;

	[AutoBind("./Root/PaiHangGroup/HeroGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerItemObj;

	[AutoBind("./Root/MainGroup/HeroGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_shouFuBtn;

	[AutoBind("./Root/MainGroup/HeroGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wuShenBtn;

	[AutoBind("./Root/MainGroup/HeroGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wenKuiBtn;

	[AutoBind("./Root/MainGroup/HeroGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gaoShiBtn;

	[AutoBind("./Root/MainGroup/HeroGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_xianZunBtn;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnBackRankClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnRankListTypeBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_playerItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPlayerItemUICtrl>(m_playerItemObj);
		m_playerIetmPool.Setup(m_playerItemObj, m_rankListContent);
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_backRankBtn.onClick.AddListener(OnBackRankBtnClick);
		m_shouFuBtn.onClick.AddListener(() =>
		{
			OnRankListTypeBtnClick(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_ShangYe);
		});
		m_wuShenBtn.onClick.AddListener(() =>
		{
			OnRankListTypeBtnClick(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WuLi);
		});
		m_wenKuiBtn.onClick.AddListener(() =>
		{
			OnRankListTypeBtnClick(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_WenHua);
		});
		m_gaoShiBtn.onClick.AddListener(() =>
		{
			OnRankListTypeBtnClick(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_GuanLu);
		});
		m_xianZunBtn.onClick.AddListener(() =>
		{
			OnRankListTypeBtnClick(CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_XianLu);
		});
		m_rankListState.SetActiveSafely(p2: false);
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(RankingListInfo p1, List<CelebrityStoryBattleCompletedInfo> p2, CelebrifyStoryOriginPropType p3, bool p4 = false)
	{
		m_type = p3;
		if (m_type != CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
		{
			m_palyerInfo = p1;
			m_rankListInfo = p2;
			List<int> list = Enumerable.Range(0, m_rankListInfo.Count).ToList();
			list.Sort((int index3, int index2) => m_rankListInfo.get_Item(index2).CelebrityProps.get_Item((int)p3).CompareTo(m_rankListInfo.get_Item(index3).CelebrityProps.get_Item((int)p3)));
			m_playerIetmPool.Deactive();
			for (int num = 0; num < m_rankListInfo.Count; num++)
			{
				int index = list.get_Item(num);
				m_playerIetmPool.Allocate().UpdateItem(m_palyerInfo.PlayerList.get_Item(index), m_rankListInfo.get_Item(index), m_type, num == 0);
			}
		}
		ShowUIByType(p4);
	}

	public void ShowUIByType(bool p1)
	{
		if (!p1)
		{
			if (m_type == CelebrifyStoryOriginPropType.CelebrifyStoryOriginPropType_Unknow)
			{
				m_rankListState.SetToUIStateExtra("Close", p2: false, p3: false);
				return;
			}
			m_rankTitleState.SetToUIStateExtra(CelebrifyStoryUtility.GetRankTitleStateByType(m_type));
			m_rankListState.SetToUIStateExtra("Show", p2: false, p3: false);
		}
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnBackRankBtnClick()
	{
		if (EventOnBackRankClick != null)
		{
			EventOnBackRankClick();
		}
	}

	private void OnRankListTypeBtnClick(CelebrifyStoryOriginPropType p1)
	{
		if (EventOnRankListTypeBtnClick != null)
		{
			EventOnRankListTypeBtnClick(p1);
		}
	}
}

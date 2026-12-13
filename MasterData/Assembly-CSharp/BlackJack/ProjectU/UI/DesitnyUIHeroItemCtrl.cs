using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUIHeroItemCtrl : UIControllerBase
{
	public bool CanOpen;

	public bool Locked;

	public int UnLockLevel;

	public static bool bUnLocking;

	public Action<int> EventOnClickButton;

	public Action EventOnUnLock;

	public ConfigDataCharacterInfo m_heroInfo;

	public DesitnyUIMainPanelController m_desPanelCtrl;

	private Dictionary<string, GameObject> m_dicFxParent = new Dictionary<string, GameObject>();

	private int m_group;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_commonUIState;

	[AutoBind("./NormalHead/HeadItem", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./NormalHead/QualityImg", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./Locked25/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLvLocked;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_dicFxParent.set_Item("CanOpenR", transform.Find("FX_FettersUI_R").gameObject);
		m_dicFxParent.set_Item("AniR", transform.Find("FX_FettersUI_R_hit").gameObject);
		m_dicFxParent.set_Item("CanOpenSR", transform.Find("FX_FettersUI_SR").gameObject);
		m_dicFxParent.set_Item("AniSR", transform.Find("FX_FettersUI_SR_hit").gameObject);
		m_dicFxParent.set_Item("CanOpenSSR", transform.Find("FX_FettersUI_SSR").gameObject);
		m_dicFxParent.set_Item("AniSSR", transform.Find("FX_FettersUI_SSR_hit").gameObject);
		m_dicFxParent.set_Item("RedMark", transform.Find("FX_RedMarkFX").gameObject);
	}

	public void Initialize(ConfigDataCharacterInfo _1, ConfigDataCharacterFootprintAchievementInfo _1)
	{
		CanOpen = false;
		Locked = false;
		m_group = _1.STARPOS / 1000;
		UIUtility.SetSmallHeadIcon(m_icon, m_imgQuality, _1.ID);
		m_heroInfo = _1;
		EventOnClickButton = null;
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1.ID);
		UnLockLevel = _1.AchieveLevel;
		if (staticActor != null && _1.AchieveLevel > staticActor._0024bFC())
		{
			Locked = true;
		}
		if (PlayerContext.GamePlayer._0024znD(_1.ID, out var _))
		{
			PlayItemState("CanOpen" + HeroRarity(), true);
			CanOpen = true;
		}
		bool flag = UpdateRedPoint();
		if (!CanOpen)
		{
			if (Locked)
			{
				PlayItemState("Locked25", true);
			}
			else if (!flag)
			{
				PlayItemState("Open" + HeroRarity(), true);
			}
			else
			{
				PlayItemState("RedMark", true);
			}
		}
		m_txtLvLocked.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnLockChrAchieve), _1.AchieveLevel);
	}

	public bool UpdateRedPoint()
	{
		RedPointComponent componentInChildren = GetComponentInChildren<RedPointComponent>();
		if (componentInChildren != null)
		{
			componentInChildren._0024hpb(0, m_heroInfo.ID);
		}
		if (CanOpen || Locked)
		{
			if (componentInChildren != null && componentInChildren.mRedpoint != null)
			{
				componentInChildren.mRedpoint.SetActiveSafely(_1: false);
				return false;
			}
		}
		else if (componentInChildren != null)
		{
			componentInChildren._0024Fpb();
			if (DestinyUIUtility.UpdateRedPointState(m_heroInfo.ID))
			{
				Singleton<RedPointSystem>.Instance._0024ppb(componentInChildren.msTreeNodeName, 1);
				return true;
			}
			Singleton<RedPointSystem>.Instance._0024ppb(componentInChildren.msTreeNodeName, 0);
			return false;
		}
		return false;
	}

	public void OnClick()
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterListStarLock, m_heroInfo.ID) || bUnLocking)
		{
			return;
		}
		if (PlayerContext.GamePlayer._0024znD(m_heroInfo.ID, out var _))
		{
			DestinyCharacterCollectionNetTask destinyCharacterCollectionNetTask = new DestinyCharacterCollectionNetTask(m_heroInfo.ID);
			destinyCharacterCollectionNetTask.EventOnGetCharacterCollectionRewardAck += (int num, int num2, List<BagItem> list) =>
			{
				if (num == 0)
				{
					OnUnLock(list);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(num);
				}
			};
			destinyCharacterCollectionNetTask.Start();
		}
		else if (Locked)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnLockChrAchieveLvLimit), UnLockLevel));
		}
		else
		{
			EventOnClickButton(m_heroInfo.ID);
		}
	}

	private string HeroRarity()
	{
		return m_heroInfo.Rarity switch
		{
			Rarity.Rarity_SSR => "SSR", 
			Rarity.Rarity_SR => "SR", 
			_ => "R", 
		};
	}

	public void OnUnLock(List<BagItem> _1)
	{
		bUnLocking = true;
		CanOpen = PlayerContext.GamePlayer._0024znD(m_heroInfo.ID, out var _);
		bool showredmark = UpdateRedPoint();
		PlayItemState("Ani" + HeroRarity(), _1: false, _1: true, delegate
		{
			if (_1 != null && _1.Count > 0)
			{
				ShowRewardUITask.StartUITask(_1);
			}
			bUnLocking = false;
			if (Locked)
			{
				PlayItemState("Locked25", true);
			}
			else if (showredmark)
			{
				PlayItemState("RedMark", true);
			}
		});
		if (EventOnUnLock != null)
		{
			EventOnUnLock();
		}
	}

	public void TryUnLock()
	{
		if (PlayerContext.GamePlayer._0024znD(m_heroInfo.ID, out var _))
		{
			return;
		}
		bool canOpen = CanOpen;
		CanOpen = false;
		bool showredmark = UpdateRedPoint();
		if (!canOpen)
		{
			return;
		}
		bUnLocking = true;
		PlayItemState("Ani" + HeroRarity(), _1: false, _1: true, delegate
		{
			bUnLocking = false;
			if (Locked)
			{
				PlayItemState("Locked25", true);
			}
			else if (showredmark)
			{
				PlayItemState("RedMark", true);
			}
		});
	}

	private void PlayItemState(string _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		if (!(null == m_commonUIState))
		{
			m_commonUIState.SetToUIStateExtra(_1, _1, _1, _1);
			if (null != m_desPanelCtrl && m_dicFxParent.ContainsKey(_1) && m_group == m_desPanelCtrl.CurrentGroup)
			{
				m_desPanelCtrl.PlayHeroItemStatefx(m_dicFxParent.get_Item(_1), _1);
			}
		}
	}
}

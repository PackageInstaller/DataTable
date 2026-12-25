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

	public void Initialize(ConfigDataCharacterInfo p1, ConfigDataCharacterFootprintAchievementInfo p2)
	{
		CanOpen = false;
		Locked = false;
		m_group = p2.STARPOS / 1000;
		UIUtility.SetSmallHeadIcon(m_icon, m_imgQuality, p1.ID);
		m_heroInfo = p1;
		EventOnClickButton = null;
		IStaticActor staticActor = PlayerContext.GamePlayer._0024snD(p1.ID);
		UnLockLevel = p2.AchieveLevel;
		if (staticActor != null && p2.AchieveLevel > staticActor._0024WgC())
		{
			Locked = true;
		}
		if (PlayerContext.GamePlayer._0024bOD(p1.ID, out var _))
		{
			PlayItemState("CanOpen" + HeroRarity(), p2: true);
			CanOpen = true;
		}
		bool flag = UpdateRedPoint();
		if (!CanOpen)
		{
			if (Locked)
			{
				PlayItemState("Locked25", p2: true);
			}
			else if (!flag)
			{
				PlayItemState("Open" + HeroRarity(), p2: true);
			}
			else
			{
				PlayItemState("RedMark", p2: true);
			}
		}
		m_txtLvLocked.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnLockChrAchieve), p2.AchieveLevel);
	}

	public bool UpdateRedPoint()
	{
		RedPointComponent componentInChildren = GetComponentInChildren<RedPointComponent>();
		if (componentInChildren != null)
		{
			componentInChildren._0024OPb(0, m_heroInfo.ID);
		}
		if (CanOpen || Locked)
		{
			if (componentInChildren != null && componentInChildren.mRedpoint != null)
			{
				componentInChildren.mRedpoint.SetActiveSafely(p2: false);
				return false;
			}
		}
		else if (componentInChildren != null)
		{
			componentInChildren._0024nPb();
			if (DestinyUIUtility.UpdateRedPointState(m_heroInfo.ID))
			{
				Singleton<RedPointSystem>.Instance._0024WPb(componentInChildren.msTreeNodeName, 1);
				return true;
			}
			Singleton<RedPointSystem>.Instance._0024WPb(componentInChildren.msTreeNodeName, 0);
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
		if (PlayerContext.GamePlayer._0024bOD(m_heroInfo.ID, out var _))
		{
			DestinyCharacterCollectionNetTask destinyCharacterCollectionNetTask = new DestinyCharacterCollectionNetTask(m_heroInfo.ID);
			destinyCharacterCollectionNetTask.EventOnGetCharacterCollectionRewardAck += (int num, int num2, List<BagItem> p2) =>
			{
				if (num == 0)
				{
					OnUnLock(p2);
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
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnLockChrAchieveLvLimit), UnLockLevel));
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

	public void OnUnLock(List<BagItem> p1)
	{
		bUnLocking = true;
		CanOpen = PlayerContext.GamePlayer._0024bOD(m_heroInfo.ID, out var _);
		bool showredmark = UpdateRedPoint();
		PlayItemState("Ani" + HeroRarity(), p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null && p1.Count > 0)
			{
				ShowRewardUITask.StartUITask(p1);
			}
			bUnLocking = false;
			if (Locked)
			{
				PlayItemState("Locked25", p2: true);
			}
			else if (showredmark)
			{
				PlayItemState("RedMark", p2: true);
			}
		});
		if (EventOnUnLock != null)
		{
			EventOnUnLock();
		}
	}

	public void TryUnLock()
	{
		if (PlayerContext.GamePlayer._0024bOD(m_heroInfo.ID, out var _))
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
		PlayItemState("Ani" + HeroRarity(), p2: false, p3: true, (bool flag) =>
		{
			bUnLocking = false;
			if (Locked)
			{
				PlayItemState("Locked25", p2: true);
			}
			else if (showredmark)
			{
				PlayItemState("RedMark", p2: true);
			}
		});
	}

	private void PlayItemState(string p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		if (!(null == m_commonUIState))
		{
			m_commonUIState.SetToUIStateExtra(p1, p2, p3, p4);
			if (null != m_desPanelCtrl && m_dicFxParent.ContainsKey(p1) && m_group == m_desPanelCtrl.CurrentGroup)
			{
				m_desPanelCtrl.PlayHeroItemStatefx(m_dicFxParent.get_Item(p1), p1);
			}
		}
	}
}

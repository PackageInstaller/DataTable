using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RewardItemWithTagUIController : UIControllerBase
{
	[Flags]
	public enum ERewardState
	{
		None = 1,
		Achieve = 2,
		Team = 4,
		Daily = 8,
		Treasure = 0x10,
		Plus = 0x20,
		BuddhaHigh = 0x40,
		ExtraReward = 0x80,
		Newbee = 0x100,
		Unexpected = 0x200,
		Travel = 0x400,
		LiXuZhaoYuan = 0x800,
		TeXuanFengLi = 0x1000,
		Bless = 0x2000
	}

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyObj;

	[AutoBind("./KindTag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardStateCtrl;

	[AutoBind("./KindTag/QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityGroup;

	[AutoBind("./KindTag/LabelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_liYuLabelGroup;

	[AutoBind("./KindTag/LabelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_liYuText;

	public CommonItemIconUIController ItemCtrl { get; private set; }

	public ScrollItemBaseUIController ScrollItemCtrl { get; private set; }

	public void Init()
	{
		if (ItemCtrl == null)
		{
			ItemCtrl = CommonItemIconUIController.CreateItemIcon(m_emptyObj.transform, null);
		}
		if (ScrollItemCtrl == null)
		{
			ScrollItemCtrl = gameObject.GetOrAddComponent<ScrollItemBaseUIController>();
			ScrollItemCtrl.Init(this);
		}
	}

	public void SetItemInfo(BagItem p1, bool p2 = true)
	{
		Init();
		ItemCtrl.SetItemInfo(p1, p2);
		m_qualityGroup.SetActiveSafely(p2: false);
		IRewardItem rewardItem = p1 as IRewardItem;
		ERewardState eRewardState = ERewardState.None;
		if (rewardItem != null)
		{
			eRewardState = rewardItem.RwdState;
			SetRewardState(eRewardState);
		}
		else
		{
			m_rewardStateCtrl.SetActiveSafely(p2: false);
		}
		SetSoulQuality(p1);
		ShowExtraState(eRewardState);
	}

	public void SetSoulQuality(BagItem p1)
	{
		if (p1.m_type == ItemType.ItemType_Soul && p1.ItemConfig != null)
		{
			SetQuality(p1.ItemConfig.Rarity);
			ItemCtrl.SetSoulLevelGroup(p1: false);
		}
	}

	public void SetQuality(Rarity p1)
	{
		string text = "R";
		m_qualityGroup.SetToUIStateExtra(p1 switch
		{
			Rarity.Rarity_SSR => "SSR", 
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_R => "R", 
			_ => "N", 
		});
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = p1;
	}

	public void SetRewardState(ERewardState p1)
	{
		m_rewardStateCtrl.SetActiveSafely(p2: true);
		m_rewardStateCtrl.SetToUIStateExtra(GetRewardStateName(p1));
	}

	private void ShowExtraState(ERewardState p1)
	{
		if ((p1 & ERewardState.LiXuZhaoYuan) == ERewardState.LiXuZhaoYuan)
		{
			m_liYuLabelGroup.SetActiveSafely(p2: true);
			m_liYuText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_LiYuZhaoHuan));
		}
		else if ((p1 & ERewardState.TeXuanFengLi) == ERewardState.TeXuanFengLi)
		{
			m_liYuLabelGroup.SetActiveSafely(p2: true);
			m_liYuText.SetTextSafely(ConfigDataUtils._0024thb(StringTableId.StringTableId_TeXuanFengLi));
		}
		else
		{
			m_liYuLabelGroup.SetActiveSafely(p2: false);
		}
	}

	private string GetRewardStateName(ERewardState p1)
	{
		if ((p1 & ERewardState.None) == ERewardState.None)
		{
			return "Normal";
		}
		if ((p1 & ERewardState.Achieve) == ERewardState.Achieve)
		{
			return "Achievement";
		}
		if ((p1 & ERewardState.Team) == ERewardState.Team)
		{
			return "Team";
		}
		if ((p1 & ERewardState.Daily) == ERewardState.Daily)
		{
			return "Daily";
		}
		if ((p1 & ERewardState.Treasure) == ERewardState.Treasure)
		{
			return "TreasureChest";
		}
		if ((p1 & ERewardState.Plus) == ERewardState.Plus)
		{
			return "RareImage";
		}
		if ((p1 & ERewardState.BuddhaHigh) == ERewardState.BuddhaHigh)
		{
			return "BuddhaHigh";
		}
		if ((p1 & ERewardState.ExtraReward) == ERewardState.ExtraReward)
		{
			return "ExtraReward";
		}
		if ((p1 & ERewardState.Newbee) == ERewardState.Newbee)
		{
			return "ExtraReward";
		}
		if ((p1 & ERewardState.Unexpected) == ERewardState.Unexpected)
		{
			return "WindFallImage";
		}
		if ((p1 & ERewardState.Travel) == ERewardState.Travel)
		{
			return "TravelledImage";
		}
		if ((p1 & ERewardState.Bless) == ERewardState.Bless)
		{
			return "Bless";
		}
		return string.Empty;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}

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

	public void SetItemInfo(BagItem _1, bool _1 = true)
	{
		Init();
		ItemCtrl.SetItemInfo(_1, _1);
		m_qualityGroup.SetActiveSafely(_1: false);
		IRewardItem rewardItem = _1 as IRewardItem;
		ERewardState eRewardState = ERewardState.None;
		if (rewardItem != null)
		{
			eRewardState = rewardItem.RwdState;
			SetRewardState(eRewardState);
		}
		else
		{
			m_rewardStateCtrl.SetActiveSafely(_1: false);
		}
		SetSoulQuality(_1);
		ShowExtraState(eRewardState);
	}

	public void SetSoulQuality(BagItem _1)
	{
		if (_1.m_type == ItemType.ItemType_Soul && _1.ItemConfig != null)
		{
			SetQuality(_1.ItemConfig.Rarity);
			ItemCtrl.SetSoulLevelGroup(_1: false);
		}
	}

	public void SetQuality(Rarity _1)
	{
		string text = "R";
		m_qualityGroup.SetToUIStateExtra(_1 switch
		{
			Rarity.Rarity_SSR => "SSR", 
			Rarity.Rarity_SR => "SR", 
			Rarity.Rarity_R => "R", 
			_ => "N", 
		});
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void SetRewardState(ERewardState _1)
	{
		m_rewardStateCtrl.SetActiveSafely(_1: true);
		m_rewardStateCtrl.SetToUIStateExtra(GetRewardStateName(_1));
	}

	private void ShowExtraState(ERewardState _1)
	{
		if ((_1 & ERewardState.LiXuZhaoYuan) == ERewardState.LiXuZhaoYuan)
		{
			m_liYuLabelGroup.SetActiveSafely(_1: true);
			m_liYuText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LiYuZhaoHuan));
		}
		else if ((_1 & ERewardState.TeXuanFengLi) == ERewardState.TeXuanFengLi)
		{
			m_liYuLabelGroup.SetActiveSafely(_1: true);
			m_liYuText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TeXuanFengLi));
		}
		else
		{
			m_liYuLabelGroup.SetActiveSafely(_1: false);
		}
	}

	private string GetRewardStateName(ERewardState _1)
	{
		if ((_1 & ERewardState.None) == ERewardState.None)
		{
			return "Normal";
		}
		if ((_1 & ERewardState.Achieve) == ERewardState.Achieve)
		{
			return "Achievement";
		}
		if ((_1 & ERewardState.Team) == ERewardState.Team)
		{
			return "Team";
		}
		if ((_1 & ERewardState.Daily) == ERewardState.Daily)
		{
			return "Daily";
		}
		if ((_1 & ERewardState.Treasure) == ERewardState.Treasure)
		{
			return "TreasureChest";
		}
		if ((_1 & ERewardState.Plus) == ERewardState.Plus)
		{
			return "RareImage";
		}
		if ((_1 & ERewardState.BuddhaHigh) == ERewardState.BuddhaHigh)
		{
			return "BuddhaHigh";
		}
		if ((_1 & ERewardState.ExtraReward) == ERewardState.ExtraReward)
		{
			return "ExtraReward";
		}
		if ((_1 & ERewardState.Newbee) == ERewardState.Newbee)
		{
			return "ExtraReward";
		}
		if ((_1 & ERewardState.Unexpected) == ERewardState.Unexpected)
		{
			return "WindFallImage";
		}
		if ((_1 & ERewardState.Travel) == ERewardState.Travel)
		{
			return "TravelledImage";
		}
		if ((_1 & ERewardState.Bless) == ERewardState.Bless)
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

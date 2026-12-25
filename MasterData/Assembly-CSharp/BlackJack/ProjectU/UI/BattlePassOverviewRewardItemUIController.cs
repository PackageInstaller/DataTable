using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassOverviewRewardItemUIController : UIControllerBase
{
	public List<BattlePassOverviewItemIconUIController> m_itemIconList = new List<BattlePassOverviewItemIconUIController>();

	private const int m_bgLoopCount = 5;

	private const int m_bgCount = 4;

	private const string m_titleNormalStateMode = "Nomal";

	private const string m_titleNowLevelStateMode = "NowLevel";

	private const string m_titleGreyStateMode = "Grey";

	private const string m_bgLightStateName = "Light";

	private const string m_bgLightBackStateName = "LightBack";

	private const string m_bgDarkStateName = "Dark";

	private const string m_bgDarkBackStateName = "DarkBack";

	private const string m_bgAllStateName = "All";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./LevelTextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTextGrey;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIconDummy1;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIconDummy2;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemIconDummy3;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./BgColorGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./BgColorGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_bgLayoutGroup;

	[AutoBind("./BgColorGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgLightImage;

	[AutoBind("./BgColorGroup/ImageBack", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgLightBackImage;

	[AutoBind("./BgColorGroup/ImageDark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgDarkImage;

	[AutoBind("./BgColorGroup/ImageDarkBack", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bgDarkBackImage;

	[AutoBind("./LevelLineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goldBar;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int Level { get; set; }

	public bool IsPreview { get; set; }

	public bool IsExtra { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconList.Clear();
		m_itemIconList.Add(GameObjectUtility.AddControllerToGameObject<BattlePassOverviewItemIconUIController>(m_itemIconDummy1));
		m_itemIconList.Add(GameObjectUtility.AddControllerToGameObject<BattlePassOverviewItemIconUIController>(m_itemIconDummy2));
		m_itemIconList.Add(GameObjectUtility.AddControllerToGameObject<BattlePassOverviewItemIconUIController>(m_itemIconDummy3));
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		foreach (BattlePassOverviewItemIconUIController itemIcon in m_itemIconList)
		{
			itemIcon.Init();
		}
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public void UpdateItem(int p1, int p2, int p3, int p4, ConfigDataBattlePassLevelInfo p5, bool p6 = false)
	{
		IsShowContent(p5 != null);
		if (p5 != null)
		{
			Level = p5.Level;
			IsExtra = false;
			IsPreview = p6;
			UpdateBg(p1, p2);
			m_goldBar.SetActiveSafely(p4 + 1 == Level && !IsPreview && !IsExtra);
			bool flag = p4 >= p5.Level;
			CommonUIStateController mainStateCtrl = m_mainStateCtrl;
			string p7;
			if (p6)
			{
				p7 = "Nomal";
			}
			else
			{
				p7 = (flag ? "NowLevel" : "Grey");
			}
			mainStateCtrl.SetToUIStateExtra(p7, p2: false, p3: false);
			string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), Level);
			m_levelText.text = text;
			m_levelTextGrey.text = text;
			List<ItemInfo> list = new List<ItemInfo>();
			if (BattlePassUtil.GetDropGroupRewardList(p5.NormalReward).Count <= 0)
			{
				list.Add(null);
			}
			list.AddRange(BattlePassUtil.GetLevelRewardItemList(p3, p5, p3: false));
			UpdateReward(p3, p4, list, p6);
		}
	}

	public void UpdateExtraReward(int p1, int p2, int p3, int p4, int p5, int p6, bool p7 = false)
	{
		IsShowContent(p1: true);
		Level = int.MaxValue;
		IsExtra = true;
		IsPreview = p7;
		UpdateBg(p1, 0);
		m_goldBar.SetActiveSafely(p2: false);
		bool flag = p2 > p3;
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p8;
		if (p7 || IsExtra)
		{
			p8 = "Nomal";
		}
		else
		{
			p8 = (flag ? "NowLevel" : "Grey");
		}
		mainStateCtrl.SetToUIStateExtra(p8, p2: false, p3: false);
		string text = $"{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), p3)}+";
		m_levelText.text = text;
		m_levelTextGrey.text = text;
		List<ItemInfo> list = new List<ItemInfo>();
		List<ItemInfo> dropGroupRewardList = BattlePassUtil.GetDropGroupRewardList(p5);
		if (dropGroupRewardList.Count > 0)
		{
			list.AddRange(dropGroupRewardList);
		}
		else
		{
			list.Add(null);
		}
		list.AddRange(BattlePassUtil.GetDropGroupRewardList(p6));
		UpdateReward(p4, p2, list, p7, p5: true, p3);
	}

	private void UpdateBg(int p1, int p2)
	{
		if (!IsExtra && !IsPreview)
		{
			m_bgStateCtrl.SetActiveSafely(p2: true);
			string p3 = GetBgState(p1, p2);
			if (p1 == p2)
			{
				m_bgLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
				SetBgImageOrder(p3, p2: true);
				p3 = "All";
			}
			else if (p1 == 0)
			{
				m_bgLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperRight;
				SetBgImageOrder(p3, p2: false);
				p3 = "All";
			}
			m_bgStateCtrl.SetToUIStateExtra(p3, p2: false, p3: false);
		}
		else
		{
			m_bgStateCtrl.SetActiveSafely(p2: false);
		}
	}

	private void UpdateReward(int p1, int p2, List<ItemInfo> p3, bool p4, bool p5 = false, int p6 = 0)
	{
		bool p7 = BattlePassUtil.IsPremiumPassActivated(p1);
		int p8 = PlayerContext.GamePlayer._0024rKD();
		int p9 = PlayerContext.GamePlayer._0024RKD();
		for (int i = 0; i < m_itemIconList.Count; i++)
		{
			if (p3.Count > i && m_itemIconList.get_Item(i) != null)
			{
				m_itemIconList.get_Item(i).RegisterOwnerCtrl(this);
				m_itemIconList.get_Item(i).UpdateItem(i, p3.get_Item(i), p9, p8, p2, p6, p7);
			}
			else
			{
				m_itemIconList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	private void IsShowContent(bool p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Nomal");
		m_levelText.SetActiveSafely(p1);
		m_itemIconDummy1.SetActiveSafely(p1);
		m_itemIconDummy2.SetActiveSafely(p1);
		m_itemIconDummy3.SetActiveSafely(p1);
	}

	private string GetBgState(int p1, int p2)
	{
		return (p1 % 5) switch
		{
			0 => "Light", 
			1 => "LightBack", 
			2 => "Dark", 
			3 => "DarkBack", 
			4 => "Dark", 
			_ => "Light", 
		};
	}

	private void SetBgImageOrder(string p1, bool p2)
	{
		switch (p1)
		{
		case "Light":
			if (p2)
			{
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
			}
			else
			{
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
			}
			break;
		case "LightBack":
			if (p2)
			{
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
			}
			else
			{
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
			}
			break;
		case "Dark":
			if (p2)
			{
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
			}
			else
			{
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgDarkBackImage.transform.SetAsLastSibling();
			}
			break;
		case "DarkBack":
			if (p2)
			{
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
			}
			else
			{
				m_bgDarkBackImage.transform.SetAsLastSibling();
				m_bgDarkImage.transform.SetAsLastSibling();
				m_bgLightBackImage.transform.SetAsLastSibling();
				m_bgLightImage.transform.SetAsLastSibling();
			}
			break;
		}
	}
}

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
		m_scrollItemCtrl.Init(this, _1: false);
		foreach (BattlePassOverviewItemIconUIController itemIcon in m_itemIconList)
		{
			itemIcon.Init();
		}
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public void UpdateItem(int _1, int _1, int _1, int _1, ConfigDataBattlePassLevelInfo _1, bool _1 = false)
	{
		IsShowContent(_1 != null);
		if (_1 != null)
		{
			Level = _1.Level;
			IsExtra = false;
			IsPreview = _1;
			UpdateBg(_1, _1);
			m_goldBar.SetActiveSafely(_1 + 1 == Level && !IsPreview && !IsExtra);
			bool flag = _1 >= _1.Level;
			CommonUIStateController mainStateCtrl = m_mainStateCtrl;
			string text;
			if (_1)
			{
				text = "Nomal";
			}
			else
			{
				text = (flag ? "NowLevel" : "Grey");
			}
			mainStateCtrl.SetToUIStateExtra(text, false, false);
			string text2 = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip), Level);
			m_levelText.text = text2;
			m_levelTextGrey.text = text2;
			List<ItemInfo> list = new List<ItemInfo>();
			if (BattlePassUtil.GetDropGroupRewardList(_1.NormalReward).Count <= 0)
			{
				list.Add(null);
			}
			list.AddRange(BattlePassUtil.GetLevelRewardItemList(_1, _1, _1: false));
			UpdateReward(_1, _1, list, _1);
		}
	}

	public void UpdateExtraReward(int _1, int _1, int _1, int _1, int _1, int _1, bool _1 = false)
	{
		IsShowContent(_1: true);
		Level = int.MaxValue;
		IsExtra = true;
		IsPreview = _1;
		UpdateBg(_1, 0);
		m_goldBar.SetActiveSafely(_1: false);
		bool flag = _1 > _1;
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1 || IsExtra)
		{
			text = "Nomal";
		}
		else
		{
			text = (flag ? "NowLevel" : "Grey");
		}
		mainStateCtrl.SetToUIStateExtra(text, false, false);
		string text2 = $"{string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip), _1)}+";
		m_levelText.text = text2;
		m_levelTextGrey.text = text2;
		List<ItemInfo> list = new List<ItemInfo>();
		List<ItemInfo> dropGroupRewardList = BattlePassUtil.GetDropGroupRewardList(_1);
		if (dropGroupRewardList.Count > 0)
		{
			list.AddRange(dropGroupRewardList);
		}
		else
		{
			list.Add(null);
		}
		list.AddRange(BattlePassUtil.GetDropGroupRewardList(_1));
		UpdateReward(_1, _1, list, _1, _1: true, _1);
	}

	private void UpdateBg(int _1, int _1)
	{
		if (!IsExtra && !IsPreview)
		{
			m_bgStateCtrl.SetActiveSafely(_1: true);
			string text = GetBgState(_1, _1);
			if (_1 == _1)
			{
				m_bgLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
				SetBgImageOrder(text, _1: true);
				text = "All";
			}
			else if (_1 == 0)
			{
				m_bgLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperRight;
				SetBgImageOrder(text, _1: false);
				text = "All";
			}
			m_bgStateCtrl.SetToUIStateExtra(text, false, false);
		}
		else
		{
			m_bgStateCtrl.SetActiveSafely(_1: false);
		}
	}

	private void UpdateReward(int _1, int _1, List<ItemInfo> _1, bool _1, bool _1 = false, int _1 = 0)
	{
		bool flag = BattlePassUtil.IsPremiumPassActivated(_1);
		int num = PlayerContext.GamePlayer._0024pJD();
		int num2 = PlayerContext.GamePlayer._0024PJD();
		for (int i = 0; i < m_itemIconList.Count; i++)
		{
			if (_1.Count > i && m_itemIconList.get_Item(i) != null)
			{
				m_itemIconList.get_Item(i).RegisterOwnerCtrl(this);
				m_itemIconList.get_Item(i).UpdateItem(i, _1.get_Item(i), num2, num, _1, _1, flag);
			}
			else
			{
				m_itemIconList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	private void IsShowContent(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Nomal");
		m_levelText.SetActiveSafely(_1);
		m_itemIconDummy1.SetActiveSafely(_1);
		m_itemIconDummy2.SetActiveSafely(_1);
		m_itemIconDummy3.SetActiveSafely(_1);
	}

	private string GetBgState(int _1, int _1)
	{
		return (_1 % 5) switch
		{
			0 => "Light", 
			1 => "LightBack", 
			2 => "Dark", 
			3 => "DarkBack", 
			4 => "Dark", 
			_ => "Light", 
		};
	}

	private void SetBgImageOrder(string _1, bool _1)
	{
		switch (_1)
		{
		case "Light":
			if (_1)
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
			if (_1)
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
			if (_1)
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
			if (_1)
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

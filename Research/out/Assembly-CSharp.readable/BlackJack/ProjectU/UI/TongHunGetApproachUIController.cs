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

public sealed class TongHunGetApproachUIController : UIControllerBase
{
	public Action<int> EventOnGetApproachClick;

	private int[] m_itemIds = new int[3];

	private CommonItemIconUIController[] m_itemIconCtrls = new CommonItemIconUIController[3];

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./Detail/Group/Item1/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Detail/Group/Item2/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./Detail/Group/Item3/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3;

	[AutoBind("./Detail/Group/Item1/Count/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText1;

	[AutoBind("./Detail/Group/Item2/Count/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText2;

	[AutoBind("./Detail/Group/Item3/Count/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText3;

	[AutoBind("./Detail/Group/Item1/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button1;

	[AutoBind("./Detail/Group/Item2/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button2;

	[AutoBind("./Detail/Group/Item3/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button3;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		if (p1 == null)
		{
			return;
		}
		SoulStoneType[] array = new SoulStoneType[3]
		{
			SoulStoneType.SoulStoneType_Heaven,
			SoulStoneType.SoulStoneType_Earth,
			SoulStoneType.SoulStoneType_Desolate
		};
		GameObject[] array2 = new GameObject[3] { m_item1, m_item2, m_item3 };
		Text[] array3 = new Text[3] { m_valueText1, m_valueText2, m_valueText3 };
		for (int i = 0; i < 3; i++)
		{
			int soulStoneItemId = GetSoulStoneItemId(p1.Group, array[i]);
			m_itemIds[i] = soulStoneItemId;
			if (m_itemIconCtrls[i] == null)
			{
				m_itemIconCtrls[i] = UIUtility.AttachCommonItemIconCtrl(array2[i].transform, p2: false, p3: false);
			}
			m_itemIconCtrls[i].SetItemInfo(ItemType.ItemType_Soul, soulStoneItemId, "", p4: false);
			m_itemIconCtrls[i].SetSoulLevelGroup(p1: false);
			int soulCount = GetSoulCount(p1, array[i], p2);
			array3[i].text = soulCount.ToString();
		}
		m_titleTxt.SetTextSafely(p1.Name);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button1.AddClickListener(() =>
		{
			if (EventOnGetApproachClick != null)
			{
				EventOnGetApproachClick(m_itemIds[0]);
			}
		});
		m_button2.AddClickListener(() =>
		{
			if (EventOnGetApproachClick != null)
			{
				EventOnGetApproachClick(m_itemIds[1]);
			}
		});
		m_button3.AddClickListener(() =>
		{
			if (EventOnGetApproachClick != null)
			{
				EventOnGetApproachClick(m_itemIds[2]);
			}
		});
	}

	private int GetSoulStoneItemId(int p1, SoulStoneType p2)
	{
		Dictionary<int, ConfigDataSoulStoneInfo> allConfigDataSoulStoneInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulStoneInfo();
		if (allConfigDataSoulStoneInfo == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, ConfigDataSoulStoneInfo> item in allConfigDataSoulStoneInfo)
		{
			ConfigDataSoulStoneInfo value = item.Value;
			if (value != null && value.SuitGroupId == p1 && value.SoulType == p2)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ID);
				if (configDataItemInfo != null && configDataItemInfo.Rarity == Rarity.Rarity_SSR)
				{
					return value.ID;
				}
			}
		}
		return 0;
	}

	private int GetSoulCount(ConfigDataSoulSuitInfo p1, SoulStoneType p2, List<SoulItemInfo> p3)
	{
		if (p3 == null)
		{
			return 0;
		}
		return Enumerable.Count(p3, (SoulItemInfo soulItemInfo) => SoulItemListFilterController.IsMatchSoulName(soulItemInfo, p1) && soulItemInfo.Config.SoulType == p2);
	}
}

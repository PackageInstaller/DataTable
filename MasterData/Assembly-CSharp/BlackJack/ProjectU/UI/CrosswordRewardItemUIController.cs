using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CrosswordRewardItemUIController : UIControllerBase
{
	private int m_index;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImage;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardCountText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public event Action<int, GameObject> EventOnItemClick;

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1, int p2, int p3, int p4)
	{
		int p5 = 0;
		m_index = p1;
		bool flag = GameStaticVar.gamePlayer._0024Nde(p2, p3);
		bool flag2 = GameStaticVar.gamePlayer._0024nde(p2, p3, out p5);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p6;
		if (flag)
		{
			p6 = "Got";
		}
		else
		{
			p6 = (flag2 ? "CanGet" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(p6);
		m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip), p1 + 1));
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p4, list);
		if (list != null && list.Count > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0).ItemId);
			m_rewardImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_rewardCountText.SetTextSafely(list.get_Item(0).Count);
		}
	}

	private void OnButtonClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_index, gameObject);
		}
	}
}

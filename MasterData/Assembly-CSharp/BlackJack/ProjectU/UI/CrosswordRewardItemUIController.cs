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

	public void UpdateItem(int _1, int _1, int _1, int _1)
	{
		int _2 = 0;
		m_index = _1;
		bool flag = GameStaticVar.gamePlayer._0024Lce(_1, _1);
		bool flag2 = GameStaticVar.gamePlayer._0024lce(_1, _1, out _2);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag)
		{
			text = "Got";
		}
		else
		{
			text = (flag2 ? "CanGet" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(text);
		m_levelText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LevelTip), _1 + 1));
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(_1, list);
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

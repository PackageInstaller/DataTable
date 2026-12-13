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

public class UnRealSea3DBLZCNewsItemUIController : UIControllerBase
{
	public Action<ConfigDataUnrealSeaAnniversaryNewsInfo> EventOnGetRewardItem;

	private ConfigDataUnrealSeaAnniversaryNewsInfo m_newsCnf;

	private List<GameObject> m_rewardItemTrans = new List<GameObject>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Button/ReceiveButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	[AutoBind("./ChuanWenName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./ChuanWenName/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./ChuanWenText/ChuanWenText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./CollectReward/ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelReward1;

	[AutoBind("./CollectReward/ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelReward2;

	[AutoBind("./CollectReward/ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelReward3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemTrans.Add(m_levelReward1);
		m_rewardItemTrans.Add(m_levelReward2);
		m_rewardItemTrans.Add(m_levelReward3);
		m_rewardBtn.onClick.AddListener(OnRewardBtnClick);
	}

	public void UpdateInfo(int _1, ConfigDataUnrealSeaAnniversaryNewsInfo _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null || _1 == null)
		{
			Debug.LogError("UnRealSea3DBLZCNewsItemUIController UpdateInfo settingCnf is null,id:" + _1);
			return;
		}
		bool flag = GameStaticVar.gamePlayer._0024fuD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _2);
		bool flag2 = _2 == 7327;
		bool flag3 = m_newsCnf == _1;
		CommonUIStateController mainStateController = m_mainStateController;
		string text;
		if (flag2)
		{
			text = "Collected";
		}
		else
		{
			text = (flag ? "Receive" : "UnCollected");
		}
		mainStateController.SetToUIStateExtra(text);
		m_newsCnf = _1;
		m_nameTxt.text = _1.Name;
		m_descTxt.text = _1.Descprition;
		m_icon.sprite = AssetUtility.GetSprite(_1.ICON);
		if (flag3)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_newsCnf.DropId, out var _3);
		int num = Mathf.Min(m_rewardItemTrans.Count, _3.Count);
		for (int i = 0; i < num; i++)
		{
			BagItem bagItem = _3.get_Item(i);
			GameObject gameObject = m_rewardItemTrans.get_Item(i);
			CommonItemIconUIController componentInChildren = gameObject.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(gameObject.transform, bagItem, true, true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
		}
		for (int j = num; j < m_rewardItemTrans.Count; j++)
		{
			m_rewardItemTrans.get_Item(j).SetActiveSafely(_1: false);
		}
	}

	private void OnRewardBtnClick()
	{
		if (EventOnGetRewardItem != null)
		{
			EventOnGetRewardItem(m_newsCnf);
		}
	}
}

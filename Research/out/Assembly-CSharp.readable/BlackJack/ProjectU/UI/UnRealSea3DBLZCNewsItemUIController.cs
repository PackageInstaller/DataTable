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

	public void UpdateInfo(int p1, ConfigDataUnrealSeaAnniversaryNewsInfo p2)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting == null || p2 == null)
		{
			Debug.LogError("UnRealSea3DBLZCNewsItemUIController UpdateInfo settingCnf is null,id:" + p1);
			return;
		}
		bool flag = GameStaticVar.gamePlayer._0024Yae(configDataUnrealSeaSetting.ActivityID, p2.ID, out var p3);
		bool flag2 = p3 == 7327;
		bool flag3 = m_newsCnf == p2;
		CommonUIStateController mainStateController = m_mainStateController;
		string p4;
		if (flag2)
		{
			p4 = "Collected";
		}
		else
		{
			p4 = (flag ? "Receive" : "UnCollected");
		}
		mainStateController.SetToUIStateExtra(p4);
		m_newsCnf = p2;
		m_nameTxt.text = p2.Name;
		m_descTxt.text = p2.Descprition;
		m_icon.sprite = AssetUtility.GetSprite(p2.ICON);
		if (flag3)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_newsCnf.DropId, out var p5);
		int num = Mathf.Min(m_rewardItemTrans.Count, p5.Count);
		for (int i = 0; i < num; i++)
		{
			BagItem bagItem = p5.get_Item(i);
			GameObject gameObject = m_rewardItemTrans.get_Item(i);
			CommonItemIconUIController componentInChildren = gameObject.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(gameObject.transform, bagItem, p3: true, p4: true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
		}
		for (int j = num; j < m_rewardItemTrans.Count; j++)
		{
			m_rewardItemTrans.get_Item(j).SetActiveSafely(p2: false);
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

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelJinDanZengliMissionItem : UIControllerBase
{
	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummyParent1;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./ButtonGroup/Receive", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getBtn;

	[AutoBind("./ButtonGroup/GoTo", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoBtn;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getStateCtrl;

	[AutoBind("./HeroItem/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_jindanText;

	[AutoBind("./HeroItem/JobGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jindanSign;

	[AutoBind("./HeroItem/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_jindanImage;

	public Action<int> ButtonClickCallBack;

	protected List<RewardItemWithTagUIController> m_items = new List<RewardItemWithTagUIController>();

	protected ConfigDataJinDanZengLiInfo m_jindanConf;

	protected ConfigDataMissionInfo m_missionInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_items.Count == 0)
		{
			GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), m_itemDummyParent1);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(p));
			m_items.ForEach((RewardItemWithTagUIController rewardItemWithTagUIController) =>
			{
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			});
		}
		m_getBtn.onClick.AddListener(OnBtnClick);
		m_gotoBtn.onClick.AddListener(OnBtnClick);
	}

	public void UpdateView(ConfigDataJinDanZengLiInfo p1)
	{
		m_missionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1.MissionId);
		m_jindanConf = p1;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		bool flag = gamePlayer._0024tyD(m_missionInfo.ID);
		bool flag2 = gamePlayer._0024TyD(m_missionInfo.ID);
		CommonUIStateController getStateCtrl = m_getStateCtrl;
		string p;
		if (flag)
		{
			p = "Received";
		}
		else
		{
			p = (flag2 ? "Receive" : "GoTo");
		}
		getStateCtrl.SetToUIStateExtra(p);
		if (m_gotoBtn.gameObject.activeSelf && m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None)
		{
			m_gotoBtn.SetActiveSafely(p2: false);
		}
		m_titleText.text = ConfigDataUtils._0024Shb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024Shb(m_missionInfo.DescStrKey);
		m_jindanText.text = ConfigDataUtils._0024Shb(m_jindanConf.ContentStrKey);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_jindanConf.ActorSign);
		m_jindanSign.SetActiveSafely(configDataActorSignInfo != null);
		m_jindanSign.sprite = ((configDataActorSignInfo != null) ? AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath) : null);
		m_jindanImage.sprite = AssetUtility.GetSprite(m_jindanConf.HeadImage);
		int p2 = GameStaticVar.gamePlayer._0024UYD(m_jindanConf.MissionId);
		int num = 0;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2, out var p3);
		foreach (BagItem item in p3)
		{
			if (m_items.Count > num)
			{
				m_items.get_Item(num).SetActiveSafely(p2: true);
				m_items.get_Item(num).SetItemInfo(item, p2: false);
				m_items.get_Item(num).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
				m_items.get_Item(num).ItemCtrl.m_qualityImage.SetActiveSafely(p2: false);
				m_items.get_Item(num).ItemCtrl.m_bgImage.SetActiveSafely(p2: false);
				num++;
			}
		}
	}

	private void OnBtnClick()
	{
		if (ButtonClickCallBack != null)
		{
			ButtonClickCallBack(m_missionInfo.ID);
		}
	}
}

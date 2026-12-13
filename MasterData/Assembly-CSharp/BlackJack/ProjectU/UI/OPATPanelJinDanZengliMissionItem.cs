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
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath), m_itemDummyParent1);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			m_items.ForEach((RewardItemWithTagUIController rewardItemWithTagUIController) =>
			{
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			});
		}
		m_getBtn.onClick.AddListener(OnBtnClick);
		m_gotoBtn.onClick.AddListener(OnBtnClick);
	}

	public void UpdateView(ConfigDataJinDanZengLiInfo _1)
	{
		m_missionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1.MissionId);
		m_jindanConf = _1;
		UpdateInfo();
	}

	private void UpdateInfo()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		bool flag = gamePlayer._0024ZRD(m_missionInfo.ID);
		bool flag2 = gamePlayer._0024asD(m_missionInfo.ID);
		CommonUIStateController getStateCtrl = m_getStateCtrl;
		string text;
		if (flag)
		{
			text = "Received";
		}
		else
		{
			text = (flag2 ? "Receive" : "GoTo");
		}
		getStateCtrl.SetToUIStateExtra(text);
		if (m_gotoBtn.gameObject.activeSelf && m_missionInfo.GoToFunction == GameFunctionType.GameFunctionType_None)
		{
			m_gotoBtn.SetActiveSafely(_1: false);
		}
		m_titleText.text = ConfigDataUtils._0024kGb(m_missionInfo.TitleStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(m_missionInfo.DescStrKey);
		m_jindanText.text = ConfigDataUtils._0024kGb(m_jindanConf.ContentStrKey);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_jindanConf.ActorSign);
		m_jindanSign.SetActiveSafely(configDataActorSignInfo != null);
		m_jindanSign.sprite = ((configDataActorSignInfo != null) ? AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath) : null);
		m_jindanImage.sprite = AssetUtility.GetSprite(m_jindanConf.HeadImage);
		int num = GameStaticVar.gamePlayer._0024bSD(m_jindanConf.MissionId);
		int num2 = 0;
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var );
		foreach (BagItem item in )
		{
			if (m_items.Count > num2)
			{
				m_items.get_Item(num2).SetActiveSafely(_1: true);
				m_items.get_Item(num2).SetItemInfo(item, _1: false);
				m_items.get_Item(num2).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
				m_items.get_Item(num2).ItemCtrl.m_qualityImage.SetActiveSafely(_1: false);
				m_items.get_Item(num2).ItemCtrl.m_bgImage.SetActiveSafely(_1: false);
				num2++;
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

using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapEventItemUIController : UIControllerBase
{
	private List<CommonItemIconUIController> m_itemCtrls = new List<CommonItemIconUIController>();

	[AutoBind("./Detail/ItemDummy/ItemBG1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBG1;

	[AutoBind("./Detail/ItemDummy/ItemBG2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBG2;

	[AutoBind("./Detail/ItemDummy/ItemBG3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBG3;

	[AutoBind("./Detail/ItemDummy/ItemBG4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBG4;

	[AutoBind("./Detail/ButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonButton;

	[AutoBind("./Detail/BG/Title/Title", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/BG/Title/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/BG/Title/TipImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tipImage;

	[AutoBind("./Detail/BG/Title/TipImage/ImageGreen", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageGreen;

	[AutoBind("./Detail/BG/Title/TipImage/ImagePurple", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imagePurple;

	[AutoBind("./Detail/BG/Title/TipImage/TextPlot", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textPlot;

	[AutoBind("./Detail/BG/Title/TipImage/TextChallenge", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textChallenge;

	[AutoBind("./Detail/BorderImage/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./Detail/BlessingBtn", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blessingBtn;

	[AutoBind("./Detail/SaoButtonButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_saoButtonButton;

	public IPointEvent PointEvent { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<IPointEvent> EventOnItem;

	public event Action<IPointEvent> EventOnSweepCb;

	public event Action<GameObject, ConfigDataWayPointEventInfo> EventOnBless;

	public void ShowItem(IPointEvent p1)
	{
		PointEvent = p1;
		WorldWayPointEventInfo worldWayPointEventInfo = p1._0024doE();
		ConfigDataWayPointEventInfo config = p1._0024doE().Config;
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(config.ID);
		m_titleText.text = ConfigDataUtils._0024Shb(worldWayPointEventInfo.Config.NameStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(config.FuncTypeParam);
		if (configDataBattleSceneInfo == null)
		{
			m_levelText.text = "??";
		}
		else
		{
			m_levelText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip1), configDataBattleSceneInfo.DefaultNpcLevel);
		}
		bool flag = p1._0024BoE(0);
		m_tipImage.SetToUIStateExtra((config.EventShowType == WayPointEventShowType.WayPointEventShowType_Challlenge) ? "Purple" : "Green");
		UpdateDropReward();
		int num = (flag ? config.EnergySuccess : config.FirstEnergySuccess);
		m_textNum.text = num.ToString();
		bool flag2 = flag && config.WinBuffId != 0;
		m_blessingBtn.SetActiveSafely(flag2);
		if (flag2 && (bool)m_blessingBtn.GetComponent<Image>())
		{
			m_blessingBtn.GetComponent<Image>();
			ConfigDataLoader.Instance.GetConfigDataActorBufInfo(config.WinBuffId);
		}
		m_saoButtonButton.SetActiveSafely(flag && configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.IsSweep);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject item2 in new List<GameObject> { m_itemBG1, m_itemBG2, m_itemBG3, m_itemBG4 })
		{
			CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(item2.transform, null);
			m_itemCtrls.Add(item);
		}
		m_buttonButton.onClick.AddListener(OnClickCb);
		m_blessingBtn.onClick.AddListener(OnBlessBtnCb);
		m_saoButtonButton.onClick.AddListener(OnSaoDangCb);
	}

	private void UpdateDropReward()
	{
		ConfigDataWayPointEventInfo config = PointEvent._0024doE().Config;
		int p = (PointEvent._0024BoE(0) ? config.RewardDropId : config.FirstRewardDropId);
		if (config.EventType == WayPointEventType.WayPointEventType_Fortuitous)
		{
			p = config.RewardDropId;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p, out var p2);
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemCtrls.get_Item(i);
			if (i < p2.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p2.get_Item(i), p2.get_Item(i).m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnClickCb()
	{
		if (EventOnItem != null)
		{
			EventOnItem(PointEvent);
		}
	}

	private void OnBlessBtnCb()
	{
		if (EventOnBless != null)
		{
			EventOnBless(m_blessingBtn.gameObject, PointEvent._0024DoE());
		}
	}

	private void OnSaoDangCb()
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(PointEvent);
		}
	}
}

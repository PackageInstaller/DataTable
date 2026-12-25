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

public sealed class GreenSnakeEventItemUIController : UIControllerBase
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

	public ConfigDataUnrealSeaLevelInfo ConfUnrealSeaLevelInfo { get; private set; }

	public bool IsComplete { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ConfigDataUnrealSeaLevelInfo> EventOnItem;

	public event Action<ConfigDataUnrealSeaLevelInfo> EventOnSweepCb;

	public event Action<GameObject, ConfigDataUnrealSeaLevelInfo> EventOnBless;

	public void ShowItem(ConfigDataUnrealSeaLevelInfo p1)
	{
		ConfUnrealSeaLevelInfo = p1;
		IsComplete = GameStaticVar.gamePlayer._0024qae(p1.ID);
		m_titleText.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId);
		if (configDataBattleSceneInfo == null)
		{
			m_levelText.text = "??";
		}
		else
		{
			m_levelText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip1), configDataBattleSceneInfo.DefaultNpcLevel);
		}
		m_tipImage.SetActiveSafely(p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown);
		if (p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			string p2 = ((p1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario) ? "Green" : "Purple");
			m_tipImage.SetToUIStateExtra(p2);
			m_textChallenge.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ChallengeTip);
		}
		int num = (IsComplete ? p1.EnergySuccess : p1.FirstEnergySuccess);
		m_textNum.text = num.ToString();
		bool flag = IsComplete && p1.Buff.Count != 0;
		m_blessingBtn.SetActiveSafely(flag);
		if (flag && (bool)m_blessingBtn.GetComponent<Image>())
		{
			Image component = m_blessingBtn.GetComponent<Image>();
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.Buff.get_Item(0));
			component.sprite = AssetUtility.GetSprite(configDataActorBufInfo.Icon);
		}
		m_saoButtonButton.SetActiveSafely(IsComplete && p1.LoopStage);
		UpdateDropReward();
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
		CommonLogicUtil.ConvertDropIdToBagItemBase(IsComplete ? ConfUnrealSeaLevelInfo.DropId : ConfUnrealSeaLevelInfo.FirstRewardDropId, out var p);
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemCtrls.get_Item(i);
			if (i < p.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p.get_Item(i), p.get_Item(i).m_count > 0);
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
			EventOnItem(ConfUnrealSeaLevelInfo);
		}
	}

	private void OnBlessBtnCb()
	{
		if (EventOnBless != null)
		{
			EventOnBless(m_blessingBtn.gameObject, ConfUnrealSeaLevelInfo);
		}
	}

	private void OnSaoDangCb()
	{
		if (EventOnSweepCb != null)
		{
			EventOnSweepCb(ConfUnrealSeaLevelInfo);
		}
	}
}

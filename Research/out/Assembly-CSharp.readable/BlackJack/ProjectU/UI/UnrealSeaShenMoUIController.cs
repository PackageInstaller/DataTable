using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoUIController : UIControllerBase
{
	private GameObjectPool<UnrealSeaShenMoLevelItemUIController> m_levelItemPool = new GameObjectPool<UnrealSeaShenMoLevelItemUIController>();

	private List<UnrealSeaShenMoLevelItemUIController> m_levelItemList = new List<UnrealSeaShenMoLevelItemUIController>();

	private GameObjectPool<UnrealSeaShenMoRewardItemUIController> m_rewardItemPool = new GameObjectPool<UnrealSeaShenMoRewardItemUIController>();

	private GameObject m_leftFxObj;

	private GameObject m_rightFxObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/TopicGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pvButton;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./Root/LowerLeftScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_levelRoot;

	[AutoBind("./Root/LowerLeftScrollView/Viewport/Content/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./Root/RightGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Root/RightGroup/ItemScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItem;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyRoot;

	[AutoBind("./Root/ButtonR/BattleButton/HungryGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyText;

	[AutoBind("./Root/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_storeRedMark;

	public event Action<int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<UnrealSeaShenMoRewardItemUIController>(m_rewardItem);
		m_rewardItemPool.Setup(m_rewardItem, m_rewardRoot);
		m_rewardItem.SetActiveSafely(p2: false);
		m_levelItemList.Clear();
		GameObjectUtility.AddControllerToGameObject<UnrealSeaShenMoLevelItemUIController>(m_levelItemObj);
		m_levelItemPool.Setup(m_levelItemObj, m_levelRoot.gameObject);
		m_levelItemObj.SetActiveSafely(p2: false);
		m_levelRoot.anchorMax = Vector2.zero;
		m_levelRoot.anchorMin = Vector2.zero;
		m_levelRoot.pivot = Vector2.zero;
	}

	public void InitFx(string p1, string p2)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		m_leftFxObj = GameObjectInstanteUtil.Instantiate(asset, gameObject.transform);
		m_leftFxObj.SetActiveSafely(p2: false);
		GameObject asset2 = AssetUtility.GetAsset<GameObject>(p2);
		m_rightFxObj = GameObjectInstanteUtil.Instantiate(asset2, gameObject.transform);
		m_rightFxObj.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		UnityEngine.Object.Destroy(m_leftFxObj);
		UnityEngine.Object.Destroy(m_rightFxObj);
		m_leftFxObj = null;
		m_rightFxObj = null;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, int p2, ILBOperationalActivityBase p3)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2);
		int num = 0;
		m_levelItemList.Clear();
		m_levelItemPool.Deactive();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool p4 = false;
				UnrealSeaShenMoLevelItemUIController unrealSeaShenMoLevelItemUIController = m_levelItemPool.Allocate(out p4);
				unrealSeaShenMoLevelItemUIController.Init(num, p1, i, OnLevelItemClick);
				num++;
				m_levelItemList.Add(unrealSeaShenMoLevelItemUIController);
			}
		}
		m_storeButton.SetActiveSafely(p3?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false);
	}

	public void UpdatePanel(ILBOperationalActivityBase p1, int p2, bool p3 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024Qae(p2);
		bool flag2 = p1?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		UnrealSeaShenMoLevelItemUIController unrealSeaShenMoLevelItemUIController = null;
		foreach (UnrealSeaShenMoLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.UpdateItem(p2);
			if (levelItem.UnrealSeaId == p2)
			{
				unrealSeaShenMoLevelItemUIController = levelItem;
			}
		}
		m_rewardItemPool.Deactive();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo == null)
		{
			return;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		int num = 0;
		if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null)
			{
				UIUtility.AddItemInfoToListByDropGroup(flag2 ? configDataUnrealSeaLevelInfo.FirstRewardDropId : configDataUnrealSeaLevelInfo.CommonFirstRewardDropId, list);
				num = (flag ? configDataUnrealSeaLevelInfo.EnergySuccess : configDataUnrealSeaLevelInfo.FirstEnergySuccess);
			}
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(configDataUnrealSeaInfo.DialogSectionId);
			if (configDataUnrealSeaDialogSectionInfo != null)
			{
				UIUtility.AddItemInfoToListByDropGroup(configDataUnrealSeaDialogSectionInfo.RewardDropId, list);
			}
		}
		foreach (ItemInfo item in list)
		{
			bool p4 = false;
			UnrealSeaShenMoRewardItemUIController unrealSeaShenMoRewardItemUIController = m_rewardItemPool.Allocate(out p4);
			if (p4)
			{
				unrealSeaShenMoRewardItemUIController.Init();
			}
			unrealSeaShenMoRewardItemUIController.UpdateItem(item, flag);
		}
		m_energyText.SetTextSafely(num);
		m_energyRoot.SetActiveSafely(num != 0);
		m_storeRedMark.SetActiveSafely(flag2 && StrangeMazeUtil.HasExchangeNewGood(p1._0024eke()));
		if (!p3)
		{
			return;
		}
		Vector2 zero = Vector2.zero;
		m_levelRoot.anchoredPosition = zero;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_levelRoot);
		if (unrealSeaShenMoLevelItemUIController != null)
		{
			float num2 = Mathf.Abs(unrealSeaShenMoLevelItemUIController.Rect.anchoredPosition.x) + unrealSeaShenMoLevelItemUIController.Rect.rect.width / 2f;
			float width = m_levelRoot.parent.GetComponent<RectTransform>().rect.width;
			if (num2 > width)
			{
				zero.x = width - num2;
				m_levelRoot.anchoredPosition = zero;
			}
		}
	}

	public void SwitchScene(int p1, int p2)
	{
		if (p1 != 0)
		{
			GameObject p3 = ((p1 > p2) ? m_leftFxObj : m_rightFxObj);
			PlayFx(p3);
		}
	}

	private void OnLevelItemClick(int p1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1);
		}
	}

	private float PlayFx(GameObject p1)
	{
		p1.SetActiveSafely(p2: true);
		ParticleSystem component = p1.FindChild("Efx").GetComponent<ParticleSystem>();
		if (component != null)
		{
			component.Play(withChildren: true);
			return component.main.duration;
		}
		return 0f;
	}
}

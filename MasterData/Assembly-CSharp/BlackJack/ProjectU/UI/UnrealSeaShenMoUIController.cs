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
		m_rewardItem.SetActiveSafely(_1: false);
		m_levelItemList.Clear();
		GameObjectUtility.AddControllerToGameObject<UnrealSeaShenMoLevelItemUIController>(m_levelItemObj);
		m_levelItemPool.Setup(m_levelItemObj, m_levelRoot.gameObject);
		m_levelItemObj.SetActiveSafely(_1: false);
		m_levelRoot.anchorMax = Vector2.zero;
		m_levelRoot.anchorMin = Vector2.zero;
		m_levelRoot.pivot = Vector2.zero;
	}

	public void InitFx(string _1, string _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		m_leftFxObj = GameObjectInstanteUtil.Instantiate(asset, gameObject.transform);
		m_leftFxObj.SetActiveSafely(_1: false);
		GameObject asset2 = AssetUtility.GetAsset<GameObject>(_1);
		m_rightFxObj = GameObjectInstanteUtil.Instantiate(asset2, gameObject.transform);
		m_rightFxObj.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		UnityEngine.Object.Destroy(m_leftFxObj);
		UnityEngine.Object.Destroy(m_rightFxObj);
		m_leftFxObj = null;
		m_rightFxObj = null;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, int _1, ILBOperationalActivityBase _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		int num = 0;
		m_levelItemList.Clear();
		m_levelItemPool.Deactive();
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				bool _2 = false;
				UnrealSeaShenMoLevelItemUIController unrealSeaShenMoLevelItemUIController = m_levelItemPool.Allocate(out _2);
				unrealSeaShenMoLevelItemUIController.Init(num, _1, i, OnLevelItemClick);
				num++;
				m_levelItemList.Add(unrealSeaShenMoLevelItemUIController);
			}
		}
		m_storeButton.SetActiveSafely(_1?._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()) ?? false);
	}

	public void UpdatePanel(ILBOperationalActivityBase _1, int _1, bool _1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024OzD(_1);
		bool flag2 = _1?._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		UnrealSeaShenMoLevelItemUIController unrealSeaShenMoLevelItemUIController = null;
		foreach (UnrealSeaShenMoLevelItemUIController levelItem in m_levelItemList)
		{
			levelItem.UpdateItem(_1);
			if (levelItem.UnrealSeaId == _1)
			{
				unrealSeaShenMoLevelItemUIController = levelItem;
			}
		}
		m_rewardItemPool.Deactive();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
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
			bool _2 = false;
			UnrealSeaShenMoRewardItemUIController unrealSeaShenMoRewardItemUIController = m_rewardItemPool.Allocate(out _2);
			if (_2)
			{
				unrealSeaShenMoRewardItemUIController.Init();
			}
			unrealSeaShenMoRewardItemUIController.UpdateItem(item, flag);
		}
		m_energyText.SetTextSafely(num);
		m_energyRoot.SetActiveSafely(num != 0);
		m_storeRedMark.SetActiveSafely(flag2 && StrangeMazeUtil.HasExchangeNewGood(_1._0024pIe()));
		if (!_1)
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

	public void SwitchScene(int _1, int _1)
	{
		if (_1 != 0)
		{
			GameObject gameObject = ((_1 > _1) ? m_leftFxObj : m_rightFxObj);
			PlayFx(gameObject);
		}
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1);
		}
	}

	private float PlayFx(GameObject _1)
	{
		_1.SetActiveSafely(_1: true);
		ParticleSystem component = _1.FindChild("Efx").GetComponent<ParticleSystem>();
		if (component != null)
		{
			component.Play(withChildren: true);
			return component.main.duration;
		}
		return 0f;
	}
}

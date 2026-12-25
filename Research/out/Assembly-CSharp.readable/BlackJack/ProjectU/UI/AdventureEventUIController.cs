using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class AdventureEventUIController : UIControllerBase
{
	private ConfigDataWayPointEventInfo EvtConfig;

	private WayPointInfo WayptInfo;

	public EasyObjectPool m_itemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiDetailState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goButton;

	[AutoBind("./Detail/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemRoot;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leveltitleTxt;

	[AutoBind("./Detail/LevelAndEnegryGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelvalueTxt;

	[AutoBind("./Detail/LevelAndEnegryGroup/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_staminaCostTxt;

	[AutoBind("./Detail/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Detail/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventonClose;

	public void ShowEventInfo(ConfigDataWayPointEventInfo p1, WayPointInfo p2)
	{
		LockUITask.ShowLockUI(LockUIType.GameLock);
		m_uiState.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			LockUITask.HideLockUI();
		});
		if (p1.IsDanger)
		{
			m_uiDetailState.SetToUIStateExtra("Boss");
		}
		else
		{
			m_uiDetailState.SetToUIStateExtra("Normal");
		}
		m_leveltitleTxt.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
		m_descTxt.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.FuncTypeParam);
		if (configDataBattleSceneInfo == null)
		{
			m_levelvalueTxt.text = "??";
		}
		else
		{
			m_levelvalueTxt.text = configDataBattleSceneInfo.DefaultNpcLevel.ToString();
		}
		int num = (m_playerContext.GamePlayer._0024fXD(p1.ID) ? p1.EnergySuccess : p1.FirstEnergySuccess);
		m_staminaCostTxt.text = num.ToString();
		m_heroWrap.SetActor(p1.CharImageId, EFlatActorRootType.Adventure, EFlatActorResourceType.Picture);
		m_heroWrap.Play(p1.MotionName, p1.EmotionName, 0.2f, p4: true);
		AudioPlayUtility.PlaySoundIndependently("UI_AdventureEventWindow_Show");
		if (p1.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			ShowItemsInfo(p1.FirstRewardDropId);
		}
		else
		{
			ShowItemsInfo(p1.RewardDropId);
		}
		EvtConfig = p1;
		WayptInfo = p2;
	}

	public void Hide()
	{
		m_uiState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			gameObject.SetActiveSafely(p2: false);
		});
		if (EventonClose != null)
		{
			EventonClose();
		}
	}

	private void ShowItemsInfo(int p1)
	{
		ClearItem();
		if (ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1) == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		for (int i = 0; i < p2.Count; i++)
		{
			if (i < m_itemRoot.childCount)
			{
				Transform child = m_itemRoot.transform.GetChild(i);
				GameObject objectFromPool = m_itemPool.GetObjectFromPool("AdventureEventUIController_Item");
				objectFromPool.transform.SetParent(child, worldPositionStays: false);
				CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(objectFromPool);
				commonItemIconUIController.SetItemInfo(p2.get_Item(i), p2.get_Item(i).m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private void ClearItem()
	{
		for (int num = m_itemRoot.transform.childCount - 1; num >= 0; num--)
		{
			Transform child = m_itemRoot.transform.GetChild(num);
			if (child.childCount > 0)
			{
				m_itemPool.ReturnObjectToPool(child.GetChild(0).gameObject);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.OnClick.RemoveAllListeners();
		m_backButton.OnClick.AddListener(() =>
		{
			CommonUtility.FireWorldMapEnterEnd();
			Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
			Hide();
		});
		m_goButton.OnClick.RemoveAllListeners();
		m_goButton.OnClick.AddListener(TryStartBattle);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		if (asset != null && m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 5,
						poolName = "AdventureEventUIController_Item",
						prefab = asset
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
			m_itemPool.EventOnPoolObjectCreated += itemPool_EventOnPoolObjectCreated;
		}
		m_heroWrap.Init(m_staticHeroWrap);
	}

	private void itemPool_EventOnPoolObjectCreated(string p1, GameObject p2)
	{
		PrefabControllerCreater.CreateAllControllers(p2);
	}

	private void TryStartBattle()
	{
		if (AdventureEventSweepUtils.IsNiLunZhiHuangFull() && AdventureEventSweepUtils.isShiLunZhiYuTask(EvtConfig))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_AdventureEventSweepItemFull), StartBattle, null, MessageBoxType.Normal, p5: true);
		}
		else
		{
			StartBattle();
		}
	}

	private void StartBattle()
	{
		Hide();
		Happening happening = Singleton<HappeningManager>.Instance.Happening;
		Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, happening.m_battleSceneId, happening.m_eventInfo.m_dialogInfoBefore);
	}
}

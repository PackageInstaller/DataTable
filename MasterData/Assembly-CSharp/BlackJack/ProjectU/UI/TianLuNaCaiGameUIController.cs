using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiGameUIController : UIControllerBase
{
	private static readonly int s_sortDropFrameInterval = 5;

	private List<GameObject> m_startPosList = new List<GameObject>();

	private List<GameObject> m_targetPosList = new List<GameObject>();

	private List<GameObjectPool> m_dropItemPoolList = new List<GameObjectPool>();

	private GameObjectPool m_dropItemPool;

	private int m_validRadius;

	private List<TianLuNaCaiDropItemUIController> m_aliveDropItemList = new List<TianLuNaCaiDropItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Root/Detail/TitleGroup/CountDownGroup/CountDownNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownNumText;

	[AutoBind("./Root/Detail/KillNumGroup/KillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeGameButton;

	[AutoBind("./Root/GameoverPannel/InfoGroup/ThisTimeKillPannel/ThisTimeKillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_thisTimeKillNumText;

	[AutoBind("./Root/GameoverPannel/InfoGroup/HighestIncomePannel/HighestIncomeNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_highestRecordNumText;

	[AutoBind("./Root/GameoverPannel/InfoGroup/RichnessPanel/RichnessNumText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_richnessEnterLevel;

	[AutoBind("./Root/GameoverPannel/InfoGroup/RichnessPanel/RichnessNumText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_richnessAfterGame;

	[AutoBind("./Root/GameoverPannel/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_resultConfirmButton;

	[AutoBind("./Root/Detail/MainCharacterGroup/RichnessGroup/KillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerLevelNumText;

	[AutoBind("./Root/Detail/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_monsterGroup;

	[AutoBind("./Root/Detail/EnemyLayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dropItemLayer;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_firstStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_secondStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_thirdStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fourthStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fifthStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/StartPoint6", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_sixthStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_firstEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_secondEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_thirdEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fourthEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_fifthEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/EndPoint6", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_sixthEndPoint;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/baopen_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_baopenSpine;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/baopen_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SkeletonGraphic m_baopenGraphic;

	[AutoBind("./Root/Detail/KillNumGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_killNumGroup;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/levelup_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_levelupSpine;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/levelup_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SkeletonGraphic m_levelUpGraphic;

	public event Action<int> EventOnDropItemCollected;

	protected override void OnBindFiledsCompleted()
	{
		m_levelupSpine.Init();
		m_baopenSpine.Init();
		PushPosToList();
		InitObjectPool();
		m_validRadius = ConfigDataLoader.Instance.GetConfigDataConfigableConst(324).Value;
		base.OnBindFiledsCompleted();
	}

	private void PushPosToList()
	{
		m_startPosList.AddRange(new GameObject[6] { m_firstStartPoint, m_secondStartPoint, m_thirdStartPoint, m_fourthStartPoint, m_fifthStartPoint, m_sixthStartPoint });
		m_targetPosList.AddRange(new GameObject[6] { m_firstEndPoint, m_secondEndPoint, m_thirdEndPoint, m_fourthEndPoint, m_fifthEndPoint, m_sixthEndPoint });
	}

	private void InitObjectPool()
	{
		GameObjectPool gameObjectPool = gameObject.AddComponent<GameObjectPool>();
		gameObjectPool.Init(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/tongbi/tongbi_Graphic_Prefab.prefab"));
		GameObjectPool gameObjectPool2 = gameObject.AddComponent<GameObjectPool>();
		gameObjectPool2.Init(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/yinyuanbao/yinyuanbao_Graphic_Prefab.prefab"));
		GameObjectPool gameObjectPool3 = gameObject.AddComponent<GameObjectPool>();
		gameObjectPool3.Init(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/jinyuanbao/jinyuanbao_Graphic_Prefab.prefab"));
		GameObjectPool gameObjectPool4 = gameObject.AddComponent<GameObjectPool>();
		gameObjectPool4.Init(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/zhadan/zhadan_Graphic_Prefab.prefab"));
		m_dropItemPoolList.AddRange(new GameObjectPool[4] { gameObjectPool, gameObjectPool2, gameObjectPool3, gameObjectPool4 });
		GameObjectUtility.AddControllerToGameObject<TianLuNaCaiDropItemUIController>(m_monsterGroup);
		m_dropItemPool = gameObject.AddComponent<GameObjectPool>();
		m_dropItemPool.Init(m_monsterGroup);
	}

	public void Tick(int _1)
	{
		MoveAllDropItem();
		if (_1 % s_sortDropFrameInterval == 0)
		{
			m_aliveDropItemList.SortGameObjectsLayer();
		}
		UpdateDropItemAfterMove();
	}

	private void MoveAllDropItem()
	{
		for (int i = 0; i < m_aliveDropItemList.Count; i++)
		{
			m_aliveDropItemList.get_Item(i).DeltaMove(Time.deltaTime);
		}
	}

	private void UpdateDropItemAfterMove()
	{
		for (int num = m_aliveDropItemList.Count - 1; num >= 0; num--)
		{
			TianLuNaCaiDropItemUIController dropItem = m_aliveDropItemList.get_Item(num);
			if (!dropItem.isAlive())
			{
				OnDropItemCollected(dropItem.m_id);
				dropItem.OnCollected(() =>
				{
					FreeDropItem(dropItem);
				});
				m_aliveDropItemList.Remove(dropItem);
			}
			else if (dropItem.isArrived())
			{
				dropItem.OnArrive();
				FreeDropItem(dropItem);
				m_aliveDropItemList.Remove(dropItem);
			}
		}
	}

	private void FreeDropItem(TianLuNaCaiDropItemUIController _1)
	{
		m_dropItemPoolList.get_Item(_1.m_id - 1).Release(_1.m_spineActor.gameObject);
		m_dropItemPool.Release(_1.gameObject);
	}

	public void TryCollectMoneyByTouchPos(Vector2 _1, int _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_dropItemLayer.transform as RectTransform, _1, uiSceneGroup1Camera, out var localPoint);
		for (int i = 0; i < m_aliveDropItemList.Count; i++)
		{
			if (Vector2.Distance(m_aliveDropItemList.get_Item(i).transform.localPosition, localPoint) <= (float)m_validRadius)
			{
				m_aliveDropItemList.get_Item(i).TappedByPlayer(_1);
			}
		}
	}

	public void SpawnDropItem(int _1, ConfigDataTianLuNaCaiDropInfo _1)
	{
		GameObject gameObject = m_startPosList.get_Item(_1);
		GameObject gameObject2 = m_targetPosList.get_Item(_1);
		TianLuNaCaiDropItemUIController tianLuNaCaiDropItemUIController = CreateDropItemInstance(_1);
		tianLuNaCaiDropItemUIController.InitInstance(_1.ID, gameObject.transform.position, gameObject2.transform.position, _1.Speed, _1.Hp);
		m_aliveDropItemList.Add(tianLuNaCaiDropItemUIController);
	}

	private TianLuNaCaiDropItemUIController CreateDropItemInstance(ConfigDataTianLuNaCaiDropInfo _1)
	{
		GameObject obj = m_dropItemPoolList.get_Item(_1.ID - 1).Fetch().obj;
		TianLuNaCaiDropItemUIController component = m_dropItemPool.Fetch().GetComponent<TianLuNaCaiDropItemUIController>();
		component.SetAvatarObj(obj);
		component.gameObject.SetParent(m_dropItemLayer);
		return component;
	}

	private void OnDropItemCollected(int _1)
	{
		if (EventOnDropItemCollected != null)
		{
			EventOnDropItemCollected(_1);
		}
	}

	public UIProcess CreateRoundProcess()
	{
		return CreateUIProcess(m_uiStateController, "Round");
	}

	public UIProcess CreateBattleProcess()
	{
		return CreateUIProcess(m_uiStateController, "Battle");
	}

	public UIProcess CreateGameOverProcess()
	{
		return CreateUIProcess(m_uiStateController, "Gameover");
	}

	public UIProcess CreateScoreIncreasedProcess()
	{
		return CreateUIProcess(m_killNumGroup, "NumberIncrease");
	}

	public override void Clear()
	{
		for (int i = 0; i < m_aliveDropItemList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_aliveDropItemList.get_Item(i).gameObject);
		}
		base.Clear();
	}

	public void ClearEnemy()
	{
		foreach (GameObjectPool dropItemPool in m_dropItemPoolList)
		{
			dropItemPool.ReleaseAll();
		}
		m_dropItemPool.ReleaseAll();
		foreach (TianLuNaCaiDropItemUIController aliveDropItem in m_aliveDropItemList)
		{
			aliveDropItem.Clear();
		}
	}

	public void SetPlayerScore(int _1)
	{
		m_scoreText.text = _1.ToString();
	}

	public void SetPlayerLevelText(int _1)
	{
		m_playerLevelNumText.text = _1.ToString();
	}

	public void UpdateGameResultUI(EncryptInt _1, int _1, int _1, EncryptInt _1)
	{
		m_thisTimeKillNumText.text = _1.Value.ToString();
		m_highestRecordNumText.text = _1.ToString();
		m_richnessEnterLevel.text = _1.ToString();
		m_richnessAfterGame.text = _1.Value.ToString();
	}

	public void RefreshCDTimeUI(int _1)
	{
		m_countDownNumText.text = _1.ToString();
	}

	public void RefreshPlayerLevel(int _1)
	{
		PlayLevelUpUIAnimation();
		SetPlayerLevelText(_1);
	}

	public void PlayGetCoinUIAnimation()
	{
		m_baopenSpine.PlayInternal("getCoin", _1: false, 0, 0.2f, _1: true, () =>
		{
			m_baopenSpine.Stop(0f);
		});
		AudioPlayUtility.PlaySoundIndependently("UI_SanXiaWuYi_Cai");
		m_baopenGraphic.Update();
	}

	public void PlayLevelUpUIAnimation()
	{
		m_levelupSpine.PlayInternal("levelup", _1: false, 0, 0.2f, _1: false, () =>
		{
			m_levelupSpine.Stop(0f);
		});
		AudioPlayUtility.PlaySoundIndependently("UI_TianLuNaCaiGame_Bonus ");
		m_levelUpGraphic.Update();
	}

	private UIProcess CreateUIProcess(CommonUIStateController _1, string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(_1, _1, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}
}

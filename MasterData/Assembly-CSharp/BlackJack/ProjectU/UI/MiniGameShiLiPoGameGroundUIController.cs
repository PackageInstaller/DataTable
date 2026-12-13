using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniGameShiLiPoGameGroundUIController : UIControllerBase
{
	private int m_sortEnemyUIFrame = 5;

	private List<MiniGameShiLiPoEnemyUIController> m_aliveEnemyList;

	private List<GameObject> m_buffItemList = new List<GameObject>();

	private int m_AttackRadius;

	private GameObjectPool m_enemyJiuPool;

	private GameObjectPool m_enemyMaoqiuPool;

	private GameObjectPool m_enemyYongPool;

	private GameObjectPool m_enemyMifengPool;

	private GameObjectPool m_monsterGroupPool;

	private SkeletonGraphic m_playerGraphic;

	private SkeletonGraphic m_levelUpGraphic;

	private SkeletonGraphic m_buffGraphic;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Root/Detail/TitleGroup/CountDownGroup/CountDownNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownNumText;

	[AutoBind("./Root/Detail/KillNumGroup/KillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killNumText;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeGameButton;

	[AutoBind("./Root/GameoverPannel/InfoGroup/ThisTimeKillPannel/ThisTimeKillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_thisTimeKillNumText;

	[AutoBind("./Root/GameoverPannel/InfoGroup/HighestRecordPannel/HighestRecordNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_highestRecordNumText;

	[AutoBind("./Root/GameoverPannel/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_resultConfirmButton;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/lixiaoyao_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_playerSpine;

	[AutoBind("./Root/Detail/MainCharacterGroup/LevelNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerLevelNumText;

	[AutoBind("./Root/Detail/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_monsterGroup;

	[AutoBind("./Root/Detail/EnemyLayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyLayer;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointLeft", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointLeft;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointRight", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointRight;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointUp", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointUp;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointDown", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointDown;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointLeftDown", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointLeftDown;

	[AutoBind("./Root/Detail/EnemyLayer/StartPointRightUp", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_startPointRightUp;

	[AutoBind("./Root/Detail/KillNumGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_killNumGroup;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/levelup_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_levelupSpine;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy/buff_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_buffSpine;

	[AutoBind("./Root/Detail/BuffGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buffGroup;

	[AutoBind("./Root/Detail/BuffGroup/BuffItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_buffItem;

	[AutoBind("./Root/Detail/TitleGroup/CountDownGroup/AddNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffAddTimeText;

	[AutoBind("./Root/BG/RedEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redEffectObj;

	[AutoBind("./Root/BG/RedEffect", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_redEffectUIStateController;

	[AutoBind("./Root/Detail/TitleGroup/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addTimeEffectGroup;

	public event Action<int> EventOnEnemyKilled;

	public UIProcess CreateRoundUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Round", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateBattleUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Battle", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateGameOverUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Gameover", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateRedScreenUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_redEffectUIStateController, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateGameOverCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "GameoverClose", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateKillNumIncreaseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_killNumGroup, "NumberIncrease", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Tick(int _1, int _1)
	{
		EnemyMove(_1);
		if (_1 % m_sortEnemyUIFrame == 0)
		{
			m_aliveEnemyList.SortGameObjectsLayer();
		}
		EnemyAfterMove();
	}

	public void OnGameStart()
	{
		m_aliveEnemyList = new List<MiniGameShiLiPoEnemyUIController>();
	}

	public void OnGameEnd()
	{
		Clear();
	}

	public void OnEnemyKilled(int _1)
	{
		if (EventOnEnemyKilled != null)
		{
			EventOnEnemyKilled(_1);
		}
	}

	public void PlayerLevelUpView(int _1)
	{
		PlayLevelUpEffect();
		SetPlayerLevelTxt(_1);
	}

	public void RefreshCDTimeUI(int _1)
	{
		m_countDownNumText.text = _1.ToString();
	}

	public void EnemySpawn(int _1, ConfigDataXianJianGameEnemyInfo _1, bool _1)
	{
		Vector2 enemyStartPosByIndex = GetEnemyStartPosByIndex(_1);
		Vector2 enemyTargetPosByIndex = GetEnemyTargetPosByIndex(_1);
		MiniGameShiLiPoEnemyUIController miniGameShiLiPoEnemyUIController = CreateEnemyInstance(_1);
		miniGameShiLiPoEnemyUIController.InitEnemy(_1.ID, enemyStartPosByIndex, enemyTargetPosByIndex, _1.Speed, _1.Hp, _1);
		m_aliveEnemyList.Add(miniGameShiLiPoEnemyUIController);
	}

	public void BuffSpawn(int _1, ConfigDataXianJianGameEnemyInfo _1)
	{
		Vector2 enemyStartPosByIndex = GetEnemyStartPosByIndex(_1);
		Vector2 enemyTargetPosByIndex = GetEnemyTargetPosByIndex(_1);
		MiniGameShiLiPoEnemyUIController miniGameShiLiPoEnemyUIController = CreateBuffInstance(_1);
		miniGameShiLiPoEnemyUIController.InitEnemy(_1.ID, enemyStartPosByIndex, enemyTargetPosByIndex, _1.Speed, _1.Hp, _1: false);
		m_aliveEnemyList.Add(miniGameShiLiPoEnemyUIController);
	}

	public void TryAttackEnemyByTouchPos(Vector2 _1, int _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_enemyLayer.transform as RectTransform, _1, uiSceneGroup1Camera, out var localPoint);
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			if (Vector2.Distance(m_aliveEnemyList.get_Item(i).transform.localPosition, localPoint) <= (float)m_AttackRadius)
			{
				m_aliveEnemyList.get_Item(i).BeAttacked(_1);
			}
		}
		PlayPlayerAttackAnim();
	}

	public void AttackAllEnemy(int _1)
	{
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			m_aliveEnemyList.get_Item(i).BeAttacked(_1);
		}
	}

	public void SetGameResultUI(int _1, int _1)
	{
		m_thisTimeKillNumText.text = _1.ToString();
		m_highestRecordNumText.text = _1.ToString();
	}

	public void SetPlayerLevelTxt(int _1)
	{
		m_playerLevelNumText.text = _1.ToString();
	}

	public void SetPlayerKillNum(int _1)
	{
		m_killNumText.text = _1.ToString();
	}

	public void HideUIBeforeStartGame()
	{
		m_killNumGroup.SetActiveSafely(_1: false);
	}

	public void ShowUIAfterStartGame()
	{
		m_killNumGroup.SetActiveSafely(_1: true);
	}

	public void PlayBuffEffectIdle()
	{
		m_buffSpine.SetActiveSafely(_1: true);
		AudioPlayUtility.PlaySoundIndependently("UI_XianJianQiXiaZhuan_Buff");
		m_buffSpine.PlayInternal("idle", false, 0, 0.2f, false);
		try
		{
			m_buffGraphic.Update();
			Singleton<TimerManager>.Instance.Start(0.5f, PlayBuffEffectStar);
		}
		catch
		{
		}
	}

	private void PlayBuffEffectStar()
	{
		m_buffSpine.PlayInternal("buffStar", _1: false, 0, 0.2f, _1: true, () =>
		{
			m_buffSpine.Stop(0f);
			m_buffSpine.SetActiveSafely(_1: false);
		});
		try
		{
			m_buffGraphic.Update();
		}
		catch
		{
		}
	}

	public void ShowBuffUI(XianJianKilledEffectType _1, int _1)
	{
		string text = null;
		switch (_1)
		{
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_A:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShilipoBuffA);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_B:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShilipoBuffB);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_C:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShilipoBuffC);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_D:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShilipoBuffD);
			break;
		}
		if (text != null)
		{
			CreateBuffItem(string.Format(text, _1.ToString()));
		}
	}

	public void ShowBuffCEnemySpine()
	{
		foreach (MiniGameShiLiPoEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnShowHitBuffSpine();
		}
	}

	public void ShowRedScreenEffect()
	{
		Debug.LogError("全屏红色特效");
		m_redEffectObj.SetActiveSafely(_1: true);
		m_redEffectUIStateController.SetToUIStateExtra("Show", _1: true, _1: false, delegate
		{
		});
	}

	public void ShowBuffBEnemySpine()
	{
		foreach (MiniGameShiLiPoEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnShowIceBuffSpine();
		}
	}

	public void HideBuffBEnemySpine()
	{
		foreach (MiniGameShiLiPoEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnHideIceBuffSpine();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_playerSpine.Init();
		m_playerGraphic = m_playerSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_levelupSpine.Init();
		m_levelUpGraphic = m_levelupSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_buffSpine.Init();
		m_buffGraphic = m_buffSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_buffSpine.SetActiveSafely(_1: false);
		InitEnemyPool();
		m_AttackRadius = ConfigDataLoader.Instance.GetConfigDataConfigableConst(324).Value;
	}

	private void EnemyMove(int _1)
	{
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			m_aliveEnemyList.get_Item(i).DeltaMove(Time.deltaTime, _1);
		}
	}

	private void EnemyAfterMove()
	{
		if (m_aliveEnemyList.Count == 0)
		{
			return;
		}
		for (int num = m_aliveEnemyList.Count - 1; num >= 0; num--)
		{
			MiniGameShiLiPoEnemyUIController miniGameShiLiPoEnemyUIController = m_aliveEnemyList.get_Item(num);
			if (!miniGameShiLiPoEnemyUIController.IsAlive())
			{
				OnEnemyKilled(miniGameShiLiPoEnemyUIController.m_enemyId);
				miniGameShiLiPoEnemyUIController.OnKilled(m_aliveEnemyList);
				m_aliveEnemyList.Remove(miniGameShiLiPoEnemyUIController);
			}
			else if (miniGameShiLiPoEnemyUIController.IsArrive())
			{
				miniGameShiLiPoEnemyUIController.OnArrive(m_aliveEnemyList);
				m_aliveEnemyList.Remove(miniGameShiLiPoEnemyUIController);
			}
		}
	}

	private Vector2 GetEnemyStartPosByIndex(int _1)
	{
		return _1 switch
		{
			1 => (Vector2)m_startPointUp.transform.position, 
			2 => (Vector2)m_startPointDown.transform.position, 
			3 => (Vector2)m_startPointLeft.transform.position, 
			4 => (Vector2)m_startPointRight.transform.position, 
			5 => (Vector2)m_startPointLeftDown.transform.position, 
			6 => (Vector2)m_startPointRightUp.transform.position, 
			_ => Vector2.zero, 
		};
	}

	private Vector2 GetEnemyTargetPosByIndex(int _1)
	{
		return _1 switch
		{
			2 => (Vector2)m_startPointUp.transform.position, 
			1 => (Vector2)m_startPointDown.transform.position, 
			4 => (Vector2)m_startPointLeft.transform.position, 
			3 => (Vector2)m_startPointRight.transform.position, 
			6 => (Vector2)m_startPointLeftDown.transform.position, 
			5 => (Vector2)m_startPointRightUp.transform.position, 
			_ => Vector2.zero, 
		};
	}

	private void InitEnemyPool()
	{
		m_enemyJiuPool = base.gameObject.AddComponent<GameObjectPool>();
		m_enemyMaoqiuPool = base.gameObject.AddComponent<GameObjectPool>();
		m_enemyMifengPool = base.gameObject.AddComponent<GameObjectPool>();
		m_enemyYongPool = base.gameObject.AddComponent<GameObjectPool>();
		m_monsterGroupPool = base.gameObject.AddComponent<GameObjectPool>();
		GameObject gameObject = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/jiu/jiu_Graphic_Prefab.prefab");
		GameObject gameObject2 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/maoqiu/maoqiu_Graphic_Prefab.prefab");
		GameObject gameObject3 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/mifeng/mifeng_Graphic_Prefab.prefab");
		GameObject gameObject4 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/yong/yong_Graphic_Prefab.prefab");
		GameObject gameObject5 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/CriticalHit/CriticalHit_Graphic_Prefab.prefab");
		GameObject gameObject6 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/iceDebuff/iceDebuff_Graphic_Prefab.prefab");
		GameObjectUtility.AddControllerToGameObject<MiniGameShiLiPoEnemyUIController>(m_monsterGroup).InitBuffSpine(gameObject5, gameObject6);
		m_enemyJiuPool.Init(gameObject);
		m_enemyMaoqiuPool.Init(gameObject2);
		m_enemyMifengPool.Init(gameObject3);
		m_enemyYongPool.Init(gameObject4);
		m_monsterGroupPool.Init(m_monsterGroup);
	}

	private MiniGameShiLiPoEnemyUIController CreateEnemyInstance(ConfigDataXianJianGameEnemyInfo _1)
	{
		GameObjectPool enemyPoolByEnemyInfo = GetEnemyPoolByEnemyInfo(_1);
		GameObjectPool.PoolObjHolder poolObjHolder = enemyPoolByEnemyInfo.Fetch();
		MiniGameShiLiPoEnemyUIController component = m_monsterGroupPool.Fetch().GetComponent<MiniGameShiLiPoEnemyUIController>();
		component.SetEnemyObj(enemyPoolByEnemyInfo, poolObjHolder.obj, m_monsterGroupPool);
		component.gameObject.SetParent(m_enemyLayer);
		return component;
	}

	private MiniGameShiLiPoEnemyUIController CreateBuffInstance(ConfigDataXianJianGameEnemyInfo _1)
	{
		string text = null;
		switch (_1.XianJianKilledEffectType)
		{
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_A:
			text = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong2/denglong2_Graphic_Prefab.prefab";
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_B:
			text = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong1/denglong1_Graphic_Prefab.prefab";
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_C:
			text = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong4/denglong4_Graphic_Prefab.prefab";
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_D:
			text = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong3/denglong3_Graphic_Prefab.prefab";
			break;
		}
		if (text == null)
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(text), m_enemyLayer.transform);
		MiniGameShiLiPoEnemyUIController component = m_monsterGroupPool.Fetch().GetComponent<MiniGameShiLiPoEnemyUIController>();
		component.SetEnemyObj(null, gameObject, m_monsterGroupPool);
		component.gameObject.SetParent(m_enemyLayer);
		return component;
	}

	private GameObjectPool GetEnemyPoolByEnemyInfo(ConfigDataXianJianGameEnemyInfo _1)
	{
		return _1.ID switch
		{
			1 => m_enemyMaoqiuPool, 
			2 => m_enemyJiuPool, 
			3 => m_enemyMifengPool, 
			4 => m_enemyYongPool, 
			_ => m_enemyMaoqiuPool, 
		};
	}

	private void PlayLevelUpEffect()
	{
		m_levelupSpine.PlayInternal("levelup", _1: false, 0, 0.2f, _1: true, () =>
		{
			m_levelupSpine.Stop(0f);
		});
		AudioPlayUtility.PlaySoundIndependently("UI_TianLuNaCaiGame_Bonus");
		try
		{
			m_levelUpGraphic.Update();
		}
		catch
		{
		}
	}

	private void PlayPlayerIdleAnim()
	{
		m_playerSpine.Play("idle", 0f, true);
	}

	private void PlayPlayerAttackAnim()
	{
		m_playerSpine.PlayInternal("attack", _1: true, 0, 0.2f, _1: true, () =>
		{
			m_playerSpine.Stop(0f);
		});
		AudioPlayUtility.PlaySoundIndependently("UI_SanXiaWuYi_Cai");
		try
		{
			m_playerGraphic.Update();
		}
		catch
		{
		}
	}

	private void CreateBuffItem(string _1)
	{
		GameObject obj = UnityEngine.Object.Instantiate(m_buffItem, m_buffGroup.transform);
		obj.SetActiveSafely(_1: true);
		obj.GetComponentInChildren<Text>().text = _1;
		m_buffItemList.Add(obj);
		Singleton<TimerManager>.Instance.Start(5f, () =>
		{
			m_buffItemList.Remove(obj);
			if (obj != null)
			{
				UnityEngine.Object.Destroy(obj);
			}
		});
	}

	public override void Clear()
	{
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			UnityEngine.Object.Destroy(m_aliveEnemyList.get_Item(i).gameObject);
		}
		m_aliveEnemyList.Clear();
		foreach (GameObject buffItem in m_buffItemList)
		{
			UnityEngine.Object.Destroy(buffItem);
		}
		m_buffItemList.Clear();
		base.Clear();
	}

	public void ClearEnemy()
	{
		m_enemyJiuPool.ReleaseAll();
		m_enemyMaoqiuPool.ReleaseAll();
		m_enemyMifengPool.ReleaseAll();
		m_enemyYongPool.ReleaseAll();
		m_monsterGroupPool.ReleaseAll();
		foreach (MiniGameShiLiPoEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			if (aliveEnemy.m_isBuff)
			{
				UnityEngine.Object.Destroy(aliveEnemy.gameObject);
			}
		}
		m_aliveEnemyList.Clear();
	}
}

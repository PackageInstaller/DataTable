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

public class UnRealSeaMiniGameGroundUIController : UIControllerBase
{
	private int m_currentBuffTextTimerId;

	private int m_sortEnemyUIFrame = 5;

	public List<UnRealSeaMiniGameEnemyUIController> m_aliveEnemyList;

	private List<GameObject> m_buffItemList = new List<GameObject>();

	private Dictionary<string, GameObjectPool> m_enemyPoolDic = new Dictionary<string, GameObjectPool>();

	private GameObjectPool m_monsterGroupPool;

	private SkeletonGraphic m_playerGraphic;

	private SkeletonGraphic m_levelUpGraphic;

	private SkeletonGraphic m_buffGraphic;

	private SpineActor m_playerSpine;

	private SpineActor m_bgSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Root/Detail/CountdownGroup/CountDownGroup/CountDownNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownNumText;

	[AutoBind("./Root/Detail/KillNumGroup/KillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killNumText;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeGameButton;

	[AutoBind("./Root/GameoverPannel/InfoGroup/ThisTimeKillPannel/ThisTimeKillNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_thisTimeKillNumText;

	[AutoBind("./Root/GameoverPannel/InfoGroup/HighestRecordPannel/HighestRecordNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_highestRecordNumText;

	[AutoBind("./Root/BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_resultConfirmButton;

	[AutoBind("./Root/Detail/MainCharacterGroup/MainCharacterDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_playerDummy;

	[AutoBind("./Root/BG/HhmcBGGraphicSpine", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_bGGraphicSpineDummy;

	[AutoBind("./Root/Detail/MainCharacterGroup/LevelNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerLevelNumText;

	[AutoBind("./Root/Detail/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_monsterGroup;

	[AutoBind("./Root/Detail/EnemyLayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_enemyLayer;

	[AutoBind("./Root/Detail/EnemyLayer/AStartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_aStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/AEndPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_aEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/BStartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/BEndPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/CStartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_cStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/CEndPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_cEndPoint;

	[AutoBind("./Root/Detail/EnemyLayer/DStartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/DEndPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dEndPoint;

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

	[AutoBind("./Root/Detail/CountdownGroup/CountDownGroup/AddNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffAddTimeText;

	[AutoBind("./Root/BG/RedEffect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redEffectObj;

	[AutoBind("./Root/BG/RedEffect", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_redEffectUIStateController;

	[AutoBind("./Root/Detail/CountdownGroup/EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_addTimeEffectGroup;

	[AutoBind("./Root/Detail/BuildingBlood", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buildingBloodUIState;

	[AutoBind("./Root/Detail/BuildingBlood/BGImage/Blood", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bloodImage;

	[AutoBind("./Root/Detail/BuildingBlood/BGImage/CountDownNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buildingHpText;

	[AutoBind("./Root/Detail/BuildingBlood/BGImage/AddNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_attackedValueText;

	[AutoBind("./Root/GameoverPannel/InfoGroup/BuildingBloodPannel/BGImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_resultPlayerHpProgressbar;

	[AutoBind("./Root/GameoverPannel/InfoGroup/BuildingBloodPannel/ThisTimeKillNumGroup/ThisTimeKillNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_resultPlayerHpText1;

	[AutoBind("./Root/GameoverPannel/InfoGroup/BuildingBloodPannel/ThisTimeKillNumGroup/ThisTimeKillNumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_resultPlayerHpText2;

	[AutoBind("./Root/GameoverPannel/InfoGroup/CharInfo/LevelGroup/BeforeLevel", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_beforeLevel;

	[AutoBind("./Root/GameoverPannel/InfoGroup/CharInfo/LevelGroup/AfterLevel", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_afterLevel;

	[AutoBind("./Root/GameoverPannel/InfoGroup/CharInfo/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelState;

	public event Action<int> EventOnEnemyKilled;

	public event Action<int> EventOnEnemyArrive;

	public UIProcess CreateRoundUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Round", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateBattleUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Battle", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateGameOverUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Gameover", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateRedScreenUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_redEffectUIStateController, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateGameOverCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "GameoverClose", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateCloseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateKillNumIncreaseUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_killNumGroup, "NumberIncrease", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void Tick(int p1, int p2)
	{
		EnemyMove(p1);
		if (p2 % m_sortEnemyUIFrame == 0)
		{
			m_aliveEnemyList.SortGameObjectsLayer();
		}
		EnemyAfterMove();
	}

	public void OnGameStart(int p1)
	{
		m_aliveEnemyList = new List<UnRealSeaMiniGameEnemyUIController>();
		m_buildingBloodUIState.SetActiveSafely(p2: true);
		m_buildingHpText.text = p1.ToString();
		m_bloodImage.fillAmount = 1f;
		PlayPlayerIdleAnim();
	}

	public void OnGameEnd()
	{
		Clear();
	}

	public void OnEnemyKilled(int p1)
	{
		if (EventOnEnemyKilled != null)
		{
			EventOnEnemyKilled(p1);
		}
	}

	public void OnEnemyArrive(int p1)
	{
		if (EventOnEnemyArrive != null)
		{
			EventOnEnemyArrive(p1);
		}
	}

	public void PlayerLevelUpView(int p1)
	{
		PlayLevelUpEffect();
		SetPlayerLevelTxt(p1);
	}

	public void RefreshCDTimeUI(int p1)
	{
		m_countDownNumText.text = p1.ToString();
	}

	public void EnemySpawn(int p1, ConfigDataXianJianGameEnemyInfo p2, bool p3, int p4)
	{
		Vector2 enemyStartPosByIndex = GetEnemyStartPosByIndex(p1);
		Vector2 enemyTargetPosByIndex = GetEnemyTargetPosByIndex(p1);
		UnRealSeaMiniGameEnemyUIController unRealSeaMiniGameEnemyUIController = CreateEnemyInstance(p2);
		unRealSeaMiniGameEnemyUIController.InitEnemy(p2.ID, enemyStartPosByIndex, enemyTargetPosByIndex, p2.Speed, p2.Hp, p3, p1, p4);
		m_aliveEnemyList.Add(unRealSeaMiniGameEnemyUIController);
	}

	public void BuffSpawn(int p1, ConfigDataXianJianGameEnemyInfo p2, int p3)
	{
		Vector2 enemyStartPosByIndex = GetEnemyStartPosByIndex(p1);
		Vector2 enemyTargetPosByIndex = GetEnemyTargetPosByIndex(p1);
		UnRealSeaMiniGameEnemyUIController unRealSeaMiniGameEnemyUIController = CreateBuffInstance(p2);
		unRealSeaMiniGameEnemyUIController.InitEnemy(p2.ID, enemyStartPosByIndex, enemyTargetPosByIndex, p2.Speed, p2.Hp, p6: false, p1, p3);
		m_aliveEnemyList.Add(unRealSeaMiniGameEnemyUIController);
	}

	public void TryAttackEnemyByTouchPos(Vector2 p1, int p2, int p3)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_enemyLayer.transform as RectTransform, p1, uiSceneGroup1Camera, out var localPoint);
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			if (Vector2.Distance(m_aliveEnemyList.get_Item(i).transform.localPosition, localPoint) <= (float)p3)
			{
				m_aliveEnemyList.get_Item(i).BeAttacked(p2);
			}
		}
		PlayPlayerAttackAnim();
	}

	public void AttackAllEnemy(int p1)
	{
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			m_aliveEnemyList.get_Item(i).BeAttacked(p1);
		}
	}

	public void SetGameResultUI(int p1, int p2, int p3, int p4, int p5, int p6)
	{
		m_thisTimeKillNumText.text = p1.ToString();
		m_highestRecordNumText.text = p2.ToString();
		m_resultPlayerHpProgressbar.fillAmount = (float)p3 * 1f / (float)p4;
		m_resultPlayerHpText1.text = p3.ToString();
		m_resultPlayerHpText2.text = $"/{p4.ToString()}";
		m_beforeLevel.text = p5.ToString();
		m_afterLevel.text = p6.ToString();
		m_levelState.SetToUIStateExtra((p5 == p6) ? "None" : "Change", p2: true);
	}

	public void SetPlayerLevelTxt(int p1)
	{
		m_playerLevelNumText.text = p1.ToString();
	}

	public void SetPlayerKillNum(int p1)
	{
		m_killNumText.text = p1.ToString();
	}

	public void HideUIBeforeStartGame()
	{
		m_killNumGroup.SetActiveSafely(p2: false);
	}

	public void ShowUIAfterStartGame()
	{
		m_killNumGroup.SetActiveSafely(p2: true);
	}

	public void PlayBuffEffectIdle()
	{
		m_buffSpine.SetActiveSafely(p2: true);
		AudioPlayUtility.PlaySoundIndependently("UI_XianJianQiXiaZhuan_Buff");
		m_buffSpine.PlayInternal("idle", p2: false, 0, 0.2f, p5: false);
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
		m_buffSpine.PlayInternal("buffStar", p2: false, 0, 0.2f, p5: true, () =>
		{
			m_buffSpine.Stop(0f);
			m_buffSpine.SetActiveSafely(p2: false);
		});
		try
		{
			m_buffGraphic.Update();
		}
		catch
		{
		}
	}

	public void ShowBuffUI(XianJianKilledEffectType p1, int p2)
	{
		string text = null;
		switch (p1)
		{
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_A:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffA);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_B:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffB);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_C:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffC);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_D:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffD);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_E:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffE);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_F:
			text = ConfigDataUtils._0024thb(StringTableId.StringTableId_ShilipoBuffF);
			break;
		}
		if (text != null)
		{
			if (p1 == XianJianKilledEffectType.XianJianKilledEffectType_Buff_F)
			{
				CreateBuffItem(text);
			}
			else
			{
				CreateBuffItem(string.Format(text, p2.ToString()));
			}
		}
	}

	public void ShowBuffCEnemySpine()
	{
		foreach (UnRealSeaMiniGameEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnShowHitBuffSpine();
		}
	}

	public void ShowRedScreenEffect()
	{
		Debug.LogError("全屏红色特效");
		m_redEffectObj.SetActiveSafely(p2: true);
		m_redEffectUIStateController.SetToUIStateExtra("Show", p2: true, p3: false, (bool p1) =>
		{
		});
	}

	public void ShowBuffBEnemySpine()
	{
		foreach (UnRealSeaMiniGameEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnShowIceBuffSpine();
		}
	}

	public void HideBuffBEnemySpine()
	{
		foreach (UnRealSeaMiniGameEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			aliveEnemy.OnHideIceBuffSpine();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject original = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Hhmc_ABS/bg/Hhmc_BG_Graphic_Prefab.prefab");
		m_bgSpine = UnityEngine.Object.Instantiate(original, m_bGGraphicSpineDummy).GetComponent<SpineActor>();
		GameObject original2 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Hhmc_ABS/gaohuangjun/gaohuangjun_Graphic_Prefab.prefab");
		m_playerSpine = UnityEngine.Object.Instantiate(original2, m_playerDummy).GetComponent<SpineActor>();
		m_playerSpine.Init();
		m_playerGraphic = m_playerSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_levelupSpine.Init();
		m_levelUpGraphic = m_levelupSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_buffSpine.Init();
		m_buffGraphic = m_buffSpine.gameObject.GetComponent<SkeletonGraphic>();
		m_buffSpine.SetActiveSafely(p2: false);
		InitEnemyPool();
		m_buffItem.SetActiveSafely(p2: false);
	}

	private void EnemyMove(int p1)
	{
		for (int i = 0; i < m_aliveEnemyList.Count; i++)
		{
			m_aliveEnemyList.get_Item(i).DeltaMove(Time.deltaTime, p1);
			m_aliveEnemyList.get_Item(i).UpdateCurrentTargetPos();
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
			UnRealSeaMiniGameEnemyUIController unRealSeaMiniGameEnemyUIController = m_aliveEnemyList.get_Item(num);
			if (!unRealSeaMiniGameEnemyUIController.IsAlive())
			{
				OnEnemyKilled(unRealSeaMiniGameEnemyUIController.m_enemyId);
				unRealSeaMiniGameEnemyUIController.OnKilled(m_aliveEnemyList);
				m_aliveEnemyList.Remove(unRealSeaMiniGameEnemyUIController);
			}
			else if (unRealSeaMiniGameEnemyUIController.IsArrive())
			{
				OnEnemyArrive(unRealSeaMiniGameEnemyUIController.m_enemyId);
				unRealSeaMiniGameEnemyUIController.OnArrive(m_aliveEnemyList);
				m_aliveEnemyList.Remove(unRealSeaMiniGameEnemyUIController);
			}
		}
	}

	private Vector2 GetEnemyStartPosByIndex(int p1)
	{
		return p1 switch
		{
			1 => (Vector2)m_aStartPoint.transform.position, 
			2 => (Vector2)m_bStartPoint.transform.position, 
			3 => (Vector2)m_cStartPoint.transform.position, 
			4 => (Vector2)m_dStartPoint.transform.position, 
			_ => Vector2.zero, 
		};
	}

	public Vector2 GetEnemyTargetPosByIndex(int p1)
	{
		return p1 switch
		{
			1 => (Vector2)m_aEndPoint.transform.position, 
			2 => (Vector2)m_bEndPoint.transform.position, 
			3 => (Vector2)m_cEndPoint.transform.position, 
			4 => (Vector2)m_dEndPoint.transform.position, 
			_ => Vector2.zero, 
		};
	}

	private void InitEnemyPool()
	{
		m_monsterGroupPool = gameObject.AddComponent<GameObjectPool>();
		GameObject p = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/CriticalHit/CriticalHit_Graphic_Prefab.prefab");
		GameObject p2 = ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/iceDebuff/iceDebuff_Graphic_Prefab.prefab");
		GameObjectUtility.AddControllerToGameObject<UnRealSeaMiniGameEnemyUIController>(m_monsterGroup).InitBuffSpine(p, p2);
		m_monsterGroupPool.Init(m_monsterGroup);
	}

	private UnRealSeaMiniGameEnemyUIController CreateEnemyInstance(ConfigDataXianJianGameEnemyInfo p1)
	{
		GameObjectPool enemyPoolByEnemyInfo = GetEnemyPoolByEnemyInfo(p1);
		GameObjectPool.PoolObjHolder poolObjHolder = enemyPoolByEnemyInfo.Fetch();
		UnRealSeaMiniGameEnemyUIController component = m_monsterGroupPool.Fetch().GetComponent<UnRealSeaMiniGameEnemyUIController>();
		component.SetEnemyObj(enemyPoolByEnemyInfo, poolObjHolder.obj, m_monsterGroupPool);
		component.gameObject.SetParent(m_enemyLayer);
		return component;
	}

	private UnRealSeaMiniGameEnemyUIController CreateBuffInstance(ConfigDataXianJianGameEnemyInfo p1)
	{
		string prefabResPath = p1.PrefabResPath;
		if (prefabResPath == null)
		{
			return null;
		}
		GameObject p2 = UnityEngine.Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(prefabResPath), m_enemyLayer.transform);
		UnRealSeaMiniGameEnemyUIController component = m_monsterGroupPool.Fetch().GetComponent<UnRealSeaMiniGameEnemyUIController>();
		component.SetEnemyObj(null, p2, m_monsterGroupPool);
		component.gameObject.SetParent(m_enemyLayer);
		return component;
	}

	private GameObjectPool GetEnemyPoolByEnemyInfo(ConfigDataXianJianGameEnemyInfo p1)
	{
		if (p1 == null || p1.PrefabResPath == null)
		{
			return null;
		}
		GameObjectPool value = null;
		if (m_enemyPoolDic.TryGetValue(p1.PrefabResPath, out value))
		{
			return value;
		}
		GameObject p2 = ResourceManager.Instance.LoadAssetSync<GameObject>(p1.PrefabResPath);
		value = gameObject.AddComponent<GameObjectPool>();
		value.Init(p2);
		m_enemyPoolDic.Add(p1.PrefabResPath, value);
		return value;
	}

	private void PlayLevelUpEffect()
	{
		m_levelupSpine.PlayInternal("levelup", p2: false, 0, 0.2f, p5: true, () =>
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
		m_playerSpine.Play("idle", 0.2f, p3: true);
	}

	private void PlayPlayerAttackAnim()
	{
		m_playerSpine.PlayInternal("attack", p2: false, 0, 0.2f, p5: true, () =>
		{
			PlayPlayerIdleAnim();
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

	private void CreateBuffItem(string p1)
	{
		if (m_currentBuffTextTimerId != 0)
		{
			Singleton<TimerManager>.Instance.Finish(m_currentBuffTextTimerId);
		}
		GameObject obj = UnityEngine.Object.Instantiate(m_buffItem, m_buffGroup.transform);
		obj.SetActiveSafely(p2: true);
		obj.GetComponentInChildren<Text>().text = p1;
		m_buffItemList.Add(obj);
		m_currentBuffTextTimerId = Singleton<TimerManager>.Instance.Start(5f, () =>
		{
			m_buffItemList.Remove(obj);
			if (obj != null)
			{
				UnityEngine.Object.Destroy(obj);
			}
			m_currentBuffTextTimerId = 0;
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
		foreach (GameObjectPool value in m_enemyPoolDic.Values)
		{
			value.ReleaseAll();
			UnityEngine.Object.Destroy(value);
		}
		m_enemyPoolDic.Clear();
		m_monsterGroupPool.ReleaseAll();
		foreach (UnRealSeaMiniGameEnemyUIController aliveEnemy in m_aliveEnemyList)
		{
			if (aliveEnemy.m_isBuff)
			{
				UnityEngine.Object.Destroy(aliveEnemy.gameObject);
			}
		}
		m_aliveEnemyList.Clear();
	}
}

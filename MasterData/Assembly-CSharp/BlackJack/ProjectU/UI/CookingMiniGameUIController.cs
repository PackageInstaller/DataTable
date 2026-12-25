using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingMiniGameUIController : UIControllerBase
{
	private static readonly int s_sortDropFrameInterval = 5;

	private List<GameObject> m_ingredientstartPoints = new List<GameObject>();

	private List<GameObject> m_seasonIcons = new List<GameObject>();

	private List<SeasoningItemUIController> m_iconCtrls;

	private GameObjectPool<IngredientItemUIController> m_recipeIngredientIcons = new GameObjectPool<IngredientItemUIController>();

	private List<CookingGameIngredientUIController> m_allIngredientsOnUI = new List<CookingGameIngredientUIController>();

	private IngredientGenerator m_ingredientGenerator;

	private const int m_validRadius = 75;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Root/Detail/EnemyLayer/LineLeft/StartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_leftStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/LineRight/StartPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rightStartPoint;

	[AutoBind("./Root/Detail/EnemyLayer/LineRight/EndPoint", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonStartPoint;

	[AutoBind("./Root/UpPanel/CountDownGroup/CountDownNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countDownNumText;

	[AutoBind("./Root/UpPanel/ProcessGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_progressText;

	[AutoBind("./Root/UpPanel/ProcessGroup/Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_dishIcon;

	[AutoBind("./Root/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_proficiencyLevelText;

	[AutoBind("./Root/Detail/SpicalMissionGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_specialDishDescText;

	[AutoBind("./Root/UpPanel/MenuGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_ingredientIconTemplate;

	[AutoBind("./Root/UpPanel/MenuGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemGroup;

	[AutoBind("./Root/UpPanel/MenuGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_menuGroupState;

	[AutoBind("./Root/UpPanel/SpicesGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonItem1;

	[AutoBind("./Root/UpPanel/SpicesGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonItem2;

	[AutoBind("./Root/UpPanel/SpicesGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonItem3;

	[AutoBind("./Root/UpPanel/SpicesGroup/ItemGroup/Item4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonItem4;

	[AutoBind("./Root/UpPanel/SpicesGroup/ItemGroup/Item5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_seasonItem5;

	[AutoBind("./Root/Detail/EnemyLayer", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_ingredientLayer;

	[AutoBind("./Root/Detail/EnemyLayer/DropPosition", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_dropPosition;

	[AutoBind("./Root/Detail/MonsterGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_monsterGroup;

	[AutoBind("./Root/Detail/SpineWok/guo_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, false)]
	private SpineActor m_guo_Graphic_Prefab;

	[AutoBind("./Root/SpineCharDown", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineCharDown;

	[AutoBind("./Root/UpPanel/SpicesGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spicesGroup;

	[AutoBind("./Root/HandState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_handState;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeButton;

	private SeasonIconManager m_loopSeasonIcons;

	private SeasonPlayerCacheKeyGenerator m_seasonKeyGenerator;

	public event Func<CookingGameIngredientUIController, bool> EventOnIngredientCollected;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recipeIngredientIcons.Setup(m_ingredientIconTemplate, m_itemGroup);
		m_ingredientstartPoints.Add(m_leftStartPoint);
		m_ingredientstartPoints.Add(m_rightStartPoint);
		m_guo_Graphic_Prefab.Init();
		m_seasonIcons.Add(m_seasonItem1);
		m_seasonIcons.Add(m_seasonItem2);
		m_seasonIcons.Add(m_seasonItem3);
		m_seasonIcons.Add(m_seasonItem4);
		m_seasonIcons.Add(m_seasonItem5);
	}

	public void InitObjectPool(List<ConfigDataIngredientInfo> p1, List<ConfigDataIngredientInfo> p2, List<HomeCookingSeasoningType> p3)
	{
		Dictionary<int, GameObjectPool> dictionary = new Dictionary<int, GameObjectPool>();
		Dictionary<int, GameObjectPool> dictionary2 = new Dictionary<int, GameObjectPool>();
		Dictionary<int, GameObjectPool> dictionary3 = new Dictionary<int, GameObjectPool>();
		foreach (ConfigDataIngredientInfo item in p1)
		{
			GameObjectPool gameObjectPool = gameObject.AddComponent<GameObjectPool>();
			gameObjectPool.Init(ResourceManager.Instance.LoadAssetSync<GameObject>(item.SpinePath));
			dictionary.Add(item.ID, gameObjectPool);
		}
		foreach (ConfigDataIngredientInfo item2 in p2)
		{
			GameObjectPool gameObjectPool2 = gameObject.AddComponent<GameObjectPool>();
			gameObjectPool2.Init(ResourceManager.Instance.LoadAssetSync<GameObject>(item2.SpinePath));
			dictionary2.Add(item2.ID, gameObjectPool2);
		}
		foreach (HomeCookingSeasoningType item3 in p3)
		{
			GameObjectPool gameObjectPool3 = gameObject.AddComponent<GameObjectPool>();
			ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo((int)item3);
			gameObjectPool3.Init(ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCookingSeasoningInfo.SeasonSpinePath));
			if (!dictionary3.ContainsKey((int)item3))
			{
				dictionary3.Add((int)item3, gameObjectPool3);
			}
		}
		GameObjectUtility.AddControllerToGameObject<CookingGameIngredientUIController>(m_monsterGroup);
		GameObjectPool gameObjectPool4 = gameObject.AddComponent<GameObjectPool>();
		gameObjectPool4.Init(m_monsterGroup);
		m_ingredientGenerator = new IngredientGenerator(dictionary, dictionary2, dictionary3, gameObjectPool4);
	}

	public void InitSeasonComponent(int p1)
	{
		List<SeasoningItemUIController> list = new List<SeasoningItemUIController>();
		foreach (GameObject seasonIcon in m_seasonIcons)
		{
			SeasoningItemUIController item = GameObjectUtility.AddControllerToGameObject<SeasoningItemUIController>(seasonIcon);
			list.Add(item);
		}
		m_iconCtrls = list;
		m_loopSeasonIcons = new SeasonIconManager(list);
		long p2 = long.Parse(GameStaticVar.gamePlayer._0024qkD());
		m_seasonKeyGenerator = new SeasonPlayerCacheKeyGenerator(p2, p1);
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

	public UIProcess CreateBattleWithOutDownSpineProcess()
	{
		return CreateUIProcess(m_uiStateController, "BattleWithoutDownSpine");
	}

	public UIProcess CreateGameOverCloseProcess()
	{
		return CreateUIProcess(m_uiStateController, "GameoverClose");
	}

	public UIProcess CreateCloseProcess()
	{
		return CreateUIProcess(m_uiStateController, "Close");
	}

	public void SetDishImage(string p1)
	{
		m_dishIcon.sprite = AssetUtility.GetSprite(p1);
	}

	public void SetKnackCountText(int p1)
	{
		m_proficiencyLevelText.text = p1.ToString();
	}

	public void SetIngredientsBoard(List<ConfigDataIngredientInfo> p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			IngredientItemUIController ingredientItemUIController = m_recipeIngredientIcons.Allocate();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.get_Item(i).ID);
			ingredientItemUIController.SetBg(configDataItemInfo.ItemIcon);
		}
	}

	public void SetCountDownTime(int p1)
	{
		m_countDownNumText.text = p1.ToString();
	}

	public void SetProgressCount(int p1, int p2)
	{
		m_progressText.text = $"{p1}/{p2}份";
	}

	public void SetIngredientsBoardStatus(List<bool> p1)
	{
		List<IngredientItemUIController> list = m_recipeIngredientIcons.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).SetState(p1.get_Item(i));
		}
	}

	public void SetSpecialDishReminder(string p1)
	{
		m_specialDishDescText.text = p1;
	}

	public void BeginCoroutine(IEnumerator p1)
	{
		StartCoroutine(p1);
	}

	public void SetSelectedSeasoning(int p1, int p2)
	{
		m_loopSeasonIcons.SetNextSeasonIcon(p1, p2);
	}

	public void InitializeAllSeasonings(IEnumerable<HomeCookingSeasoningType> p1)
	{
		for (int i = 0; i < p1.Count(); i++)
		{
			if (p1.ElementAt(i) != HomeCookingSeasoningType.HomeCookingSeasoningType_NONE)
			{
				ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo((int)p1.ElementAt(i));
				m_iconCtrls.get_Item(i).UpdateSilhouetteSeasoning(configDataCookingSeasoningInfo);
			}
		}
	}

	public void SetSeasoningObjectState(bool p1)
	{
		m_spicesGroup.SetActiveSafely(p1);
	}

	public void SetHandState(bool p1)
	{
		m_handState.SetToUIStateExtra(p1 ? "Hands" : "None");
	}

	public int GetCurSeasonIndex()
	{
		return m_loopSeasonIcons.GetCurIndex();
	}

	public void Tick(int p1)
	{
		MoveAllDropItem();
		if (p1 % s_sortDropFrameInterval == 0)
		{
			m_allIngredientsOnUI.SortGameObjectsLayer();
		}
		UpdateDropItemAfterMove();
	}

	public void CollectIngredient(Vector3 p1, int p2)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_ingredientLayer.transform as RectTransform, p1, uiSceneGroup1Camera, out var localPoint);
		foreach (CookingGameIngredientUIController item in m_allIngredientsOnUI)
		{
			Vector3 localPosition = item.transform.localPosition;
			if (Vector2.Distance(localPoint, localPosition) <= 75f)
			{
				item.TappedByPlayer(p2);
			}
		}
	}

	public void SpawnIngredients(ConfigDataIngredientInfo p1, int p2)
	{
		if (p2 < 0 || p2 >= m_ingredientstartPoints.Count)
		{
			Debug.LogErrorFormat("CookingMiniGameUIController :: startPosIdx {0} is out of bound ", p2);
			return;
		}
		GameObject gameObject = m_ingredientstartPoints.get_Item(p2);
		CookingGameIngredientUIController cookingGameIngredientUIController = CreateIngredientInstance(p1);
		cookingGameIngredientUIController.InitCtrl(p1.ID, p1.SpeedCoefficient, IngredientType.Food, m_ingredientLayer, gameObject.transform.localPosition, (Location)p2);
		m_allIngredientsOnUI.Add(cookingGameIngredientUIController);
	}

	public void SpawnSeasoning(ConfigDataCookingSeasoningInfo p1)
	{
		CookingGameIngredientUIController cookingGameIngredientUIController = CreateSeasonInstance(p1);
		cookingGameIngredientUIController.InitCtrl(p1.ID, p1.InitialSpeed, IngredientType.Season, m_ingredientLayer, m_seasonStartPoint.transform.localPosition, Location.Down);
		m_allIngredientsOnUI.Add(cookingGameIngredientUIController);
	}

	public void ClearIngredients()
	{
		m_ingredientGenerator.ReleaseAllObjectPools();
	}

	private void MoveAllDropItem()
	{
		foreach (CookingGameIngredientUIController item in m_allIngredientsOnUI)
		{
			item.DeltaMove(Time.deltaTime);
		}
	}

	private void UpdateDropItemAfterMove()
	{
		for (int num = m_allIngredientsOnUI.Count - 1; num >= 0; num--)
		{
			CookingGameIngredientUIController ingredient = m_allIngredientsOnUI.get_Item(num);
			if (ingredient.IsArrived())
			{
				ingredient.OnArrive();
				FreeIngredient(ingredient);
				m_allIngredientsOnUI.Remove(ingredient);
			}
			else if (ingredient.IsCollected())
			{
				bool p = OnIngredientCollceted(ingredient);
				ingredient.OnCollceted(() =>
				{
					FreeIngredient(ingredient);
				}, p, m_dropPosition.transform.localPosition);
				m_allIngredientsOnUI.Remove(ingredient);
			}
		}
	}

	public void PlayWokAnime(string p1, Action p2)
	{
		m_guo_Graphic_Prefab.Play(p1, 0f, p3: false, p2);
	}

	public void PlayMenuWiggle(Action<bool> p1)
	{
		m_menuGroupState.SetToUIStateExtra("ItemWiggle", p2: false, p3: true, p1);
	}

	private void FreeIngredient(CookingGameIngredientUIController p1)
	{
		m_ingredientGenerator.ReleaseFunctionNode(p1.gameObject);
		switch (p1.GetIngredientType())
		{
		case IngredientType.Food:
			m_ingredientGenerator.ReleaseIngredientToCorrespondingPool(p1.GetIngredientId(), p1.GetSpineGo());
			break;
		case IngredientType.Season:
			m_ingredientGenerator.ReleaseSeasoningNode(p1.GetIngredientId(), p1.GetSpineGo());
			break;
		}
	}

	private UIProcess CreateUIProcess(CommonUIStateController p1, string p2)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(p1, p2, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private CookingGameIngredientUIController CreateIngredientInstance(ConfigDataIngredientInfo p1)
	{
		GameObjectPool.PoolObjHolder spineObj = m_ingredientGenerator.FetchIngredientFromCorrespondingPool(p1.ID);
		CookingGameIngredientUIController component = m_ingredientGenerator.FetchFuncNode().GetComponent<CookingGameIngredientUIController>();
		component.SetSpineObj(spineObj);
		return component;
	}

	private CookingGameIngredientUIController CreateSeasonInstance(ConfigDataCookingSeasoningInfo p1)
	{
		GameObjectPool.PoolObjHolder spineObj = m_ingredientGenerator.FectchSeasoningCorrespondingPool(p1.ID);
		CookingGameIngredientUIController component = m_ingredientGenerator.FetchFuncNode().GetComponent<CookingGameIngredientUIController>();
		component.SetSpineObj(spineObj);
		return component;
	}

	private bool OnIngredientCollceted(CookingGameIngredientUIController p1)
	{
		if (EventOnIngredientCollected != null)
		{
			return EventOnIngredientCollected(p1);
		}
		return false;
	}
}

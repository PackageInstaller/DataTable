using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WithDrawSnapShotUIController : UIControllerBase
{
	public Coroutine m_openPanelCoroutine;

	public bool m_waitForPanelOpen;

	public float m_delayTime = 0.5f;

	public float m_tweenTime = 0.5f;

	public float m_costTime;

	public SkillDescUIController m_skillDesUI;

	public GameObjectPool<WithDrawSnapShotImgItemUI> m_sanpShoImgPool;

	public GameObjectPool<WithDrawSnapShotEnemyItemUI> m_enemyPool;

	public GameObjectPool<WithDrawSnapShotPlayerHeroItemUI> m_playerHeroPool;

	public Dictionary<int, WithDrawSnapShot> m_snapShotDic = new Dictionary<int, WithDrawSnapShot>();

	public bool m_hasLoadSnapShotData;

	public int m_selectedTurnIndex;

	public float m_padding;

	public float m_itemWith = 977.6f;

	public float m_spacing;

	public const string m_path = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/RegretChessPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/BottomRoot/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmButton;

	[AutoBind("./Root/CentralScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_centralScrollView;

	[AutoBind("./Root/CentralScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Root/CentralScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefab;

	[AutoBind("./Root/BottomRoot/EnemeyExist/Title/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_aliveEnemyNumText;

	[AutoBind("./Root/BottomRoot/EnemeyExist/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_enemyScrollView;

	[AutoBind("./Root/BottomRoot/EnemeyExist/ScrollView/Viewport/EnemeyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemeyGroup;

	[AutoBind("./Root/BottomRoot/EnemeyExist/ScrollView/Viewport/EnemeyGroup/Monster1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyPrefab;

	[AutoBind("./Root/BottomRoot/OurDead/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_playerHeroScrollView;

	[AutoBind("./Root/BottomRoot/OurDead/ScrollView/Viewport/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./Root/BottomRoot/OurDead/ScrollView/Viewport/HeroGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	[AutoBind("./Root/BottomRoot/OurDead/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerNoneGroup;

	[AutoBind("./Root/BottomRoot/EnemeyExist/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyNoneGroup;

	public int m_itemCount => m_sanpShoImgPool.GetList().Count;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sanpShoImgPool = new GameObjectPool<WithDrawSnapShotImgItemUI>();
		m_sanpShoImgPool.Setup(m_itemPrefab, m_content);
		m_itemPrefab.SetActiveSafely(p2: false);
		m_enemyPool = new GameObjectPool<WithDrawSnapShotEnemyItemUI>();
		m_enemyPool.Setup(m_enemyPrefab, m_enemeyGroup);
		m_enemyPrefab.SetActiveSafely(p2: false);
		m_playerHeroPool = new GameObjectPool<WithDrawSnapShotPlayerHeroItemUI>();
		m_playerHeroPool.Setup(m_heroPrefab, m_heroGroup);
		m_heroPrefab.SetActiveSafely(p2: false);
		m_skillDesUI = SkillDescUIController.Create(transform);
		m_skillDesUI.SetActiveSafely(p2: false);
	}

	public static WithDrawSnapShotUIController Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<WithDrawSnapShotUIController>(Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/RegretChessPrefab.prefab"), p1));
	}

	public UIProcess ShowMainUI(bool p1)
	{
		if (p1)
		{
			RefreshScrollViewPadding();
		}
		else
		{
			TryStopRunningCoroutine();
		}
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.WithDrawUI, !p1);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ReloadSnapShotData()
	{
		m_hasLoadSnapShotData = true;
		m_snapShotDic.Clear();
		int maxTurnIndex = Singleton<BattleWithdrawManager>.Instance.GetMaxTurnIndex();
		for (int i = 0; i <= maxTurnIndex; i++)
		{
			int num = i + 1;
			WithDrawSnapShot value = MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.Read(num);
			m_snapShotDic.Add(num, value);
		}
	}

	public void RefreshScreenShotScrollView()
	{
		m_sanpShoImgPool.Deactive();
		foreach (WithDrawSnapShot value in m_snapShotDic.Values)
		{
			m_sanpShoImgPool.Allocate().RefreshUI(value);
		}
	}

	public void RefreshBottomUIByTurnIndex(int p1)
	{
		int key = p1 + 1;
		if (!m_snapShotDic.TryGetValue(key, out var value))
		{
			Debug.LogError($"找不到悔棋快照 turnIndex:{p1}");
			return;
		}
		m_aliveEnemyNumText.text = value.TurnData.AliveEnemies.Count.ToString();
		RefreshEnemyScrollView(value);
		RefreshPlayerHeroScrollView(value);
	}

	public void OnPanelOpen(int p1)
	{
		StartCoroutine(OnPanelOpenCoroutine(p1));
	}

	public void CenterOnItem(int p1, bool p2 = false)
	{
		if (m_waitForPanelOpen)
		{
			return;
		}
		float x = m_centralScrollView.content.sizeDelta.x;
		float value = (float)p1 * (m_itemWith + m_spacing) / x;
		value = Mathf.Clamp(value, 0f, 1f);
		float num = Mathf.Abs(m_centralScrollView.horizontalNormalizedPosition - value);
		if (p2)
		{
			m_centralScrollView.horizontalNormalizedPosition = value;
			SetSelectImg(p1);
			return;
		}
		if (num > 0.02f)
		{
			m_centralScrollView.DOHorizontalNormalizedPos(value, 0.5f);
		}
		SetSelectImg(p1);
	}

	private IEnumerator OnPanelOpenCoroutine(int p1)
	{
		CenterOnItem(p1);
		m_waitForPanelOpen = true;
		yield return new WaitForSeconds(0.5f);
		m_waitForPanelOpen = false;
	}

	private void TryStopRunningCoroutine()
	{
		if (m_openPanelCoroutine != null)
		{
			StopCoroutine(m_openPanelCoroutine);
			m_waitForPanelOpen = false;
		}
	}

	private int GetClosestItemIndex()
	{
		float x = m_centralScrollView.content.sizeDelta.x;
		float horizontalNormalizedPosition = m_centralScrollView.horizontalNormalizedPosition;
		float num = float.MaxValue;
		int result = 0;
		for (int i = 0; i < m_itemCount; i++)
		{
			float num2 = (float)i * (m_itemWith + m_spacing) / x;
			float num3 = Mathf.Abs(horizontalNormalizedPosition - num2);
			if (num3 < num)
			{
				num = num3;
				result = i;
			}
		}
		return result;
	}

	private void SetSelectImg(int p1)
	{
		for (int i = 0; i < m_sanpShoImgPool.GetList().Count; i++)
		{
			m_sanpShoImgPool.GetList().get_Item(i).SetSelectUI(i == p1);
		}
	}

	private void RefreshScrollViewPadding()
	{
		HorizontalLayoutGroup component = m_content.GetComponent<HorizontalLayoutGroup>();
		m_spacing = component.spacing;
		m_padding = (m_centralScrollView.GetComponent<RectTransform>().rect.width - m_itemWith) / 2f;
		component.padding = new RectOffset((int)m_padding, (int)m_padding, 0, 0);
	}

	private void Update()
	{
		if (IsButtonDown())
		{
			m_costTime = 0f;
			return;
		}
		m_costTime += Time.deltaTime;
		if (!(m_costTime < m_delayTime))
		{
			int closestItemIndex = GetClosestItemIndex();
			if (m_selectedTurnIndex != closestItemIndex)
			{
				RefreshBottomUIByTurnIndex(closestItemIndex);
			}
			m_selectedTurnIndex = closestItemIndex;
			CenterOnItem(m_selectedTurnIndex);
		}
	}

	private bool IsButtonDown()
	{
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
			{
				return true;
			}
		}
		else if (Input.GetMouseButton(0))
		{
			return true;
		}
		return false;
	}

	private void RefreshEnemyScrollView(WithDrawSnapShot p1)
	{
		m_enemyPool.Deactive();
		m_enemyScrollView.ScrollToTop();
		RefreshEnemy(p1, p2: true);
		RefreshEnemy(p1, p2: false);
	}

	private void RefreshEnemy(WithDrawSnapShot p1, bool p2)
	{
		foreach (WithDrawSnapShotActorData aliveEnemy in p1.TurnData.AliveEnemies)
		{
			if (aliveEnemy.IsBoss != p2)
			{
				continue;
			}
			WithDrawSnapShotEnemyItemUI item = m_enemyPool.Allocate(out var p3);
			if (p3)
			{
				item.m_btn.AddClickListener(() =>
				{
					OnItemBtnClick(item);
				});
				item.m_tipsButton.AddClickListener(() =>
				{
					OnItemBtnClick(item);
				});
			}
			item.RefreshUI(aliveEnemy);
		}
		m_enemyNoneGroup.SetActiveSafely(p1.TurnData.AliveEnemies.Count == 0);
	}

	private void OnItemBtnClick(WithDrawSnapShotEnemyItemUI p1)
	{
		if (p1.m_actorData.IsBoss)
		{
			m_skillDesUI.ShowWithDrawSnapShotActorSkillDes(p1.m_actorData, p2: false);
		}
	}

	private void RefreshPlayerHeroScrollView(WithDrawSnapShot p1)
	{
		m_playerHeroPool.Deactive();
		m_playerHeroScrollView.ScrollToTop();
		foreach (WithDrawSnapShotActorData playerDeadActor in p1.TurnData.PlayerDeadActors)
		{
			m_playerHeroPool.Allocate().RefreshUI(playerDeadActor);
		}
		m_playerNoneGroup.SetActiveSafely(p1.TurnData.PlayerDeadActors.Count == 0);
	}
}

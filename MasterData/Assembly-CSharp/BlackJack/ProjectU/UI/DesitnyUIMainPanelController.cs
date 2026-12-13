using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUIMainPanelController : UIControllerBase
{
	public static int MaxGroup = 2;

	public int CurrentGroup;

	public Action<int> OnSelectChar;

	public Rarity m_chrRarityFitler;

	private DestinyUIMainPanelSignFilterController m_chrSignFilterCtrl;

	public List<DesitnyUIHeroItemCtrl> m_heroItemList = new List<DesitnyUIHeroItemCtrl>();

	public List<List<ButtonEx>>[] m_heroItemRoot = new List<List<ButtonEx>>[MaxGroup];

	private Dictionary<string, GameObjectPoolIns> m_fxPoolDic = new Dictionary<string, GameObjectPoolIns>();

	public const string m_strheroItemPoolName = "heroItem";

	public EasyObjectPool m_heroItemPool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public PrefabResourceContainer m_heroItemfxContainer;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./FettersButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fetterButton;

	[AutoBind("./FettersButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	[AutoBind("./FettersButton/IconImag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFetterIcon;

	[AutoBind("./FettersButton/ValueBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goFetterBG;

	[AutoBind("./ScrollViewGroupNew", AutoBindAttribute.InitState.NotInit, false)]
	public DestinyScrollRect m_scrollRect;

	[AutoBind("./ScrollViewGroupNew/Viewport/Contect/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentItem;

	[AutoBind("./ScrollViewGroupNew/Viewport/Contect/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentItem2;

	[AutoBind("./ScrollViewGroupNew/Viewport/Contect/Detail/StarAndHero/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_allheroRoot;

	[AutoBind("./ScrollViewGroupNew/Viewport/Contect/Detail/StarAndHero/HeroGroup/Group0/HeroDummy1/HeadGroupItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem;

	[AutoBind("./AllSelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAllGet;

	[AutoBind("./ScrollViewGroupNew/Viewport/Contect/Detail2/StarAndHero/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_allheroRoot2;

	[AutoBind("./ArrowButtonGroup/LeftArrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftButton;

	[AutoBind("./ArrowButtonGroup/RightArrowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightButton;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./ResonanceTurnTable", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signFilterPanel;

	public ActorSign m_chrSignFilter { get; private set; }

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action<int> EventOnGroupChange;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_filterButton", OnFilterClick);
		SetButtonClickListener("m_closefilterButton", OnFilterCloseClick);
		SetButtonClickListener("m_btnAllGet", OnGetAll);
		m_leftButton.AddClickListener(OnLeft);
		m_rightButton.AddClickListener(OnRight);
		SetToggleValueChangedListener(new string[4] { "m_ssrToggle", "m_srToggle", "m_rToggle", "m_allToggle" }, OnFilterToggleChange);
		if (m_allheroRoot != null)
		{
			m_heroItemRoot[0] = new List<List<ButtonEx>>();
			for (int i = 0; i < m_allheroRoot.transform.childCount; i++)
			{
				List<ButtonEx> list = new List<ButtonEx>();
				m_heroItemRoot[0].Add(list);
				Transform child = m_allheroRoot.transform.GetChild(i);
				for (int j = 0; j < child.childCount; j++)
				{
					ButtonEx btn = child.GetChild(j).GetComponent<ButtonEx>();
					btn.onClick.AddListener(() =>
					{
						OnHeroItemRootClick(btn);
					});
					btn.interactable = false;
					list.Add(btn);
				}
			}
		}
		if (m_allheroRoot2 != null)
		{
			m_heroItemRoot[1] = new List<List<ButtonEx>>();
			for (int num = 0; num < m_allheroRoot2.transform.childCount; num++)
			{
				List<ButtonEx> list2 = new List<ButtonEx>();
				m_heroItemRoot[1].Add(list2);
				Transform child2 = m_allheroRoot2.transform.GetChild(num);
				for (int num2 = 0; num2 < child2.childCount; num2++)
				{
					ButtonEx btn2 = child2.GetChild(num2).GetComponent<ButtonEx>();
					btn2.onClick.AddListener(() =>
					{
						OnHeroItemRootClick(btn2);
					});
					btn2.interactable = false;
					list2.Add(btn2);
				}
			}
		}
		m_heroItem.SetActive(value: false);
		if (m_heroItemPool == null)
		{
			m_heroItemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_heroItemPool == null)
			{
				m_heroItemPool = gameObject.AddComponent<EasyObjectPool>();
				m_heroItemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 32,
						poolName = "heroItem",
						prefab = m_heroItem
					}
				};
			}
		}
		if (m_heroItemPool != null)
		{
			m_heroItemPool.GetPoolInfoByName("heroItem");
			m_heroItemPool.CreatePools();
		}
		m_chrSignFilterCtrl = GameObjectUtility.AddControllerToGameObject<DestinyUIMainPanelSignFilterController>(m_signFilterPanel.gameObject);
		m_chrSignFilterCtrl.OnSignClickCallBack += OnActorSignFilter;
	}

	public override void Clear()
	{
		base.Clear();
		ClearHeroList();
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			UIPlayingEffectInfo uIPlayingEffectInfo2 = new UIPlayingEffectInfo(m_signFilterPanel, "Up", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo, uIPlayingEffectInfo2);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	public void PlayHeroItemStatefx(GameObject _1, string _1)
	{
		string heroItemStateFxPath = GetHeroItemStateFxPath(_1);
		if (!string.IsNullOrEmpty(heroItemStateFxPath) && !AllocateFxFromPool(_1, _1))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(heroItemStateFxPath);
			if (!(null == asset))
			{
				GameObject gameObject = GameObjectUtility.CloneGameObject(asset, null);
				gameObject.name = gameObject.name.Replace("(Clone)", "");
				m_fxPoolDic.set_Item(_1, new GameObjectPoolIns());
				m_fxPoolDic.get_Item(_1).Setup(gameObject, base.gameObject);
				AllocateFxFromPool(_1, _1);
			}
		}
	}

	private bool AllocateFxFromPool(GameObject _1, string _1)
	{
		if (m_fxPoolDic.ContainsKey(_1))
		{
			GameObject gameObject = m_fxPoolDic.get_Item(_1).Allocate(out var _, _1);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			gameObject.transform.SetParent(_1.transform, worldPositionStays: false);
			gameObject.gameObject.SetActive(value: true);
			gameObject.gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.gameObject.transform.localPosition = Vector3.zero;
			return true;
		}
		return false;
	}

	private string GetHeroItemStateFxPath(string _1)
	{
		if (null == m_heroItemfxContainer)
		{
			return string.Empty;
		}
		foreach (PrefabResourceContainerBase.AssetCacheItem asset in m_heroItemfxContainer.AssetList)
		{
			if (asset.Name == _1)
			{
				return asset.AssetPath;
			}
		}
		return string.Empty;
	}

	public void OnFilterClick(UIControllerBase _1)
	{
	}

	public void OnFilterCloseClick(UIControllerBase _1)
	{
	}

	public void OnGetAll(UIControllerBase _1)
	{
		DestinyCharacterCollectionAllNetTask destinyCharacterCollectionAllNetTask = new DestinyCharacterCollectionAllNetTask();
		destinyCharacterCollectionAllNetTask.EventOnGetAllCharacterCollectionRewardAck += (int num, List<BagItem> list) =>
		{
			if (num == 0)
			{
				for (int i = 0; i < m_heroItemList.Count; i++)
				{
					if (m_heroItemList.get_Item(i).CanOpen)
					{
						m_heroItemList.get_Item(i).TryUnLock();
					}
				}
				m_btnAllGet.SetActiveSafely(_1: false);
				ShowRewardUITask.StartUITask(list);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(num);
			}
		};
		destinyCharacterCollectionAllNetTask.Start();
	}

	private void OnFilterToggleChange(UIControllerBase _1, bool _1)
	{
	}

	public void UpdateHeroList(int _1 = 0, ActorSign _1 = ActorSign.ActorSign_Unknow, bool _1 = true)
	{
		DesitnyUIHeroItemCtrl.bUnLocking = false;
		if (_1 >= 0)
		{
			CurrentGroup = _1;
		}
		m_chrSignFilter = _1;
		m_chrSignFilterCtrl.ChangeStateToSign(m_chrSignFilter, _1);
		ClearHeroList();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataCharacterFootprintAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterFootprintAchievementInfo())
		{
			if (item.Value.AchievementGroups.Count > 0)
			{
				num++;
			}
		}
		int num2 = 0;
		IEnumerable<BlackJack.ProjectU.Common.CharacterInfo> enumerable = PlayerContext.GamePlayer._0024SmD();
		int num3 = 0;
		int num4 = 0;
		foreach (BlackJack.ProjectU.Common.CharacterInfo item2 in enumerable)
		{
			num2++;
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(item2.CharId);
			ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(item2.CharId);
			if (configDataCharacterInfo == null || configDataCharacterFootprintAchievementInfo == null || (m_chrSignFilter != ActorSign.ActorSign_Unknow && configDataCharacterInfo.ActorSign != m_chrSignFilter) || (m_chrRarityFitler != Rarity.Rarity_None && configDataCharacterInfo.Rarity != m_chrRarityFitler))
			{
				continue;
			}
			int sTARPOS = configDataCharacterFootprintAchievementInfo.STARPOS;
			int num5 = sTARPOS / 1000;
			if (num5 < 0 && num5 >= m_heroItemRoot.Length)
			{
				continue;
			}
			List<List<ButtonEx>> list = m_heroItemRoot[num5];
			if (list == null)
			{
				continue;
			}
			int num6 = sTARPOS % 1000;
			int num7 = num6 / 10;
			int num8 = num6 % 10;
			if (num7 < 0 || num7 >= list.Count)
			{
				continue;
			}
			List<ButtonEx> list2 = list.get_Item(num7);
			if (num8 < 0 || num8 >= list2.Count)
			{
				continue;
			}
			if (num5 > 0)
			{
				num4++;
			}
			ButtonEx buttonEx = list2.get_Item(num8);
			GameObject objectFromPool = m_heroItemPool.GetObjectFromPool("heroItem");
			if (objectFromPool != null)
			{
				objectFromPool.transform.SetParent(buttonEx.transform);
				objectFromPool.transform.localPosition = Vector3.zero;
				objectFromPool.transform.localScale = Vector3.one;
				DesitnyUIHeroItemCtrl desitnyUIHeroItemCtrl = GameObjectUtility.AddControllerToGameObject<DesitnyUIHeroItemCtrl>(objectFromPool);
				desitnyUIHeroItemCtrl.m_desPanelCtrl = this;
				m_heroItemList.Add(desitnyUIHeroItemCtrl);
				desitnyUIHeroItemCtrl.Initialize(configDataCharacterInfo, configDataCharacterFootprintAchievementInfo);
				if (desitnyUIHeroItemCtrl.CanOpen)
				{
					num3++;
				}
				buttonEx.GetComponent<ButtonEx>().interactable = true;
				desitnyUIHeroItemCtrl.EventOnClickButton = OnSelectChar;
				desitnyUIHeroItemCtrl.EventOnUnLock = OnUnLock;
			}
		}
		int _2 = 0;
		if (!PlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterStarGroup, out _2))
		{
			m_txtValue.SetActiveSafely(_1: false);
			m_goFetterIcon.SetActiveSafely(_1: false);
			m_goFetterBG.SetActiveSafely(_1: false);
		}
		else
		{
			m_txtValue.SetActiveSafely(_1: true);
			m_goFetterIcon.SetActiveSafely(_1: true);
			m_goFetterBG.SetActiveSafely(_1: true);
			m_txtValue.text = $"{num2}/{num}";
		}
		m_btnAllGet.SetActiveSafely(num3 > 0);
		m_leftButton.SetActiveSafely(CurrentGroup > 0);
		m_rightButton.SetActiveSafely(CurrentGroup < MaxGroup - 1 && num4 > 0);
	}

	public void OnUnLock()
	{
		m_btnAllGet.SetActiveSafely(_1: false);
		for (int i = 0; i < m_heroItemList.Count; i++)
		{
			if (m_heroItemList.get_Item(i).CanOpen)
			{
				m_btnAllGet.SetActiveSafely(_1: true);
				break;
			}
		}
	}

	public void ClearHeroList()
	{
		foreach (DesitnyUIHeroItemCtrl heroItem in m_heroItemList)
		{
			m_heroItemPool.ReturnObjectToPool(heroItem.gameObject);
		}
		m_heroItemList.Clear();
		foreach (KeyValuePair<string, GameObjectPoolIns> item in m_fxPoolDic)
		{
			item.Value.Deactive();
		}
		List<List<ButtonEx>>[] heroItemRoot = m_heroItemRoot;
		for (int i = 0; i < heroItemRoot.Length; i++)
		{
			foreach (List<ButtonEx> item2 in heroItemRoot[i])
			{
				foreach (ButtonEx item3 in item2)
				{
					item3.interactable = false;
				}
			}
		}
	}

	public void OnLeft()
	{
		if (CurrentGroup > 0)
		{
			CurrentGroup--;
			UpdateHeroList(CurrentGroup, m_chrSignFilter);
			ShowGroup();
			if (EventOnGroupChange != null)
			{
				EventOnGroupChange(CurrentGroup);
			}
		}
	}

	public void OnRight()
	{
		if (CurrentGroup < MaxGroup - 1)
		{
			CurrentGroup++;
			UpdateHeroList(CurrentGroup, m_chrSignFilter);
			ShowGroup();
			if (EventOnGroupChange != null)
			{
				EventOnGroupChange(CurrentGroup);
			}
		}
	}

	public void ShowGroup(bool _1 = true)
	{
		float width = (m_contentItem.transform as RectTransform).rect.width;
		float num = width * 0.5f;
		float num2 = (m_scrollRect.content.transform as RectTransform).rect.width - width * 0.5f;
		float width2 = (m_scrollRect.viewport.transform as RectTransform).rect.width;
		float num3 = ((float)CurrentGroup * width + width * 0.5f - width2 * 0.5f) / num2;
		float num4 = num * 0.5f / num2;
		m_scrollRect.FMinPos = num3 - num4;
		m_scrollRect.FMaxPos = num3 + num4;
		if (CurrentGroup == 0)
		{
			if (m_scrollRect.ScaleTrans != null)
			{
				m_contentItem.transform.localScale = m_scrollRect.ScaleTrans.localScale;
			}
			m_scrollRect.ScaleTrans = m_contentItem.transform;
		}
		else if (CurrentGroup == 1)
		{
			if (m_scrollRect.ScaleTrans != null)
			{
				m_contentItem2.transform.localScale = m_scrollRect.ScaleTrans.localScale;
			}
			m_scrollRect.ScaleTrans = m_contentItem2.transform;
		}
		if (_1)
		{
			m_scrollRect.TweenPlaying = true;
			DOTween.To(() => m_scrollRect.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
			{
				m_scrollRect.horizontalNormalizedPosition = horizontalNormalizedPosition;
			}, num3, 0.2f).OnComplete(() =>
			{
				m_scrollRect.TweenPlaying = false;
			});
		}
		else
		{
			m_scrollRect.horizontalNormalizedPosition = num3;
			m_scrollRect.verticalNormalizedPosition = 0.5f;
			m_scrollRect.TweenPlaying = false;
		}
	}

	private void OnActorSignFilter(ActorSign _1)
	{
		if (m_chrSignFilter != _1)
		{
			m_chrSignFilter = _1;
			UpdateHeroList(CurrentGroup, m_chrSignFilter, _1: false);
		}
	}

	private void OnHeroItemRootClick(ButtonEx _1)
	{
		if (!(null == _1))
		{
			DesitnyUIHeroItemCtrl componentInChildren = _1.gameObject.GetComponentInChildren<DesitnyUIHeroItemCtrl>();
			if (null != componentInChildren)
			{
				componentInChildren.OnClick();
			}
		}
	}
}

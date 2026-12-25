using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using JetBrains.Annotations;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityBannerUIController : UIControllerBase, LoopScrollPrefabSourceV1, LoopScrollDataSourceV1
{
	[Flags]
	private enum ScrollState
	{
		[UsedImplicitly]
		None = 0,
		Hide = 1,
		Infinite = 2,
		AutoPlay = 4,
		Normal = 8,
		Zero = Hide,
		One = Normal,
		Multiple = Infinite | AutoPlay
	}

	private List<ConfigDataActivitySmallBanner> m_configs;

	private string m_saveKey;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_root;

	[AutoBind("./ActivityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainCtrl;

	[AutoBind("./RightArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityBannerRightBtn;

	[AutoBind("./LeftArrowImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_activityBannerLeftBtn;

	private float m_indicatorTime;

	private const float m_indicatorRefreshInterval = 0.1f;

	[Header("Drag触发的Center偏移")]
	[SerializeField]
	private float m_centerOffsetRatio = 0.5f;

	private ScrollState m_scrollState;

	private LoopScrollRectBaseV1.SnapType m_autoPlayType;

	private LoopScrollRectBaseV1.SnapType m_snapType;

	[SerializeField]
	private float m_snapSecs = 0.5f;

	private ActivityPageIndicator m_pageIndicator;

	private bool m_isDragging;

	private float m_time;

	private int Total;

	private int Interval;

	private int Duration;

	[AutoBind("./ActivityGroup/PointGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_pointGroup;

	private const string PoolName = "Pool";

	private const int PoolSize = 3;

	[AutoBind("./ActivityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_poolRoot;

	[AutoBind("./ActivityGroup/Viewport/Prefabs/OperateActivityButton", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_prefab;

	[AutoBind("./ActivityGroup", AutoBindAttribute.InitState.NotInit, false)]
	private AutoHScrollRect m_scrollView;

	private EasyObjectPool m_objectPool;

	private string BannerKey
	{
		get
		{
			if (string.IsNullOrEmpty(m_saveKey))
			{
				string text = GameStaticVar.gamePlayer._0024qkD();
				m_saveKey = text + "_actBannerKey";
			}
			return m_saveKey;
		}
	}

	public event Action<ConfigDataActivitySmallBanner> EventOnBannerClicked;

	protected override void OnBindFiledsCompleted()
	{
		InitScrollView();
		m_activityBannerRightBtn.OnClick.AddListener(OnArrowClick);
		m_activityBannerLeftBtn.onClick.AddListener(OnArrowClick);
	}

	public void UpdateView(List<ConfigDataActivitySmallBanner> p1, bool p2)
	{
		if (!p2 || p1.Count == 0)
		{
			m_root.SetActiveSafely(p2: false);
			return;
		}
		m_root.SetActiveSafely(p2: true);
		m_configs = p1;
		SetScrollState();
		m_pointGroup.SetActiveSafely(IsMaskEnabled(ScrollState.Multiple));
		RefillCells();
		UpdateBannerView();
	}

	public void UpdateToggleState(bool p1)
	{
		int value = ((PlayerPrefs.GetInt(BannerKey, 1) == 0) ? 1 : 0);
		if (p1)
		{
			value = 1;
		}
		PlayerPrefs.SetInt(BannerKey, value);
		PlayerPrefs.Save();
	}

	private void OnArrowClick()
	{
		if (!m_configs.IsNullOrEmpty())
		{
			int num = PlayerPrefs.GetInt(BannerKey, 1);
			UpdateToggleState(p1: false);
			m_mainCtrl.SetToUIStateExtra((num == 1) ? "Hide" : "Appear", p2: false, p3: true, UpdateBannerView);
			UpdateLeftArrowVisible();
		}
	}

	private void UpdateLeftArrowVisible()
	{
		m_activityBannerLeftBtn.SetActiveSafely(!m_activityBannerRightBtn.gameObject.activeSelf);
		if (PlayerPrefs.GetInt(BannerKey, 1) == 0 && LocalConfig.Instance.Data.AdvertiseMode == 1)
		{
			m_activityBannerLeftBtn.SetActiveSafely(p2: false);
		}
	}

	private void UpdateBannerView(bool p1 = true)
	{
		if (p1)
		{
			int num = PlayerPrefs.GetInt(BannerKey, 1);
			m_mainCtrl.SetToUIStateExtra((num == 1) ? "KeepAppear" : "KeepHide", p2: true);
			UpdateLeftArrowVisible();
		}
	}

	private void InitScrollView()
	{
		m_objectPool = m_poolRoot.GetOrAddComponent<EasyObjectPool>();
		m_prefab.SetActiveSafely(p2: false);
		m_prefab.AddPrefabController<ScrollItemBaseUIController>();
		m_prefab.AddPrefabController<ActivityBannerItemUIController>();
		m_objectPool.poolInfo = new PoolInfo[1]
		{
			new PoolInfo
			{
				poolName = "Pool",
				poolSize = 3,
				prefab = m_prefab
			}
		};
		m_objectPool.EventOnPoolObjectCreated += OnPoolItemCreated;
		m_objectPool.CreatePools();
		m_scrollView.prefabSource = this;
		m_scrollView.dataSource = this;
		m_scrollView.totalCount = 0;
		m_scrollView.movementType = LoopScrollRectBaseV1.MovementType.Unrestricted;
		m_scrollView.elasticity = 0f;
		m_scrollView.inertia = false;
		RegScrollViewCallbacks();
		LoadPlayConfig();
		m_pageIndicator = m_pointGroup.AddPrefabController<ActivityPageIndicator>();
	}

	[UsedImplicitly]
	private void Update()
	{
		if (IsMaskEnabled(ScrollState.AutoPlay))
		{
			TickAutoPlay();
		}
		m_indicatorTime += Time.deltaTime;
		if (!(m_indicatorTime < 0.1f))
		{
			m_indicatorTime = 0f;
			if (m_isDragging)
			{
				OnItemStartChanged(m_scrollView.GetCenterIndex());
			}
		}
	}

	private void TickAutoPlay()
	{
		if (m_isDragging || !m_scrollView.IsActive())
		{
			m_time = 0f;
			return;
		}
		m_time += Time.deltaTime;
		if (m_time > (float)Total)
		{
			m_time = 0f;
			m_scrollView.SnapNext(Duration, m_autoPlayType);
		}
	}

	private void RegScrollViewCallbacks()
	{
		m_scrollView.EventOnBeginDrag += OnBeginDrag;
		m_scrollView.EventOnEndDrag += OnEndDrag;
		m_scrollView.EventOnItemStartChanged += OnItemStartChanged;
		m_scrollView.EventOnSnapEnd += () =>
		{
			OnItemStartChanged(m_scrollView.GetCenterIndex());
		};
	}

	private void LoadPlayConfig()
	{
		Interval = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SmallBannerInterval);
		Duration = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SmallBannerDuration);
		Total = Interval + Duration;
	}

	private void OnItemStartChanged(int p1)
	{
		if (IsMaskEnabled(ScrollState.Multiple))
		{
			m_pageIndicator.SetOn(ScrollIndex2ConfigIndex(p1));
		}
	}

	private void OnBeginDrag()
	{
		m_scrollView.StopAllCoroutines();
		m_isDragging = true;
	}

	private void OnEndDrag()
	{
		m_isDragging = false;
		AutoHScrollRect.EDragDir dragDir = m_scrollView.DragDir;
		if ((dragDir & AutoHScrollRect.EDragDir.Right) == AutoHScrollRect.EDragDir.Right)
		{
			m_scrollView.Snap(m_snapSecs, m_snapType, m_centerOffsetRatio);
		}
		else if ((dragDir & AutoHScrollRect.EDragDir.Left) == AutoHScrollRect.EDragDir.Left)
		{
			m_scrollView.Snap(m_snapSecs, m_snapType, 0f - m_centerOffsetRatio);
		}
		else
		{
			m_scrollView.Snap(m_snapSecs, m_snapType);
		}
	}

	private void OnPoolItemCreated(string p1, GameObject p2)
	{
		if (p1 == "Pool")
		{
			ActivityBannerItemUIController component = p2.GetComponent<ActivityBannerItemUIController>();
			component.Init();
			component.EventOnBannerClicked += OnBannerClick;
		}
	}

	private void OnBannerClick(ConfigDataActivitySmallBanner p1)
	{
		if (EventOnBannerClicked != null)
		{
			EventOnBannerClicked(p1);
		}
	}

	private void RefillCells()
	{
		if (IsMaskEnabled(ScrollState.AutoPlay))
		{
			m_scrollView.totalCount = -1;
			m_scrollView.movementType = LoopScrollRectBaseV1.MovementType.Unrestricted;
			m_time = 0f;
			m_pageIndicator.Reset(m_configs.Count);
			m_pageIndicator.RefreshState();
		}
		else
		{
			m_scrollView.movementType = LoopScrollRectBaseV1.MovementType.Elastic;
			m_scrollView.totalCount = m_configs.Count;
		}
		m_scrollView.RefillCells();
	}

	private int ScrollIndex2ConfigIndex(int p1)
	{
		int num = p1 % m_configs.Count;
		if (num < 0)
		{
			num += m_configs.Count;
		}
		return num;
	}

	public GameObject GetObject(int p1)
	{
		RectTransform rectTransform = m_objectPool.GetObjectFromPool("Pool").transform as RectTransform;
		if (rectTransform == null)
		{
			return null;
		}
		return rectTransform.gameObject;
	}

	public void ReturnObject(Transform p1)
	{
		m_objectPool.ReturnObjectToPool(p1.gameObject);
	}

	public void ProvideData(Transform p1, int p2)
	{
		p1.GetComponent<ActivityBannerItemUIController>().UpdateView(m_configs.get_Item(ScrollIndex2ConfigIndex(p2)));
	}

	private bool IsMaskEnabled(ScrollState p1)
	{
		return (m_scrollState & p1) != 0;
	}

	private void SetScrollState()
	{
		if (m_configs == null || m_configs.Count == 0)
		{
			m_scrollState = ScrollState.Hide;
		}
		else if (m_configs.Count == 1)
		{
			m_scrollState = ScrollState.Normal;
		}
		else
		{
			m_scrollState = ScrollState.Multiple;
		}
	}
}

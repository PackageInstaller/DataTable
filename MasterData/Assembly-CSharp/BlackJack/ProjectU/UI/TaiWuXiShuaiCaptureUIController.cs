using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureUIController : UIControllerBase
{
	private sealed class ToolView
	{
		public Button Button;

		public CommonUIStateController State;

		public Image IconImage;

		public Text CountText;

		public int ToolId;
	}

	public Action ActionOnClose;

	public Action<int> ActionOnGridClick;

	public Action<int> ActionOnToolClick;

	public Action<TaiWuXiShuaiCricketInfo, GameObject> ActionOnShowDetail;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string StateNormal = "Normal";

	private const string StateTakeEffect = "TakeEffect";

	private const int NoticeGrade = 8;

	private const int CountdownWarningSeconds = 10;

	private static readonly Color CountdownWarningColor = new Color32(231, 45, 45, byte.MaxValue);

	private bool m_inputEnabled;

	private Color m_countdownNormalColor;

	private TaiWuXiShuaiCaptureSessionInfo m_session;

	private TaiWuXiShuaiEntryInfo m_entryInfo;

	private TaiWuXiShuaiCaptureSingRuntime m_singRuntime;

	private TaiWuXiShuaiCaptureCommitResult m_result;

	private readonly List<Transform> m_pointAnchors = new List<Transform>();

	private readonly Dictionary<int, TaiWuXiShuaiCaptureGridItemUIController> m_gridItems = new Dictionary<int, TaiWuXiShuaiCaptureGridItemUIController>();

	private readonly List<ToolView> m_toolViews = new List<ToolView>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_backButton;

	[AutoBind("./Root/Points/Fourth", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_points0;

	[AutoBind("./Root/Points/Third", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_points1;

	[AutoBind("./Root/Points/Second", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_points2;

	[AutoBind("./Root/Points/First", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_points3;

	[AutoBind("./Root/Remaining/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countdownText;

	[AutoBind("./Root/Notic", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_notice;

	[AutoBind("./Root/Prefab/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_gridTemplate;

	[AutoBind("./Root/ItemBuyGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tool1Button;

	[AutoBind("./Root/ItemBuyGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tool1State;

	[AutoBind("./Root/ItemBuyGroup/Item1/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_tool1IconImage;

	[AutoBind("./Root/ItemBuyGroup/Item1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tool1CountText;

	[AutoBind("./Root/ItemBuyGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_tool2Button;

	[AutoBind("./Root/ItemBuyGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_tool2State;

	[AutoBind("./Root/ItemBuyGroup/Item2/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_tool2IconImage;

	[AutoBind("./Root/ItemBuyGroup/Item2/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tool2CountText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnCloseButtonClick);
		m_tool1Button.onClick.AddListener(OnTool1ButtonClick);
		m_tool2Button.onClick.AddListener(OnTool2ButtonClick);
		m_countdownNormalColor = m_countdownText.color;
		m_toolViews.Add(CreateToolView(m_tool1Button, m_tool1State, m_tool1IconImage, m_tool1CountText));
		m_toolViews.Add(CreateToolView(m_tool2Button, m_tool2State, m_tool2IconImage, m_tool2CountText));
		List<ConfigDataTaiWuXiShuaiToolInfo> list = ConfigDataLoader.Instance.GetAllConfigDataTaiWuXiShuaiToolInfo().Values.OrderBy((ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo2) => configDataTaiWuXiShuaiToolInfo2.ID).ToList();
		for (int num = 0; num < m_toolViews.Count; num++)
		{
			ToolView toolView = m_toolViews.get_Item(num);
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((num < list.Count) ? list.get_Item(num) : null);
			toolView.ToolId = configDataTaiWuXiShuaiToolInfo?.ID ?? 0;
			toolView.IconImage.sprite = ((configDataTaiWuXiShuaiToolInfo == null || string.IsNullOrEmpty(configDataTaiWuXiShuaiToolInfo.ToolIcon)) ? null : AssetUtility.GetSprite(configDataTaiWuXiShuaiToolInfo.ToolIcon));
			toolView.Button.SetActiveSafely(configDataTaiWuXiShuaiToolInfo != null);
		}
		GenerateAllPoint(m_points0);
		GenerateAllPoint(m_points1);
		GenerateAllPoint(m_points2);
		GenerateAllPoint(m_points3);
		m_gridTemplate.SetActiveSafely(_1: false);
		m_notice.SetActiveSafely(_1: false);
	}

	internal UIProcess CreateUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainState, _1 ? "Show" : "Close", false, true));
	}

	public override void Clear()
	{
		m_backButton.onClick.RemoveListener(OnCloseButtonClick);
		m_tool1Button.onClick.RemoveListener(OnTool1ButtonClick);
		m_tool2Button.onClick.RemoveListener(OnTool2ButtonClick);
		foreach (TaiWuXiShuaiCaptureGridItemUIController value in m_gridItems.Values)
		{
			value.ActionOnClick = null;
			value.Clear();
			UnityEngine.Object.Destroy(value.gameObject);
		}
		m_gridItems.Clear();
		ActionOnClose = null;
		ActionOnGridClick = null;
		ActionOnToolClick = null;
		ActionOnShowDetail = null;
		base.Clear();
	}

	public void ShowWaiting()
	{
		gameObject.SetActiveSafely(_1: true);
		m_countdownText.text = "--";
		m_countdownText.color = m_countdownNormalColor;
		StopAllSingPerformance();
		m_session = null;
		m_singRuntime = null;
		m_inputEnabled = false;
		m_result = null;
		HideAllGridItems();
		m_notice.SetActiveSafely(_1: false);
		RefreshTools();
	}

	internal void InitializeCapture(TaiWuXiShuaiCaptureSessionInfo _1, TaiWuXiShuaiEntryInfo _1, ConfigDataTaiWuXiShuaiCatchNodeInfo _1, TaiWuXiShuaiCaptureSingRuntime _1)
	{
		if (_1 != null)
		{
			bool num = m_session == null || m_session.SessionId != _1.SessionId;
			gameObject.SetActiveSafely(_1: true);
			m_session = _1;
			m_entryInfo = _1;
			m_singRuntime = _1;
			m_result = null;
			RefreshNotice();
			if (num)
			{
				int num2 = Mathf.Min(_1?.GridTotal ?? m_pointAnchors.Count, m_pointAnchors.Count);
				InitializeGridItems(num2);
				RefreshGridItems(0f, 0f);
			}
			SetInputEnabled(_1: true);
		}
	}

	internal void RefreshCaptureSession(TaiWuXiShuaiCaptureSessionInfo _1)
	{
		m_session = _1;
		RefreshNotice();
	}

	private void RefreshNotice()
	{
		m_notice.SetActiveSafely(m_session?.GridInfos != null && m_session.GridInfos.Exists((TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo) => taiWuXiShuaiCaptureGridInfo != null && taiWuXiShuaiCaptureGridInfo.CricketInfo?.Grade == 8));
	}

	public void SetInputEnabled(bool _1)
	{
		m_inputEnabled = _1;
		foreach (TaiWuXiShuaiCaptureGridItemUIController value in m_gridItems.Values)
		{
			value.SetInputEnabled(_1);
		}
		RefreshTools();
	}

	public void Tick(float _1, float _1, float _1)
	{
		if (m_session != null)
		{
			int num = Mathf.CeilToInt(Mathf.Max(0f, _1));
			m_countdownText.text = num.ToString();
			m_countdownText.color = ((num <= 10) ? CountdownWarningColor : m_countdownNormalColor);
			RefreshGridItems(_1, _1);
		}
	}

	public void ShowResult(TaiWuXiShuaiCaptureCommitResult _1)
	{
		m_result = _1;
		m_inputEnabled = false;
		m_countdownText.text = "0";
		m_countdownText.color = CountdownWarningColor;
		StopAllSingPerformance();
	}

	private void InitializeGridItems(int _1)
	{
		HideAllGridItems();
		if (m_session == null || m_session.GridInfos == null)
		{
			return;
		}
		int linkageMapClientId = TaiWuXiShuaiViewDataUtility.GetLinkageMapClientId(m_session.MapId);
		foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in m_session.GridInfos)
		{
			if (gridInfo == null || gridInfo.GridIndex <= 0 || gridInfo.GridIndex > _1)
			{
				continue;
			}
			if (!m_gridItems.TryGetValue(gridInfo.GridIndex, out var value))
			{
				Transform transform = m_pointAnchors.get_Item(gridInfo.GridIndex - 1);
				if (transform == null)
				{
					continue;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(m_gridTemplate, transform, worldPositionStays: false);
				gameObject.name = $"CaptureGrid{gridInfo.GridIndex}";
				gameObject.SetActiveSafely(_1: true);
				value = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCaptureGridItemUIController>(gameObject);
				value.ActionOnClick = OnGridItemClick;
				m_gridItems.Add(gridInfo.GridIndex, value);
			}
			ConfigDataTaiWuXiShuaiCatchPointInfo configDataTaiWuXiShuaiCatchPointInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCatchPointInfo(gridInfo.CatchPointId);
			value.SetIcon(configDataTaiWuXiShuaiCatchPointInfo?.CatchPointIcon);
			value.SetMapState(linkageMapClientId);
			value.gameObject.SetActiveSafely(_1: true);
		}
	}

	private void RefreshGridItems(float _1, float _1)
	{
		if (m_session == null || m_session.GridInfos == null)
		{
			return;
		}
		foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in m_session.GridInfos)
		{
			if (gridInfo != null && m_gridItems.TryGetValue(gridInfo.GridIndex, out var value))
			{
				int _2 = 0;
				float _3 = 0f;
				float _4 = 1f;
				float _5 = 0f;
				int _6 = -1;
				bool flag = m_singRuntime != null && m_singRuntime.GetState(gridInfo, _1, _1, out _2, out _4, out _3, out _5, out _6);
				value.SetData(gridInfo, flag, _2, _4, _3, _5, _6);
			}
		}
	}

	public void StopAllSingPerformance()
	{
		foreach (TaiWuXiShuaiCaptureGridItemUIController value in m_gridItems.Values)
		{
			value.StopCallingPerformance();
		}
	}

	private void RefreshTools()
	{
		foreach (ToolView toolView in m_toolViews)
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((toolView.ToolId <= 0) ? null : ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiToolInfo(toolView.ToolId));
			if (configDataTaiWuXiShuaiToolInfo != null)
			{
				int value = 0;
				int value2 = 0;
				m_entryInfo?.ToolInfos?.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out value);
				m_session?.UsedToolCounts?.TryGetValue(configDataTaiWuXiShuaiToolInfo.ID, out value2);
				bool flag = value2 >= configDataTaiWuXiShuaiToolInfo.LimitPerSession;
				toolView.CountText.text = value.ToString();
				toolView.State.SetToUIStateExtra(flag ? "TakeEffect" : "Normal");
				toolView.Button.interactable = m_inputEnabled && !flag;
			}
		}
	}

	private void HideAllGridItems()
	{
		foreach (TaiWuXiShuaiCaptureGridItemUIController value in m_gridItems.Values)
		{
			value.StopCallingPerformance();
			value.gameObject.SetActiveSafely(_1: false);
		}
	}

	private ToolView CreateToolView(Button _1, CommonUIStateController _1, Image _1, Text _1)
	{
		return new ToolView
		{
			Button = _1,
			State = _1,
			IconImage = _1,
			CountText = _1
		};
	}

	private void OnGridItemClick(int _1, GameObject _1)
	{
		if (m_result != null && m_result.GridIndex == _1 && m_result.CricketInfo != null)
		{
			ActionOnShowDetail?.Invoke(m_result.CricketInfo, _1);
		}
		else if (m_inputEnabled)
		{
			ActionOnGridClick?.Invoke(_1);
		}
	}

	private void OnCloseButtonClick()
	{
		ActionOnClose?.Invoke();
	}

	private void OnTool1ButtonClick()
	{
		if (m_toolViews.Count > 0 && m_toolViews.get_Item(0).ToolId > 0)
		{
			ActionOnToolClick?.Invoke(m_toolViews.get_Item(0).ToolId);
		}
	}

	private void OnTool2ButtonClick()
	{
		if (m_toolViews.Count > 1 && m_toolViews.get_Item(1).ToolId > 0)
		{
			ActionOnToolClick?.Invoke(m_toolViews.get_Item(1).ToolId);
		}
	}

	private void GenerateAllPoint(Transform _1)
	{
		int childCount = _1.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_pointAnchors.Add(_1.GetChild(i));
		}
	}
}

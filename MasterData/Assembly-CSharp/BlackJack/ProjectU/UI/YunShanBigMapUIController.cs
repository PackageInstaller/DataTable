using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YunShanBigMapUIController : UIControllerBase
{
	private class MoveCmdItem
	{
		public float m_moveTime = 0.5f;

		public float m_totalTime = 0.5f;

		public float m_startX;

		public float m_endX;

		public float m_time = 0.0001f;

		public event Action EventOnMoveEnd;

		public event Action EventOnCmdEnd;

		public void InvokeOnMoveEnd()
		{
			if (EventOnMoveEnd != null)
			{
				Action action = EventOnMoveEnd;
				EventOnMoveEnd = null;
				action();
			}
		}

		public void InvokeOnCmdEnd()
		{
			if (EventOnCmdEnd != null)
			{
				Action action = EventOnCmdEnd;
				EventOnCmdEnd = null;
				action();
			}
		}
	}

	private class DelayExecItem
	{
		public float m_delayTime;

		public Action EventOnExce;
	}

	private float m_clockTimer = 0.001f;

	private float m_guideTimer = 0.001f;

	private MoveCmdItem m_curCmd;

	private Queue<MoveCmdItem> m_moveCmdItems = new Queue<MoveCmdItem>();

	private List<DelayExecItem> m_delayActionList = new List<DelayExecItem>();

	private int m_mapLastShowAreaId;

	private int m_standAreaId;

	private float m_leftestAreaX = float.MinValue;

	private float m_rightestAreaX;

	private GameObject m_guideObj;

	private bool m_isAllMainEventClear;

	private List<YunShanMapItemUIController> m_areaItemList = new List<YunShanMapItemUIController>();

	private List<YunShanMapItemUIController> m_storyAreaItemList = new List<YunShanMapItemUIController>();

	private List<YunShanMapItemUIController> m_storyAreaItemListSortByPos;

	private YunShanBigMapCharacterUIController m_playerCtrl;

	private YunShanBigMapCharacterUIController m_tempPlayerCtrl;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_enterStateCtrl;

	[AutoBind("./BottomGroup/ButtonGroup/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./BottomGroup/ButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossChallengeButton;

	[AutoBind("./BottomGroup/ButtonGroup/BossChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bossChallengeButtonStateCtrl;

	[AutoBind("./BottomGroup/ButtonGroup/LianyaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lianYaoButton;

	[AutoBind("./BottomGroup/GotoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goButton;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButton;

	[AutoBind("./MapScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_areaItemRoot;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./MapScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./MapScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapView;

	[AutoBind("./MapScrollView/Viewport/Content/MoveLine", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_moveLineStateCtrl;

	[AutoBind("./MapScrollView/Viewport/Content/CharacterAnimation", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerRoot;

	[AutoBind("./MapScrollView/Viewport/Content/TempCharacter", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tempPlayerRoot;

	[AutoBind("./ButtonLeft", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftButtonStateCtrl;

	[AutoBind("./ButtonRight", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightButtonStateCtrl;

	[AutoBind("./ButtonLeft", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftButton;

	[AutoBind("./ButtonRight", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public LayerParamComp m_moveParam;

	[AutoBind("./ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonGroupStateCtrl;

	[AutoBind("./AdmissionPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	private RectTransform MapContentRect
	{
		get
		{
			if (m_mapRoot != null)
			{
				return m_mapRoot.GetComponent<RectTransform>();
			}
			return null;
		}
	}

	private float MapViewportWidth
	{
		get
		{
			if (m_mapView != null)
			{
				return m_mapView.GetComponent<RectTransform>().rect.width;
			}
			return 0f;
		}
	}

	private AnimationCurve MoveCurve
	{
		get
		{
			if (m_moveParam != null)
			{
				return m_moveParam.functionCurve;
			}
			return new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));
		}
	}

	private float MoveTotalTime
	{
		get
		{
			if (m_moveParam != null)
			{
				return m_moveParam.Time;
			}
			return 2f;
		}
	}

	private float MapContentStartPos => 0f;

	private float MapContentEndPos
	{
		get
		{
			if (m_mapLastShowAreaId != 0 && m_storyAreaItemListSortByPos != null && m_storyAreaItemListSortByPos.Count != 0)
			{
				int num = m_storyAreaItemListSortByPos.Count;
				for (int i = 0; i < m_storyAreaItemListSortByPos.Count; i++)
				{
					if (m_storyAreaItemListSortByPos.get_Item(i).AreaId <= m_mapLastShowAreaId)
					{
						num = i;
					}
				}
				YunShanMapItemUIController yunShanMapItemUIController = (m_storyAreaItemListSortByPos.IsIndexValid(num) ? m_storyAreaItemListSortByPos.get_Item(num) : null);
				YunShanMapItemUIController yunShanMapItemUIController2 = (m_storyAreaItemListSortByPos.IsIndexValid(num + 1) ? m_storyAreaItemListSortByPos.get_Item(num + 1) : null);
				if (yunShanMapItemUIController != null && yunShanMapItemUIController2 != null)
				{
					Vector2 vector = (yunShanMapItemUIController.gameObject.GetComponent<RectTransform>().anchoredPosition + yunShanMapItemUIController2.gameObject.GetComponent<RectTransform>().anchoredPosition) / 2f;
					return Mathf.Min(0f, MapViewportWidth - (vector.x + MapContentRect.rect.width / 2f));
				}
			}
			if (MapContentRect != null)
			{
				return MapViewportWidth - MapContentRect.rect.width;
			}
			return 0f;
		}
	}

	public event Action<YunShanMapItemUIController> EventOnAreaItemClick;

	public event Action<int> EventOnRewardButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_storyAreaItemList.Clear();
		foreach (GameObject child in m_areaItemRoot.GetChildren())
		{
			YunShanBigMapAreaPointParam component = child.GetComponent<YunShanBigMapAreaPointParam>();
			if (component == null)
			{
				continue;
			}
			ConfigDataYunShanAreaInfo configDataYunShanAreaInfo = ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(component.AreaId);
			if (configDataYunShanAreaInfo != null)
			{
				YunShanMapItemUIController yunShanMapItemUIController = ((configDataYunShanAreaInfo.Type == YunShanAreaType.YunShanAreaType_Explore) ? GameObjectUtility.AddControllerToGameObject<YunShanMapStoryItemUIController>(child) : GameObjectUtility.AddControllerToGameObject<YunShanMapItemUIController>(child));
				yunShanMapItemUIController.Init(component);
				yunShanMapItemUIController.EventOnClick += OnAreaItemClick;
				if (yunShanMapItemUIController is YunShanMapStoryItemUIController)
				{
					(yunShanMapItemUIController as YunShanMapStoryItemUIController).EventOnRewardButtonClick += OnRewardButtonClick;
					m_storyAreaItemList.Add(yunShanMapItemUIController);
				}
				m_areaItemList.Add(yunShanMapItemUIController);
			}
		}
		m_storyAreaItemList.Sort((YunShanMapItemUIController yunShanMapItemUIController2, YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController2.AreaId - yunShanMapItemUIController3.AreaId);
		m_storyAreaItemListSortByPos = new List<YunShanMapItemUIController>(m_storyAreaItemList);
		m_storyAreaItemListSortByPos.Sort((YunShanMapItemUIController yunShanMapItemUIController2, YunShanMapItemUIController yunShanMapItemUIController3) => (!(yunShanMapItemUIController2.RectTransform.anchoredPosition.x < yunShanMapItemUIController3.RectTransform.anchoredPosition.x)) ? 1 : (-1));
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GuideRemindUIPrefab.prefab");
		m_guideObj = GameObjectInstanteUtil.Instantiate(asset, m_goButton.transform);
		SetGuideObj(_1: false);
		m_playerCtrl = GameObjectUtility.AddControllerToGameObject<YunShanBigMapCharacterUIController>(m_playerRoot);
		m_tempPlayerCtrl = GameObjectUtility.AddControllerToGameObject<YunShanBigMapCharacterUIController>(m_tempPlayerRoot);
		m_tempPlayerCtrl.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		CommonUIStateEffectProcess commonUIStateEffectProcess = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
		if (!_1 || !_1)
		{
			return commonUIStateEffectProcess;
		}
		m_mainStateCtrl.SetToUIStateExtra("Close", true);
		m_buttonGroupStateCtrl.SetToUIStateExtra("Disappear", true);
		CommonUIStateEffectProcess commonUIStateEffectProcess2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_titleStateCtrl, "Show", false, true));
		commonUIStateEffectProcess2.AddChild(commonUIStateEffectProcess);
		return commonUIStateEffectProcess2;
	}

	public void SetGuideObj(bool _1)
	{
		if (_1 && (m_isAllMainEventClear || m_curCmd != null))
		{
			_1 = false;
		}
		m_guideTimer = (float)ConfigDataLoader.Instance.GetConfigDataConfigableConst(268).Value / 1000f;
		if (!(m_guideObj != null))
		{
			return;
		}
		if ((!m_guideObj.activeSelf & _1) && m_guideObj != null)
		{
			TweenMain[] componentsInChildren = m_guideObj.GetComponentsInChildren<TweenMain>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Play();
			}
		}
		m_guideObj.SetActiveSafely(_1);
	}

	public void InitPanel(int _1, int _1, bool _1)
	{
		m_isAllMainEventClear = _1;
		m_mapLastShowAreaId = _1;
		m_standAreaId = _1;
		YunShanMapItemUIController yunShanMapItemUIController = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController2) => yunShanMapItemUIController2.AreaId == _1);
		if (yunShanMapItemUIController == null)
		{
			return;
		}
		Vector2 anchoredPosition = MapContentRect.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(SwitchPosToContentX(yunShanMapItemUIController.GetComponent<RectTransform>().anchoredPosition), MapContentEndPos, MapContentStartPos);
		MapContentRect.anchoredPosition = anchoredPosition;
		foreach (YunShanMapItemUIController storyAreaItem in m_storyAreaItemList)
		{
			YunShanMapStoryItemUIController yunShanMapStoryItemUIController = storyAreaItem as YunShanMapStoryItemUIController;
			if (yunShanMapStoryItemUIController != null)
			{
				if (!GameStaticVar.gamePlayer._0024OFe(storyAreaItem.AreaId))
				{
					break;
				}
				float contentLeftToPointLength = GetContentLeftToPointLength(yunShanMapStoryItemUIController.RectTransform.anchoredPosition);
				if (contentLeftToPointLength + yunShanMapStoryItemUIController.RectTransform.rect.width / 2f > m_leftestAreaX)
				{
					m_leftestAreaX = contentLeftToPointLength + yunShanMapStoryItemUIController.RectTransform.rect.width / 2f;
				}
				else if (contentLeftToPointLength - yunShanMapStoryItemUIController.RectTransform.rect.width / 2f < m_rightestAreaX)
				{
					m_rightestAreaX = contentLeftToPointLength - yunShanMapStoryItemUIController.RectTransform.rect.width / 2f;
				}
			}
		}
		m_leftestAreaX = Mathf.Clamp(m_leftestAreaX, 0f - MapContentRect.rect.width, 0.01f);
		m_rightestAreaX = Mathf.Clamp(m_rightestAreaX, 0f - MapContentRect.rect.width, 0.01f);
		m_buttonGroupStateCtrl.SetToUIStateExtra("Show");
		SetGuideObj(_1: false);
	}

	public void UpdatePanel(int _1, int _1)
	{
		m_mapLastShowAreaId = _1;
		m_standAreaId = _1;
		m_currencyCtrl.Refresh();
		m_bossChallengeButtonStateCtrl.SetToUIStateExtra(XianJianChallengeUtils.CheckXianJianChallenge(_1: false) ? "Normal" : "lock");
		UpdateAreaSelectedState(_1);
		YunShanMapItemUIController item = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController) => yunShanMapItemUIController.AreaId == _1);
		m_playerCtrl.UpdateStandState(m_storyAreaItemList.IndexOf(item) + 1);
		m_tempPlayerCtrl.SetActiveSafely(_1: false);
		RefreshLianYaoBtnUI();
	}

	public void MoveToMapPoint(GameObject _1)
	{
		MoveMap(GetCurScreenCenterAnchoredPos(), _1.GetComponent<RectTransform>().anchoredPosition);
	}

	public void MoveFirstAreaPoint()
	{
		YunShanMapItemUIController yunShanMapItemUIController = ((m_storyAreaItemListSortByPos.Count > 0) ? m_storyAreaItemListSortByPos.get_Item(0) : null);
		RectTransform rectTransform = ((yunShanMapItemUIController != null) ? yunShanMapItemUIController.GetComponent<RectTransform>() : null);
		if (!(rectTransform == null))
		{
			MoveMap(GetCurScreenCenterAnchoredPos(), rectTransform.anchoredPosition);
		}
	}

	public void MoveLastAreaPoint()
	{
		YunShanMapItemUIController yunShanMapItemUIController = ((m_storyAreaItemListSortByPos.Count > 0) ? m_storyAreaItemListSortByPos.get_Item(m_storyAreaItemListSortByPos.Count - 1) : null);
		RectTransform rectTransform = ((yunShanMapItemUIController != null) ? yunShanMapItemUIController.GetComponent<RectTransform>() : null);
		if (!(rectTransform == null))
		{
			MoveMap(GetCurScreenCenterAnchoredPos(), rectTransform.anchoredPosition);
		}
	}

	public void MoveStandPoint(int _1, Action _1 = null, Action _1 = null)
	{
		YunShanMapItemUIController yunShanMapItemUIController = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController3.AreaId == m_standAreaId);
		YunShanMapItemUIController yunShanMapItemUIController2 = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController3.AreaId == _1);
		if (yunShanMapItemUIController == null || yunShanMapItemUIController2 == null)
		{
			return;
		}
		MoveMap(GetCurScreenCenterAnchoredPos(), yunShanMapItemUIController.RectTransform.anchoredPosition, () =>
		{
			m_playerCtrl.PlayTeleportEffect();
			DelayExecItem delayExecItem = new DelayExecItem
			{
				m_delayTime = 0.3f
			};
			delayExecItem.EventOnExce = (Action)Delegate.Combine(delayExecItem.EventOnExce, (Action)(() =>
			{
				m_playerCtrl.ShowOrHidePlayer(_1: false);
			}));
			m_delayActionList.Add(delayExecItem);
			m_tempPlayerCtrl.SetActiveSafely(_1: true);
			YunShanMapItemUIController item = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController3.AreaId == _1);
			m_tempPlayerCtrl.UpdateStandState(m_storyAreaItemList.IndexOf(item) + 1);
			m_tempPlayerCtrl.ShowOrHidePlayer(_1: false);
			m_tempPlayerCtrl.PlayTeleportEffect();
			DelayExecItem delayExecItem2 = new DelayExecItem
			{
				m_delayTime = 0.3f
			};
			delayExecItem2.EventOnExce = (Action)Delegate.Combine(delayExecItem2.EventOnExce, (Action)(() =>
			{
				m_tempPlayerCtrl.ShowOrHidePlayer(_1: true);
				UpdateAreaSelectedState(_1);
			}));
			m_delayActionList.Add(delayExecItem2);
			DelayExecItem delayExecItem3 = new DelayExecItem
			{
				m_delayTime = m_playerCtrl.TeleportEffectDuration
			};
			delayExecItem3.EventOnExce = (Action)Delegate.Combine(delayExecItem3.EventOnExce, (Action)(() =>
			{
				m_playerCtrl.StopTeleportEffect();
				m_tempPlayerCtrl.StopTeleportEffect();
				m_tempPlayerCtrl.SetActiveSafely(_1: false);
				if (_1 != null)
				{
					_1();
				}
			}));
			m_delayActionList.Add(delayExecItem3);
		}, null, -1f, 0.3f);
		MoveMap(yunShanMapItemUIController.RectTransform.anchoredPosition, yunShanMapItemUIController2.RectTransform.anchoredPosition, _1);
	}

	public void MoveScreenToPointsCenter(int _1, int _1, Action _1)
	{
		YunShanMapItemUIController yunShanMapItemUIController = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController3.AreaId == _1);
		YunShanMapItemUIController yunShanMapItemUIController2 = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController3) => yunShanMapItemUIController3.AreaId == _1);
		if (!(yunShanMapItemUIController == null) && !(yunShanMapItemUIController2 == null))
		{
			RectTransform component = yunShanMapItemUIController.gameObject.GetComponent<RectTransform>();
			RectTransform component2 = yunShanMapItemUIController2.gameObject.GetComponent<RectTransform>();
			if (!(component == null) && !(component2 == null))
			{
				Vector2 vector = (component.anchoredPosition + component2.anchoredPosition) / 2f;
				MoveMap(GetCurScreenCenterAnchoredPos(), vector, _1);
			}
		}
	}

	public void PlayAreaUnlock(int _1, List<int> _1, Action _1 = null)
	{
		m_tempPlayerCtrl.SetActiveSafely(_1: false);
		m_buttonGroupStateCtrl.SetToUIStateExtra("Disappear");
		int num = _1.IndexOf(_1);
		int preAreaId = (_1.IsIndexValid(num - 1) ? _1.get_Item(num - 1) : _1);
		YunShanMapItemUIController curProcessAreaItem = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController2) => yunShanMapItemUIController2.AreaId == _1);
		YunShanMapItemUIController yunShanMapItemUIController = m_storyAreaItemList.Find((YunShanMapItemUIController yunShanMapItemUIController2) => yunShanMapItemUIController2.AreaId == preAreaId);
		if (curProcessAreaItem == null || yunShanMapItemUIController == null)
		{
			return;
		}
		RectTransform curAreaRect = curProcessAreaItem.gameObject.GetComponent<RectTransform>();
		RectTransform preAreaRect = yunShanMapItemUIController.gameObject.GetComponent<RectTransform>();
		if (curAreaRect == null || preAreaRect == null)
		{
			return;
		}
		Vector2 targetPos = (curAreaRect.anchoredPosition + preAreaRect.anchoredPosition) / 2f;
		string moveStateName = $"{num.ToString()}to{(num + 1).ToString()}";
		Action action = () =>
		{
			m_moveLineStateCtrl.SetToUIStateExtra($"Line{moveStateName}");
			string playerMotionState = GetPlayerMotionState(curProcessAreaItem.gameObject, GetContentLeftToPointLength(preAreaRect.anchoredPosition), GetContentLeftToPointLength(curAreaRect.anchoredPosition));
			m_playerCtrl.PlayMoveAni(playerMotionState, moveStateName, delegate
			{
				MoveMap(targetPos, curAreaRect.anchoredPosition, null, () =>
				{
					UpdateAreaSelectedState(_1);
					m_buttonGroupStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, delegate
					{
						if (_1 != null)
						{
							_1();
						}
					});
				});
			});
		};
		Vector2 curScreenCenterAnchoredPos = GetCurScreenCenterAnchoredPos();
		if (Math.Abs(curScreenCenterAnchoredPos.x - targetPos.x) < 0.01f)
		{
			action();
		}
		else
		{
			MoveMap(curScreenCenterAnchoredPos, targetPos, null, action);
		}
	}

	public void RefreshLianYaoBtnUI()
	{
		bool flag = LianYaoHelper.IsLianYaoOpen();
		CommonUIStateController component = m_lianYaoButton.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			component.SetToUIStateExtra(flag ? "Normal" : "lock");
		}
	}

	private void MoveMap(Vector3 _1, Vector3 _1, Action _1 = null, Action _1 = null, float _1 = -1f, float _1 = 0f)
	{
		float value = SwitchPosToContentX(_1);
		float value2 = SwitchPosToContentX(_1);
		MoveCmdItem moveCmdItem = new MoveCmdItem();
		moveCmdItem.EventOnMoveEnd += _1;
		moveCmdItem.EventOnCmdEnd += _1;
		moveCmdItem.m_startX = Mathf.Clamp(value, MapContentEndPos, MapContentStartPos);
		moveCmdItem.m_endX = Mathf.Clamp(value2, MapContentEndPos, MapContentStartPos);
		if (Math.Abs(moveCmdItem.m_startX - moveCmdItem.m_endX) < 0.0001f)
		{
			_1 = 0.0001f;
		}
		else if (_1 < 0f)
		{
			_1 = Mathf.Max(0.25f, Mathf.Abs(moveCmdItem.m_startX - moveCmdItem.m_endX) / MapContentRect.rect.width * MoveTotalTime);
		}
		moveCmdItem.m_moveTime = _1;
		moveCmdItem.m_totalTime = _1 + _1;
		m_moveCmdItems.Enqueue(moveCmdItem);
	}

	private void UpdateAreaSelectedState(int _1)
	{
		foreach (YunShanMapItemUIController areaItem in m_areaItemList)
		{
			areaItem.UpdateItem(_1);
		}
	}

	private float SwitchPosToContentX(Vector3 _1)
	{
		return MapViewportWidth / 2f - (_1.x + MapContentRect.rect.width / 2f);
	}

	private float GetContentLeftToPointLength(Vector3 _1)
	{
		return -1f * (MapContentRect.rect.width / 2f + _1.x);
	}

	private Vector2 GetCurScreenCenterAnchoredPos()
	{
		Vector2 zero = Vector2.zero;
		zero.x = MapViewportWidth / 2f - MapContentRect.anchoredPosition.x - MapContentRect.rect.width / 2f;
		return zero;
	}

	private string GetPlayerMotionState(GameObject _1, float _1, float _1)
	{
		YunShanBigMapAreaPointParam component = _1.GetComponent<YunShanBigMapAreaPointParam>();
		if (component != null)
		{
			return component.UnlockMoveType switch
			{
				YunShanBigMapAreaPointParam.MoveType.Run => "Run", 
				YunShanBigMapAreaPointParam.MoveType.LuoTuo => "Camel", 
				YunShanBigMapAreaPointParam.MoveType.Ship => "Ship", 
				_ => "Run", 
			};
		}
		return "Run";
	}

	public void Tick()
	{
		m_clockTimer += Time.deltaTime;
		if (m_curCmd == null && m_moveCmdItems.Count > 0)
		{
			m_curCmd = m_moveCmdItems.Dequeue();
			m_curCmd.m_totalTime = ((m_curCmd.m_totalTime > m_curCmd.m_moveTime) ? m_curCmd.m_totalTime : m_curCmd.m_moveTime);
			m_curCmd.m_startX = Mathf.Clamp(m_curCmd.m_startX, MapContentEndPos, MapContentStartPos);
			m_curCmd.m_endX = Mathf.Clamp(m_curCmd.m_endX, MapContentEndPos, MapContentStartPos);
			m_curCmd.m_time = 0.0001f;
		}
		if (m_curCmd != null)
		{
			m_curCmd.m_time += Time.deltaTime;
			float time = Mathf.Min(1f, m_curCmd.m_time / m_curCmd.m_moveTime);
			float num = MoveCurve.Evaluate(time);
			float x = Mathf.Lerp(m_curCmd.m_startX, m_curCmd.m_endX, num);
			Vector2 anchoredPosition = MapContentRect.anchoredPosition;
			anchoredPosition.x = x;
			MapContentRect.anchoredPosition = anchoredPosition;
			if (num >= 1f)
			{
				m_curCmd.InvokeOnMoveEnd();
			}
			if (m_curCmd.m_time >= m_curCmd.m_totalTime)
			{
				m_curCmd.InvokeOnCmdEnd();
				m_curCmd = null;
			}
		}
		if (m_delayActionList.Count > 0)
		{
			foreach (DelayExecItem item in new List<DelayExecItem>(m_delayActionList))
			{
				item.m_delayTime -= Time.deltaTime;
				if (item.m_delayTime <= 0.001f)
				{
					Action eventOnExce = item.EventOnExce;
					if (eventOnExce != null)
					{
						eventOnExce();
						item.EventOnExce = null;
					}
					m_delayActionList.Remove(item);
				}
			}
		}
		if (MapContentRect != null)
		{
			Vector2 anchoredPosition2 = MapContentRect.anchoredPosition;
			anchoredPosition2.x = Mathf.Clamp(anchoredPosition2.x, MapContentEndPos, MapContentStartPos);
			MapContentRect.anchoredPosition = anchoredPosition2;
		}
		if (m_clockTimer > 0.1f)
		{
			m_clockTimer = 0.001f;
			UpdateArrow();
		}
		m_guideTimer -= Time.deltaTime;
		if (m_guideTimer < 0.001f)
		{
			SetGuideObj(_1: true);
		}
	}

	private void UpdateArrow()
	{
		if (MapContentRect == null)
		{
			return;
		}
		YunShanMapStoryItemUIController yunShanMapStoryItemUIController = null;
		foreach (YunShanMapItemUIController storyAreaItem in m_storyAreaItemList)
		{
			YunShanMapStoryItemUIController yunShanMapStoryItemUIController2 = storyAreaItem as YunShanMapStoryItemUIController;
			if (yunShanMapStoryItemUIController2 != null && yunShanMapStoryItemUIController2.IsNewUnlock)
			{
				yunShanMapStoryItemUIController = yunShanMapStoryItemUIController2;
				break;
			}
		}
		if (yunShanMapStoryItemUIController != null)
		{
			float contentLeftToPointLength = GetContentLeftToPointLength(yunShanMapStoryItemUIController.RectTransform.anchoredPosition);
			if (contentLeftToPointLength > MapContentRect.anchoredPosition.x)
			{
				m_leftButtonStateCtrl.SetActiveSafely(_1: true);
				m_leftButtonStateCtrl.SetToUIStateExtra("Highlight", false, false);
				m_rightButtonStateCtrl.SetActiveSafely(_1: false);
				return;
			}
			if (contentLeftToPointLength < MapContentRect.anchoredPosition.x - MapViewportWidth)
			{
				m_rightButtonStateCtrl.SetActiveSafely(_1: true);
				m_rightButtonStateCtrl.SetToUIStateExtra("Highlight", false, false);
				m_leftButtonStateCtrl.SetActiveSafely(_1: false);
				return;
			}
		}
		if (MapContentRect.anchoredPosition.x > m_rightestAreaX + MapViewportWidth)
		{
			m_rightButtonStateCtrl.SetActiveSafely(_1: true);
			m_rightButtonStateCtrl.SetToUIStateExtra("Normal", false, false);
			m_leftButtonStateCtrl.SetActiveSafely(_1: false);
		}
		else if (MapContentRect.anchoredPosition.x < m_leftestAreaX)
		{
			m_leftButtonStateCtrl.SetActiveSafely(_1: true);
			m_leftButtonStateCtrl.SetToUIStateExtra("Normal", false, false);
			m_rightButtonStateCtrl.SetActiveSafely(_1: false);
		}
		else
		{
			m_rightButtonStateCtrl.SetActiveSafely(_1: false);
			m_leftButtonStateCtrl.SetActiveSafely(_1: false);
		}
	}

	private void OnAreaItemClick(YunShanMapItemUIController _1)
	{
		if (EventOnAreaItemClick != null)
		{
			EventOnAreaItemClick(_1);
		}
	}

	private void OnRewardButtonClick(int _1)
	{
		if (EventOnRewardButtonClick != null)
		{
			EventOnRewardButtonClick(_1);
		}
	}
}

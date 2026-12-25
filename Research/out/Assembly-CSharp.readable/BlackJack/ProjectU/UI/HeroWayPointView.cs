using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace BlackJack.ProjectU.UI;

public class HeroWayPointView : UIControllerBase
{
	[SerializeField]
	public TravelPathMoveable m_moveable;

	[SerializeField]
	private CanvasGroup m_canvasGroup;

	[SerializeField]
	private GameObject m_carriageSpine;

	[SerializeField]
	private SkeletonGraphic m_carriageSG;

	private bool m_running;

	private int m_cityId;

	private Dictionary<HomeTravelEventPoolType, TravelStageVO> m_stageDic = new Dictionary<HomeTravelEventPoolType, TravelStageVO>();

	private DateTime m_finalEndDt;

	private HomeTravelEventPoolType m_curStage;

	private double m_stageDuration;

	private double m_stageDurationAt;

	private DateTime m_curDt;

	private float m_timer;

	private float m_timerInterval = 0.05f;

	[AutoBind("./Collider", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./HeropGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgHeroHead;

	[AutoBind("./TimeGorup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRes;

	[AutoBind("./TimeGorup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimer;

	[AutoBind("./CarriageDummy", AutoBindAttribute.InitState.Active, false)]
	public GameObject m_carriageDummy;

	private bool IsForward => m_curStage != HomeTravelEventPoolType.HomeTravelEventPoolType_End;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private static void Log(string p1)
	{
		Debug.Log("[HeroWayPointView] " + p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	private void InitViews()
	{
		m_running = false;
		m_moveable = gameObject.GetOrAddComponent<TravelPathMoveable>();
		m_canvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
		m_canvasGroup.blocksRaycasts = false;
		m_canvasGroup.SetAlpha(0f);
		m_txtTimer.text = string.Empty;
		m_txtTimer.verticalOverflow = VerticalWrapMode.Overflow;
		m_txtTimer.horizontalOverflow = HorizontalWrapMode.Overflow;
		m_imgHeroHead.sprite = null;
		m_imgRes.sprite = null;
		Transform transform = m_carriageDummy.transform.Find("CarriageSpine");
		if (transform != null)
		{
			m_carriageSpine = transform.gameObject;
		}
		else
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_homeTravelCarriageSpine);
			m_carriageSpine = GameObjectInstanteUtil.Instantiate(asset, m_carriageDummy.transform);
			m_carriageSpine.name = "CarriageSpine";
		}
		m_carriageSG = m_carriageSpine.GetComponent<SkeletonGraphic>();
		m_carriageSG.raycastTarget = false;
		m_carriageSG.startingAnimation = "side";
	}

	public void SetClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btn", p1);
	}

	public void Show(int p1, UILineRenderer p2, Dictionary<HomeTravelEventPoolType, TravelStageVO> p3, DateTime p4, DateTime p5)
	{
		m_cityId = p1;
		m_stageDic = p3;
		m_finalEndDt = p5;
		m_curDt = p4;
		GetCurrentStage(out m_curStage, out m_stageDuration, out m_stageDurationAt);
		if (m_curStage == HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			Log($"{gameObject.name}: stage HomeTravelEventPoolType_None");
			Hide();
			return;
		}
		m_moveable.Play(new TravelPathMoveableData(p2, (float)m_stageDuration, (float)m_stageDurationAt, IsForward), ShowInternal);
		Log($"{gameObject.name}: stage {m_curStage}, {m_moveable.DurationStartAt}s / {m_moveable.Duration}s");
	}

	private void ShowInternal()
	{
		gameObject.SetActiveSafely(p2: true);
		m_canvasGroup.SetAlpha(1f);
		m_btn.interactable = true;
		m_canvasGroup.blocksRaycasts = true;
		UpdateViews();
		RefreshCarriageView();
		m_running = true;
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(p2: true);
		m_canvasGroup.SetAlpha(0f);
		SetClickListener(null);
		m_btn.interactable = false;
		m_canvasGroup.blocksRaycasts = false;
		m_carriageSpine.SetActiveSafely(p2: false);
		m_moveable.Stop();
		m_running = false;
	}

	public double GetAllStageDuration()
	{
		double num = 0.0;
		foreach (TravelStageVO value in m_stageDic.Values)
		{
			double duration = value.GetDuration();
			num += duration;
		}
		return num;
	}

	public void GetCurrentStage(out HomeTravelEventPoolType p1, out double p2, out double p3)
	{
		DateTime dateTime = m_curDt;
		if (dateTime < m_stageDic.get_Item(HomeTravelEventPoolType.HomeTravelEventPoolType_Start).StartDt)
		{
			dateTime = m_stageDic.get_Item(HomeTravelEventPoolType.HomeTravelEventPoolType_Start).StartDt;
		}
		if (dateTime > m_finalEndDt)
		{
			dateTime = m_finalEndDt;
		}
		p1 = HomeTravelEventPoolType.HomeTravelEventPoolType_None;
		p2 = 0.0;
		p3 = 0.0;
		for (int i = 1; i <= 4; i++)
		{
			HomeTravelEventPoolType homeTravelEventPoolType = (HomeTravelEventPoolType)i;
			TravelStageVO travelStageVO = m_stageDic.get_Item(homeTravelEventPoolType);
			if (m_stageDic.ContainsKey(homeTravelEventPoolType) && dateTime >= travelStageVO.StartDt && dateTime < travelStageVO.EndDt)
			{
				p1 = homeTravelEventPoolType;
				p2 = travelStageVO.GetDuration();
				if (homeTravelEventPoolType == HomeTravelEventPoolType.HomeTravelEventPoolType_Arrive || homeTravelEventPoolType == HomeTravelEventPoolType.HomeTravelEventPoolType_Play)
				{
					p3 = p2;
				}
				else
				{
					p3 = (dateTime - travelStageVO.StartDt).TotalSeconds;
				}
				if (p3 < 0.0)
				{
					p3 = 0.0;
				}
				if (p3 > p2)
				{
					p3 = p2;
				}
				break;
			}
		}
	}

	public HomeTravelEventPoolType GetCurrentStage()
	{
		GetCurrentStage(out var p, out var _, out var _);
		return p;
	}

	public void Update()
	{
		try
		{
			if (m_running)
			{
				m_curDt = m_curDt.AddSeconds(Time.unscaledDeltaTime);
				m_timer += Time.unscaledDeltaTime;
				if (m_timer >= m_timerInterval)
				{
					m_timer = 0f;
					UpdateViews();
					CheckCurrentStage();
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	public void CheckCurrentStage()
	{
		HomeTravelEventPoolType curStage = m_curStage;
		if (GetCurrentStage() != curStage && curStage != HomeTravelEventPoolType.HomeTravelEventPoolType_End)
		{
			Show(m_cityId, m_moveable.Path, m_stageDic, m_curDt, m_finalEndDt);
		}
	}

	public void RefreshCarriageView()
	{
		TravelPathDirection pathDirection = m_moveable.GetPathDirection(IsForward);
		if (pathDirection == TravelPathDirection.None)
		{
			m_carriageSpine.SetActiveSafely(p2: false);
			return;
		}
		m_carriageSpine.SetActiveSafely(p2: true);
		m_carriageSpine.transform.SetLocalScaleX((pathDirection != TravelPathDirection.LeftToRight) ? 1 : (-1));
		string carriageSpineAnimNameByPathDirection = TravelUIUtility.GetCarriageSpineAnimNameByPathDirection(pathDirection);
		m_carriageSG.AnimationState.SetAnimation(0, carriageSpineAnimNameByPathDirection, loop: true);
	}

	public void UpdateViews()
	{
		double totalSeconds = (m_finalEndDt - m_curDt).TotalSeconds;
		if (totalSeconds >= -1.0)
		{
			m_txtTimer.text = TravelUIUtility.GetFormatTravelTime(totalSeconds);
		}
		else
		{
			m_txtTimer.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc10);
		}
	}
}

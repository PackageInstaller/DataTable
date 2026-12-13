using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBuildingBubbleItemUIController : UIControllerBase
{
	private float m_tick;

	private const float m_interval = 0.5f;

	private RectTransform m_parentTransform;

	public HomeBuildingType m_buildingType;

	public GameObject m_bindObj;

	public HomeBuildingBubbleInfo m_bubleInfo;

	public float m_lerptimer;

	public Vector3 m_lastposition;

	private int m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./PointBubble", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_pointBubble;

	[AutoBind("./PointBubble/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./PointBubble/Text_Time", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text_Time;

	[AutoBind("./TimeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_timeButton;

	[AutoBind("./TimeButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_goOnImage;

	[AutoBind("./TimeButton/Progress_Bg/Progress", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_progress;

	[AutoBind("./HarvestButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_harvestButton;

	[AutoBind("./HarvestButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_completeImage;

	[AutoBind("./FertilizeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_fertilizeButton;

	[AutoBind("./FertilizeButton/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineDummy;

	public bool IsShow { get; private set; }

	public void ShowView(HomeBuildingType _1, GameObject _1)
	{
		m_buildingType = _1;
		m_bindObj = _1;
		m_id = 0;
		ShowInternal();
	}

	public void Tick(float _1, Camera _1)
	{
		UpdateItemPos(_1, _1);
		if (m_bubleInfo.m_status != HomeBubbleStatus.LevelUp)
		{
			return;
		}
		if (GameStaticVar.playerContext.GetCurrServerTime() >= m_bubleInfo.m_endTime)
		{
			ShowInternal();
			return;
		}
		ShowPercent();
		if (m_bubleInfo.m_buildingType == HomeBuildingType.HomeBuildingType_Plant)
		{
			m_tick += _1;
			if (m_tick > 0.5f)
			{
				m_tick = 0f;
				m_bubleInfo = HomeUtility.GetHomeBubbleByType(m_buildingType);
			}
		}
	}

	public void UpdateItemPos(float _1, Camera _1)
	{
		if (_1 == null || !IsShow)
		{
			return;
		}
		Vector3 vector = m_bindObj.transform.position + new Vector3(0f, 1.2f, 0f);
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(m_buildingType);
		if (homeBuilding != null)
		{
			HomeBuildingState state = homeBuilding.GetState(GameStaticVar.playerContext.GetCurrServerTime());
			if (state == HomeBuildingState.InLevelUp || state == HomeBuildingState.LevelUpTimeEnd)
			{
				vector += new Vector3(0f, 0.2f, 0f);
			}
		}
		Vector3 lastposition;
		if (_1 != 0f)
		{
			float num = 0.02f;
			float num2 = 0.001f;
			if (m_lerptimer > 0f)
			{
				float sqrMagnitude = (m_lastposition - vector).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					if (sqrMagnitude > num)
					{
						m_lerptimer = 0.2f;
					}
					lastposition = Vector3.Lerp(m_lastposition, vector, 0.2f);
					m_lerptimer -= _1;
				}
				else
				{
					m_lerptimer = 0f;
					lastposition = vector;
				}
			}
			else
			{
				lastposition = m_lastposition;
				Vector3 vector2 = m_lastposition - vector;
				vector2.x = (vector2.z = 0f);
				if (vector2.sqrMagnitude > num)
				{
					m_lerptimer = 0.2f;
				}
			}
		}
		else
		{
			lastposition = vector;
		}
		m_lastposition = lastposition;
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (!(componentInParent == null))
		{
			if (m_parentTransform == null)
			{
				m_parentTransform = gameObject.transform.parent.transform as RectTransform;
			}
			Vector3 vector3 = _1.WorldToScreenPoint(vector);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector3, componentInParent, out var localPoint);
			localPoint += new Vector2(0f, 100f);
			SetAnchorPos(localPoint);
		}
	}

	private void SetAnchorPos(Vector3 _1)
	{
		(gameObject.transform as RectTransform).anchoredPosition = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_timeButton.onClick.AddListener(OnPointBubble);
		m_pointBubble.onClick.AddListener(OnPointBubble);
		m_harvestButton.onClick.AddListener(OnPointBubble);
		m_fertilizeButton.onClick.AddListener(OnPointBubble);
	}

	private void OnPointBubble()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_Click, m_buildingType);
	}

	private void ShowInternal()
	{
		IsShow = false;
		m_bubleInfo = HomeUtility.GetHomeBubbleByType(m_buildingType);
		if (m_bubleInfo.m_status == HomeBubbleStatus.None)
		{
			Debug.LogWarning("in HomeBuildingBubbleItemUIController, info is null or info.state is None ");
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		IsShow = true;
		string goOnBuildingSingImageByType = HomeUtility.GetGoOnBuildingSingImageByType(m_buildingType, m_bubleInfo);
		string text = string.Empty;
		if (m_bubleInfo.m_status == HomeBubbleStatus.CanUp)
		{
			text = "Point";
			if (!string.IsNullOrEmpty(goOnBuildingSingImageByType))
			{
				m_imageIcon.sprite = AssetUtility.GetSprite(goOnBuildingSingImageByType);
			}
		}
		else if (m_bubleInfo.m_status == HomeBubbleStatus.LevelUp)
		{
			text = "Time";
			if (!string.IsNullOrEmpty(goOnBuildingSingImageByType))
			{
				m_goOnImage.sprite = AssetUtility.GetSprite(goOnBuildingSingImageByType);
			}
			ShowPercent();
		}
		else if (m_bubleInfo.m_status == HomeBubbleStatus.Completed)
		{
			text = "Harvest";
			if (!string.IsNullOrEmpty(goOnBuildingSingImageByType))
			{
				m_completeImage.sprite = AssetUtility.GetSprite(goOnBuildingSingImageByType);
			}
		}
		else if (m_bubleInfo.m_status == HomeBubbleStatus.InSeedEvent)
		{
			text = "FertilizeButton";
			CommonUIStateController component = m_fertilizeButton.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra("Show");
			}
			if (m_id != m_bubleInfo.m_id)
			{
				HomeUtility.SetSeedEventSpine(m_bubleInfo.m_id, m_spineDummy.transform);
			}
			m_id = m_bubleInfo.m_id;
		}
		m_panelState.SetToUIStateExtra(text);
	}

	private void ShowPercent()
	{
		TimeSpan timeSpan = m_bubleInfo.m_endTime - GameStaticVar.playerContext.GetCurrServerTime();
		float num = (float)((timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero).TotalSeconds / m_bubleInfo.m_totalTime;
		m_progress.fillAmount = 1f - num;
	}
}

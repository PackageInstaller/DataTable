using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBubbleTipItemUIController : UIControllerBase
{
	private float m_tick;

	private const float m_interval = 0.5f;

	private int m_id;

	private Vector3 m_pos = Vector3.zero;

	private BindPosDirEnum m_posDir;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	public HomeBuildingType m_buildingType;

	public GameObject m_bindObj;

	public HomeBuildingBubbleInfo m_bubleInfo;

	private float m_halfWidth;

	private float m_halfHeight;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBubble/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	[AutoBind("./BlackBubble/Text_Time", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_text_Time;

	[AutoBind("./WhiteButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./BlackBubble", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_blackCtrl;

	[AutoBind("./WhiteButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_whiteCtrl;

	[AutoBind("./BlackBubble", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBubble;

	[AutoBind("./WhiteButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_whiteButton;

	[AutoBind("./FertilizeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_fertilizeButton;

	[AutoBind("./FertilizeButton/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_spineDummy;

	public HomeMainUITask MainUITask { get; private set; }

	public bool IsShow { get; private set; }

	public void ShowView(HomeBuildingType _1, GameObject _1, HomeMainUITask _1)
	{
		m_buildingType = _1;
		m_bindObj = _1;
		MainUITask = _1;
		m_id = 0;
		RectTransform rectTransform = gameObject.transform.parent.transform as RectTransform;
		m_halfWidth = rectTransform.rect.width / 2f - GetRectSize().width / 2f;
		m_halfHeight = rectTransform.rect.height / 2f - GetRectSize().height * 0.4f;
		m_bubleInfo = HomeUtility.GetHomeBubbleByType(m_buildingType);
		ShowInternal();
	}

	private Rect GetRectSize()
	{
		return (gameObject.transform as RectTransform).rect;
	}

	public void Tick(float _1, Camera _1)
	{
		if (m_bubleInfo.m_status == HomeBubbleStatus.LevelUp)
		{
			if (GameStaticVar.playerContext.GetCurrServerTime() >= m_bubleInfo.m_endTime)
			{
				m_bubleInfo = HomeUtility.GetHomeBubbleByType(m_buildingType);
			}
			else if (m_bubleInfo.m_buildingType == HomeBuildingType.HomeBuildingType_Plant)
			{
				m_tick += _1;
				if (m_tick > 0.5f)
				{
					m_tick = 0f;
					m_bubleInfo = HomeUtility.GetHomeBubbleByType(m_buildingType);
				}
			}
		}
		CheckBubblePos(_1);
		if (IsShow)
		{
			SetAnchorPos(m_pos);
			UpdateStatus();
		}
		else
		{
			m_id = 0;
			gameObject.SetActiveSafely(_1: false);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBubble.onClick.AddListener(OnBubbleClick);
		m_whiteButton.onClick.AddListener(OnBubbleClick);
		m_fertilizeButton.onClick.AddListener(OnBubbleClick);
	}

	private void SetAnchorPos(Vector3 _1)
	{
		(gameObject.transform as RectTransform).anchoredPosition = _1;
	}

	private void ShowInternal()
	{
		string goOnBuildingSingImageByType = HomeUtility.GetGoOnBuildingSingImageByType(m_buildingType, m_bubleInfo);
		if (!string.IsNullOrEmpty(goOnBuildingSingImageByType))
		{
			m_imageIcon.sprite = AssetUtility.GetSprite(goOnBuildingSingImageByType);
		}
		if (!string.IsNullOrEmpty(goOnBuildingSingImageByType))
		{
			m_image.sprite = AssetUtility.GetSprite(goOnBuildingSingImageByType);
		}
		UpdateStatus();
	}

	private void UpdateStatus()
	{
		if (!IsShow)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		if (m_bubleInfo.m_status == HomeBubbleStatus.Completed)
		{
			m_stateCtrl.SetToUIStateExtra("White", false, false);
			UpdateUICtrl(m_whiteCtrl, m_posDir);
		}
		else if (m_bubleInfo.m_status == HomeBubbleStatus.InSeedEvent)
		{
			m_stateCtrl.SetToUIStateExtra("FertilizeButton", false, false);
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
		else
		{
			m_stateCtrl.SetToUIStateExtra("Black", false, false);
			UpdateUICtrl(m_blackCtrl, m_posDir);
		}
	}

	private void UpdateUICtrl(CommonUIStateController _1, BindPosDirEnum _1)
	{
		switch (_1)
		{
		case BindPosDirEnum.up:
			_1.SetToUIStateExtra("Up", false, false);
			break;
		case BindPosDirEnum.down:
			_1.SetToUIStateExtra("Down", false, false);
			break;
		case BindPosDirEnum.left:
			_1.SetToUIStateExtra("Left", false, false);
			break;
		case BindPosDirEnum.right:
			_1.SetToUIStateExtra("Right", false, false);
			break;
		}
	}

	private void CheckBubblePos(Camera _1)
	{
		IsShow = false;
		m_pos = Vector3.zero;
		if (m_bubleInfo.m_status == HomeBubbleStatus.None)
		{
			return;
		}
		Vector2 _2 = Vector2.zero;
		bool bindPos = GetBindPos(_1, ref _2);
		Vector2 vector = _2 - new Vector2(0f, 100f);
		if (bindPos || (!((double)Mathf.Abs(vector.x) > (double)m_halfWidth + (double)GetRectSize().width * 0.2) && (!(vector.y > 0f) || !(vector.y > m_halfHeight)) && (!(vector.y < 0f) || !(Mathf.Abs(vector.y) > m_halfHeight + GetRectSize().height))))
		{
			return;
		}
		IsShow = true;
		float num = ((Mathf.Abs(vector.x) > m_halfWidth) ? m_halfWidth : Mathf.Abs(vector.x));
		num = ((vector.x > 0f) ? num : (0f - num));
		float num2 = ((Mathf.Abs(vector.y) > m_halfHeight) ? m_halfHeight : Mathf.Abs(vector.y));
		num2 = ((vector.y > 0f) ? num2 : (0f - num2));
		m_pos = new Vector3(num, num2, 0f);
		if (vector.y > m_halfHeight || vector.y < 0f - m_halfHeight)
		{
			if (vector.y < 0f)
			{
				m_posDir = BindPosDirEnum.down;
			}
			else
			{
				m_posDir = BindPosDirEnum.up;
			}
		}
		else if (vector.x < 0f)
		{
			m_posDir = BindPosDirEnum.left;
		}
		else
		{
			m_posDir = BindPosDirEnum.right;
		}
	}

	public bool GetBindPos(Camera _1, ref Vector2 _1)
	{
		if (m_bindObj == null)
		{
			return false;
		}
		Vector3 vector = m_bindObj.gameObject.transform.position + new Vector3(0f, 1.2f, 0f);
		Vector3 vector2 = _1.WorldToScreenPoint(vector);
		if (m_parentTransform == null)
		{
			m_parentTransform = gameObject.transform.parent.transform as RectTransform;
		}
		if (m_canvasCamera == null)
		{
			m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		}
		bool flag = RectTransformUtility.RectangleContainsScreenPoint(m_parentTransform, vector2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, vector2, m_canvasCamera, out var localPoint);
		_1 = localPoint;
		if (!flag)
		{
			HomeMainUITask mainUITask = MainUITask;
			if (mainUITask == null)
			{
				Debug.LogWarning("in uitask ,mainTask is error !");
				return false;
			}
			Vector3 vector3 = mainUITask.HomeSceneController.mCameraCtrl.GetPosition() + new Vector3(0f, 1f, 0f);
			Vector3 vector4 = vector - vector3;
			if (m_buildingType != HomeBuildingType.HomeBuildingType_Travel)
			{
				if (vector4.z < -9f && _1.y > m_halfHeight)
				{
					_1.y = 0f - m_halfHeight;
				}
				if (vector4.z > 10f && _1.y < 0f - m_halfHeight)
				{
					_1.y = m_halfHeight;
				}
			}
		}
		return flag;
	}

	private void OnBubbleClick()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_BubbleTipClick, m_buildingType);
	}
}

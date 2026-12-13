using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBuildingUpgradeItemUIController : UIControllerBase
{
	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	public HomeBuildingType m_buildingType;

	public GameObject m_bindObj;

	public HomeBuilding m_homeBuilding;

	private float m_halfWidth;

	private float m_halfHeight;

	private Vector3 m_pos = Vector3.zero;

	private BindPosDirEnum m_posDir;

	private bool m_isMatchCondition;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageIcon;

	public HomeMainUITask MainUITask { get; private set; }

	public bool IsShow { get; private set; }

	public void ShowView(HomeBuildingType _1, GameObject _1, HomeMainUITask _1)
	{
		m_buildingType = _1;
		m_bindObj = _1;
		MainUITask = _1;
		m_homeBuilding = GameStaticVar.gamePlayer._0024HVD<HomeBuilding>(_1);
		RectTransform rectTransform = gameObject.transform.parent.transform as RectTransform;
		m_halfWidth = rectTransform.rect.width / 2f - (gameObject.transform as RectTransform).rect.width / 2f;
		m_halfHeight = rectTransform.rect.height / 2f - (gameObject.transform as RectTransform).rect.height * 0.4f;
		ShowInternal();
	}

	public void Tick(float _1, Camera _1)
	{
		UpdateStatus(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBubbleClick);
	}

	private void ShowInternal()
	{
		m_isMatchCondition = HomeUtility.CanFirstUpgrade(m_homeBuilding);
		string text = ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault);
		m_imageIcon.sprite = AssetUtility.GetSprite(text);
		UpdateStatus(MainUITask.HomeSceneController.CampCamera);
	}

	private void CheckBubblePos(Camera _1)
	{
		IsShow = false;
		m_pos = Vector3.zero;
		if (!m_isMatchCondition)
		{
			return;
		}
		Vector2 _2 = Vector2.zero;
		bool bindPos = GetBindPos(_1, ref _2);
		Vector2 vector = _2 - new Vector2(0f, 100f);
		if (bindPos || (!(Mathf.Abs(vector.x) > m_halfWidth) && !(Mathf.Abs(vector.y) > m_halfHeight)))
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

	private void UpdateStatus(Camera _1)
	{
		CheckBubblePos(_1);
		if (IsShow)
		{
			gameObject.SetActiveSafely(_1: true);
			SetAnchorPos(m_pos);
			UpdateUICtrl(m_uiCtrl, m_posDir);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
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
			if (vector4.z < -9f && _1.y > m_halfHeight)
			{
				_1.y = 0f - m_halfHeight;
			}
			if (vector4.z > 10f && _1.y < 0f - m_halfHeight)
			{
				_1.y = m_halfHeight;
			}
		}
		return flag;
	}

	private void SetAnchorPos(Vector3 _1)
	{
		(gameObject.transform as RectTransform).anchoredPosition = _1;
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

	private void OnBubbleClick()
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_BubbleTipClick, m_buildingType);
	}
}

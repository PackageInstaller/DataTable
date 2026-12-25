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

	public void ShowView(HomeBuildingType p1, GameObject p2, HomeMainUITask p3)
	{
		m_buildingType = p1;
		m_bindObj = p2;
		MainUITask = p3;
		m_homeBuilding = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(p1);
		RectTransform rectTransform = gameObject.transform.parent.transform as RectTransform;
		m_halfWidth = rectTransform.rect.width / 2f - (gameObject.transform as RectTransform).rect.width / 2f;
		m_halfHeight = rectTransform.rect.height / 2f - (gameObject.transform as RectTransform).rect.height * 0.4f;
		ShowInternal();
	}

	public void Tick(float p1, Camera p2)
	{
		UpdateStatus(p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBubbleClick);
	}

	private void ShowInternal()
	{
		m_isMatchCondition = HomeUtility.CanFirstUpgrade(m_homeBuilding);
		string p = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault);
		m_imageIcon.sprite = AssetUtility.GetSprite(p);
		UpdateStatus(MainUITask.HomeSceneController.CampCamera);
	}

	private void CheckBubblePos(Camera p1)
	{
		IsShow = false;
		m_pos = Vector3.zero;
		if (!m_isMatchCondition)
		{
			return;
		}
		Vector2 p2 = Vector2.zero;
		bool bindPos = GetBindPos(p1, ref p2);
		Vector2 vector = p2 - new Vector2(0f, 100f);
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

	private void UpdateStatus(Camera p1)
	{
		CheckBubblePos(p1);
		if (IsShow)
		{
			gameObject.SetActiveSafely(p2: true);
			SetAnchorPos(m_pos);
			UpdateUICtrl(m_uiCtrl, m_posDir);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
		}
	}

	public bool GetBindPos(Camera p1, ref Vector2 p2)
	{
		if (m_bindObj == null)
		{
			return false;
		}
		Vector3 vector = m_bindObj.gameObject.transform.position + new Vector3(0f, 1.2f, 0f);
		Vector3 vector2 = p1.WorldToScreenPoint(vector);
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
		p2 = localPoint;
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
			if (vector4.z < -9f && p2.y > m_halfHeight)
			{
				p2.y = 0f - m_halfHeight;
			}
			if (vector4.z > 10f && p2.y < 0f - m_halfHeight)
			{
				p2.y = m_halfHeight;
			}
		}
		return flag;
	}

	private void SetAnchorPos(Vector3 p1)
	{
		(gameObject.transform as RectTransform).anchoredPosition = p1;
	}

	private void UpdateUICtrl(CommonUIStateController p1, BindPosDirEnum p2)
	{
		switch (p2)
		{
		case BindPosDirEnum.up:
			p1.SetToUIStateExtra("Up", p2: false, p3: false);
			break;
		case BindPosDirEnum.down:
			p1.SetToUIStateExtra("Down", p2: false, p3: false);
			break;
		case BindPosDirEnum.left:
			p1.SetToUIStateExtra("Left", p2: false, p3: false);
			break;
		case BindPosDirEnum.right:
			p1.SetToUIStateExtra("Right", p2: false, p3: false);
			break;
		}
	}

	private void OnBubbleClick()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.HomeBuilding_BubbleTipClick, m_buildingType);
	}
}

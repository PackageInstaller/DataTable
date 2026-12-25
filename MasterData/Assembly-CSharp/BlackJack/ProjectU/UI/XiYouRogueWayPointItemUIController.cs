using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueWayPointItemUIController : UIControllerBase
{
	private int m_wayPointGroupId;

	private int m_index;

	private int m_level;

	[AutoBind("./ContentGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reachStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./ContentGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./debug", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_debugGO;

	[AutoBind("./debug/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_debugText;

	public int Level => m_level;

	public event Action<int, int, GameObject> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_wayPointGroupId = p1;
		m_level = p2;
		m_index = p3;
		m_typeStateCtrl.SetToUIStateExtra("Normal");
		ConfigDataXiyouWayPointGroupInfo configDataXiyouWayPointGroupInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointGroupInfo(p1);
		if (configDataXiyouWayPointGroupInfo != null)
		{
			ConfigDataXiyouWayPointTypeInfo configDataXiyouWayPointTypeInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointTypeInfo((int)configDataXiyouWayPointGroupInfo.Type);
			string empty = string.Empty;
			empty = ((configDataXiyouWayPointGroupInfo.Type != XiyouWayPointType.XiyouWayPointType_BossBattle) ? "Normal" : "Boss");
			Sprite sprite = AssetUtility.GetSprite(configDataXiyouWayPointTypeInfo.Icon);
			m_image.sprite = sprite;
			m_image.SetActiveSafely(m_image.sprite != null);
			m_typeStateCtrl.SetToUIStateExtra(empty);
			m_debugGO.SetActiveSafely(GMManager.Instance.IsOpen);
			if (GMManager.Instance.IsOpen)
			{
				m_debugText.text = m_wayPointGroupId.ToString();
			}
		}
	}

	public void RefreshItem(int p1, bool p2, bool p3, bool p4)
	{
		UIStateDesc currentUIState = m_reachStateCtrl.GetCurrentUIState();
		string p5 = "Normal";
		if (!p4 && !p3)
		{
			p5 = "Gray";
		}
		else if (p1 > m_level)
		{
			p5 = ((currentUIState != null && currentUIState.StateName == "Next") ? "NextToComplete" : "Complete");
		}
		else if (p1 == m_level)
		{
			p5 = "Next";
		}
		m_reachStateCtrl.SetToUIStateExtra(p5);
	}

	public void UpdatePos(float p1)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = p1;
			component.anchoredPosition = anchoredPosition;
		}
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_index, m_wayPointGroupId, gameObject);
		}
	}
}

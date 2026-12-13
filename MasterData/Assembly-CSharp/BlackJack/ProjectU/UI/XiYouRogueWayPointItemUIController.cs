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

	public void UpdateItem(int _1, int _1, int _1)
	{
		m_wayPointGroupId = _1;
		m_level = _1;
		m_index = _1;
		m_typeStateCtrl.SetToUIStateExtra("Normal");
		ConfigDataXiyouWayPointGroupInfo configDataXiyouWayPointGroupInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointGroupInfo(_1);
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

	public void RefreshItem(int _1, bool _1, bool _1, bool _1)
	{
		UIStateDesc currentUIState = m_reachStateCtrl.GetCurrentUIState();
		string text = "Normal";
		if (!_1 && !_1)
		{
			text = "Gray";
		}
		else if (_1 > m_level)
		{
			text = ((currentUIState != null && currentUIState.StateName == "Next") ? "NextToComplete" : "Complete");
		}
		else if (_1 == m_level)
		{
			text = "Next";
		}
		m_reachStateCtrl.SetToUIStateExtra(text);
	}

	public void UpdatePos(float _1)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = _1;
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

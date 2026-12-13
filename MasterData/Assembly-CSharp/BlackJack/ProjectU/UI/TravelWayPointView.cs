using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelWayPointView : UIControllerBase
{
	public enum Style
	{
		Normal,
		Activty,
		Gray
	}

	public TravelCityIdScript m_cityIdScript;

	public TravelWayPointViewBillboardSetting m_viewSetting;

	public ConfigDataHomeTravelCityInfo m_cityInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clickArea;

	[AutoBind("./LeftOrRightController", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_locationCtrl;

	[AutoBind("./InfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCityName;

	[AutoBind("./InfoGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./InfoGroup/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMark;

	[AutoBind("./ActivityGroup/ActivityGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtEventName;

	public RectTransform BelongDummyPoint => transform.parent as RectTransform;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cityIdScript = BelongDummyPoint.GetComponent<TravelCityIdScript>();
		if (m_cityIdScript == null)
		{
			Debug.LogError("TravelWayPointView: m_cityIdScript is null!");
		}
		m_viewSetting = BelongDummyPoint.GetComponent<TravelWayPointViewBillboardSetting>();
		if (m_viewSetting == null)
		{
			Debug.LogError("TravelWayPointView: m_billboardSetting is null! " + m_cityIdScript.m_cityId);
		}
		m_cityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(m_cityIdScript.m_cityId);
		SetTextName(m_cityInfo.GetLocName());
	}

	public void SetClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btn", _1);
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		if (_1)
		{
			m_locationCtrl.SetToUIStateExtra(m_viewSetting.m_posType.ToString());
		}
	}

	public void SetTextName(string _1)
	{
		m_txtCityName.SetTextSafely(_1);
	}

	public void SetTextLevel(int _1)
	{
		if (_1 >= 0)
		{
			m_txtLevel.text = UIUtility.GetComplexChineseNumber(_1);
		}
		else
		{
			m_txtLevel.text = string.Empty;
		}
	}

	public void SetStyle(Style _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1.ToString());
	}

	public void SetRedPointActive(bool _1)
	{
		m_redMark.SetActive(_1);
	}
}

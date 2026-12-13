using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanWayPointSelectUIController : UIControllerBase
{
	private Vector3 m_detailInitLocalPos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detail;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goBtn;

	[AutoBind("./Detail/ButtonGroup/EneryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyObj;

	[AutoBind("./Detail/ButtonGroup/EneryGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyTxt;

	[AutoBind("./Detail/TitleGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_eventIcon;

	[AutoBind("./Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventName;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_eventScrollrect;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventDesc;

	public ClimbTowerWayPointInitInfo WaypointInfo { get; private set; }

	private event Action<UIControllerBase> m_eventGoBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.OnClick.AddListener(OnCloseBtnClick);
		m_goBtn.OnClick.AddListener(OnGoBtnClick);
		m_detailInitLocalPos = m_detail.localPosition;
	}

	public void UpdateView(ClimbTowerWayPointInitInfo _1, Vector3 _1, Vector2 _1, Action<UIControllerBase> _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		WaypointInfo = _1;
		Vector3 vector = m_detail.parent.worldToLocalMatrix.MultiplyPoint3x4(_1);
		m_detail.localPosition = new Vector3(vector.x + _1.x, m_detailInitLocalPos.y + _1.y, m_detailInitLocalPos.z);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ((_1 != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1.InitEventId) : null);
		ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ((_1 != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(_1.WayPointId) : null);
		if (configDataClimbTowerEventInfo != null && configDataClimbTowerWayPointInfo != null)
		{
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(configDataClimbTowerEventInfo.HardMysteryShow);
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo3 = (XuanYuanSwordTowerClimbData.Instance.NeedHideEventDesc(_1.InitEventId) ? configDataClimbTowerEventInfo2 : configDataClimbTowerEventInfo);
			m_eventScrollrect.verticalNormalizedPosition = 1f;
			m_energyObj.SetActiveSafely(configDataClimbTowerWayPointInfo.Energy > 0);
			m_energyTxt.text = configDataClimbTowerWayPointInfo.Energy.ToString();
			m_eventIcon.sprite = AssetUtility.GetSprite(configDataClimbTowerEventInfo3.PopIcon);
			m_eventName.text = ConfigDataUtils._0024MGb(configDataClimbTowerEventInfo3.WayPointTitleStrKey);
			m_eventGoBtnClick = _1;
			string text = ConfigDataUtils._0024MGb(configDataClimbTowerEventInfo3.WayPointTextStrKey);
			SetDescText(text, _1, configDataClimbTowerEventInfo);
		}
	}

	private void SetDescText(string _1, ClimbTowerWayPointInitInfo _1, ConfigDataClimbTowerEventInfo _1)
	{
		if (XuanYuanSwordTowerEvents.m_showDebugInfo > 0)
		{
			string text = _1.EventType.ToString();
			text = text.Substring(text.IndexOf("_") + 1);
			string arg = $"<size=26><color=#BD2B2CFF>路点={_1.WayPointId},事件={_1.ID},{text}</color></size>";
			m_eventDesc.text = $"{_1}{Environment.NewLine}{arg}";
		}
		else
		{
			m_eventDesc.text = _1;
		}
	}

	public void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}

	private void OnGoBtnClick()
	{
		if (m_eventGoBtnClick != null)
		{
			m_eventGoBtnClick(this);
		}
	}
}

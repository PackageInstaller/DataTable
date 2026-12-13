using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerWangzuoUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./WhiteImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_whiteImage;

	[AutoBind("./WangzuoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./WangzuoGroup/BubbleImage/Bubble/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bubbleImage;

	public ClimbTowerWayPointInitInfo m_waypointInfo { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_whiteImage.SetParent(transform.parent.parent, worldPositionStays: true);
	}

	public void UpdateWaypointInfo(ClimbTowerWayPointInitInfo _1)
	{
		m_waypointInfo = _1;
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ((m_waypointInfo != null) ? ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1.InitEventId) : null);
		if (configDataClimbTowerEventInfo != null)
		{
			ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(configDataClimbTowerEventInfo.HardMysteryShow);
			m_bubbleImage.sprite = (XuanYuanSwordTowerClimbData.Instance.NeedHideEventDesc(_1.InitEventId) ? AssetUtility.GetSprite(configDataClimbTowerEventInfo2.PopIcon) : AssetUtility.GetSprite(configDataClimbTowerEventInfo.PopIcon));
		}
	}

	public void Hide()
	{
		transform.SetActiveSafely(_1: false);
		m_whiteImage.SetActiveSafely(_1: false);
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OperationalNoticeUIController : UIControllerBase
{
	public ulong m_instanceId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgCloseBtn;

	[AutoBind("./SharePic", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sharePic;

	[AutoBind("./Detail/HideGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hideGroup;

	[AutoBind("./Detail/HideGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./Detail/HideGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareBtnState;

	[AutoBind("./Detail/HideGroup/FirstShareReward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_shareReward;

	[AutoBind("./Detail/PopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_popParent;

	[AutoBind("./Detail/PopGroup/Pop", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_pop;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descText;

	[AutoBind("./Detail/HideGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeText;

	[AutoBind("./Detail/HideGroup/TextLong", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeTextLong;

	[AutoBind("./Detail/HideGroup/TextShort", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeTextShort;

	[AutoBind("./SharePic/Detail/TextShort", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_timeTextShortShare;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(ulong p1, bool p2, bool p3, Action p4 = null)
	{
		m_instanceId = p1;
		if (p2)
		{
			m_stateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				if (p4 != null)
				{
					p4();
				}
			});
		}
		else if (p4 != null)
		{
			p4();
		}
		m_shareReward.SetActiveSafely(OperationalNoticeUtil.NeedShowNoticeReward(p1));
		m_descText.SetActiveSafely(p3);
		LBShareOperationalActivityBase notice = OperationalNoticeUtil.GetNotice(p1);
		string timeStr = OperateActivityUIUtil.GetTimeStr(notice);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
		string text = timeStr;
		if (notice != null)
		{
			DateTime dateTime = notice._0024Gke();
			text = string.Format(format, dateTime.Month, dateTime.Day);
		}
		if (null != m_timeText)
		{
			m_timeText.text = timeStr;
		}
		if (null != m_timeTextLong)
		{
			m_timeTextLong.text = timeStr;
		}
		if (null != m_timeTextShort)
		{
			m_timeTextShort.text = text;
		}
		if (null != m_timeTextShortShare)
		{
			m_timeTextShortShare.text = text;
		}
	}

	public void OnShareCaptureStart()
	{
		m_sharePic.SetActiveSafely(p2: true);
	}

	public void OnShareCaptureEnd()
	{
		m_sharePic.SetActiveSafely(p2: false);
	}

	public void ScaleLarge()
	{
		Vector3[] array = new Vector3[4];
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		float num3 = float.MinValue;
		float num4 = float.MinValue;
		m_pop.GetWorldCorners(array);
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		Vector3[] array2 = array;
		foreach (Vector3 worldPoint in array2)
		{
			Vector2 vector = RectTransformUtility.WorldToScreenPoint(uiSceneGroup1Camera, worldPoint);
			num = Mathf.Min(num, vector.x);
			num3 = Mathf.Max(num3, vector.x);
			num2 = Mathf.Min(num2, vector.y);
			num4 = Mathf.Max(num4, vector.y);
		}
		float a = (float)Screen.height / (num4 - num2);
		float b = (float)Screen.width / (num3 - num);
		float num5 = Mathf.Min(a, b);
		m_popParent.localScale = new Vector3(num5, num5, 1f);
	}

	public void ScaleBack()
	{
		m_popParent.localScale = Vector3.one;
	}
}

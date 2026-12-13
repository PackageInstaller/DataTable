using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoLevelItemUIController : UIControllerBase
{
	private int m_index;

	private int m_activityId;

	private int m_unrealSeaId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_posStateCtrl;

	[AutoBind("./ChapterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ChapterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./ChapterGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./ChapterGroup/LightText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	public int UnrealSeaId => m_unrealSeaId;

	public RectTransform Rect => gameObject.GetComponent<RectTransform>();

	private event Action<int> EventOnButtonClick;

	public void Init(int _1, int _1, int _1, Action<int> _1)
	{
		m_index = _1;
		m_activityId = _1;
		m_unrealSeaId = _1;
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick = _1;
		m_posStateCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "Shang" : "Xia");
		m_text.SetTextSafely(UIUtility.GetComplexChineseNumber(m_index + 1));
		m_text2.SetTextSafely(UIUtility.GetComplexChineseNumber(m_index + 1));
	}

	public void UpdateItem(int _1)
	{
		bool flag = !GameStaticVar.gamePlayer._0024PzD(m_activityId, m_unrealSeaId, out var _);
		bool flag2 = GameStaticVar.gamePlayer._0024OzD(m_unrealSeaId);
		bool flag3 = _1 == m_unrealSeaId;
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag)
		{
			text = "Lock";
		}
		else if (flag3)
		{
			text = "Light";
		}
		else
		{
			text = (flag2 ? "TongGuan" : "Common");
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_unrealSeaId);
		}
	}
}

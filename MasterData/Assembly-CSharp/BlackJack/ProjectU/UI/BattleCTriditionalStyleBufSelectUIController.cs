using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufSelectUIController : UIControllerBase
{
	public Action<int> OnSelectBufAction;

	private List<CTriditionStyleSelectBufItemUIController> m_bufList = new List<CTriditionStyleSelectBufItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Root/Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public UIGraphicGrayComponent m_confirmGray;

	[AutoBind("./Root/Detail/ChiYouButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bagBtn;

	[AutoBind("./Root/Detail/TeamLevelGroup/BeforeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lv1;

	[AutoBind("./Root/Detail/TeamLevelGroup/AfterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lv2;

	[AutoBind("./Root/Detail/ItemAll/ItemButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./Root/Detail/ItemAll/ItemButton2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./Root/Detail/ItemAll/ItemButton3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item3;

	public int SelectBufId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bufList.Clear();
		m_bufList.Add(GameObjectUtility.AddControllerToGameObject<CTriditionStyleSelectBufItemUIController>(m_item1));
		m_bufList.Add(GameObjectUtility.AddControllerToGameObject<CTriditionStyleSelectBufItemUIController>(m_item2));
		m_bufList.Add(GameObjectUtility.AddControllerToGameObject<CTriditionStyleSelectBufItemUIController>(m_item3));
		for (int i = 0; i < m_bufList.Count; i++)
		{
			m_bufList.get_Item(i).Init(OnSelectBuf);
		}
	}

	public UIProcess CreateUIProcess(bool _1 = true, bool _1 = false)
	{
		CommonUIStateController panelState = m_panelState;
		string text;
		if (_1)
		{
			text = (_1 ? "Show" : "Show2");
		}
		else
		{
			text = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(panelState, text, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(int _1, List<int> _1)
	{
		int num = _1?.Count ?? 0;
		if (num == 0 || !_1.Contains(SelectBufId))
		{
			SelectBufId = 0;
		}
		SetSelectId(SelectBufId);
		m_lv1.text = (_1 - 1).ToString();
		m_lv2.text = _1.ToString();
		for (int i = 0; i < m_bufList.Count; i++)
		{
			m_bufList.get_Item(i).gameObject.SetActive(i < num);
			if (i < num)
			{
				int num2 = _1.get_Item(i);
				m_bufList.get_Item(i).UpdateItem(num2, BattleCTriditionalStyleBufBagUITask.GetRelateBufId(_1, num2));
				m_bufList.get_Item(i).UpdateSelect(SelectBufId);
			}
		}
	}

	private void OnSelectBuf(int _1)
	{
		SetSelectId(_1);
		for (int i = 0; i < m_bufList.Count; i++)
		{
			m_bufList.get_Item(i).UpdateSelect(_1);
		}
	}

	private void SetSelectId(int _1)
	{
		SelectBufId = _1;
		m_confirmGray.SetGrayState(_1 == 0);
		m_confirmBtn.interactable = _1 != 0;
	}
}

using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlowerPoolGroupItemController : UIControllerBase
{
	public bool m_isUnLock;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TextGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textGray;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	public ConfigDataFlowerPooGroupInfo GroupConf { get; private set; }

	public bool IsSelect { get; private set; }

	public event Action<FlowerPoolGroupItemController> EventOnClick;

	public void ShowView(ConfigDataFlowerPooGroupInfo _1, bool _1)
	{
		GroupConf = _1;
		IsSelect = _1;
		m_isUnLock = GameStaticVar.gamePlayer._0024aPD(_1.ConditionInfos, out var _);
		m_text.text = _1.GroupName;
		m_textGray.text = _1.GroupName;
		UpdateStatus();
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		UpdateStatus();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClockCb);
	}

	private void UpdateStatus()
	{
		if (!m_isUnLock)
		{
			m_panelState.SetToUIStateExtra(IsSelect ? "Lightlock" : "Normallock");
		}
		else
		{
			m_panelState.SetToUIStateExtra(IsSelect ? "Light" : "Normal");
		}
	}

	private void OnClockCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}

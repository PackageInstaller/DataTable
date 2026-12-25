using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CommonSelectItemCountUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useButton;

	[AutoBind("./Detail/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addButton;

	[AutoBind("./Detail/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reduceButton;

	[AutoBind("./Detail/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxButton;

	[AutoBind("./Detail/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputField;

	public event Action<int> EventOnFieldTextChange;

	protected override void OnBindFiledsCompleted()
	{
		m_inputField.onEndEdit.AddListener(OnUserFieldTextChange);
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close"));
	}

	public void UpdateCountText(int p1, int p2)
	{
		if (p1 <= 0)
		{
			p1 = 1;
		}
		if (p1 > p2)
		{
			p1 = p2;
		}
		m_inputField.text = p1.ToString();
	}

	private void OnUserFieldTextChange(string p1)
	{
		if (p1 == null)
		{
			p1 = m_inputField.text;
		}
		if (p1 != "")
		{
			int result = 0;
			int.TryParse(p1, out result);
			if (EventOnFieldTextChange != null)
			{
				EventOnFieldTextChange(result);
			}
		}
		else if (EventOnFieldTextChange != null)
		{
			EventOnFieldTextChange(0);
		}
	}
}

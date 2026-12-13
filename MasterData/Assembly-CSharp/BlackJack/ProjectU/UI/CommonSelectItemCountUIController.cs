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

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close"));
	}

	public void UpdateCountText(int _1, int _1)
	{
		if (_1 <= 0)
		{
			_1 = 1;
		}
		if (_1 > _1)
		{
			_1 = _1;
		}
		m_inputField.text = _1.ToString();
	}

	private void OnUserFieldTextChange(string _1)
	{
		if (_1 == null)
		{
			_1 = m_inputField.text;
		}
		if (_1 != "")
		{
			int result = 0;
			int.TryParse(_1, out result);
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

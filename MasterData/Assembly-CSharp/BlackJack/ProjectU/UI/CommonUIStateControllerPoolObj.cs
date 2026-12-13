using System;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class CommonUIStateControllerPoolObj
{
	private bool m_isFree;

	private CommonUIStateController m_stateCtrl;

	private Action<CommonUIStateController> m_actionReset;

	public bool IsFree => m_isFree;

	public CommonUIStateController StateCtrl => m_stateCtrl;

	public CommonUIStateControllerPoolObj(CommonUIStateController _1)
	{
		m_isFree = true;
		m_stateCtrl = _1;
	}

	public CommonUIStateControllerPoolObj(CommonUIStateController _1, Action<CommonUIStateController> _1)
		: this(_1)
	{
		m_actionReset = _1;
		Reset();
	}

	public void PlayState(string _1)
	{
		m_isFree = false;
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_stateCtrl, _1, false, true)).Start(delegate
		{
			Reset();
		});
	}

	public void PlayStateRaw(string _1, bool _1 = true)
	{
		m_isFree = false;
		m_stateCtrl.SetToUIStateExtra(_1, _1: false, _1);
	}

	public void Reset()
	{
		if (m_actionReset != null)
		{
			m_actionReset(m_stateCtrl);
		}
		m_isFree = true;
	}
}

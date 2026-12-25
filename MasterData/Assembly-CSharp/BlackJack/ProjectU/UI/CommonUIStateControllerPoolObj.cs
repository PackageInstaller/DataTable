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

	public CommonUIStateControllerPoolObj(CommonUIStateController p1)
	{
		m_isFree = true;
		m_stateCtrl = p1;
	}

	public CommonUIStateControllerPoolObj(CommonUIStateController p1, Action<CommonUIStateController> p2)
		: this(p1)
	{
		m_actionReset = p2;
		Reset();
	}

	public void PlayState(string p1)
	{
		m_isFree = false;
		UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true)).Start((UIProcess uIProcess, bool flag) =>
		{
			Reset();
		});
	}

	public void PlayStateRaw(string p1, bool p2 = true)
	{
		m_isFree = false;
		m_stateCtrl.SetToUIStateExtra(p1, p2: false, p2);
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

using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("等待时间")]
[Name("等待时间", 0)]
public class WaitTime : ActionTask
{
	[Name("等待时间", 0)]
	public float waitTime;

	private float m_startTime;

	private float m_runTime;

	protected override string info => "等待时间:" + (waitTime - m_runTime);

	protected override void OnExecute()
	{
		m_runTime = 0f;
	}

	protected override void OnUpdate()
	{
		m_runTime += deltaTime;
		if (m_runTime >= waitTime)
		{
			EndAction();
			m_runTime = 0f;
		}
	}

	protected override void OnStop()
	{
		m_runTime = 0f;
	}
}

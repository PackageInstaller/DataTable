using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/Common/Action")]
[Description("等待时间")]
[Name("等待时间", 0)]
public class CountdownAction : ActionTask
{
	[Name("需要等待的时间", 0)]
	public BBParameter<float> countdownTime;

	private float m_CountdownTime;

	protected override string info => "倒计时" + countdownTime.value;

	protected override void OnExecute()
	{
		if (countdownTime == null)
		{
			EndAction();
		}
		else if (entity == null)
		{
			EndAction();
		}
		else
		{
			m_CountdownTime = countdownTime.value;
		}
	}

	protected override void OnUpdate()
	{
		m_CountdownTime -= entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (m_CountdownTime <= 0f)
		{
			EndAction();
		}
	}
}

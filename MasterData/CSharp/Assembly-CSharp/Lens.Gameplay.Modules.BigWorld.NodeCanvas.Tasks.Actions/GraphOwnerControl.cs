using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Actions;

[Name("Control Graph Owner", 0)]
[Category("✫ Utility")]
[Description("Start, Resume, Pause, Stop a GraphOwner's behaviour")]
public class GraphOwnerControl : ActionTask<GraphOwner>
{
	public enum Control
	{
		StartBehaviour,
		StopBehaviour,
		PauseBehaviour
	}

	public Control control;

	public bool waitActionFinish = true;

	protected override string info => agentInfo + "." + control;

	protected override void OnExecute()
	{
		if (control == Control.StartBehaviour)
		{
			if (waitActionFinish)
			{
				agent.StartBehaviour((bool s) =>
				{
					EndAction(s);
				});
			}
			else
			{
				agent.StartBehaviour();
				EndAction();
			}
		}
		else if (agent == ownerSystemAgent)
		{
			StartCoroutine(YieldDo());
		}
		else
		{
			Do();
		}
	}

	private IEnumerator YieldDo()
	{
		yield return null;
		Do();
	}

	private void Do()
	{
		if (control == Control.StopBehaviour)
		{
			EndAction(null);
			agent.StopBehaviour();
		}
		if (control == Control.PauseBehaviour)
		{
			EndAction(null);
			agent.PauseBehaviour();
		}
	}

	protected override void OnStop()
	{
		if (waitActionFinish && control == Control.StartBehaviour)
		{
			agent.StopBehaviour();
		}
	}
}

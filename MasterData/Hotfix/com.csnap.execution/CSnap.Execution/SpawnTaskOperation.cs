namespace CSnap.Execution;

public class SpawnTaskOperation : TaskOperationBase<uint>
{
	protected override void Execute()
	{
		Complete(0u, success: true);
	}
}

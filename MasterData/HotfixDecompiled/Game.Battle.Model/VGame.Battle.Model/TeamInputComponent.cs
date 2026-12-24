namespace VGame.Battle.Model
{
	public class TeamInputComponent : Entity, IAwake, IDestroy
	{
		public Dictionary<int, SInputValue> InputValues = new Dictionary<int, SInputValue>();

		public bool PreInputLock;

		public PreInputKeyQueue PreInputQueue = new PreInputKeyQueue(1);

		public EInputKey DebugKey;

		public bool Debug;
	}
}

namespace VGame.Battle.Model
{
	public class VirtualInputComponent : Entity, IAwake, ILateUpdate, ILateFixedUpdate, IDestroy, IReset, IBattleLogicComponent
	{
		public List<TemporaryInputInfo> TemporaryInputList = new List<TemporaryInputInfo>();

		public EInputKey DebugKey;

		public bool Debug;

		public Dictionary<int, SInputValue> InputValues { get; } = new Dictionary<int, SInputValue>();
	}
}

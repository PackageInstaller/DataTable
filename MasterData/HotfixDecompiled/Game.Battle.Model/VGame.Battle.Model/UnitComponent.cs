namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class UnitComponent : Entity, IAwake, IDestroy
	{
		public int selfAddId = ExprUtility.Xor((-2097817526), (-2097817525));

		public readonly List<Unit> validUnits = new List<Unit>();

		public Dictionary<int, List<Unit>> unitCache = new Dictionary<int, List<Unit>>();

		public Dictionary<Unit, int> recycledLogicIds = new Dictionary<Unit, int>();

		public DeterministicDictionary<int, Unit> AllUnits { get; } = new DeterministicDictionary<int, Unit>(ExprUtility.Multiply((1057169443), (1866974592)));

		public Dictionary<Unit, int> RecycledLogicIds => recycledLogicIds;

		public Dictionary<string, Stack<SkillGraph>> SkillCache { get; } = new Dictionary<string, Stack<SkillGraph>>();

		public Dictionary<int, Stack<UniFSM>> FSMCache { get; } = new Dictionary<int, Stack<UniFSM>>();
	}
}

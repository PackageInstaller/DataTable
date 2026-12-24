namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	public class PassiveSkillMgrComponent : Entity, IAwake, IDestroy
	{
		[fsHideInInspector]
		public List<int> WaitLoadPSkillList = new List<int>();

		[fsHideInInspector]
		public Dictionary<EPSkillSlotType, List<PassiveSlot>> SlotDic = new Dictionary<EPSkillSlotType, List<PassiveSlot>>();

		[fsHideInInspector]
		public List<PassiveSkillInstance> WaitInvokePSkills = new List<PassiveSkillInstance>();

		[fsHideInInspector]
		public List<PassiveSkillInstance> WaitInitPSkills = new List<PassiveSkillInstance>();

		public int MaxInvokeSkill = 2;

		public List<PassiveSkillInstance> AllSkillList_Cache = new List<PassiveSkillInstance>();

		public bool bAllSkillListDirty;

		public bool bInLoading;

		public int LoaderID;

		public Dictionary<int, Stack<BuffGraph>> PSkillGraphCache = new Dictionary<int, Stack<BuffGraph>>();

		public List<PrefetchPSkillGraphJob> PendingPrefetchJobs = new List<PrefetchPSkillGraphJob>();

		[fsHideInInspector]
		public bool eventBusBound;

		[fsHideInInspector]
		public int lastPointEventId;

		[fsHideInInspector]
		public int lastPointEventFrame;

		[fsHideInInspector]
		public long lastPointEventUnitId;

		[fsHideInInspector]
		public int lastPointEventTeamId;

		[fsHideInInspector]
		public bool lastPointEventIsTeam;

		public bool IsLoading => bInLoading;

		public bool EventBusBound
		{
			get
			{
				return eventBusBound;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_005d;
				IL_005d:
				num = 2;
				goto IL_0008;
				IL_0008:
				PassiveSkillMgrComponent passiveSkillMgrComponent = default;
				int num2 = default;
				while (true)
				{
					PassiveSkillMgrComponent passiveSkillMgrComponent2;
					int num3;
					switch (num)
					{
					case 0:
						passiveSkillMgrComponent2 = passiveSkillMgrComponent;
						num3 = TraceRt.WI((num2), (282904840));
						goto IL_0083;
					case 2:
						passiveSkillMgrComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							passiveSkillMgrComponent = passiveSkillMgrComponent2;
							num = 0;
							continue;
						}
						goto IL_0083;
					case 1:
						{
							passiveSkillMgrComponent.eventBusBound = (byte)num2 != 0;
							return;
						}
						IL_0083:
						num2 = num3;
						passiveSkillMgrComponent = passiveSkillMgrComponent2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Xor((439719704), (269245159))), (value ? 1 : 0));
				goto IL_005d;
			}
		}
	}
}

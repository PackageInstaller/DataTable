namespace VGame.Battle.Model
{
	public class BuffComponent : Entity, IAwake, ITransfer, IDestroy, IReset, IBattleLogicComponent
	{
		public enum EBuffEventType
		{
			Add,
			Exit
		}

		public struct BuffEventInfo
		{
			public EBuffEventType Type;

			public SimpleBuff Buff;
		}

		public struct BuffOpInfo
		{
			public int id;

			public int level;

			public PassiveSkillInstance addedby;

			public IBlackboard bb;

			public bool add;

			public SimpleBuff buff;
		}

		public List<SimpleBuff> buffs2 = new List<SimpleBuff>();

		public Entity m_owner;

		public List<BuffOpInfo> m_toAddBuffs = new List<BuffOpInfo>();

		public List<BuffOpInfo> m_toAddBuffs2 = new List<BuffOpInfo>();

		public List<SimpleBuff> buffs { get; } = new List<SimpleBuff>();

		public List<SimpleBuff> Buffs => ((BuffComponent)(this)).buffs;

		public bool bDead
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BuffComponent buffComponent = default;
				while (true)
				{
					BuffComponent buffComponent2;
					int num3;
					switch (num)
					{
					default:
						buffComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							buffComponent = buffComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						buffComponent2 = buffComponent;
						num3 = TraceRt.WI((num2), (11776539));
						goto IL_004a;
					case 0:
						{
							buffComponent.<bDead>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						buffComponent = buffComponent2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool bSilenced
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				BuffComponent buffComponent = default;
				while (true)
				{
					BuffComponent buffComponent2;
					int num3;
					switch (num)
					{
					default:
						buffComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							buffComponent = buffComponent2;
							num = 1;
							break;
						}
						goto IL_004a;
					case 1:
						buffComponent2 = buffComponent;
						num3 = TraceRt.WI((num2), (277196584));
						goto IL_004a;
					case 2:
						{
							buffComponent.<bSilenced>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						buffComponent = buffComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}

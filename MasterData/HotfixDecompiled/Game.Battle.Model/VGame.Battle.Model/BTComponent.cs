namespace VGame.Battle.Model
{
	public class BTComponent : Entity, IAwake, IFixedUpdate, IUpdate, IDestroy, IUniAgent
	{
		public UniBT BT
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				BTComponent bTComponent = default;
				UniBT uniBT = default;
				while (true)
				{
					BTComponent bTComponent2;
					UniBT uniBT2;
					switch (num)
					{
					case 0:
						bTComponent2 = bTComponent;
						uniBT2 = uniBT;
						TraceRt.WO((uniBT2), (ExprUtility.Xor((-347302482), (-464126869))));
						goto IL_005a;
					default:
						bTComponent2 = this;
						uniBT2 = value;
						if (TraceRt.On)
						{
							uniBT = uniBT2;
							bTComponent = bTComponent2;
							num = 0;
							break;
						}
						goto IL_005a;
					case 2:
						{
							bTComponent.<BT>k__BackingField = uniBT;
							return;
						}
						IL_005a:
						uniBT = uniBT2;
						bTComponent = bTComponent2;
						num = 2;
						break;
					}
				}
			}
		}

		public bool Pause { get; }

		public bool EditorPause
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				int num2 = default;
				BTComponent bTComponent = default;
				while (true)
				{
					BTComponent bTComponent2;
					int num3;
					switch (num)
					{
					default:
						bTComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							bTComponent = bTComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						bTComponent2 = bTComponent;
						num3 = TraceRt.WI((num2), (97413346));
						goto IL_004a;
					case 0:
						{
							bTComponent.<EditorPause>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_004a:
						num2 = num3;
						bTComponent = bTComponent2;
						num = 0;
						break;
					}
				}
			}
		}
	}
}

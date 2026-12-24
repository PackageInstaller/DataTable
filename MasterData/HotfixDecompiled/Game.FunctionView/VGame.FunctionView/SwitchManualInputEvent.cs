namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	[FriendOf(typeof(InputComponent))]
	public class SwitchManualInputEvent : AEvent<Evt_SwitchManualInput>
	{
		protected override void Run(Scene scene, Evt_SwitchManualInput argv)
		{
			int num = 1;
			InputComponent instance = default;
			InputComponent inputComponent = default;
			int num2 = default;
			InputComponent inputComponent3 = default;
			while (true)
			{
				InputComponent inputComponent4;
				int num3;
				switch (num)
				{
				case 13:
					if (instance.EnemyInputTeamId == argv.TeamId)
					{
						num = 5;
						break;
					}
					return;
				case 11:
					((InputComponent)(inputComponent)).ChangeOperateTarget((num2), (EPlayerInputOperateType)(ExprUtility.Multiply((-1691519837), (0))));
					goto IL_00f9;
				case 2:
					instance.PlayerInputTeamId = ExprUtility.Multiply((-1691519837), (0));
					return;
				case 5:
					instance.EnemyInputTeamId = 0;
					return;
				case 6:
					inputComponent4 = inputComponent3;
					num3 = argv.TeamId;
					goto IL_022a;
				case 8:
				{
					InputComponent inputComponent2 = instance;
					if (!argv.Enabled)
					{
						inputComponent3 = inputComponent2;
						num = 0;
					}
					else
					{
						inputComponent3 = inputComponent2;
						num = 6;
					}
					break;
				}
				case 15:
					num = (argv.Enabled ? 9 : 3);
					break;
				case 7:
					if (instance.PlayerInputTeamId == argv.TeamId)
					{
						num = 2;
						break;
					}
					return;
				case 0:
					inputComponent4 = inputComponent3;
					num3 = 0;
					goto IL_022a;
				case 16:
					instance.PlayerInputTeamId = argv.TeamId;
					return;
				case 4:
					instance.EnemyInputTeamId = argv.TeamId;
					return;
				case 12:
					instance = InputComponent.Instance;
					if (instance != null)
					{
						num = 10;
						break;
					}
					return;
				case 9:
					num = (argv.IsPlayer ? 16 : 4);
					break;
				case 10:
					if (!argv.InputOnly)
					{
						num = 14;
						break;
					}
					goto IL_00f9;
				default:
					if (argv.TeamId != 0)
					{
						num = 12;
						break;
					}
					return;
				case 14:
					if (argv.IsPlayer)
					{
						num = 8;
						break;
					}
					goto IL_00f9;
				case 3:
					{
						num = ((!argv.IsPlayer) ? 13 : 7);
						break;
					}
					IL_00f9:
					num = 15;
					break;
					IL_022a:
					num2 = num3;
					inputComponent = inputComponent4;
					num = 11;
					break;
				}
			}
		}
	}
}

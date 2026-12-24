namespace VGame.Mono
{
	public class FMS_ParamDebugger : StateMachineBehaviour
	{
		public string Prefix;

		public AnimatorControllerParameterType AnimatorControllerParameterType;

		public string ParamName;

		public bool OnStateEnterDebug;

		public bool OnStateUpdateDebug;

		public bool OnStateExitDebug;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!OnStateEnterDebug)
					{
						return;
					}
					break;
				case 1:
					((FMS_ParamDebugger)(this)).DebugPrint((string)("OnStateEnter"), (Animator)(animator), (stateInfo), (layerIndex));
					return;
				}
				num = 1;
			}
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!OnStateUpdateDebug)
					{
						return;
					}
					break;
				case 0:
					((FMS_ParamDebugger)(this)).DebugPrint((string)("OnStateUpdate"), (Animator)(animator), (stateInfo), (layerIndex));
					return;
				}
				num = 0;
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!OnStateExitDebug)
					{
						return;
					}
					break;
				case 1:
					((FMS_ParamDebugger)(this)).DebugPrint((string)("OnStateExit"), (Animator)(animator), (stateInfo), (layerIndex));
					return;
				}
				num = 1;
			}
		}

		private void DebugPrint(string label, Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			int num = 4;
			AnimatorControllerParameterType animatorControllerParameterType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					string[] array2 = new string[7];
					array2[0] = Prefix;
					array2[1] = "【";
					array2[2] = label;
					array2[3] = "】 ";
					array2[4] = ParamName;
					array2[5] = ": ";
					array2[6] = ((Animator)(animator)).GetFloat((string)(ParamName)).ToString(CultureInfo.InvariantCulture);
					Log.LogError((string)(string.Concat(array2)));
					return;
				}
				case 1:
				{
					string[] array3 = new string[7];
					array3[0] = Prefix;
					array3[1] = "【";
					array3[2] = label;
					array3[3] = "】 ";
					array3[ExprUtility.Add((2018297415), (-2018297411))] = ParamName;
					array3[5] = ": ";
					array3[6] = ((Animator)(animator)).GetInteger((string)(ParamName)).ToString();
					Log.LogError((string)(string.Concat(array3)));
					return;
				}
				default:
					if (!string.IsNullOrEmpty(ParamName))
					{
						num = 5;
						break;
					}
					return;
				case 5:
					animatorControllerParameterType = AnimatorControllerParameterType;
					switch (animatorControllerParameterType - (1))
					{
					case AnimatorControllerParameterType.Int:
						break;
					case (AnimatorControllerParameterType)2:
						goto IL_00d7;
					case AnimatorControllerParameterType.Float:
						goto IL_017e;
					case (AnimatorControllerParameterType)0:
						goto IL_01d6;
					default:
						goto IL_0292;
					}
					goto IL_00cb;
				case 0:
					if (animatorControllerParameterType == (AnimatorControllerParameterType)9)
					{
						goto IL_00cb;
					}
					goto IL_017e;
				case 2:
					{
						string[] array = new string[7];
						array[ExprUtility.Multiply((-1691519837), (0))] = Prefix;
						array[1] = "【";
						array[2] = label;
						array[3] = "】 ";
						array[ExprUtility.Add((2018297415), (-2018297411))] = ParamName;
						array[5] = ": ";
						array[6] = ((Animator)(animator)).GetBool((string)(ParamName)).ToString();
						Log.LogError((string)(string.Concat(array)));
						return;
					}
					IL_0292:
					num = 0;
					break;
					IL_01d6:
					num = 3;
					break;
					IL_017e:
					throw new ArgumentOutOfRangeException();
					IL_00d7:
					num = 1;
					break;
					IL_00cb:
					num = 2;
					break;
				}
			}
		}
	}
}

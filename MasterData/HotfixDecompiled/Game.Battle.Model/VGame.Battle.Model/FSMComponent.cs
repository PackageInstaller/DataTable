namespace VGame.Battle.Model
{
	public class FSMComponent : Entity, IAwake, IFixedUpdate, IUpdate, IDestroy, IReset, IBattleLogicComponent
	{
		public int curID;

		public UniFSM Fsm
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				FSMComponent fSMComponent = default;
				UniFSM uniFSM = default;
				while (true)
				{
					FSMComponent fSMComponent2;
					UniFSM uniFSM2;
					switch (num)
					{
					case 2:
						fSMComponent2 = fSMComponent;
						uniFSM2 = uniFSM;
						TraceRt.WO((uniFSM2), (682984170 ^ 0x235D724B));
						goto IL_0051;
					default:
						fSMComponent2 = this;
						uniFSM2 = value;
						if (TraceRt.On)
						{
							uniFSM = uniFSM2;
							fSMComponent = fSMComponent2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 1:
						{
							fSMComponent.<Fsm>k__BackingField = uniFSM;
							return;
						}
						IL_0051:
						uniFSM = uniFSM2;
						fSMComponent = fSMComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public HashSet<int> FsmStateEvents { get; } = new HashSet<int>();

		public bool DoBreakDefense
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				FSMComponent fSMComponent = default;
				int num2 = default;
				while (true)
				{
					FSMComponent fSMComponent2;
					int num3;
					switch (num)
					{
					case 2:
						fSMComponent2 = fSMComponent;
						num3 = TraceRt.WI((num2), (280383401));
						goto IL_0050;
					default:
						fSMComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							fSMComponent = fSMComponent2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							fSMComponent.<DoBreakDefense>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						fSMComponent = fSMComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool CantBreak
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				int num2 = default;
				FSMComponent fSMComponent = default;
				while (true)
				{
					FSMComponent fSMComponent2;
					int num3;
					switch (num)
					{
					default:
						fSMComponent2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							fSMComponent = fSMComponent2;
							num = 0;
							break;
						}
						goto IL_0050;
					case 0:
						fSMComponent2 = fSMComponent;
						num3 = TraceRt.WI((num2), (146680962));
						goto IL_0050;
					case 1:
						{
							fSMComponent.<CantBreak>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						fSMComponent = fSMComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public int DeadCnt
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				int num2 = default;
				FSMComponent fSMComponent = default;
				while (true)
				{
					FSMComponent fSMComponent2;
					int num3;
					switch (num)
					{
					default:
						fSMComponent2 = this;
						num3 = value;
						if (TraceRt.On)
						{
							num2 = num3;
							fSMComponent = fSMComponent2;
							num = 2;
							break;
						}
						goto IL_004a;
					case 2:
						fSMComponent2 = fSMComponent;
						num3 = TraceRt.WI((num2), (262606996));
						goto IL_004a;
					case 1:
						{
							fSMComponent.<DeadCnt>k__BackingField = num2;
							return;
						}
						IL_004a:
						num2 = num3;
						fSMComponent = fSMComponent2;
						num = 1;
						break;
					}
				}
			}
		}

		public bool TryManualCondition(EInputKey key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00a8;
			IL_00a8:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num4 = default;
			HashSet<int> hashSet = default;
			int num2 = default;
			while (true)
			{
				HashSet<int> hashSet2;
				int num3;
				switch (num)
				{
				case 1:
					num4 = (int)key;
					if (!((HashSet<int>)(((FSMComponent)(this)).FsmStateEvents)).Contains(((int)key)))
					{
						num = 0;
						continue;
					}
					goto IL_0094;
				case 5:
					hashSet2 = hashSet;
					num3 = num2;
					TraceRt.WS((262197301));
					goto IL_00cf;
				case 0:
					hashSet2 = ((FSMComponent)(this)).FsmStateEvents;
					num3 = num4;
					if (TraceRt.On)
					{
						num2 = num3;
						hashSet = hashSet2;
						num = 5;
						continue;
					}
					goto IL_00cf;
				case 2:
					((HashSet<int>)(hashSet)).Add((num2));
					goto IL_0094;
				case 4:
					{
						Log.Info((string)(ZString.Format((string)("unit id: {0} key == {1}"), (((Entity)(((Entity)(this)).Parent)).Id), (EInputKey)((int)key))));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0094:
					num = 4;
					continue;
					IL_00cf:
					num2 = num3;
					hashSet = hashSet2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((509637702));
			goto IL_00a8;
		}

		public void SetHostState(bool _bHost)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((FSMComponent)(this)).ClearManualCondition((EInputKey)(38));
					((FSMComponent)(this)).TryManualCondition((EInputKey)(37));
					return;
				case 0:
					num = ((!_bHost) ? 1 : 2);
					continue;
				case 1:
					Log.Info((string)(ZString.Format((string)("{0} Leave host"), (((Entity)(((Entity)(this)).GetParent<Entity>())).Id))));
					((FSMComponent)(this)).ClearManualCondition((EInputKey)(37));
					((FSMComponent)(this)).TryManualCondition((EInputKey)(38));
					return;
				}
				break;
			}
			TraceRt.E1((290466547), (_bHost ? 1 : 0));
			goto IL_0081;
		}

		public void ClearManualCondition(EInputKey key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 1;
			goto IL_0008;
			IL_0008:
			HashSet<int> hashSet = default;
			int num2 = default;
			while (true)
			{
				HashSet<int> hashSet2;
				int num3;
				switch (num)
				{
				case 2:
					hashSet2 = hashSet;
					num3 = num2;
					TraceRt.WS((ExprUtility.Multiply((-1156943791), (-449201081))));
					goto IL_00a0;
				case 1:
					hashSet2 = ((FSMComponent)(this)).FsmStateEvents;
					num3 = (int)key;
					if (TraceRt.On)
					{
						num2 = num3;
						hashSet = hashSet2;
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 3:
					{
						((HashSet<int>)(hashSet)).Remove((num2));
						return;
					}
					IL_00a0:
					num2 = num3;
					hashSet = hashSet2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-266251037), (689533277))));
			goto IL_0031;
		}

		public bool HasManualCondition(EInputKey key)
		{
			return ((HashSet<int>)(((FSMComponent)(this)).FsmStateEvents)).Contains(((int)key));
		}

		public static EInputKey GetKeyByStr(string eventStr)
		{
			int num = 0;
			EInputKey result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("{0} 未定义事件对应的Vkey"), (string)(eventStr))));
					break;
				default:
					result = (EInputKey)(20000);
					if (!Enum.TryParse<EInputKey>(eventStr, out result))
					{
						goto IL_001e;
					}
					break;
				}
				break;
				IL_001e:
				num = 1;
			}
			return result;
		}
	}
}

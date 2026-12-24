namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Guard", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Shield", false, "")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Protects the decorated child from running if another Guard with the same token is already guarding (Running) that token.\nGuarding is global for all of the agent Behaviour Trees.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Guard : BTDecorator, IMemoryPackable<Guard>, IMemoryPackFormatterRegister
	{
		public enum GuardMode
		{
			ReturnFailure,
			WaitUntilReleased
		}

		[Preserve]
		private sealed class GuardFormatter : MemoryPackFormatter<Guard>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Guard value)
			{
				Guard.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Guard value)
			{
				Guard.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Guard?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("token")]
		[MemoryPackOrder(0)]
		public BBParameter<string> token;

		[fsSerializeAs("ifGuarded")]
		[MemoryPackOrder(1)]
		public GuardMode ifGuarded;

		private bool isGuarding;

		private static readonly Dictionary<IUniAgent, List<Guard>> guards;

		private static List<Guard> AgentGuards(IUniAgent agent)
		{
			return guards[agent];
		}

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Guard)(this)).SetGuards((IUniAgent)(((Node)(this)).graphAgent));
				return;
			}
			TraceRt.E0((132400078));
			goto IL_0038;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				using (IEnumerator<Graph> enumerator = Graph.runningGraphs.GetEnumerator())
				{
					Graph current = default;
					while (true)
					{
						IL_007f:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (((Graph)(current)).agent == ((Node)(this)).graphAgent)
								{
									return;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0061;
							default:
								current = enumerator.Current;
								if (((Graph)(current)).agent != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_007f;
							continue;
							end_IL_0061:
							break;
						}
						break;
					}
				}
				num = 0;
				IUniAgent uniAgent2 = default;
				Dictionary<IUniAgent, List<Guard>> dictionary2 = default;
				while (true)
				{
					Dictionary<IUniAgent, List<Guard>> dictionary;
					IUniAgent uniAgent;
					switch (num)
					{
					default:
						dictionary = guards;
						uniAgent = ((Node)(this)).graphAgent;
						if (TraceRt.On)
						{
							uniAgent2 = uniAgent;
							dictionary2 = dictionary;
							num = 2;
							continue;
						}
						break;
					case 1:
						dictionary2.Remove(uniAgent2);
						return;
					case 2:
						dictionary = dictionary2;
						uniAgent = uniAgent2;
						TraceRt.WS((21370166));
						break;
					}
					uniAgent2 = uniAgent;
					dictionary2 = dictionary;
					num = 1;
				}
			}
			}
			TraceRt.E0((240784914));
			goto IL_0040;
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_00d6;
			IL_00d6:
			num = 18;
			goto IL_000b;
			IL_000b:
			int num6 = default;
			Guard guard4 = default;
			int num5 = default;
			Guard guard = default;
			int num2 = default;
			Guard guard5 = default;
			while (true)
			{
				Guard guard2;
				int num3;
				Guard guard3;
				int num4;
				switch (num)
				{
				case 5:
					num6 = 0;
					goto IL_01a7;
				case 11:
					guard4.isGuarding = (byte)num5 != 0;
					return (Status)2;
				case 18:
					if (((BTDecorator)(this)).decoratedConnection != null)
					{
						num = 9;
						continue;
					}
					return (Status)5;
				case 15:
					guard2 = guard;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((1105555249), (589376798))));
					goto IL_02ea;
				case 10:
					if (ifGuarded == GuardMode.ReturnFailure)
					{
						num = 8;
						continue;
					}
					return (Status)2;
				case 9:
					if (agent != ((Node)(this)).graphAgent)
					{
						num = 13;
						continue;
					}
					goto IL_00a4;
				case 14:
					guard3 = this;
					num4 = 1;
					if (TraceRt.On)
					{
						num5 = num4;
						guard4 = guard3;
						num = 17;
						continue;
					}
					goto IL_02cd;
				case 7:
					guard5 = Guard.AgentGuards((IUniAgent)(agent))[num6];
					if (guard5 != this)
					{
						num = 6;
						continue;
					}
					goto IL_0232;
				case 4:
					num = ((num6 < Guard.AgentGuards((IUniAgent)(agent)).Count) ? 7 : 0);
					continue;
				case 0:
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					num = ((((Node)(this)).status == (Status)2) ? 14 : 1);
					continue;
				case 6:
					if (guard5.isGuarding)
					{
						num = 3;
						continue;
					}
					goto IL_0232;
				case 16:
					num6 += 1;
					goto IL_01a7;
				case 8:
					return (Status)(0);
				case 3:
					if (((BBParameter<string>)(guard5.token)).value == ((BBParameter<string>)(token)).value)
					{
						num = 10;
						continue;
					}
					goto IL_0232;
				case 17:
					guard3 = guard4;
					num4 = TraceRt.WI((num5), (483612810));
					goto IL_02cd;
				case 13:
					((Guard)(this)).SetGuards((IUniAgent)(agent));
					goto IL_00a4;
				case 1:
					guard2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						guard = guard2;
						num = 15;
						continue;
					}
					goto IL_02ea;
				case 2:
					{
						guard.isGuarding = (byte)num2 != 0;
						return ((Node)(this)).status;
					}
					IL_00a4:
					num = 5;
					continue;
					IL_01a7:
					num = 4;
					continue;
					IL_02ea:
					num2 = num3;
					guard = guard2;
					num = 2;
					continue;
					IL_0232:
					num = 16;
					continue;
					IL_02cd:
					num5 = num4;
					guard4 = guard3;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((98870003));
			goto IL_00d6;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 2;
			goto IL_0008;
			IL_0008:
			Guard guard = default;
			int num2 = default;
			while (true)
			{
				Guard guard2;
				int num3;
				switch (num)
				{
				case 3:
					guard2 = guard;
					num3 = TraceRt.WI((num2), (67105225));
					goto IL_008f;
				case 2:
					guard2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						guard = guard2;
						num = 3;
						continue;
					}
					goto IL_008f;
				case 0:
					{
						guard.isGuarding = (byte)num2 != 0;
						return;
					}
					IL_008f:
					num2 = num3;
					guard = guard2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((697983639), (475971692))));
			goto IL_0049;
		}

		private void SetGuards(IUniAgent guardAgent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0147;
			IL_0147:
			num = 6;
			goto IL_0008;
			IL_0008:
			List<Guard> list3 = default;
			Guard guard2 = default;
			List<Guard> list = default;
			IUniAgent uniAgent = default;
			Dictionary<IUniAgent, List<Guard>> dictionary = default;
			while (true)
			{
				Dictionary<IUniAgent, List<Guard>> dictionary2;
				IUniAgent uniAgent2;
				List<Guard> list4;
				List<Guard> list2;
				Guard guard;
				switch (num)
				{
				case 2:
					list3.Add(guard2);
					return;
				case 8:
					dictionary2 = guards;
					uniAgent2 = guardAgent;
					list4 = new List<Guard>();
					if (TraceRt.On)
					{
						list = list4;
						uniAgent = uniAgent2;
						dictionary = dictionary2;
						num = 7;
						continue;
					}
					goto IL_016b;
				case 0:
					if (!Guard.AgentGuards((IUniAgent)(guardAgent)).Contains(this))
					{
						num = 3;
						continue;
					}
					return;
				case 6:
					if (!guards.ContainsKey(guardAgent))
					{
						num = 8;
						continue;
					}
					goto IL_0043;
				case 9:
					list2 = list3;
					guard = guard2;
					TraceRt.WS((29080888));
					goto IL_0188;
				case 3:
					if (!string.IsNullOrEmpty(((BBParameter<string>)(token)).value))
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					dictionary2 = dictionary;
					uniAgent2 = uniAgent;
					list4 = list;
					TraceRt.WS((532881834));
					goto IL_016b;
				case 4:
					list2 = Guard.AgentGuards((IUniAgent)(guardAgent));
					guard = this;
					if (TraceRt.On)
					{
						guard2 = guard;
						list3 = list2;
						num = 9;
						continue;
					}
					goto IL_0188;
				case 1:
					{
						dictionary[uniAgent] = list;
						goto IL_0043;
					}
					IL_016b:
					list = list4;
					uniAgent = uniAgent2;
					dictionary = dictionary2;
					num = 1;
					continue;
					IL_0188:
					guard2 = guard;
					list3 = list2;
					num = 2;
					continue;
					IL_0043:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((414588248));
			goto IL_0147;
		}

		static Guard()
		{
			guards = new Dictionary<IUniAgent, List<Guard>>();
			Guard.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_54_default;
			__obf_state_54_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Guard>)(new GuardFormatter()));
				goto IL_0084;
			__obf_state_54_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Guard[]>)(new ArrayFormatter<Guard>()));
				goto IL_002e;
			__obf_state_54_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Guard[]>())
				{
					goto __obf_state_54_3;
				}
				goto IL_002e;
			__obf_state_54_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Guard>())
				{
					goto __obf_state_54_1;
				}
				goto IL_0084;
			__obf_state_54_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Guard.GuardMode>)(new UnmanagedFormatter<GuardMode>()));
				return;
			__obf_state_54_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Guard.GuardMode>())
					{
						goto __obf_state_54_2;
					}
					return;
				}
			IL_002e:
				goto __obf_state_54_5;
			IL_0084:
				goto __obf_state_54_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Guard? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WritePackable(in value.token);
			writer.WriteUnmanaged(in value.ifGuarded);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Guard? value)
		{
			int num = 19;
			GuardMode guardMode = default;
			byte b = default;
			int iD = default;
			BBParameter<string> bBParameter = default;
			byte b2 = default;
			int num2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((value == null) ? 39 : 16);
					break;
				case 11:
					value.ifGuarded = guardMode;
					return;
				case 40:
					value = new Guard();
					num = (MemoryPackSerializer.release ? 2 : 46);
					break;
				case 13:
					value._UID = uID;
					goto IL_0638;
				case 45:
					value._tag = text2;
					goto IL_01ff;
				case 34:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 6;
						break;
					}
					goto IL_07d7;
				case 38:
					value._tag = text2;
					goto IL_0855;
				case 37:
					value._ID = iD;
					goto IL_079a;
				case 33:
					value.token = bBParameter;
					goto IL_07ef;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_07d7;
				case 27:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_08c5;
				case 47:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Guard)), ((b2)), ((b)));
					return;
				case 31:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Guard.GuardMode>(out *(Guard.GuardMode*)((UIntPtr)(&guardMode)));
					goto IL_06a5;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Guard.GuardMode>(out *(Guard.GuardMode*)((UIntPtr)(&guardMode)));
					_ = 7;
					goto IL_07d7;
				case 17:
					value._grouptag = grouptag;
					goto IL_0441;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 52;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 10;
					break;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 28;
						break;
					}
					goto IL_07d7;
				case 55:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_06d5;
				case 51:
					num = ((value == null) ? 31 : 29);
					break;
				case 39:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					bBParameter = null;
					guardMode = (GuardMode)(0);
					goto IL_0585;
				case 20:
					value._grouptag = grouptag;
					goto IL_056d;
				case 29:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					bBParameter = value.token;
					guardMode = value.ifGuarded;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Guard.GuardMode>(out *(Guard.GuardMode*)((UIntPtr)(&guardMode)));
					goto IL_02b9;
				case 42:
					if (7 <= b)
					{
						num = 11;
						break;
					}
					return;
				case 21:
					value._name = text;
					goto IL_0483;
				case 23:
					if (7 <= b)
					{
						num = 22;
						break;
					}
					return;
				case 52:
					value = null;
					return;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_07d7;
				case 26:
					if (6 <= b)
					{
						num = 33;
						break;
					}
					goto IL_07ef;
				case 6:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 5;
						break;
					}
					goto IL_07d7;
				case 22:
					value.ifGuarded = guardMode;
					return;
				case 5:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_07d7;
				case 15:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 4;
						break;
					}
					goto IL_07d7;
				case 9:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0441;
				case 0:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0483;
				case 8:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.token = bBParameter;
					value.ifGuarded = guardMode;
					return;
				case 54:
					num = ((b <= b2) ? 1 : 47);
					break;
				case 44:
					if (5 <= b)
					{
						num = 37;
						break;
					}
					goto IL_079a;
				case 36:
					if (4 <= b)
					{
						num = 45;
						break;
					}
					goto IL_01ff;
				case 46:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_06b1;
				case 14:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_07d7;
				case 30:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_07d7;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
					if (b != 6)
					{
						num = 32;
						break;
					}
					goto IL_07d7;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 54 : 51);
					break;
				case 35:
					value._ID = iD;
					goto IL_08c5;
				case 18:
					if (3 <= b)
					{
						num = 20;
						break;
					}
					goto IL_056d;
				case 7:
					value._name = text;
					goto IL_06d5;
				case 49:
					if (value != null)
					{
						goto IL_02b9;
					}
					goto IL_06a5;
				case 25:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_07d7;
				case 2:
					if ((1) <= b)
					{
						num = 13;
						break;
					}
					goto IL_0638;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_07d7;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Guard.GuardMode>(out *(Guard.GuardMode*)((UIntPtr)(&guardMode)));
					if (b != 7)
					{
					}
					goto IL_07d7;
				case 12:
					value.token = bBParameter;
					goto IL_0912;
				case 43:
					if (6 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0912;
				case 53:
					if (4 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0855;
				case 24:
					value._UID = uID;
					goto IL_06b1;
				case 16:
					{
						uID = value._UID;
						text = value._name;
						grouptag = value._grouptag;
						text2 = value._tag;
						iD = value._ID;
						bBParameter = value.token;
						guardMode = value.ifGuarded;
						goto IL_0585;
					}
					IL_0855:
					num = 27;
					break;
					IL_0912:
					num = 42;
					break;
					IL_06d5:
					num = 18;
					break;
					IL_07d7:
					num = 49;
					break;
					IL_0638:
					num = 0;
					break;
					IL_06b1:
					num = 55;
					break;
					IL_01ff:
					num = 44;
					break;
					IL_0441:
					num = 53;
					break;
					IL_06a5:
					num = 40;
					break;
					IL_08c5:
					num = 43;
					break;
					IL_0483:
					num = 9;
					break;
					IL_02b9:
					num = 8;
					break;
					IL_056d:
					num = 36;
					break;
					IL_0585:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 34 : 25);
						break;
					}
					goto IL_07d7;
					IL_07ef:
					num = 23;
					break;
					IL_079a:
					num = 26;
					break;
				}
			}
		}
	}
}

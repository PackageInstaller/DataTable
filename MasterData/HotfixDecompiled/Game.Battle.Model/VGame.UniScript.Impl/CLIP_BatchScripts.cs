namespace VGame.UniScript.Impl
{
	[Name("执行脚本", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[Game.Base.UniScript.CanvasCore.Design.Category("脚本")]
	[MemoryPackable(GenerateType.Object)]
	[ExecuteInEdit]
	public class CLIP_BatchScripts : ActionClip, IMemoryPackable<CLIP_BatchScripts>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_BatchScriptsFormatter : MemoryPackFormatter<CLIP_BatchScripts>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BatchScripts value)
			{
				CLIP_BatchScripts.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_BatchScripts value)
			{
				CLIP_BatchScripts.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("actionList")]
		[MemoryPackOrder(0)]
		public List<SimpleTask> actionList;

		[fsSerializeAs("c")]
		[MemoryPackOrder(1)]
		public List<ConditionTask> conditions;

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(2)]
		public ConditionList.ConditionsCheckMode checkMode;

		public override bool preSample
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return ((CLIP_BatchScripts)(this)).ShouldPreSample();
				}
				TraceRt.E0((292645085));
				goto IL_0037;
			}
		}

		private bool HasActionList => actionList != null;

		private bool ShouldPreSample()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0054;
			IL_0054:
			num = 1;
			goto IL_0009;
			IL_0009:
			SimpleTask current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((actionList != null) ? 3 : 0);
					continue;
				case 3:
				{
					bool result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					List<SimpleTask>.Enumerator enumerator = actionList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									num = ((!((SimpleTask)(current)).PreSample) ? 1 : 4);
									continue;
								case 0:
									if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(current)).isUserEnabled)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return result;
								case 1:
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								case 4:
									result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								}
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
			}
			TraceRt.E0((64355835));
			goto IL_0054;
		}

		static CLIP_BatchScripts()
		{
			CLIP_BatchScripts.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2324_default;
			__obf_state_2324_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BatchScripts>)(new CLIP_BatchScriptsFormatter()));
				goto IL_0036;
			__obf_state_2324_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BatchScripts>())
				{
					goto __obf_state_2324_0;
				}
				goto IL_0036;
			__obf_state_2324_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ConditionTask>>)(new ListFormatter<ConditionTask>()));
				goto IL_00eb;
			__obf_state_2324_9:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ConditionTask>>())
				{
					goto __obf_state_2324_4;
				}
				goto IL_00eb;
			__obf_state_2324_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<SimpleTask>>())
				{
					goto __obf_state_2324_3;
				}
				goto IL_006e;
			__obf_state_2324_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<SimpleTask>>)(new ListFormatter<SimpleTask>()));
				goto IL_006e;
			__obf_state_2324_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				return;
			__obf_state_2324_7:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BatchScripts[]>())
				{
					goto __obf_state_2324_5;
				}
				goto IL_00f6;
			__obf_state_2324_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BatchScripts[]>)(new ArrayFormatter<CLIP_BatchScripts>()));
				goto IL_00f6;
			__obf_state_2324_8:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
					{
						goto __obf_state_2324_1;
					}
					return;
				}
			IL_00eb:
				goto __obf_state_2324_8;
			IL_00f6:
				goto __obf_state_2324_6;
			IL_0036:
				goto __obf_state_2324_7;
			IL_006e:
				goto __obf_state_2324_9;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BatchScripts? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteValue(in value.actionList);
			writer.WriteValue(in value.conditions);
			writer.WriteUnmanaged(in value.checkMode);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_BatchScripts? value)
		{
			int num = 47;
			List<ConditionTask> list2 = default;
			byte b = default;
			List<SimpleTask> list = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			bool enable = default;
			byte b2 = default;
			int uid = default;
			FP fP = default;
			int id = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_0324;
				case 21:
					value.actionList = list;
					goto IL_0440;
				case 30:
					num = ((value != null) ? 29 : 40);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_0324;
				case 24:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					return;
				case 53:
					value.checkMode = conditionsCheckMode;
					return;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 5)
					{
						num = 48;
						break;
					}
					goto IL_0324;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != 5)
					{
						num = 5;
						break;
					}
					goto IL_0324;
				case 55:
					value._enable = enable;
					goto IL_0195;
				case 1:
					value.actionList = list;
					goto IL_07b0;
				case 13:
					if (5 <= b)
					{
						num = 1;
						break;
					}
					goto IL_07b0;
				case 41:
					num = ((value != null) ? 3 : 16);
					break;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_BatchScripts)), ((b2)), ((b)));
					return;
				case 14:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_025a;
				case 19:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 44:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_01be;
				case 12:
					if (value != null)
					{
						goto IL_02a0;
					}
					goto IL_065a;
				case 31:
					value.checkMode = conditionsCheckMode;
					return;
				case 9:
					value._uid = uid;
					goto IL_028a;
				case 10:
					value._startTime = fP;
					goto IL_0217;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0324;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out id, out fP, out enable, out uid);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<SimpleTask>>();
					list2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_065a;
				case 45:
					value._enable = enable;
					goto IL_0553;
				case 37:
					value.conditions = list2;
					goto IL_064e;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_0324;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					_ = 7;
					goto IL_0324;
				case 23:
					if (4 <= b)
					{
						num = 9;
						break;
					}
					goto IL_028a;
				case 2:
					value = null;
					return;
				case 35:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0324;
				case 28:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value.actionList = list;
					value.conditions = list2;
					value.checkMode = conditionsCheckMode;
					return;
				case 11:
					value._startTime = fP;
					goto IL_01d6;
				case 20:
					value._uid = uid;
					goto IL_025a;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 8;
						break;
					}
					goto IL_0324;
				case 15:
					if (6 <= b)
					{
						num = 37;
						break;
					}
					goto IL_064e;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 49;
						break;
					}
					goto IL_0324;
				case 40:
					id = ExprUtility.Multiply((-1691519837), (0));
					fP = default;
					enable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					uid = 0;
					list = null;
					list2 = null;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)(0);
					goto IL_0494;
				case 46:
					value._id = id;
					goto IL_0348;
				case 32:
					if ((1) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0348;
				case 22:
					value.conditions = list2;
					goto IL_07bc;
				case 39:
					value._id = id;
					goto IL_01be;
				case 51:
					if (5 <= b)
					{
						num = 21;
						break;
					}
					goto IL_0440;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0324;
				case 36:
					if (3 <= b)
					{
						num = 45;
						break;
					}
					goto IL_0553;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 4;
					}
					else
					{
						num = 2;
					}
					break;
				case 7:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_07bc;
				case 43:
					num = ((b <= b2) ? 30 : 54);
					break;
				case 34:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_01d6;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 35;
						break;
					}
					goto IL_0324;
				case 29:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.actionList;
					list2 = value.conditions;
					conditionsCheckMode = value.checkMode;
					goto IL_0494;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 7)
					{
					}
					goto IL_0324;
				case 52:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0195;
				case 3:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					list = value.actionList;
					list2 = value.conditions;
					conditionsCheckMode = value.checkMode;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					goto IL_02a0;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 4)
					{
						num = 18;
						break;
					}
					goto IL_0324;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 43 : 41);
					break;
				case 6:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0217;
				case 38:
					{
						value = new CLIP_BatchScripts();
						num = ((!MemoryPackSerializer.release) ? 32 : 44);
						break;
					}
					IL_0324:
					num = 12;
					break;
					IL_0217:
					num = 36;
					break;
					IL_028a:
					num = 51;
					break;
					IL_02a0:
					num = 28;
					break;
					IL_065a:
					num = 38;
					break;
					IL_01be:
					num = 6;
					break;
					IL_025a:
					num = 13;
					break;
					IL_07bc:
					num = 19;
					break;
					IL_0440:
					num = 15;
					break;
					IL_0348:
					num = 34;
					break;
					IL_0494:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 33);
						break;
					}
					goto IL_0324;
					IL_07b0:
					num = 7;
					break;
					IL_0195:
					num = 23;
					break;
					IL_01d6:
					num = 52;
					break;
					IL_064e:
					num = 24;
					break;
					IL_0553:
					num = 14;
					break;
				}
			}
		}
	}
}

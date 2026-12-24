namespace VGame.UniScript.Impl
{
	[Name("排除状态", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	public class CT_ExcludeFSMState : ConditionTask, IMemoryPackable<CT_ExcludeFSMState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_ExcludeFSMStateFormatter : MemoryPackFormatter<CT_ExcludeFSMState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ExcludeFSMState value)
			{
				CT_ExcludeFSMState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_ExcludeFSMState value)
			{
				CT_ExcludeFSMState.Deserialize(ref reader, ref value);
			}
		}

		[Name("获取敌方", 0)]
		[fsSerializeAs("ise")]
		[MemoryPackOrder(0)]
		public bool isEnemy;

		[Name("排除列表", 0)]
		[fsSerializeAs("es")]
		[MemoryPackOrder(1)]
		public List<cfg.action.EActionType> excludeStates = new List<cfg.action.EActionType>();

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0025;
				IL_0025:
				num = 2;
				goto IL_0008;
				IL_0008:
				object obj = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					case 2:
						text2 = (isEnemy ? "Enemy" : "Self");
						goto IL_005f;
					case 1:
					{
						string text = ZString.Concat((string)(obj), (string)("排除"));
						List<cfg.action.EActionType>.Enumerator enumerator = excludeStates.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return text;
									}
									break;
								}
								text += enumerator.Current;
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
					IL_005f:
					obj = text2;
					num = 1;
				}
				TraceRt.E0((427959217));
				goto IL_0025;
			}
		}

		static CT_ExcludeFSMState()
		{
			CT_ExcludeFSMState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2056_default;
			__obf_state_2056_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.action.EActionType>())
				{
					goto __obf_state_2056_3;
				}
				return;
			__obf_state_2056_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ExcludeFSMState>)(new CT_ExcludeFSMStateFormatter()));
				goto IL_00bc;
			__obf_state_2056_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ExcludeFSMState[]>())
				{
					goto __obf_state_2056_2;
				}
				goto IL_007f;
			__obf_state_2056_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ExcludeFSMState>())
				{
					goto __obf_state_2056_5;
				}
				goto IL_00bc;
			__obf_state_2056_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ExcludeFSMState[]>)(new ArrayFormatter<CT_ExcludeFSMState>()));
				goto IL_007f;
			__obf_state_2056_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.action.EActionType>)(new UnmanagedFormatter<cfg.action.EActionType>()));
				return;
			__obf_state_2056_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.action.EActionType>>)(new ListFormatter<cfg.action.EActionType>()));
				goto IL_0053;
			__obf_state_2056_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.action.EActionType>>())
					{
						goto __obf_state_2056_6;
					}
					goto IL_0053;
				}
			IL_0053:
				goto __obf_state_2056_4;
			IL_00bc:
				goto __obf_state_2056_1;
			IL_007f:
				goto __obf_state_2056_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ExcludeFSMState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.isEnemy);
			writer.WriteValue(in value.excludeStates);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_ExcludeFSMState? value)
		{
			int num = 37;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			bool invert = default;
			bool isUserDisabled = default;
			bool flag = default;
			List<cfg.action.EActionType> list = default;
			CT_ExcludeFSMState cT_ExcludeFSMState = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 30:
					b = (byte)num2;
					num = ((b2 != b) ? 19 : 24);
					break;
				case 38:
					value.Invert = invert;
					goto IL_0175;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out isUserDisabled, out invert, out flag);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.action.EActionType>>();
					goto IL_02ae;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b2 != 4)
					{
					}
					goto IL_04ba;
				case 36:
					if (value != null)
					{
						goto IL_0160;
					}
					goto IL_02ae;
				case 24:
					num = ((value == null) ? 41 : 27);
					break;
				case 9:
					if (2 <= b2)
					{
						num = 11;
						break;
					}
					goto IL_00e6;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 21;
						break;
					}
					goto IL_04ba;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b2))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 28);
					}
					else
					{
						num = 14;
					}
					break;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 20;
						break;
					}
					goto IL_04ba;
				case 10:
					if (3 <= b2)
					{
						num = 17;
						break;
					}
					goto IL_02ba;
				case 4:
					if ((1) <= b2)
					{
						num = 0;
						break;
					}
					goto IL_01b5;
				case 13:
					if (3 <= b2)
					{
						num = 33;
						break;
					}
					goto IL_0131;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b2)
					{
						num = 6;
						break;
					}
					goto IL_061f;
				case 35:
					if ((1) <= b2)
					{
						num = 40;
						break;
					}
					goto IL_03dc;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_01b5;
				case 1:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					list = null;
					goto IL_053f;
				case 14:
					value = null;
					goto IL_061f;
				case 19:
					num = ((b2 > b) ? 26 : 29);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b2 != 3)
					{
						num = 2;
						break;
					}
					goto IL_04ba;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b2 != 3)
					{
						num = 23;
						break;
					}
					goto IL_04ba;
				case 5:
					return;
				case 40:
					value._isUserDisabled = isUserDisabled;
					goto IL_03dc;
				case 32:
					if (2 <= b2)
					{
						num = 38;
						break;
					}
					goto IL_0175;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.isEnemy = flag;
					value.excludeStates = list;
					goto IL_061f;
				case 28:
					num3 = 4;
					goto IL_0683;
				case 29:
					num = ((value == null) ? 1 : 25);
					break;
				case 11:
					value.Invert = invert;
					goto IL_00e6;
				case 17:
					value.isEnemy = flag;
					goto IL_02ba;
				case 8:
					num3 = 4;
					goto IL_0683;
				case 33:
					value.isEnemy = flag;
					goto IL_0131;
				case 3:
					if (4 <= b2)
					{
						num = 22;
						break;
					}
					goto IL_061f;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b2 != (1))
					{
						num = 7;
						break;
					}
					goto IL_04ba;
				case 25:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					list = value.excludeStates;
					goto IL_053f;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					ExprUtility.Add((2018297415), (-2018297411));
					goto IL_04ba;
				case 42:
				{
					CT_ExcludeFSMState? obj = value;
					if (obj == null)
					{
						cT_ExcludeFSMState = obj;
						num = 5;
					}
					else
					{
						cT_ExcludeFSMState = obj;
						num = 15;
					}
					break;
				}
				case 22:
					value.excludeStates = list;
					goto IL_061f;
				case 31:
					value = new CT_ExcludeFSMState();
					num = (MemoryPackSerializer.release ? 35 : 4);
					break;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b2 != 2)
					{
						num = 16;
						break;
					}
					goto IL_04ba;
				case 27:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					list = value.excludeStates;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_0160;
				case 26:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_ExcludeFSMState)), ((b)), ((b2)));
					goto IL_061f;
				case 6:
					value.excludeStates = list;
					goto IL_061f;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_ExcludeFSMState)).OnAfterDeserialize();
						return;
					}
					IL_0131:
					num = 3;
					break;
					IL_0175:
					num = 10;
					break;
					IL_01b5:
					num = 32;
					break;
					IL_02ba:
					num = 39;
					break;
					IL_0683:
					num2 = num3;
					num = 30;
					break;
					IL_0160:
					num = 18;
					break;
					IL_04ba:
					num = 36;
					break;
					IL_053f:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 12);
						break;
					}
					goto IL_04ba;
					IL_02ae:
					num = 31;
					break;
					IL_03dc:
					num = 9;
					break;
					IL_00e6:
					num = 13;
					break;
					IL_061f:
					num = 42;
					break;
				}
			}
		}
	}
}

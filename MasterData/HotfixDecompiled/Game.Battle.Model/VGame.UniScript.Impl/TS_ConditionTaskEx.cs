namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("ConditionTask")]
	[HasRefreshButton]
	[MemoryPackable(GenerateType.Object)]
	public class TS_ConditionTaskEx : ATargetScriptBase, IMemoryPackable<TS_ConditionTaskEx>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TS_ConditionTaskExFormatter : MemoryPackFormatter<TS_ConditionTaskEx>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ConditionTaskEx value)
			{
				TS_ConditionTaskEx.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TS_ConditionTaskEx value)
			{
				TS_ConditionTaskEx.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ConditionTask")]
		[MemoryPackOrder(0)]
		public ConditionTask conditionTask;

		public override string name
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_005d;
				IL_005d:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						if (conditionTask != null)
						{
							goto IL_003c;
						}
						return "NULL";
					case 2:
						return ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditionTask)).name;
					}
					break;
					IL_003c:
					num = 2;
				}
				TraceRt.E0((ExprUtility.Add((2053151743), (-1985019683))));
				goto IL_005d;
			}
		}

		public override string description
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_001c;
				IL_001c:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						if (conditionTask != null)
						{
							goto IL_0024;
						}
						return "NULL";
					case 0:
						return ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditionTask)).description;
					}
					break;
					IL_0024:
					num = 0;
				}
				TraceRt.E0((420192889));
				goto IL_001c;
			}
		}

		protected override void NodeOnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0038;
			IL_0038:
			num = 3;
			goto IL_0009;
			IL_0009:
			string key = default;
			FieldInfo field = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_inputPortValues != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					if (conditionTask != null)
					{
						num = 1;
						continue;
					}
					return;
				case 2:
				{
					Dictionary<string, object>.Enumerator enumerator = _inputPortValues.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									key = enumerator.Current.Key;
									field = conditionTask.GetType().GetField(key, (BindingFlags)ExprUtility.Add((-225272162), (225272183)));
									if (!(field == null))
									{
										num = 0;
										continue;
									}
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 0:
									field.SetValue(conditionTask, _inputPortValues[key]);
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
			TraceRt.E0((535064885));
			goto IL_0038;
		}

		public void SetAction(ConditionTask action)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			TS_ConditionTaskEx tS_ConditionTaskEx = default;
			ConditionTask conditionTask = default;
			while (true)
			{
				TS_ConditionTaskEx tS_ConditionTaskEx2;
				ConditionTask conditionTask2;
				switch (num)
				{
				case 2:
					tS_ConditionTaskEx2 = tS_ConditionTaskEx;
					conditionTask2 = conditionTask;
					TraceRt.WO((conditionTask2), (297914828));
					goto IL_007a;
				case 3:
					tS_ConditionTaskEx2 = this;
					conditionTask2 = action;
					if (TraceRt.On)
					{
						conditionTask = conditionTask2;
						tS_ConditionTaskEx = tS_ConditionTaskEx2;
						num = 2;
						continue;
					}
					goto IL_007a;
				case 1:
					{
						tS_ConditionTaskEx.conditionTask = conditionTask;
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(action)).SetOwnerSystem((ITaskSystem)(((Node)(this)).graph));
						((FlowNode)(this)).GatherPorts();
						return;
					}
					IL_007a:
					conditionTask = conditionTask2;
					tS_ConditionTaskEx = tS_ConditionTaskEx2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((182224254));
			goto IL_0020;
		}

		static TS_ConditionTaskEx()
		{
			TS_ConditionTaskEx.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2218_default;
			__obf_state_2218_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ConditionTaskEx[]>)(new ArrayFormatter<TS_ConditionTaskEx>()));
				goto IL_0026;
			__obf_state_2218_3:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2218_1;
				}
				return;
			__obf_state_2218_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<TS_ConditionTaskEx>)(new TS_ConditionTaskExFormatter()));
				goto IL_0065;
			__obf_state_2218_4:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ConditionTaskEx[]>())
				{
					goto __obf_state_2218_5;
				}
				goto IL_0026;
			__obf_state_2218_default:
				if (!MemoryPackFormatterProvider.IsRegistered<TS_ConditionTaskEx>())
				{
					goto __obf_state_2218_0;
				}
				goto IL_0065;
			__obf_state_2218_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2218_3;
			IL_0065:
				goto __obf_state_2218_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TS_ConditionTaskEx? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteValue(in value.conditionTask);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TS_ConditionTaskEx? value)
		{
			int num = 27;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int iD = default;
			ConditionTask conditionTask = default;
			int num2 = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					value = null;
					return;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 41;
						break;
					}
					goto IL_06ad;
				case 17:
					if (5 <= b)
					{
						num = 9;
						break;
					}
					goto IL_06b9;
				case 12:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					conditionTask = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<ConditionTask>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0367;
				case 52:
					value._UID = uID;
					goto IL_0534;
				case 19:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_06ad;
				case 20:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					conditionTask = null;
					num2 = 0;
					goto IL_081e;
				case 18:
					if (3 <= b)
					{
						num = 55;
						break;
					}
					goto IL_042e;
				case 24:
					value._UID = uID;
					goto IL_02a2;
				case 22:
					if (8 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 35:
					value._ID = iD;
					goto IL_0446;
				case 30:
					if (value != null)
					{
						goto IL_02ba;
					}
					goto IL_0367;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 39;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 6;
					break;
				case 26:
					value._grouptag = grouptag;
					goto IL_07a7;
				case 48:
					if (2 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0145;
				case 42:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_07cd;
				case 51:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_066d;
				case 23:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					conditionTask = value.conditionTask;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_02ba;
				case 11:
					num = ((value == null) ? 12 : 23);
					break;
				case 6:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 11);
					break;
				case 25:
					value._name = text;
					goto IL_0655;
				case 61:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 29;
						break;
					}
					goto IL_06ad;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 61;
						break;
					}
					goto IL_06ad;
				case 31:
					if (2 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0655;
				case 43:
					value.conditionTask = conditionTask;
					goto IL_01f8;
				case 29:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 15;
						break;
					}
					goto IL_06ad;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 8)
					{
					}
					goto IL_06ad;
				case 45:
					value = new TS_ConditionTaskEx();
					num = ((!MemoryPackSerializer.release) ? 54 : 3);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 0;
						break;
					}
					goto IL_06ad;
				case 53:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_06ad;
				case 33:
					value._name = text;
					goto IL_0145;
				case 2:
					num = ((value == null) ? 20 : 28);
					break;
				case 9:
					value._ID = iD;
					goto IL_06b9;
				case 59:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 47;
						break;
					}
					goto IL_0829;
				case 16:
					value._inputPortValues = inputPortValues;
					goto IL_05f8;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 8;
					goto IL_06ad;
				case 58:
					if (8 <= b)
					{
						num = 57;
						break;
					}
					return;
				case 32:
					value._inputPortValues = inputPortValues;
					goto IL_07cd;
				case 3:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_02a2;
				case 57:
					value.nodeIndex = num2;
					return;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 13;
						break;
					}
					goto IL_06ad;
				case 47:
					value._tag = text2;
					goto IL_0829;
				case 55:
					value._grouptag = grouptag;
					goto IL_042e;
				case 36:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_01f8;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_06ad;
				case 37:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0446;
				case 40:
					value.conditionTask = conditionTask;
					goto IL_056e;
				case 21:
					value._tag = text2;
					goto IL_066d;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref conditionTask);
					if (b != 7)
					{
						num = 38;
						break;
					}
					goto IL_06ad;
				case 46:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_056e;
				case 44:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.conditionTask = conditionTask;
					value.nodeIndex = num2;
					return;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_06ad;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(TS_ConditionTaskEx)), ((b2)), ((b)));
					return;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0534;
				case 4:
					value.nodeIndex = num2;
					return;
				case 28:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					conditionTask = value.conditionTask;
					num2 = value.nodeIndex;
					goto IL_081e;
				case 1:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 50;
						break;
					}
					goto IL_06ad;
				case 10:
					num = ((b > b2) ? 8 : 2);
					break;
				case 13:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_06ad;
				case 56:
					if (6 <= b)
					{
						num = 16;
						break;
					}
					goto IL_05f8;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 53;
						break;
					}
					goto IL_06ad;
				case 60:
					{
						if (3 <= b)
						{
							num = 26;
							break;
						}
						goto IL_07a7;
					}
					IL_081e:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 7);
						break;
					}
					goto IL_06ad;
					IL_06ad:
					num = 30;
					break;
					IL_066d:
					num = 17;
					break;
					IL_06b9:
					num = 56;
					break;
					IL_07cd:
					num = 46;
					break;
					IL_0145:
					num = 18;
					break;
					IL_056e:
					num = 58;
					break;
					IL_07a7:
					num = 59;
					break;
					IL_0534:
					num = 31;
					break;
					IL_05f8:
					num = 36;
					break;
					IL_0829:
					num = 37;
					break;
					IL_02ba:
					num = 44;
					break;
					IL_0446:
					num = 42;
					break;
					IL_0367:
					num = 45;
					break;
					IL_01f8:
					num = 22;
					break;
					IL_02a2:
					num = 48;
					break;
					IL_0655:
					num = 60;
					break;
					IL_042e:
					num = 51;
					break;
				}
			}
		}
	}
}

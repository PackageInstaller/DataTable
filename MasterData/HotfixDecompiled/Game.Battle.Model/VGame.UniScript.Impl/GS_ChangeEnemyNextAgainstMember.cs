namespace VGame.UniScript.Impl
{
	[Name("换上下一个未拼刀对手", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/技能")]
	[Game.Base.UniScript.CanvasCore.Design.Description("在轮次结算开始前登记本段僵持的后续动作。确认拼中对方前台并结束本段表演后，强制换上第一个未拼刀的成员（在旧角色位置出场，不跳过封印/破防角色，不触发上下场打点）。主位切换成功→已换人；全员都拼过→没得换了。未命中或已取消时不触发输出。清空输入会撤销请求并清空已拼刀记录。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_ChangeEnemyNextAgainstMember : AGlobalScriptBase, IMemoryPackable<GS_ChangeEnemyNextAgainstMember>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GS_ChangeEnemyNextAgainstMemberFormatter : MemoryPackFormatter<GS_ChangeEnemyNextAgainstMember>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ChangeEnemyNextAgainstMember value)
			{
				GS_ChangeEnemyNextAgainstMember.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_ChangeEnemyNextAgainstMember value)
			{
				GS_ChangeEnemyNextAgainstMember.Deserialize(ref reader, ref value);
			}
		}

		[NonSerialized]
		public FlowOutput outChanged;

		[NonSerialized]
		public FlowOutput outNoMore;

		[NonSerialized]
		public List<int> clashedMemberIds = new List<int>();

		[NonSerialized]
		public Unit newMember;

		[NonSerialized]
		public System.Action cancelPendingChange;

		static GS_ChangeEnemyNextAgainstMember()
		{
			GS_ChangeEnemyNextAgainstMember.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2076_default;
			__obf_state_2076_3:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ChangeEnemyNextAgainstMember[]>())
				{
					goto __obf_state_2076_5;
				}
				goto IL_0026;
			__obf_state_2076_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ChangeEnemyNextAgainstMember>)(new GS_ChangeEnemyNextAgainstMemberFormatter()));
				goto IL_005d;
			__obf_state_2076_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2076_0;
				}
				return;
			__obf_state_2076_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_ChangeEnemyNextAgainstMember[]>)(new ArrayFormatter<GS_ChangeEnemyNextAgainstMember>()));
				goto IL_0026;
			__obf_state_2076_default:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_ChangeEnemyNextAgainstMember>())
				{
					goto __obf_state_2076_2;
				}
				goto IL_005d;
			__obf_state_2076_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					return;
				}
			IL_0026:
				goto __obf_state_2076_4;
			IL_005d:
				goto __obf_state_2076_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_ChangeEnemyNextAgainstMember? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_ChangeEnemyNextAgainstMember? value)
		{
			int num = 53;
			Dictionary<string, object> inputPortValues = default;
			byte b = default;
			int num3 = default;
			int num2 = default;
			int iD = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 54:
					if (value != null)
					{
						goto IL_0417;
					}
					goto IL_080e;
				case 50:
					value._inputPortValues = inputPortValues;
					goto IL_010b;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = ((!MemoryPackSerializer.release) ? 7 : 7);
						num = 11;
					}
					else
					{
						num = 23;
					}
					break;
				case 2:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_025f;
				case 44:
					value.nodeIndex = num2;
					return;
				case 8:
					if (5 <= b)
					{
						num = 35;
						break;
					}
					goto IL_056e;
				case 33:
					value._tag = text2;
					goto IL_053e;
				case 24:
					if (6 <= b)
					{
						num = 50;
						break;
					}
					goto IL_010b;
				case 7:
					value.nodeIndex = num2;
					return;
				case 47:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					num2 = 0;
					goto IL_085f;
				case 36:
					num = ((value != null) ? 27 : 25);
					break;
				case 29:
					value = new GS_ChangeEnemyNextAgainstMember();
					num = ((!MemoryPackSerializer.release) ? 4 : 0);
					break;
				case 38:
					value._inputPortValues = inputPortValues;
					goto IL_03e9;
				case 11:
					b2 = (byte)num3;
					num = ((b != b2) ? 9 : 36);
					break;
				case 26:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_02a2;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_080e;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0417;
				case 20:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_053e;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 7;
					goto IL_02a2;
				case 19:
					value._name = text;
					goto IL_0532;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 40;
						break;
					}
					goto IL_02a2;
				case 10:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_02a2;
				case 23:
					value = null;
					return;
				case 6:
					if (2 <= b)
					{
						num = 45;
						break;
					}
					goto IL_048e;
				case 43:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_ChangeEnemyNextAgainstMember)), ((b2)), ((b)));
					return;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_02a2;
				case 9:
					num = ((b <= b2) ? 41 : 43);
					break;
				case 49:
					value._UID = uID;
					goto IL_015f;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 15;
						break;
					}
					goto IL_02a2;
				case 35:
					value._ID = iD;
					goto IL_056e;
				case 16:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.nodeIndex = num2;
					return;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 52;
						break;
					}
					goto IL_02a2;
				case 0:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 39;
						break;
					}
					goto IL_05af;
				case 48:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_02a2;
				case 31:
					if (3 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0253;
				case 40:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 7)
					{
					}
					goto IL_02a2;
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 10;
						break;
					}
					goto IL_02a2;
				case 42:
					value._grouptag = grouptag;
					goto IL_0253;
				case 5:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 48;
						break;
					}
					goto IL_02a2;
				case 39:
					value._UID = uID;
					goto IL_05af;
				case 1:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_070d;
				case 17:
					value._tag = text2;
					goto IL_04fc;
				case 51:
					if (7 <= b)
					{
						num = 7;
						break;
					}
					return;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 30;
						break;
					}
					goto IL_02a2;
				case 32:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					num2 = value.nodeIndex;
					goto IL_085f;
				case 21:
					value._grouptag = grouptag;
					goto IL_070d;
				case 3:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0532;
				case 4:
					if ((1) <= b)
					{
						num = 49;
						break;
					}
					goto IL_015f;
				case 37:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_02a2;
				case 45:
					value._name = text;
					goto IL_048e;
				case 34:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					return;
				case 12:
					value._ID = iD;
					goto IL_025f;
				case 41:
					num = ((value == null) ? 47 : 32);
					break;
				case 13:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_04fc;
				case 28:
					if (6 <= b)
					{
						num = 38;
						break;
					}
					goto IL_03e9;
				case 30:
					{
						((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
						if (b != 5)
						{
							num = 55;
							break;
						}
						goto IL_02a2;
					}
					IL_080e:
					num = 29;
					break;
					IL_056e:
					num = 24;
					break;
					IL_03e9:
					num = 51;
					break;
					IL_04fc:
					num = 2;
					break;
					IL_070d:
					num = 13;
					break;
					IL_025f:
					num = 28;
					break;
					IL_0253:
					num = 20;
					break;
					IL_085f:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 18 : 26);
						break;
					}
					goto IL_02a2;
					IL_05af:
					num = 3;
					break;
					IL_015f:
					num = 6;
					break;
					IL_010b:
					num = 34;
					break;
					IL_02a2:
					num = 54;
					break;
					IL_048e:
					num = 31;
					break;
					IL_0417:
					num = 16;
					break;
					IL_0532:
					num = 1;
					break;
					IL_053e:
					num = 8;
					break;
				}
			}
		}
	}
}

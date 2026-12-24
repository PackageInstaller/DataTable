namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("解锁成就", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/ServersCmd")]
	[Color("3a8c21", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class AchievementNode : StoryCmdNodeBase, IStoryServersCmdNode, IMemoryPackable<AchievementNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AchievementNodeFormatter : MemoryPackFormatter<AchievementNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AchievementNode value)
			{
				AchievementNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AchievementNode value)
			{
				AchievementNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AchievementID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("成就ID", 0)]
		[MemoryPackOrder(1)]
		public int AchievementID;

		private const int CmdID = 8;

		public override StoryServersCmdData GetCmdData()
		{
			return new StoryServersCmdData(CmdNodeID, ExclusionGroup, 8)
			{
				args = { (object)AchievementID }
			};
		}

		static AchievementNode()
		{
			AchievementNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_887_default;
			__obf_state_887_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AchievementNode>)(new AchievementNodeFormatter()));
				goto IL_009b;
			__obf_state_887_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				return;
			__obf_state_887_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_887_0;
				}
				return;
			__obf_state_887_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AchievementNode>())
				{
					goto __obf_state_887_3;
				}
				goto IL_009b;
			__obf_state_887_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AchievementNode[]>)(new ArrayFormatter<AchievementNode>()));
				goto IL_00a6;
			__obf_state_887_5:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AchievementNode[]>())
					{
						goto __obf_state_887_1;
					}
					goto IL_00a6;
				}
			IL_00a6:
				goto __obf_state_887_4;
			IL_009b:
				goto __obf_state_887_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AchievementNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((-201418147), (201418157)) : ExprUtility.Add((-201418147), (201418157)));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.CmdNodeID, in value.ExclusionGroup, in value.AchievementID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AchievementNode? value)
		{
			int num = 55;
			int cmdNodeID = default;
			string grouptag = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			int exclusionGroup = default;
			int achievementID = default;
			int num3 = default;
			string uID = default;
			string text = default;
			string text2 = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					num2 = 10;
					goto IL_0cb3;
				case 43:
					value._grouptag = grouptag;
					goto IL_08b3;
				case 53:
					value.CmdNodeID = cmdNodeID;
					goto IL_04d6;
				case 11:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					achievementID = value.AchievementID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&achievementID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_04ee;
				case 0:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0705;
				case 75:
					if (10 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 30:
					value._tag = text2;
					goto IL_0afd;
				case 16:
					value.nodeIndex = num3;
					return;
				case 20:
					value._name = text;
					goto IL_0bf4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 7 : 63);
					}
					else
					{
						num = 57;
					}
					break;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_0476;
				case 1:
					if (7 <= b)
					{
						num = 41;
						break;
					}
					goto IL_04ca;
				case 52:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 49;
						break;
					}
					goto IL_0476;
				case 59:
					b2 = (byte)num4;
					num = ((b == b2) ? 48 : 56);
					break;
				case 67:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					cmdNodeID = 0;
					exclusionGroup = ExprUtility.Multiply((-1691519837), (0));
					achievementID = 0;
					num3 = 0;
					goto IL_06ab;
				case 6:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_034e;
				case 63:
					num2 = 10;
					goto IL_0cb3;
				case 35:
					if (4 <= b)
					{
						num = 60;
						break;
					}
					goto IL_05bd;
				case 48:
					num = ((value != null) ? 11 : 71);
					break;
				case 73:
					value._ID = iD;
					goto IL_0ac0;
				case 41:
					value.CmdNodeID = cmdNodeID;
					goto IL_04ca;
				case 38:
					if (5 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0444;
				case 2:
					if (10 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 52;
						break;
					}
					goto IL_0476;
				case 14:
					value._inputPortValues = inputPortValues;
					goto IL_07b5;
				case 61:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0818;
				case 18:
					if (9 <= b)
					{
						num = 65;
						break;
					}
					goto IL_0535;
				case 34:
					value._UID = uID;
					goto IL_034e;
				case 26:
					if (value != null)
					{
						goto IL_04ee;
					}
					goto IL_07cd;
				case 17:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0476;
				case 40:
					if (6 <= b)
					{
						num = 70;
						break;
					}
					goto IL_0315;
				case 5:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0bf4;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 10;
					goto IL_0476;
				case 51:
					if (7 <= b)
					{
						num = 53;
						break;
					}
					goto IL_04d6;
				case 39:
					value = new AchievementNode();
					num = (MemoryPackSerializer.release ? 61 : 6);
					break;
				case 64:
					value.AchievementID = achievementID;
					goto IL_05ef;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&cmdNodeID)));
					if (b != 7)
					{
						num = 27;
						break;
					}
					goto IL_0476;
				case 65:
					value.AchievementID = achievementID;
					goto IL_0535;
				case 22:
					if (5 <= b)
					{
						num = 73;
						break;
					}
					goto IL_0ac0;
				case 69:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0438;
				case 46:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 37;
						break;
					}
					goto IL_0476;
				case 23:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 46;
						break;
					}
					goto IL_0476;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.CmdNodeID = cmdNodeID;
					value.ExclusionGroup = exclusionGroup;
					value.AchievementID = achievementID;
					value.nodeIndex = num3;
					return;
				case 8:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 17;
						break;
					}
					goto IL_0476;
				case 66:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0476;
				case 57:
					value = null;
					return;
				case 19:
					value._name = text;
					goto IL_0178;
				case 24:
					if (4 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0afd;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 32;
						break;
					}
					goto IL_0476;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&achievementID)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_0476;
				case 4:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0bad;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 31;
						break;
					}
					goto IL_0476;
				case 33:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					cmdNodeID = value.CmdNodeID;
					exclusionGroup = value.ExclusionGroup;
					achievementID = value.AchievementID;
					num3 = value.nodeIndex;
					goto IL_06ab;
				case 45:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0178;
				case 50:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 58;
						break;
					}
					goto IL_0476;
				case 71:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, int, int>(out *(int*)((UIntPtr)(&cmdNodeID)), out *(int*)((UIntPtr)(&exclusionGroup)), out *(int*)((UIntPtr)(&achievementID)), out *(int*)((UIntPtr)(&num3)));
					goto IL_07cd;
				case 13:
					value.nodeIndex = num3;
					return;
				case 58:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 23;
						break;
					}
					goto IL_0476;
				case 72:
					num = ((value == null) ? 67 : 33);
					break;
				case 60:
					value._tag = text2;
					goto IL_05bd;
				case 9:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_07b5;
				case 28:
					value._grouptag = grouptag;
					goto IL_0bad;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 10)
					{
					}
					goto IL_0476;
				case 54:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AchievementNode)), ((b2)), ((b)));
					return;
				case 74:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&achievementID)));
					if (b != 9)
					{
						num = 25;
						break;
					}
					goto IL_0476;
				case 36:
					if (9 <= b)
					{
						num = 64;
						break;
					}
					goto IL_05ef;
				case 56:
					num = ((b <= b2) ? 72 : 54);
					break;
				case 15:
					if (8 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0705;
				case 3:
					value.ExclusionGroup = exclusionGroup;
					goto IL_0438;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 62;
						break;
					}
					goto IL_0476;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 66;
						break;
					}
					goto IL_0476;
				case 68:
					value._ID = iD;
					goto IL_0444;
				case 42:
					value._UID = uID;
					goto IL_0818;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&exclusionGroup)));
					if (b != 8)
					{
						num = 74;
						break;
					}
					goto IL_0476;
				case 70:
					value._inputPortValues = inputPortValues;
					goto IL_0315;
				case 10:
					{
						if (3 <= b)
						{
							num = 43;
							break;
						}
						goto IL_08b3;
					}
					IL_08b3:
					num = 35;
					break;
					IL_0444:
					num = 9;
					break;
					IL_0ac0:
					num = 40;
					break;
					IL_0bf4:
					num = 4;
					break;
					IL_05bd:
					num = 22;
					break;
					IL_034e:
					num = 45;
					break;
					IL_0bad:
					num = 24;
					break;
					IL_06ab:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 8 : 50);
						break;
					}
					goto IL_0476;
					IL_0afd:
					num = 38;
					break;
					IL_0178:
					num = 10;
					break;
					IL_0cb3:
					num4 = num2;
					num = 59;
					break;
					IL_0705:
					num = 36;
					break;
					IL_0438:
					num = 18;
					break;
					IL_05ef:
					num = 75;
					break;
					IL_04ee:
					num = 21;
					break;
					IL_04ca:
					num = 69;
					break;
					IL_0315:
					num = 51;
					break;
					IL_0476:
					num = 26;
					break;
					IL_07cd:
					num = 39;
					break;
					IL_0535:
					num = 2;
					break;
					IL_04d6:
					num = 15;
					break;
					IL_0818:
					num = 5;
					break;
					IL_07b5:
					num = 1;
					break;
				}
			}
		}
	}
}

namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("左上角提示", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("2f6fb5", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class ShowLeftTopTipsNode : TriggerNode, IMemoryPackable<ShowLeftTopTipsNode>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ShowLeftTopTipsNodeFormatter : MemoryPackFormatter<ShowLeftTopTipsNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowLeftTopTipsNode value)
			{
				ShowLeftTopTipsNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ShowLeftTopTipsNode value)
			{
				ShowLeftTopTipsNode.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("TextID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("提示文本", 0)]
		[MemoryPackOrder(1)]
		[PreViewTextIDField]
		public int TextID;

		[fsSerializeAs("TipsStatus")]
		[Game.Base.UniScript.CanvasCore.Design.Name("底色", 0)]
		[MemoryPackOrder(2)]
		public ELeftTopTipsStatus TipsStatus;

		[fsSerializeAs("Icon")]
		[Game.Base.UniScript.CanvasCore.Design.Name("图标", 0)]
		[MemoryPackOrder(3)]
		public ELeftTopTipsIcon Icon;

		[fsSerializeAs("Duration")]
		[Game.Base.UniScript.CanvasCore.Design.Name("停留时长(ms)", 0)]
		[MemoryPackOrder(4)]
		public int Duration = 3000;

		[fsSerializeAs("UseStatusIcon")]
		[Game.Base.UniScript.CanvasCore.Design.Name("使用状态图标", 0)]
		[MemoryPackOrder(5)]
		public bool UseStatusIcon;

		[fsSerializeAs("StatusID")]
		[Game.Base.UniScript.CanvasCore.Design.Name("状态ID", 0)]
		[MemoryPackOrder(6)]
		public int StatusID;

		static ShowLeftTopTipsNode()
		{
			ShowLeftTopTipsNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!MemoryPackFormatterProvider.IsRegistered<ELeftTopTipsIcon>())
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ELeftTopTipsIcon>)(new UnmanagedFormatter<ELeftTopTipsIcon>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<ShowLeftTopTipsNode>())
					{
						num = 7;
						continue;
					}
					break;
				case 8:
					if (!MemoryPackFormatterProvider.IsRegistered<ShowLeftTopTipsNode[]>())
					{
						num = 0;
						continue;
					}
					goto IL_0085;
				case 2:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ELeftTopTipsStatus>)(new UnmanagedFormatter<ELeftTopTipsStatus>()));
					goto IL_009b;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_00b7;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowLeftTopTipsNode[]>)(new ArrayFormatter<ShowLeftTopTipsNode>()));
					goto IL_0085;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<ELeftTopTipsStatus>())
					{
						num = 2;
						continue;
					}
					goto IL_009b;
				case 7:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ShowLeftTopTipsNode>)(new ShowLeftTopTipsNodeFormatter()));
					break;
				case 5:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
						{
							num = 3;
							continue;
						}
						goto IL_00b7;
					}
					IL_00b7:
					num = 4;
					continue;
					IL_009b:
					num = 1;
					continue;
					IL_0085:
					num = 5;
					continue;
				}
				num = 8;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ShowLeftTopTipsNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.TextID, in value.TipsStatus, in value.Icon, in value.Duration, in value.UseStatusIcon, in value.StatusID, in value.nodeIndex);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ShowLeftTopTipsNode? value)
		{
			int num = 57;
			byte b = default;
			Dictionary<string, object> inputPortValues = default;
			int statusID = default;
			int num3 = default;
			bool useStatusIcon = default;
			int duration = default;
			ELeftTopTipsStatus tipsStatus = default;
			string uID = default;
			string grouptag = default;
			string text = default;
			int iD = default;
			int textID = default;
			ELeftTopTipsIcon icon = default;
			string text2 = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 52:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 41;
						break;
					}
					goto IL_055d;
				case 15:
					value._inputPortValues = inputPortValues;
					goto IL_0cdf;
				case 59:
					if (9 <= b)
					{
						num = 51;
						break;
					}
					goto IL_030a;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&statusID)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 5;
						break;
					}
					goto IL_055d;
				case 74:
					value.nodeIndex = num3;
					return;
				case 61:
					if (6 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0cdf;
				case 75:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_055d;
				case 69:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 52;
						break;
					}
					goto IL_055d;
				case 3:
					value.UseStatusIcon = useStatusIcon;
					goto IL_0cd3;
				case 64:
					value.Duration = duration;
					goto IL_064c;
				case 66:
					value.TipsStatus = tipsStatus;
					goto IL_0de4;
				case 22:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					textID = value.TextID;
					tipsStatus = value.TipsStatus;
					icon = value.Icon;
					duration = value.Duration;
					useStatusIcon = value.UseStatusIcon;
					statusID = value.StatusID;
					num3 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsStatus>(out *(ELeftTopTipsStatus*)((UIntPtr)(&tipsStatus)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsIcon>(out *(ELeftTopTipsIcon*)((UIntPtr)(&icon)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&duration)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&useStatusIcon)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&statusID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					goto IL_0c8f;
				case 58:
					value.UseStatusIcon = useStatusIcon;
					goto IL_01a7;
				case 72:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_06d7;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ShowLeftTopTipsNode)), ((b2)), ((b)));
					return;
				case 41:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 46;
						break;
					}
					goto IL_055d;
				case 40:
					if (5 <= b)
					{
						num = 30;
						break;
					}
					goto IL_0ace;
				case 76:
					if (2 <= b)
					{
						num = 91;
						break;
					}
					goto IL_0706;
				case 47:
					if (3 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0220;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsStatus>(out *(ELeftTopTipsStatus*)((UIntPtr)(&tipsStatus)));
					if (b != 8)
					{
						num = 29;
						break;
					}
					goto IL_055d;
				case 68:
					if (4 <= b)
					{
						num = 10;
						break;
					}
					goto IL_05c5;
				case 4:
					value.nodeIndex = num3;
					return;
				case 27:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 69;
						break;
					}
					goto IL_055d;
				case 88:
					value.TextID = textID;
					goto IL_0dba;
				case 19:
					if ((12) <= b)
					{
						num = 49;
						break;
					}
					goto IL_06a2;
				case 77:
					value._UID = uID;
					goto IL_053e;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 33;
						break;
					}
					goto IL_055d;
				case 48:
					value._grouptag = grouptag;
					goto IL_0590;
				case 13:
					value._ID = iD;
					goto IL_0282;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 11;
						break;
					}
					goto IL_055d;
				case 83:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&statusID)));
					if (b != (12))
					{
						num = 44;
						break;
					}
					goto IL_055d;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsIcon>(out *(ELeftTopTipsIcon*)((UIntPtr)(&icon)));
					if (b != 9)
					{
						num = 16;
						break;
					}
					goto IL_055d;
				case 70:
					num = ((b <= b2) ? 50 : 2);
					break;
				case 20:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					textID = 0;
					tipsStatus = (ELeftTopTipsStatus)(0);
					icon = (ELeftTopTipsIcon)(0);
					duration = 0;
					useStatusIcon = (byte)(0) != 0;
					statusID = 0;
					num3 = 0;
					goto IL_0bf4;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					_ = 13;
					goto IL_055d;
				case 71:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 21;
						break;
					}
					goto IL_055d;
				case 31:
					value.Duration = duration;
					goto IL_0afc;
				case 87:
					if ((1) <= b)
					{
						num = 77;
						break;
					}
					goto IL_053e;
				case 17:
					value._grouptag = grouptag;
					goto IL_0220;
				case 79:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 64;
						break;
					}
					goto IL_064c;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&duration)));
					if (b != 10)
					{
						num = 1;
						break;
					}
					goto IL_055d;
				case 67:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_055d;
				case 81:
					if (11 <= b)
					{
						num = 58;
						break;
					}
					goto IL_01a7;
				case 86:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_044f;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 13)
					{
					}
					goto IL_055d;
				case 82:
					if (13 <= b)
					{
						num = 4;
						break;
					}
					return;
				case 90:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_09be;
				case 49:
					value.StatusID = statusID;
					goto IL_06a2;
				case 35:
					if (value != null)
					{
						goto IL_0c8f;
					}
					goto IL_0d6c;
				case 24:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, ELeftTopTipsStatus, ELeftTopTipsIcon, int, bool, int, int>(out *(int*)((UIntPtr)(&textID)), out *(ELeftTopTipsStatus*)((UIntPtr)(&tipsStatus)), out *(ELeftTopTipsIcon*)((UIntPtr)(&icon)), out *(int*)((UIntPtr)(&duration)), out *(bool*)((UIntPtr)(&useStatusIcon)), out *(int*)((UIntPtr)(&statusID)), out *(int*)((UIntPtr)(&num3)));
					goto IL_0d6c;
				case 91:
					value._name = text2;
					goto IL_0706;
				case 30:
					value._ID = iD;
					goto IL_0ace;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&useStatusIcon)));
					if (b != 11)
					{
						num = 83;
						break;
					}
					goto IL_055d;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_055d;
				case 8:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					textID = value.TextID;
					tipsStatus = value.TipsStatus;
					icon = value.Icon;
					duration = value.Duration;
					useStatusIcon = value.UseStatusIcon;
					statusID = value.StatusID;
					num3 = value.nodeIndex;
					goto IL_0bf4;
				case 73:
					if (10 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0afc;
				case 80:
					if (13 <= b)
					{
						num = 74;
						break;
					}
					return;
				case 63:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 67;
						break;
					}
					goto IL_055d;
				case 56:
					value.Icon = icon;
					goto IL_05f3;
				case 25:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 71;
						break;
					}
					goto IL_055d;
				case 14:
					if (8 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0de4;
				case 85:
					if ((1) <= b)
					{
						num = 39;
						break;
					}
					goto IL_096c;
				case 53:
					if (5 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0282;
				case 0:
					value._name = text2;
					goto IL_044f;
				case 6:
					value = new ShowLeftTopTipsNode();
					num = ((!MemoryPackSerializer.release) ? 85 : 87);
					break;
				case 89:
					if (7 <= b)
					{
						num = 88;
						break;
					}
					goto IL_0dba;
				case 23:
					value = null;
					return;
				case 50:
					num = ((value != null) ? 8 : 20);
					break;
				case 7:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.TextID = textID;
					value.TipsStatus = tipsStatus;
					value.Icon = icon;
					value.Duration = duration;
					value.UseStatusIcon = useStatusIcon;
					value.StatusID = statusID;
					value.nodeIndex = num3;
					return;
				case 55:
					value._tag = text;
					goto IL_0bda;
				case 39:
					value._UID = uID;
					goto IL_096c;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&textID)));
					if (b != 7)
					{
						num = 18;
						break;
					}
					goto IL_055d;
				case 9:
					value.StatusID = statusID;
					goto IL_09be;
				case 42:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0590;
				case 51:
					value.Icon = icon;
					goto IL_030a;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&useStatusIcon)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 37;
						break;
					}
					goto IL_055d;
				case 26:
					value._inputPortValues = inputPortValues;
					goto IL_0df0;
				case 21:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 63;
						break;
					}
					goto IL_055d;
				case 45:
					b2 = (byte)num2;
					num = ((b != b2) ? 70 : 43);
					break;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&duration)));
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 38;
						break;
					}
					goto IL_055d;
				case 65:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 55;
						break;
					}
					goto IL_0bda;
				case 43:
					num = ((value != null) ? 22 : 24);
					break;
				case 78:
					if (6 <= b)
					{
						num = 26;
						break;
					}
					goto IL_0df0;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsStatus>(out *(ELeftTopTipsStatus*)((UIntPtr)(&tipsStatus)));
					if (b != 8)
					{
						num = 62;
						break;
					}
					goto IL_055d;
				case 36:
					value.TipsStatus = tipsStatus;
					goto IL_0c83;
				case 10:
					value._tag = text;
					goto IL_05c5;
				case 28:
					value.TextID = textID;
					goto IL_06d7;
				case 32:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					goto IL_0c83;
				case 84:
					if (9 <= b)
					{
						num = 56;
						break;
					}
					goto IL_05f3;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ELeftTopTipsIcon>(out *(ELeftTopTipsIcon*)((UIntPtr)(&icon)));
					if (b != 9)
					{
						num = 54;
						break;
					}
					goto IL_055d;
				case 60:
					if (11 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0cd3;
				default:
					{
						if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num = 23;
							break;
						}
						num2 = ((!MemoryPackSerializer.release) ? 13 : 13);
						num = 45;
						break;
					}
					IL_0cd3:
					num = 90;
					break;
					IL_0282:
					num = 61;
					break;
					IL_0590:
					num = 68;
					break;
					IL_0c83:
					num = 59;
					break;
					IL_030a:
					num = 73;
					break;
					IL_053e:
					num = 76;
					break;
					IL_06a2:
					num = 80;
					break;
					IL_0dba:
					num = 14;
					break;
					IL_0df0:
					num = 89;
					break;
					IL_0bda:
					num = 53;
					break;
					IL_05c5:
					num = 40;
					break;
					IL_0cdf:
					num = 72;
					break;
					IL_096c:
					num = 86;
					break;
					IL_0220:
					num = 65;
					break;
					IL_05f3:
					num = 79;
					break;
					IL_0706:
					num = 47;
					break;
					IL_0ace:
					num = 78;
					break;
					IL_0d6c:
					num = 6;
					break;
					IL_09be:
					num = 82;
					break;
					IL_044f:
					num = 42;
					break;
					IL_055d:
					num = 35;
					break;
					IL_06d7:
					num = 32;
					break;
					IL_01a7:
					num = 19;
					break;
					IL_0afc:
					num = 60;
					break;
					IL_0bf4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 25 : 75);
						break;
					}
					goto IL_055d;
					IL_0c8f:
					num = 7;
					break;
					IL_0de4:
					num = 84;
					break;
					IL_064c:
					num = 81;
					break;
				}
			}
		}
	}
}

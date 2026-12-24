namespace Vcm.Protocol
{
	public sealed class PkgCacheSetting : IMessage<PkgCacheSetting>, IMessage, IEquatable<PkgCacheSetting>, IDeepCloneable<PkgCacheSetting>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PkgCacheSetting> _parser = new MessageParser<PkgCacheSetting>(() => new PkgCacheSetting());

		private UnknownFieldSet _unknownFields;

		public const int SerialModeFieldNumber = 1;

		private bool serialMode_;

		public const int ZonesvrSerialStartFieldNumber = 2;

		private uint zonesvrSerialStart_;

		public const int ZonesvrSerialEndFieldNumber = 3;

		private uint zonesvrSerialEnd_;

		public const int ScenesvrSerialStartFieldNumber = 4;

		private uint scenesvrSerialStart_;

		public const int ScenesvrSerialEndFieldNumber = 5;

		private uint scenesvrSerialEnd_;

		[DebuggerNonUserCode]
		public static MessageParser<PkgCacheSetting> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PkgCacheSetting.Descriptor;

		[DebuggerNonUserCode]
		public bool SerialMode
		{
			get
			{
				return serialMode_;
			}
			set
			{
				serialMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ZonesvrSerialStart
		{
			get
			{
				return zonesvrSerialStart_;
			}
			set
			{
				zonesvrSerialStart_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ZonesvrSerialEnd
		{
			get
			{
				return zonesvrSerialEnd_;
			}
			set
			{
				zonesvrSerialEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ScenesvrSerialStart
		{
			get
			{
				return scenesvrSerialStart_;
			}
			set
			{
				scenesvrSerialStart_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ScenesvrSerialEnd
		{
			get
			{
				return scenesvrSerialEnd_;
			}
			set
			{
				scenesvrSerialEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PkgCacheSetting()
		{
		}

		[DebuggerNonUserCode]
		public PkgCacheSetting(PkgCacheSetting other)
			: this()
		{
			serialMode_ = other.serialMode_;
			zonesvrSerialStart_ = other.zonesvrSerialStart_;
			zonesvrSerialEnd_ = other.zonesvrSerialEnd_;
			scenesvrSerialStart_ = other.scenesvrSerialStart_;
			scenesvrSerialEnd_ = other.scenesvrSerialEnd_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PkgCacheSetting Clone()
		{
			return new PkgCacheSetting(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PkgCacheSetting)(this)).Equals((PkgCacheSetting)(other as PkgCacheSetting));
		}

		[DebuggerNonUserCode]
		public bool Equals(PkgCacheSetting other)
		{
			int num = ((other == null) ? 3 : 5);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 5:
					num = ((other == this) ? 4 : 13);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					num = ((((PkgCacheSetting)(this)).ScenesvrSerialStart == ((PkgCacheSetting)(other)).ScenesvrSerialStart) ? 11 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 7:
					num = ((((PkgCacheSetting)(this)).ZonesvrSerialEnd == ((PkgCacheSetting)(other)).ZonesvrSerialEnd) ? 0 : 2);
					break;
				case 8:
					return (byte)(0) != 0;
				case 13:
					num = ((((PkgCacheSetting)(this)).SerialMode != ((PkgCacheSetting)(other)).SerialMode) ? 9 : 10);
					break;
				case 11:
					num = ((((PkgCacheSetting)(this)).ScenesvrSerialEnd != ((PkgCacheSetting)(other)).ScenesvrSerialEnd) ? 1 : 6);
					break;
				case 9:
					return (byte)(0) != 0;
				case 10:
					num = ((((PkgCacheSetting)(this)).ZonesvrSerialStart != ((PkgCacheSetting)(other)).ZonesvrSerialStart) ? 12 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((PkgCacheSetting)(this)).ScenesvrSerialStart.GetHashCode();
					goto IL_0059;
				case 10:
					num2 ^= ((PkgCacheSetting)(this)).SerialMode.GetHashCode();
					goto IL_0094;
				case 3:
					num2 ^= ((PkgCacheSetting)(this)).ZonesvrSerialStart.GetHashCode();
					goto IL_0142;
				case 2:
					if (((PkgCacheSetting)(this)).ScenesvrSerialStart != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0059;
				case 1:
					if (((PkgCacheSetting)(this)).ZonesvrSerialEnd != 0)
					{
						num = 11;
						continue;
					}
					goto IL_018d;
				case 9:
					num2 = ExprUtility.Xor((num2), (((PkgCacheSetting)(this)).ScenesvrSerialEnd.GetHashCode()));
					goto IL_014d;
				default:
					num2 = 1;
					if (((PkgCacheSetting)(this)).SerialMode)
					{
						num = 10;
						continue;
					}
					goto IL_0094;
				case 6:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 11:
					num2 ^= ((PkgCacheSetting)(this)).ZonesvrSerialEnd.GetHashCode();
					goto IL_018d;
				case 5:
					if (((PkgCacheSetting)(this)).ZonesvrSerialStart != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0142;
				case 8:
					if (((PkgCacheSetting)(this)).ScenesvrSerialEnd != 0)
					{
						num = 9;
						continue;
					}
					goto IL_014d;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0142:
					num = 1;
					continue;
					IL_0094:
					num = 5;
					continue;
					IL_014d:
					num = 0;
					continue;
					IL_018d:
					num = 2;
					continue;
					IL_0059:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_483_default;
			__obf_state_483_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PkgCacheSetting)(this)).SerialMode ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0193;
			__obf_state_483_1:
				if (((PkgCacheSetting)(this)).ScenesvrSerialStart != 0)
				{
					goto __obf_state_483_9;
				}
				goto IL_0120;
			__obf_state_483_default:
				if (((PkgCacheSetting)(this)).SerialMode)
				{
					goto __obf_state_483_0;
				}
				goto IL_0193;
			__obf_state_483_2:
				if (((PkgCacheSetting)(this)).ScenesvrSerialEnd != 0)
				{
					goto __obf_state_483_10;
				}
				goto IL_00b2;
			__obf_state_483_4:
				if (((PkgCacheSetting)(this)).ZonesvrSerialEnd != 0)
				{
					goto __obf_state_483_11;
				}
				goto IL_0069;
			__obf_state_483_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PkgCacheSetting)(this)).ScenesvrSerialStart));
				goto IL_0120;
			__obf_state_483_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_483_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PkgCacheSetting)(this)).ZonesvrSerialEnd));
				goto IL_0069;
			__obf_state_483_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PkgCacheSetting)(this)).ZonesvrSerialStart));
				goto IL_00cc;
			__obf_state_483_5:
				if (_unknownFields != null)
				{
					goto __obf_state_483_6;
				}
				return;
			__obf_state_483_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PkgCacheSetting)(this)).ScenesvrSerialEnd));
				goto IL_00b2;
			__obf_state_483_8:
				{
					if (((PkgCacheSetting)(this)).ZonesvrSerialStart != 0)
					{
						goto __obf_state_483_3;
					}
					goto IL_00cc;
				}
			IL_00cc:
				goto __obf_state_483_4;
			IL_0193:
				goto __obf_state_483_8;
			IL_0069:
				goto __obf_state_483_1;
			IL_0120:
				goto __obf_state_483_2;
			IL_00b2:
				goto __obf_state_483_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PkgCacheSetting)(this)).ScenesvrSerialStart));
					goto IL_00dc;
				case 0:
					if (((PkgCacheSetting)(this)).ZonesvrSerialStart != 0)
					{
						num = 3;
						continue;
					}
					goto IL_019f;
				case 8:
					if (((PkgCacheSetting)(this)).ZonesvrSerialEnd != 0)
					{
						num = 11;
						continue;
					}
					goto IL_014b;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((PkgCacheSetting)(this)).ZonesvrSerialEnd))))));
					goto IL_014b;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PkgCacheSetting)(this)).ScenesvrSerialEnd));
					goto IL_0041;
				case 9:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((PkgCacheSetting)(this)).ScenesvrSerialEnd != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0041;
				case 10:
					num2 += 2;
					goto IL_0084;
				case 2:
					if (((PkgCacheSetting)(this)).ScenesvrSerialStart != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00dc;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeUInt32Size((((PkgCacheSetting)(this)).ZonesvrSerialStart));
					goto IL_019f;
				default:
					{
						num2 = 0;
						if (((PkgCacheSetting)(this)).SerialMode)
						{
							num = 10;
							continue;
						}
						goto IL_0084;
					}
					IL_014b:
					num = 2;
					continue;
					IL_0084:
					num = 0;
					continue;
					IL_00dc:
					num = 7;
					continue;
					IL_019f:
					num = 8;
					continue;
					IL_0041:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PkgCacheSetting other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_484_default;
			__obf_state_484_default:
				if (((PkgCacheSetting)(other)).SerialMode)
				{
					goto __obf_state_484_9;
				}
				goto IL_0137;
			__obf_state_484_2:
				((PkgCacheSetting)(this)).ZonesvrSerialStart = (((PkgCacheSetting)(other)).ZonesvrSerialStart);
				goto IL_00c3;
			__obf_state_484_8:
				((PkgCacheSetting)(this)).ScenesvrSerialStart = (((PkgCacheSetting)(other)).ScenesvrSerialStart);
				goto IL_012c;
			__obf_state_484_1:
				((PkgCacheSetting)(this)).ScenesvrSerialEnd = (((PkgCacheSetting)(other)).ScenesvrSerialEnd);
				goto IL_003c;
			__obf_state_484_9:
				((PkgCacheSetting)(this)).SerialMode = ((((PkgCacheSetting)(other)).SerialMode ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0137;
			__obf_state_484_5:
				if (((PkgCacheSetting)(other)).ZonesvrSerialStart != 0)
				{
					goto __obf_state_484_2;
				}
				goto IL_00c3;
			__obf_state_484_10:
				if (((PkgCacheSetting)(other)).ScenesvrSerialStart != 0)
				{
					goto __obf_state_484_8;
				}
				goto IL_012c;
			__obf_state_484_0:
				if (((PkgCacheSetting)(other)).ScenesvrSerialEnd != 0)
				{
					goto __obf_state_484_1;
				}
				goto IL_003c;
			__obf_state_484_7:
				((PkgCacheSetting)(this)).ZonesvrSerialEnd = (((PkgCacheSetting)(other)).ZonesvrSerialEnd);
				goto IL_0095;
			__obf_state_484_4:
				if (((PkgCacheSetting)(other)).ZonesvrSerialEnd != 0)
				{
					goto __obf_state_484_7;
				}
				goto IL_0095;
			__obf_state_484_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0095:
				goto __obf_state_484_10;
			IL_00c3:
				goto __obf_state_484_4;
			IL_0137:
				goto __obf_state_484_5;
			IL_003c:
				goto __obf_state_484_3;
			IL_012c:
				goto __obf_state_484_0;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 12:
						((PkgCacheSetting)(this)).ScenesvrSerialEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 0:
						((PkgCacheSetting)(this)).ZonesvrSerialEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 3:
						((PkgCacheSetting)(this)).SerialMode = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 2:
						num = ((num2 != (uint)32) ? 4 : 1);
						continue;
					case 6:
						if (num2 != (uint)16)
						{
							goto IL_01bc;
						}
						num = 9;
						continue;
					case 7:
						num = ((num2 == (uint)8) ? 3 : 6);
						continue;
					default:
						num = ((num2 > (uint)16) ? 5 : 7);
						continue;
					case 5:
						num = ((num2 == (uint)(24)) ? 0 : 2);
						continue;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((PkgCacheSetting)(this)).ScenesvrSerialStart = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 4:
						if (num2 == (uint)(40))
						{
							num = 12;
							continue;
						}
						goto IL_01bc;
					case 9:
						{
							((PkgCacheSetting)(this)).ZonesvrSerialStart = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
							break;
						}
						IL_01bc:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneActBriefInfo : IMessage<ZoneActBriefInfo>, IMessage, IEquatable<ZoneActBriefInfo>, IDeepCloneable<ZoneActBriefInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneActBriefInfo> _parser = new MessageParser<ZoneActBriefInfo>(() => new ZoneActBriefInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int StatusFieldNumber = 2;

		private int status_;

		public const int IsOperableFieldNumber = 3;

		private int isOperable_;

		public const int ActCfgFieldNumber = 11;

		private CActConfig actCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneActBriefInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneActBriefInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsOperable
		{
			get
			{
				return isOperable_;
			}
			set
			{
				isOperable_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CActConfig ActCfg
		{
			get
			{
				return actCfg_;
			}
			set
			{
				actCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneActBriefInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneActBriefInfo(ZoneActBriefInfo other)
		{
			int num = 3;
			ZoneActBriefInfo zoneActBriefInfo3 = default;
			ZoneActBriefInfo zoneActBriefInfo = default;
			object obj = default;
			while (true)
			{
				ZoneActBriefInfo zoneActBriefInfo2;
				object obj2;
				switch (num)
				{
				case 1:
					zoneActBriefInfo2 = zoneActBriefInfo3;
					obj2 = ((CActConfig)(other.actCfg_)).Clone();
					goto IL_0084;
				case 2:
					zoneActBriefInfo2 = zoneActBriefInfo3;
					obj2 = null;
					goto IL_0084;
				case 0:
					{
						zoneActBriefInfo.actCfg_ = (CActConfig)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					zoneActBriefInfo = zoneActBriefInfo2;
					num = 0;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				status_ = other.status_;
				isOperable_ = other.isOperable_;
				if (other.actCfg_ == null)
				{
					zoneActBriefInfo3 = this;
					num = 2;
				}
				else
				{
					zoneActBriefInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneActBriefInfo Clone()
		{
			return new ZoneActBriefInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneActBriefInfo)(this)).Equals((ZoneActBriefInfo)(other as ZoneActBriefInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneActBriefInfo other)
		{
			int num = ((other != null) ? 11 : 10);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 4 : 9);
					break;
				case 1:
					num = ((((ZoneActBriefInfo)(this)).Status != ((ZoneActBriefInfo)(other)).Status) ? 0 : 5);
					break;
				case 3:
					num = (object.Equals(((ZoneActBriefInfo)(this)).ActCfg, ((ZoneActBriefInfo)(other)).ActCfg) ? 6 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 9:
					num = ((((ZoneActBriefInfo)(this)).Id != ((ZoneActBriefInfo)(other)).Id) ? 2 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneActBriefInfo)(this)).IsOperable != ((ZoneActBriefInfo)(other)).IsOperable) ? 8 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					if (actCfg_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00d7;
				case 0:
					num2 ^= ((ZoneActBriefInfo)(this)).Status.GetHashCode();
					goto IL_00ed;
				case 5:
					num2 ^= ((ZoneActBriefInfo)(this)).IsOperable.GetHashCode();
					goto IL_00bd;
				case 2:
					if (((ZoneActBriefInfo)(this)).IsOperable != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00bd;
				case 1:
					if (((ZoneActBriefInfo)(this)).Status != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ed;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneActBriefInfo)(this)).Id != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a7;
				case 8:
					num2 ^= ((ZoneActBriefInfo)(this)).ActCfg.GetHashCode();
					goto IL_00d7;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((ZoneActBriefInfo)(this)).Id.GetHashCode();
						goto IL_00a7;
					}
					IL_00ed:
					num = 2;
					continue;
					IL_00a7:
					num = 1;
					continue;
					IL_00d7:
					num = 4;
					continue;
					IL_00bd:
					num = 6;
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
						goto __obf_state_335_default;
			__obf_state_335_4:
				if (((ZoneActBriefInfo)(this)).IsOperable != 0)
				{
					goto __obf_state_335_8;
				}
				goto IL_004b;
			__obf_state_335_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActBriefInfo)(this)).Id));
				goto IL_00a6;
			__obf_state_335_5:
				if (actCfg_ != null)
				{
					goto __obf_state_335_1;
				}
				goto IL_009b;
			__obf_state_335_9:
				if (((ZoneActBriefInfo)(this)).Status != 0)
				{
					goto __obf_state_335_6;
				}
				goto IL_011b;
			__obf_state_335_0:
				if (_unknownFields != null)
				{
					goto __obf_state_335_2;
				}
				return;
			__obf_state_335_default:
				if (((ZoneActBriefInfo)(this)).Id != 0)
				{
					goto __obf_state_335_3;
				}
				goto IL_00a6;
			__obf_state_335_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActBriefInfo)(this)).IsOperable));
				goto IL_004b;
			__obf_state_335_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneActBriefInfo)(this)).ActCfg));
				goto IL_009b;
			__obf_state_335_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneActBriefInfo)(this)).Status));
				goto IL_011b;
			__obf_state_335_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00a6:
				goto __obf_state_335_9;
			IL_011b:
				goto __obf_state_335_4;
			IL_004b:
				goto __obf_state_335_5;
			IL_009b:
				goto __obf_state_335_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneActBriefInfo)(this)).IsOperable))));
					goto IL_00b7;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActBriefInfo)(this)).Status));
					goto IL_00e3;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneActBriefInfo)(this)).ActCfg));
					goto IL_007e;
				default:
					num2 = 0;
					if (((ZoneActBriefInfo)(this)).Id != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0132;
				case 7:
					if (((ZoneActBriefInfo)(this)).IsOperable != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneActBriefInfo)(this)).Id));
					goto IL_0132;
				case 6:
					if (actCfg_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_007e;
				case 1:
					if (((ZoneActBriefInfo)(this)).Status != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00e3;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00e3:
					num = 7;
					continue;
					IL_00b7:
					num = 6;
					continue;
					IL_0132:
					num = 1;
					continue;
					IL_007e:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneActBriefInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_336_default;
			__obf_state_336_8:
				if (((ZoneActBriefInfo)(other)).Status != 0)
				{
					goto __obf_state_336_6;
				}
				goto IL_00c7;
			__obf_state_336_default:
				if (((ZoneActBriefInfo)(other)).Id != 0)
				{
					goto __obf_state_336_4;
				}
				goto IL_0163;
			__obf_state_336_0:
				((ZoneActBriefInfo)(this)).ActCfg = (CActConfig)(new CActConfig());
				goto IL_0061;
			__obf_state_336_3:
				if (actCfg_ == null)
				{
					goto __obf_state_336_0;
				}
				goto IL_0061;
			__obf_state_336_1:
				((CActConfig)(((ZoneActBriefInfo)(this)).ActCfg)).MergeFrom((CActConfig)(((ZoneActBriefInfo)(other)).ActCfg));
				goto IL_0059;
			__obf_state_336_6:
				((ZoneActBriefInfo)(this)).Status = (((ZoneActBriefInfo)(other)).Status);
				goto IL_00c7;
			__obf_state_336_4:
				((ZoneActBriefInfo)(this)).Id = (((ZoneActBriefInfo)(other)).Id);
				goto IL_0163;
			__obf_state_336_5:
				((ZoneActBriefInfo)(this)).IsOperable = (((ZoneActBriefInfo)(other)).IsOperable);
				goto IL_013f;
			__obf_state_336_2:
				if (((ZoneActBriefInfo)(other)).IsOperable != 0)
				{
					goto __obf_state_336_5;
				}
				goto IL_013f;
			__obf_state_336_10:
				if (other.actCfg_ != null)
				{
					goto __obf_state_336_3;
				}
				goto IL_0059;
			__obf_state_336_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c7:
				goto __obf_state_336_2;
			IL_0163:
				goto __obf_state_336_8;
			IL_013f:
				goto __obf_state_336_10;
			IL_0059:
				goto __obf_state_336_7;
			IL_0061:
				goto __obf_state_336_1;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 > (uint)16) ? 3 : 5);
						continue;
					case 3:
						num = ((num2 != (uint)(24)) ? 0 : 9);
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 2:
						((ZoneActBriefInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)16)
						{
							num = 8;
							continue;
						}
						goto IL_0169;
					case 12:
						((ZoneActBriefInfo)(this)).ActCfg = (CActConfig)(new CActConfig());
						goto IL_0077;
					case 9:
						((ZoneActBriefInfo)(this)).IsOperable = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						if (actCfg_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_0077;
					case 0:
						if (num2 == (uint)90)
						{
							num = 10;
							continue;
						}
						goto IL_0169;
					case 8:
						((ZoneActBriefInfo)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneActBriefInfo)(this)).ActCfg));
						break;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0077:
						num = 4;
						continue;
						IL_0169:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

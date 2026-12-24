namespace Cfg.Commoncondition
{
	public sealed class UsedIPIDFinshScript : IMessage<UsedIPIDFinshScript>, IMessage, IEquatable<UsedIPIDFinshScript>, IDeepCloneable<UsedIPIDFinshScript>, IBufferMessage
	{
		private static readonly MessageParser<UsedIPIDFinshScript> _parser = new MessageParser<UsedIPIDFinshScript>(() => new UsedIPIDFinshScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int IpidNumFieldNumber = 2;

		private int ipidNum_;

		[DebuggerNonUserCode]
		public static MessageParser<UsedIPIDFinshScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.UsedIPIDFinshScript.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IpidNum
		{
			get
			{
				return ipidNum_;
			}
			set
			{
				ipidNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public UsedIPIDFinshScript()
		{
		}

		[DebuggerNonUserCode]
		public UsedIPIDFinshScript(UsedIPIDFinshScript other)
			: this()
		{
			scriptID_ = other.scriptID_;
			ipidNum_ = other.ipidNum_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UsedIPIDFinshScript Clone()
		{
			return new UsedIPIDFinshScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).Equals((Cfg.Commoncondition.UsedIPIDFinshScript)(other as UsedIPIDFinshScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(UsedIPIDFinshScript other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 2);
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					num = ((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum != ((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).IpidNum) ? 0 : 3);
					break;
				case 4:
					num = ((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID != ((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).ScriptID) ? 1 : 6);
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_007c;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 ^= ((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID.GetHashCode();
					goto IL_007c;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum.GetHashCode();
					goto IL_008f;
				case 1:
					{
						if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum != 0)
						{
							num = 2;
							continue;
						}
						goto IL_008f;
					}
					IL_008f:
					num = 4;
					continue;
					IL_007c:
					num = 1;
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
						goto __obf_state_1221_default;
			__obf_state_1221_default:
				if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID != 0)
				{
					goto __obf_state_1221_0;
				}
				goto IL_00a8;
			__obf_state_1221_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID));
				goto IL_00a8;
			__obf_state_1221_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1221_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum));
				goto IL_00d6;
			__obf_state_1221_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1221_4;
				}
				return;
			__obf_state_1221_2:
				{
					if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum != 0)
					{
						goto __obf_state_1221_5;
					}
					goto IL_00d6;
				}
			IL_00a8:
				goto __obf_state_1221_2;
			IL_00d6:
				goto __obf_state_1221_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a2;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID));
					goto IL_00a2;
				case 3:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum))));
					goto IL_0097;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					{
						if (((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0097;
					}
					IL_0097:
					num = 3;
					continue;
					IL_00a2:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UsedIPIDFinshScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1222_default;
			__obf_state_1222_default:
				if (((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).ScriptID != 0)
				{
					goto __obf_state_1222_4;
				}
				goto IL_002c;
			__obf_state_1222_3:
				if (((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).IpidNum != 0)
				{
					goto __obf_state_1222_0;
				}
				goto IL_005b;
			__obf_state_1222_0:
				((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum = (((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).IpidNum);
				goto IL_005b;
			__obf_state_1222_4:
				((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID = (((Cfg.Commoncondition.UsedIPIDFinshScript)(other)).ScriptID);
				goto IL_002c;
			__obf_state_1222_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002c:
				goto __obf_state_1222_3;
			IL_005b:
				goto __obf_state_1222_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					case 4:
						((Cfg.Commoncondition.UsedIPIDFinshScript)(this)).IpidNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}

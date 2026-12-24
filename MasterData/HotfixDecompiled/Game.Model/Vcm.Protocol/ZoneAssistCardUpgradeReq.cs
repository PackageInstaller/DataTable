namespace Vcm.Protocol
{
	public sealed class ZoneAssistCardUpgradeReq : IMessage<ZoneAssistCardUpgradeReq>, IMessage, IEquatable<ZoneAssistCardUpgradeReq>, IDeepCloneable<ZoneAssistCardUpgradeReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAssistCardUpgradeReq> _parser = new MessageParser<ZoneAssistCardUpgradeReq>(() => new ZoneAssistCardUpgradeReq());

		private UnknownFieldSet _unknownFields;

		public const int UpgradeModeFieldNumber = 1;

		private int upgradeMode_;

		public const int CardIdFieldNumber = 2;

		private int cardId_;

		public const int TargetGradeFieldNumber = 3;

		private int targetGrade_;

		public const int CountFieldNumber = 4;

		private int count_;

		public const int ObjIdFieldNumber = 5;

		private int objId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAssistCardUpgradeReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleAssistCardReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAssistCardUpgradeReq.Descriptor;

		[DebuggerNonUserCode]
		public int UpgradeMode
		{
			get
			{
				return upgradeMode_;
			}
			set
			{
				upgradeMode_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TargetGrade
		{
			get
			{
				return targetGrade_;
			}
			set
			{
				targetGrade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Count
		{
			get
			{
				return count_;
			}
			set
			{
				count_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ObjId
		{
			get
			{
				return objId_;
			}
			set
			{
				objId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUpgradeReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUpgradeReq(ZoneAssistCardUpgradeReq other)
			: this()
		{
			upgradeMode_ = other.upgradeMode_;
			cardId_ = other.cardId_;
			targetGrade_ = other.targetGrade_;
			count_ = other.count_;
			objId_ = other.objId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneAssistCardUpgradeReq Clone()
		{
			return new ZoneAssistCardUpgradeReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAssistCardUpgradeReq)(this)).Equals((ZoneAssistCardUpgradeReq)(other as ZoneAssistCardUpgradeReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAssistCardUpgradeReq other)
		{
			int num = ((other == null) ? 10 : 7);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneAssistCardUpgradeReq)(this)).UpgradeMode != ((ZoneAssistCardUpgradeReq)(other)).UpgradeMode) ? 9 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneAssistCardUpgradeReq)(this)).ObjId == ((ZoneAssistCardUpgradeReq)(other)).ObjId) ? 4 : 12);
					break;
				case 1:
					num = ((((ZoneAssistCardUpgradeReq)(this)).CardId != ((ZoneAssistCardUpgradeReq)(other)).CardId) ? 0 : 13);
					break;
				case 12:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneAssistCardUpgradeReq)(this)).TargetGrade != ((ZoneAssistCardUpgradeReq)(other)).TargetGrade) ? 2 : 11);
					break;
				case 3:
					return (byte)(1) != 0;
				case 11:
					num = ((((ZoneAssistCardUpgradeReq)(this)).Count != ((ZoneAssistCardUpgradeReq)(other)).Count) ? 8 : 6);
					break;
				case 7:
					num = ((other != this) ? 5 : 3);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneAssistCardUpgradeReq)(this)).TargetGrade != 0)
					{
						num = 5;
						continue;
					}
					goto IL_014f;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardUpgradeReq)(this)).Count.GetHashCode()));
					goto IL_00b8;
				case 8:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 2:
					num2 ^= ((ZoneAssistCardUpgradeReq)(this)).ObjId.GetHashCode();
					goto IL_0165;
				case 9:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneAssistCardUpgradeReq)(this)).CardId.GetHashCode()));
					goto IL_015a;
				case 5:
					num2 ^= ((ZoneAssistCardUpgradeReq)(this)).TargetGrade.GetHashCode();
					goto IL_014f;
				case 10:
					if (((ZoneAssistCardUpgradeReq)(this)).CardId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_015a;
				case 4:
					if (((ZoneAssistCardUpgradeReq)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				default:
					num2 = 1;
					if (((ZoneAssistCardUpgradeReq)(this)).UpgradeMode != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b5;
				case 3:
					if (((ZoneAssistCardUpgradeReq)(this)).ObjId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0165;
				case 7:
					{
						num2 ^= ((ZoneAssistCardUpgradeReq)(this)).UpgradeMode.GetHashCode();
						goto IL_01b5;
					}
					IL_014f:
					num = 4;
					continue;
					IL_01b5:
					num = 10;
					continue;
					IL_00b8:
					num = 3;
					continue;
					IL_015a:
					num = 0;
					continue;
					IL_0165:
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
						goto __obf_state_461_default;
			__obf_state_461_8:
				if (_unknownFields != null)
				{
					goto __obf_state_461_6;
				}
				return;
			__obf_state_461_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeReq)(this)).CardId));
				goto IL_017c;
			__obf_state_461_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeReq)(this)).ObjId));
				goto IL_020c;
			__obf_state_461_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_461_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeReq)(this)).Count));
				goto IL_0171;
			__obf_state_461_3:
				if (((ZoneAssistCardUpgradeReq)(this)).CardId != 0)
				{
					goto __obf_state_461_5;
				}
				goto IL_017c;
			__obf_state_461_0:
				if (((ZoneAssistCardUpgradeReq)(this)).ObjId != 0)
				{
					goto __obf_state_461_10;
				}
				goto IL_020c;
			__obf_state_461_default:
				if (((ZoneAssistCardUpgradeReq)(this)).UpgradeMode != 0)
				{
					goto __obf_state_461_7;
				}
				goto IL_0201;
			__obf_state_461_2:
				if (((ZoneAssistCardUpgradeReq)(this)).TargetGrade != 0)
				{
					goto __obf_state_461_4;
				}
				goto IL_00e1;
			__obf_state_461_9:
				if (((ZoneAssistCardUpgradeReq)(this)).Count != 0)
				{
					goto __obf_state_461_1;
				}
				goto IL_0171;
			__obf_state_461_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeReq)(this)).TargetGrade));
				goto IL_00e1;
			__obf_state_461_7:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneAssistCardUpgradeReq)(this)).UpgradeMode));
					goto IL_0201;
				}
			IL_020c:
				goto __obf_state_461_8;
			IL_00e1:
				goto __obf_state_461_9;
			IL_0201:
				goto __obf_state_461_3;
			IL_017c:
				goto __obf_state_461_2;
			IL_0171:
				goto __obf_state_461_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeReq)(this)).CardId));
					goto IL_0070;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((ZoneAssistCardUpgradeReq)(this)).ObjId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_012e;
				case 8:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeReq)(this)).Count));
					goto IL_0214;
				case 9:
					if (((ZoneAssistCardUpgradeReq)(this)).CardId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 10:
					if (((ZoneAssistCardUpgradeReq)(this)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0214;
				case 6:
					if (((ZoneAssistCardUpgradeReq)(this)).TargetGrade != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0123;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeReq)(this)).UpgradeMode))));
					goto IL_0156;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeReq)(this)).TargetGrade))))));
					goto IL_0123;
				default:
					num2 = 0;
					if (((ZoneAssistCardUpgradeReq)(this)).UpgradeMode != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0156;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneAssistCardUpgradeReq)(this)).ObjId));
						goto IL_012e;
					}
					IL_0156:
					num = 9;
					continue;
					IL_0070:
					num = 6;
					continue;
					IL_0123:
					num = 10;
					continue;
					IL_012e:
					num = 8;
					continue;
					IL_0214:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAssistCardUpgradeReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_462_default;
			__obf_state_462_10:
				if (((ZoneAssistCardUpgradeReq)(other)).Count != 0)
				{
					goto __obf_state_462_8;
				}
				goto IL_00ff;
			__obf_state_462_6:
				((ZoneAssistCardUpgradeReq)(this)).TargetGrade = (((ZoneAssistCardUpgradeReq)(other)).TargetGrade);
				goto IL_00e9;
			__obf_state_462_default:
				if (((ZoneAssistCardUpgradeReq)(other)).UpgradeMode != 0)
				{
					goto __obf_state_462_4;
				}
				goto IL_005a;
			__obf_state_462_8:
				((ZoneAssistCardUpgradeReq)(this)).Count = (((ZoneAssistCardUpgradeReq)(other)).Count);
				goto IL_00ff;
			__obf_state_462_9:
				((ZoneAssistCardUpgradeReq)(this)).ObjId = (((ZoneAssistCardUpgradeReq)(other)).ObjId);
				goto IL_0052;
			__obf_state_462_3:
				if (((ZoneAssistCardUpgradeReq)(other)).CardId != 0)
				{
					goto __obf_state_462_0;
				}
				goto IL_011d;
			__obf_state_462_5:
				if (((ZoneAssistCardUpgradeReq)(other)).TargetGrade != 0)
				{
					goto __obf_state_462_6;
				}
				goto IL_00e9;
			__obf_state_462_4:
				((ZoneAssistCardUpgradeReq)(this)).UpgradeMode = (((ZoneAssistCardUpgradeReq)(other)).UpgradeMode);
				goto IL_005a;
			__obf_state_462_7:
				if (((ZoneAssistCardUpgradeReq)(other)).ObjId != 0)
				{
					goto __obf_state_462_9;
				}
				goto IL_0052;
			__obf_state_462_0:
				((ZoneAssistCardUpgradeReq)(this)).CardId = (((ZoneAssistCardUpgradeReq)(other)).CardId);
				goto IL_011d;
			__obf_state_462_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e9:
				goto __obf_state_462_10;
			IL_011d:
				goto __obf_state_462_5;
			IL_0052:
				goto __obf_state_462_1;
			IL_00ff:
				goto __obf_state_462_7;
			IL_005a:
				goto __obf_state_462_3;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					default:
						num = ((num2 > (uint)16) ? 4 : 11);
						continue;
					case 10:
						((ZoneAssistCardUpgradeReq)(this)).ObjId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)(40))
						{
							goto IL_011b;
						}
						num = 10;
						continue;
					case 1:
						((ZoneAssistCardUpgradeReq)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((ZoneAssistCardUpgradeReq)(this)).Count = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)32) ? 8 : 12);
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 9 : 0);
						continue;
					case 3:
						if (num2 == (uint)16)
						{
							num = 1;
							continue;
						}
						goto IL_011b;
					case 6:
						((ZoneAssistCardUpgradeReq)(this)).UpgradeMode = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneAssistCardUpgradeReq)(this)).TargetGrade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						{
							num = ((num2 == (uint)8) ? 6 : 3);
							continue;
						}
						IL_011b:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}

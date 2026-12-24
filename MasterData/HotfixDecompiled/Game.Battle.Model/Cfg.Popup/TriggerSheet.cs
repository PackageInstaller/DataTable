namespace Cfg.Popup
{
	public sealed class TriggerSheet : IMessage<TriggerSheet>, IMessage, IEquatable<TriggerSheet>, IDeepCloneable<TriggerSheet>, IBufferMessage
	{
		private static readonly MessageParser<TriggerSheet> _parser = new MessageParser<TriggerSheet>(() => new TriggerSheet());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int GuideIDFieldNumber = 2;

		private int guideID_;

		public const int ConditionGroupIDFieldNumber = 3;

		private int conditionGroupID_;

		public const int CompoundConditionalLogicTypeFieldNumber = 4;

		private int compoundConditionalLogicType_;

		public const int FacePhotoSheetFieldNumber = 5;

		private FacePhotoSheet facePhotoSheet_;

		[DebuggerNonUserCode]
		public static MessageParser<TriggerSheet> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPopupReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TriggerSheet.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GuideID
		{
			get
			{
				return guideID_;
			}
			set
			{
				guideID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ConditionGroupID
		{
			get
			{
				return conditionGroupID_;
			}
			set
			{
				conditionGroupID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CompoundConditionalLogicType
		{
			get
			{
				return compoundConditionalLogicType_;
			}
			set
			{
				compoundConditionalLogicType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FacePhotoSheet FacePhotoSheet
		{
			get
			{
				return facePhotoSheet_;
			}
			set
			{
				facePhotoSheet_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TriggerSheet()
		{
		}

		[DebuggerNonUserCode]
		public TriggerSheet(TriggerSheet other)
		{
			int num = 2;
			TriggerSheet triggerSheet3 = default;
			TriggerSheet triggerSheet = default;
			object obj = default;
			while (true)
			{
				TriggerSheet triggerSheet2;
				object obj2;
				switch (num)
				{
				case 1:
					triggerSheet2 = triggerSheet3;
					obj2 = null;
					goto IL_0096;
				case 3:
					triggerSheet2 = triggerSheet3;
					obj2 = ((FacePhotoSheet)(other.facePhotoSheet_)).Clone();
					goto IL_0096;
				case 0:
					{
						triggerSheet.facePhotoSheet_ = (FacePhotoSheet)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0096:
					obj = obj2;
					triggerSheet = triggerSheet2;
					num = 0;
					continue;
				}
				this..ctor();
				iD_ = other.iD_;
				guideID_ = other.guideID_;
				conditionGroupID_ = other.conditionGroupID_;
				compoundConditionalLogicType_ = other.compoundConditionalLogicType_;
				if (other.facePhotoSheet_ == null)
				{
					triggerSheet3 = this;
					num = 1;
				}
				else
				{
					triggerSheet3 = this;
					num = 3;
				}
			}
		}

		[DebuggerNonUserCode]
		public TriggerSheet Clone()
		{
			return new TriggerSheet(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TriggerSheet)(this)).Equals((TriggerSheet)(other as TriggerSheet));
		}

		[DebuggerNonUserCode]
		public bool Equals(TriggerSheet other)
		{
			int num = ((other != null) ? 8 : 7);
			while (true)
			{
				switch (num)
				{
				case 11:
					return (byte)(0) != 0;
				case 1:
					num = ((((TriggerSheet)(this)).GuideID == ((TriggerSheet)(other)).GuideID) ? 0 : 12);
					break;
				case 2:
					num = ((!object.Equals(((TriggerSheet)(this)).FacePhotoSheet, ((TriggerSheet)(other)).FacePhotoSheet)) ? 13 : 10);
					break;
				case 4:
					num = ((((TriggerSheet)(this)).ID != ((TriggerSheet)(other)).ID) ? 3 : 1);
					break;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((TriggerSheet)(this)).ConditionGroupID == ((TriggerSheet)(other)).ConditionGroupID) ? 9 : 11);
					break;
				case 8:
					num = ((other == this) ? 6 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 9:
					num = ((((TriggerSheet)(this)).CompoundConditionalLogicType == ((TriggerSheet)(other)).CompoundConditionalLogicType) ? 2 : 5);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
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
				case 1:
					if (((TriggerSheet)(this)).GuideID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0087;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((TriggerSheet)(this)).CompoundConditionalLogicType.GetHashCode();
					goto IL_009d;
				case 7:
					num2 ^= ((TriggerSheet)(this)).GuideID.GetHashCode();
					goto IL_0087;
				case 0:
					num2 ^= ((TriggerSheet)(this)).ConditionGroupID.GetHashCode();
					goto IL_0182;
				case 10:
					num2 ^= ((TriggerSheet)(this)).FacePhotoSheet.GetHashCode();
					goto IL_00a8;
				case 8:
					if (facePhotoSheet_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00a8;
				case 11:
					if (((TriggerSheet)(this)).CompoundConditionalLogicType != 0)
					{
						num = 5;
						continue;
					}
					goto IL_009d;
				case 2:
					num2 ^= ((TriggerSheet)(this)).ID.GetHashCode();
					goto IL_01b6;
				case 6:
					if (((TriggerSheet)(this)).ConditionGroupID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0182;
				default:
					{
						num2 = 1;
						if (((TriggerSheet)(this)).ID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_01b6;
					}
					IL_01b6:
					num = 1;
					continue;
					IL_0087:
					num = 6;
					continue;
					IL_00a8:
					num = 3;
					continue;
					IL_0182:
					num = 11;
					continue;
					IL_009d:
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
						goto __obf_state_626_default;
			__obf_state_626_10:
				if (((TriggerSheet)(this)).ConditionGroupID != 0)
				{
					goto __obf_state_626_4;
				}
				goto IL_021e;
			__obf_state_626_default:
				if (((TriggerSheet)(this)).ID != 0)
				{
					goto __obf_state_626_5;
				}
				goto IL_0208;
			__obf_state_626_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_626_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TriggerSheet)(this)).CompoundConditionalLogicType));
				goto IL_00d3;
			__obf_state_626_9:
				if (((TriggerSheet)(this)).CompoundConditionalLogicType != 0)
				{
					goto __obf_state_626_0;
				}
				goto IL_00d3;
			__obf_state_626_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((TriggerSheet)(this)).FacePhotoSheet));
				goto IL_005b;
			__obf_state_626_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TriggerSheet)(this)).ID));
				goto IL_0208;
			__obf_state_626_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TriggerSheet)(this)).GuideID));
				goto IL_003e;
			__obf_state_626_6:
				if (facePhotoSheet_ != null)
				{
					goto __obf_state_626_3;
				}
				goto IL_005b;
			__obf_state_626_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TriggerSheet)(this)).ConditionGroupID));
				goto IL_021e;
			__obf_state_626_1:
				if (((TriggerSheet)(this)).GuideID != 0)
				{
					goto __obf_state_626_7;
				}
				goto IL_003e;
			__obf_state_626_11:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_626_2;
					}
					return;
				}
			IL_021e:
				goto __obf_state_626_9;
			IL_0208:
				goto __obf_state_626_1;
			IL_003e:
				goto __obf_state_626_10;
			IL_005b:
				goto __obf_state_626_11;
			IL_00d3:
				goto __obf_state_626_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TriggerSheet)(this)).ConditionGroupID))));
					goto IL_0186;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					if (facePhotoSheet_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0191;
				case 11:
					if (((TriggerSheet)(this)).GuideID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00de;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TriggerSheet)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_021c;
				case 4:
					if (((TriggerSheet)(this)).CompoundConditionalLogicType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_007c;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TriggerSheet)(this)).CompoundConditionalLogicType));
					goto IL_007c;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TriggerSheet)(this)).GuideID));
					goto IL_00de;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((TriggerSheet)(this)).FacePhotoSheet))));
					goto IL_0191;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TriggerSheet)(this)).ID));
					goto IL_021c;
				case 6:
					if (((TriggerSheet)(this)).ConditionGroupID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0186;
				case 10:
					{
						if (_unknownFields != null)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_0186:
					num = 4;
					continue;
					IL_0191:
					num = 10;
					continue;
					IL_007c:
					num = 0;
					continue;
					IL_021c:
					num = 11;
					continue;
					IL_00de:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TriggerSheet other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_627_default;
			__obf_state_627_1:
				if (((TriggerSheet)(other)).GuideID != 0)
				{
					goto __obf_state_627_5;
				}
				goto IL_009b;
			__obf_state_627_6:
				((FacePhotoSheet)(((TriggerSheet)(this)).FacePhotoSheet)).MergeFrom((FacePhotoSheet)(((TriggerSheet)(other)).FacePhotoSheet));
				goto IL_00a6;
			__obf_state_627_5:
				((TriggerSheet)(this)).GuideID = (((TriggerSheet)(other)).GuideID);
				goto IL_009b;
			__obf_state_627_10:
				((TriggerSheet)(this)).ConditionGroupID = (((TriggerSheet)(other)).ConditionGroupID);
				goto IL_004a;
			__obf_state_627_8:
				if (((TriggerSheet)(other)).CompoundConditionalLogicType != 0)
				{
					goto __obf_state_627_11;
				}
				goto IL_0124;
			__obf_state_627_2:
				if (((TriggerSheet)(other)).ConditionGroupID != 0)
				{
					goto __obf_state_627_10;
				}
				goto IL_004a;
			__obf_state_627_12:
				if (other.facePhotoSheet_ != null)
				{
					goto __obf_state_627_0;
				}
				goto IL_00a6;
			__obf_state_627_11:
				((TriggerSheet)(this)).CompoundConditionalLogicType = (((TriggerSheet)(other)).CompoundConditionalLogicType);
				goto IL_0124;
			__obf_state_627_3:
				((TriggerSheet)(this)).ID = (((TriggerSheet)(other)).ID);
				goto IL_019d;
			__obf_state_627_default:
				if (((TriggerSheet)(other)).ID != 0)
				{
					goto __obf_state_627_3;
				}
				goto IL_019d;
			__obf_state_627_0:
				if (facePhotoSheet_ == null)
				{
					goto __obf_state_627_9;
				}
				goto IL_00b1;
			__obf_state_627_9:
				((TriggerSheet)(this)).FacePhotoSheet = (FacePhotoSheet)(new FacePhotoSheet());
				goto IL_00b1;
			__obf_state_627_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b1:
				goto __obf_state_627_6;
			IL_019d:
				goto __obf_state_627_1;
			IL_00a6:
				goto __obf_state_627_4;
			IL_009b:
				goto __obf_state_627_2;
			IL_0124:
				goto __obf_state_627_12;
			IL_004a:
				goto __obf_state_627_8;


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
					default:
						num = ((num2 > (uint)16) ? 10 : 6);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 5:
						((TriggerSheet)(this)).CompoundConditionalLogicType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((TriggerSheet)(this)).FacePhotoSheet = (FacePhotoSheet)(new FacePhotoSheet());
						goto IL_0204;
					case 4:
						((TriggerSheet)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((TriggerSheet)(this)).FacePhotoSheet));
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0196;
						}
						num = 8;
						continue;
					case 10:
						num = ((num2 == (uint)(24)) ? 7 : 13);
						continue;
					case 6:
						num = ((num2 != (uint)8) ? 9 : 4);
						continue;
					case 13:
						num = ((num2 != (uint)32) ? 12 : 5);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						((TriggerSheet)(this)).ConditionGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 == (uint)(42))
						{
							num = 2;
							continue;
						}
						goto IL_0196;
					case 2:
						if (facePhotoSheet_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_0204;
					case 8:
						{
							((TriggerSheet)(this)).GuideID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0196:
						num = 14;
						continue;
						IL_0204:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}

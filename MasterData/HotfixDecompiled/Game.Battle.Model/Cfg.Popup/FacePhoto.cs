namespace Cfg.Popup
{
	public sealed class FacePhoto : IMessage<FacePhoto>, IMessage, IEquatable<FacePhoto>, IDeepCloneable<FacePhoto>, IBufferMessage
	{
		private static readonly MessageParser<FacePhoto> _parser = new MessageParser<FacePhoto>(() => new FacePhoto());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int GroupIDFieldNumber = 2;

		private int groupID_;

		public const int TypeFieldNumber = 3;

		private int type_;

		public const int BeginTimeFieldNumber = 4;

		private long beginTime_;

		public const int EndTimeFieldNumber = 5;

		private long endTime_;

		public const int RoleLoginBeginFieldNumber = 6;

		private int roleLoginBegin_;

		public const int RoleLoginEndFieldNumber = 7;

		private int roleLoginEnd_;

		public const int CanshuFieldNumber = 8;

		private string canshu_ = "";

		public const int MainHeadingFieldNumber = 9;

		private int mainHeading_;

		public const int ExplanatoryTxtFieldNumber = 10;

		private int explanatoryTxt_;

		public const int TxtNumFieldNumber = 11;

		private int txtNum_;

		public const int SkipIDFieldNumber = 12;

		private int skipID_;

		public const int SkipLinkFieldNumber = 13;

		private string skipLink_ = "";

		public const int SkipParameterFieldNumber = 14;

		private int skipParameter_;

		public const int ShutDownTypeFieldNumber = 15;

		private int shutDownType_;

		public const int PriorityFieldNumber = 16;

		private int priority_;

		public const int BtnImageFieldNumber = 17;

		private string btnImage_ = "";

		public const int PrefabFieldNumber = 18;

		private string prefab_ = "";

		public const int ActivityStyleFieldNumber = 19;

		private int activityStyle_;

		[DebuggerNonUserCode]
		public static MessageParser<FacePhoto> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgPopupReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Popup.FacePhoto.Descriptor;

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
		public int GroupID
		{
			get
			{
				return groupID_;
			}
			set
			{
				groupID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long BeginTime
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return beginTime_;
					case 1:
						return 0;
					}
					num = (((_hasBits0 & ExprUtility.Xor((-2097817526), (-2097817525))) == 0) ? 1 : 0);
				}
			}
			set
			{
				_hasBits0 |= ExprUtility.Xor((-2097817526), (-2097817525));
				beginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasBeginTime => (uint)(_hasBits0 & (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return endTime_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & 2) == 0) ? 0 : 2);
				}
			}
			set
			{
				_hasBits0 |= 2;
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasEndTime => (uint)(_hasBits0 & 2) > (uint)ExprUtility.Multiply((-1691519837), (0));

		[DebuggerNonUserCode]
		public int RoleLoginBegin
		{
			get
			{
				return roleLoginBegin_;
			}
			set
			{
				roleLoginBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoleLoginEnd
		{
			get
			{
				return roleLoginEnd_;
			}
			set
			{
				roleLoginEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Canshu
		{
			get
			{
				return canshu_;
			}
			set
			{
				canshu_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int MainHeading
		{
			get
			{
				return mainHeading_;
			}
			set
			{
				mainHeading_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplanatoryTxt
		{
			get
			{
				return explanatoryTxt_;
			}
			set
			{
				explanatoryTxt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TxtNum
		{
			get
			{
				return txtNum_;
			}
			set
			{
				txtNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SkipID
		{
			get
			{
				return skipID_;
			}
			set
			{
				skipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string SkipLink
		{
			get
			{
				return skipLink_;
			}
			set
			{
				skipLink_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int SkipParameter
		{
			get
			{
				return skipParameter_;
			}
			set
			{
				skipParameter_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShutDownType
		{
			get
			{
				return shutDownType_;
			}
			set
			{
				shutDownType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string BtnImage
		{
			get
			{
				return btnImage_;
			}
			set
			{
				btnImage_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Prefab
		{
			get
			{
				return prefab_;
			}
			set
			{
				prefab_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ActivityStyle
		{
			get
			{
				return activityStyle_;
			}
			set
			{
				activityStyle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FacePhoto()
		{
		}

		[DebuggerNonUserCode]
		public FacePhoto(FacePhoto other)
			: this()
		{
			_hasBits0 = other._hasBits0;
			iD_ = other.iD_;
			groupID_ = other.groupID_;
			type_ = other.type_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			roleLoginBegin_ = other.roleLoginBegin_;
			roleLoginEnd_ = other.roleLoginEnd_;
			canshu_ = other.canshu_;
			mainHeading_ = other.mainHeading_;
			explanatoryTxt_ = other.explanatoryTxt_;
			txtNum_ = other.txtNum_;
			skipID_ = other.skipID_;
			skipLink_ = other.skipLink_;
			skipParameter_ = other.skipParameter_;
			shutDownType_ = other.shutDownType_;
			priority_ = other.priority_;
			btnImage_ = other.btnImage_;
			prefab_ = other.prefab_;
			activityStyle_ = other.activityStyle_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FacePhoto Clone()
		{
			return new FacePhoto(this);
		}

		[DebuggerNonUserCode]
		public void ClearBeginTime()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearEndTime()
		{
			_hasBits0 &= -3;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Popup.FacePhoto)(this)).Equals((Cfg.Popup.FacePhoto)(other as FacePhoto));
		}

		[DebuggerNonUserCode]
		public bool Equals(FacePhoto other)
		{
			int num = ((other == null) ? 1 : 0);
			while (true)
			{
				switch (num)
				{
				case 22:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 31:
					num = ((((Cfg.Popup.FacePhoto)(this)).SkipParameter != ((Cfg.Popup.FacePhoto)(other)).SkipParameter) ? 28 : 38);
					break;
				case 17:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Popup.FacePhoto)(this)).TxtNum != ((Cfg.Popup.FacePhoto)(other)).TxtNum) ? 20 : 26);
					break;
				case 30:
					return (byte)(0) != 0;
				case 5:
					num = ((((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt != ((Cfg.Popup.FacePhoto)(other)).ExplanatoryTxt) ? 10 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Popup.FacePhoto)(this)).EndTime != ((Cfg.Popup.FacePhoto)(other)).EndTime) ? 11 : 34);
					break;
				case 27:
					num = ((((Cfg.Popup.FacePhoto)(this)).MainHeading == ((Cfg.Popup.FacePhoto)(other)).MainHeading) ? 5 : 30);
					break;
				case 41:
					num = ((((Cfg.Popup.FacePhoto)(this)).ActivityStyle != ((Cfg.Popup.FacePhoto)(other)).ActivityStyle) ? 39 : 2);
					break;
				case 37:
					num = ((((Cfg.Popup.FacePhoto)(this)).Prefab != ((Cfg.Popup.FacePhoto)(other)).Prefab) ? 24 : 41);
					break;
				case 25:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Popup.FacePhoto)(this)).ID == ((Cfg.Popup.FacePhoto)(other)).ID) ? 14 : 22);
					break;
				case 26:
					num = ((((Cfg.Popup.FacePhoto)(this)).SkipID == ((Cfg.Popup.FacePhoto)(other)).SkipID) ? 6 : 3);
					break;
				case 36:
					return (byte)(0) != 0;
				case 23:
					num = ((((Cfg.Popup.FacePhoto)(this)).Type != ((Cfg.Popup.FacePhoto)(other)).Type) ? 7 : 40);
					break;
				case 33:
					return (byte)(0) != 0;
				case 34:
					num = ((((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin == ((Cfg.Popup.FacePhoto)(other)).RoleLoginBegin) ? 21 : 19);
					break;
				case 39:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 29:
					num = ((!(((Cfg.Popup.FacePhoto)(this)).Canshu != ((Cfg.Popup.FacePhoto)(other)).Canshu)) ? 27 : 25);
					break;
				case 0:
					num = ((other == this) ? 35 : 13);
					break;
				case 18:
					return (byte)(0) != 0;
				case 40:
					num = ((((Cfg.Popup.FacePhoto)(this)).BeginTime != ((Cfg.Popup.FacePhoto)(other)).BeginTime) ? 36 : 4);
					break;
				case 10:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 21:
					num = ((((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd == ((Cfg.Popup.FacePhoto)(other)).RoleLoginEnd) ? 29 : 33);
					break;
				case 6:
					num = ((((Cfg.Popup.FacePhoto)(this)).SkipLink != ((Cfg.Popup.FacePhoto)(other)).SkipLink) ? 12 : 31);
					break;
				case 35:
					return (byte)(1) != 0;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 38:
					num = ((((Cfg.Popup.FacePhoto)(this)).ShutDownType != ((Cfg.Popup.FacePhoto)(other)).ShutDownType) ? 17 : 9);
					break;
				case 20:
					return (byte)(0) != 0;
				case 16:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Popup.FacePhoto)(this)).GroupID != ((Cfg.Popup.FacePhoto)(other)).GroupID) ? 16 : 23);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 28:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Popup.FacePhoto)(this)).Priority != ((Cfg.Popup.FacePhoto)(other)).Priority) ? 18 : 15);
					break;
				case 15:
					num = ((!(((Cfg.Popup.FacePhoto)(this)).BtnImage != ((Cfg.Popup.FacePhoto)(other)).BtnImage)) ? 37 : 32);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).BeginTime.GetHashCode();
					goto IL_0130;
				case 35:
					if (((Cfg.Popup.FacePhoto)(this)).MainHeading != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0196;
				case 16:
					if (((Cfg.Popup.FacePhoto)(this)).Prefab.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00d2;
				case 25:
					if (((Cfg.Popup.FacePhoto)(this)).Type != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0345;
				case 33:
					if (((Cfg.Popup.FacePhoto)(this)).SkipLink.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_00bc;
				case 4:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).MainHeading.GetHashCode();
					goto IL_0196;
				case 37:
					if (((Cfg.Popup.FacePhoto)(this)).SkipParameter != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0605;
				case 12:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).Priority.GetHashCode();
					goto IL_01e8;
				case 39:
					if (((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd != 0)
					{
						num = 14;
						continue;
					}
					goto IL_046b;
				case 27:
					if (((Cfg.Popup.FacePhoto)(this)).Priority != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01e8;
				case 36:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).GroupID.GetHashCode();
					goto IL_03a7;
				case 18:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).Prefab.GetHashCode();
					goto IL_00d2;
				case 26:
					num2 = ExprUtility.Xor((num2), (((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt.GetHashCode()));
					goto IL_0146;
				case 34:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).BtnImage.GetHashCode();
					goto IL_0176;
				case 28:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).EndTime.GetHashCode();
					goto IL_02d3;
				case 23:
					num2 = ExprUtility.Xor((num2), (((Cfg.Popup.FacePhoto)(this)).SkipLink.GetHashCode()));
					goto IL_00bc;
				case 1:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).SkipParameter.GetHashCode();
					goto IL_0605;
				case 6:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).SkipID.GetHashCode();
					goto IL_02a4;
				case 21:
					if (((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0460;
				default:
					num2 = 1;
					if (((Cfg.Popup.FacePhoto)(this)).ID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_044a;
				case 29:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).Type.GetHashCode();
					goto IL_0345;
				case 11:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).ID.GetHashCode();
					goto IL_044a;
				case 7:
					if (((Cfg.Popup.FacePhoto)(this)).HasBeginTime)
					{
						num = 38;
						continue;
					}
					goto IL_0130;
				case 0:
					if (((Cfg.Popup.FacePhoto)(this)).ShutDownType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_013b;
				case 10:
					if (((Cfg.Popup.FacePhoto)(this)).HasEndTime)
					{
						num = 28;
						continue;
					}
					goto IL_02d3;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Popup.FacePhoto)(this)).ShutDownType.GetHashCode()));
					goto IL_013b;
				case 22:
					if (((Cfg.Popup.FacePhoto)(this)).Canshu.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0245;
				case 20:
					if (((Cfg.Popup.FacePhoto)(this)).SkipID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02a4;
				case 32:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 31:
					if (((Cfg.Popup.FacePhoto)(this)).TxtNum != 0)
					{
						num = 30;
						continue;
					}
					goto IL_00b1;
				case 5:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).Canshu.GetHashCode();
					goto IL_0245;
				case 19:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).ActivityStyle.GetHashCode();
					goto IL_033a;
				case 13:
					if (((Cfg.Popup.FacePhoto)(this)).ActivityStyle != 0)
					{
						num = 19;
						continue;
					}
					goto IL_033a;
				case 2:
					if (_unknownFields != null)
					{
						num = 32;
						continue;
					}
					break;
				case 30:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).TxtNum.GetHashCode();
					goto IL_00b1;
				case 14:
					num2 ^= ((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd.GetHashCode();
					goto IL_046b;
				case 8:
					if (((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0146;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin.GetHashCode()));
					goto IL_0460;
				case 15:
					if (((Cfg.Popup.FacePhoto)(this)).BtnImage.Length != 0)
					{
						num = 34;
						continue;
					}
					goto IL_0176;
				case 24:
					{
						if (((Cfg.Popup.FacePhoto)(this)).GroupID != 0)
						{
							num = 36;
							continue;
						}
						goto IL_03a7;
					}
					IL_01e8:
					num = 15;
					continue;
					IL_0605:
					num = 0;
					continue;
					IL_033a:
					num = 2;
					continue;
					IL_00b1:
					num = 20;
					continue;
					IL_0130:
					num = 10;
					continue;
					IL_0245:
					num = 35;
					continue;
					IL_00bc:
					num = 37;
					continue;
					IL_013b:
					num = 27;
					continue;
					IL_0196:
					num = 8;
					continue;
					IL_0345:
					num = 7;
					continue;
					IL_044a:
					num = 24;
					continue;
					IL_0460:
					num = 39;
					continue;
					IL_02a4:
					num = 33;
					continue;
					IL_02d3:
					num = 21;
					continue;
					IL_0176:
					num = 16;
					continue;
					IL_0146:
					num = 31;
					continue;
					IL_03a7:
					num = 25;
					continue;
					IL_00d2:
					num = 13;
					continue;
					IL_046b:
					num = 22;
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
						goto __obf_state_624_default;
			__obf_state_624_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).SkipID));
				goto IL_0489;
			__obf_state_624_5:
				if (((Cfg.Popup.FacePhoto)(this)).Prefab.Length != 0)
				{
					goto __obf_state_624_8;
				}
				goto IL_0581;
			__obf_state_624_26:
				if (((Cfg.Popup.FacePhoto)(this)).GroupID != 0)
				{
					goto __obf_state_624_24;
				}
				goto IL_070d;
			__obf_state_624_28:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_624_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).Priority));
				goto IL_0103;
			__obf_state_624_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).TxtNum));
				goto IL_044c;
			__obf_state_624_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).ShutDownType));
				goto IL_0702;
			__obf_state_624_23:
				if (((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd != 0)
				{
					goto __obf_state_624_16;
				}
				goto IL_0375;
			__obf_state_624_35:
				if (((Cfg.Popup.FacePhoto)(this)).HasEndTime)
				{
					goto __obf_state_624_12;
				}
				goto IL_054a;
			__obf_state_624_3:
				if (_unknownFields != null)
				{
					goto __obf_state_624_28;
				}
				return;
			__obf_state_624_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).ActivityStyle));
				goto IL_05eb;
			__obf_state_624_39:
				if (((Cfg.Popup.FacePhoto)(this)).ActivityStyle != 0)
				{
					goto __obf_state_624_34;
				}
				goto IL_05eb;
			__obf_state_624_33:
				if (((Cfg.Popup.FacePhoto)(this)).Type != 0)
				{
					goto __obf_state_624_18;
				}
				goto IL_0560;
			__obf_state_624_4:
				if (((Cfg.Popup.FacePhoto)(this)).MainHeading != 0)
				{
					goto __obf_state_624_30;
				}
				goto IL_023b;
			__obf_state_624_38:
				if (((Cfg.Popup.FacePhoto)(this)).Canshu.Length != 0)
				{
					goto __obf_state_624_11;
				}
				goto IL_01df;
			__obf_state_624_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).GroupID));
				goto IL_070d;
			__obf_state_624_9:
				if (((Cfg.Popup.FacePhoto)(this)).BtnImage.Length != 0)
				{
					goto __obf_state_624_31;
				}
				goto IL_03eb;
			__obf_state_624_default:
				if (((Cfg.Popup.FacePhoto)(this)).ID != 0)
				{
					goto __obf_state_624_32;
				}
				goto IL_0555;
			__obf_state_624_10:
				if (((Cfg.Popup.FacePhoto)(this)).TxtNum != 0)
				{
					goto __obf_state_624_27;
				}
				goto IL_044c;
			__obf_state_624_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Popup.FacePhoto)(this)).SkipLink));
				goto IL_00f8;
			__obf_state_624_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).ID));
				goto IL_0555;
			__obf_state_624_1:
				if (((Cfg.Popup.FacePhoto)(this)).SkipParameter != 0)
				{
					goto __obf_state_624_15;
				}
				goto IL_049f;
			__obf_state_624_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).MainHeading));
				goto IL_023b;
			__obf_state_624_14:
				if (((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin != 0)
				{
					goto __obf_state_624_20;
				}
				goto IL_056b;
			__obf_state_624_37:
				if (((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt != 0)
				{
					goto __obf_state_624_13;
				}
				goto IL_04d5;
			__obf_state_624_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd));
				goto IL_0375;
			__obf_state_624_25:
				if (((Cfg.Popup.FacePhoto)(this)).SkipLink.Length != 0)
				{
					goto __obf_state_624_19;
				}
				goto IL_00f8;
			__obf_state_624_36:
				if (((Cfg.Popup.FacePhoto)(this)).SkipID != 0)
				{
					goto __obf_state_624_21;
				}
				goto IL_0489;
			__obf_state_624_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Popup.FacePhoto)(this)).BeginTime));
				goto IL_07ad;
			__obf_state_624_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin));
				goto IL_056b;
			__obf_state_624_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).Type));
				goto IL_0560;
			__obf_state_624_17:
				if (((Cfg.Popup.FacePhoto)(this)).ShutDownType != 0)
				{
					goto __obf_state_624_29;
				}
				goto IL_0702;
			__obf_state_624_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1493720069), (-1493719923)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Popup.FacePhoto)(this)).Prefab));
				goto IL_0581;
			__obf_state_624_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Popup.FacePhoto)(this)).Canshu));
				goto IL_01df;
			__obf_state_624_7:
				if (((Cfg.Popup.FacePhoto)(this)).Priority != 0)
				{
					goto __obf_state_624_0;
				}
				goto IL_0103;
			__obf_state_624_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt));
				goto IL_04d5;
			__obf_state_624_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Popup.FacePhoto)(this)).EndTime));
				goto IL_054a;
			__obf_state_624_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Popup.FacePhoto)(this)).BtnImage));
				goto IL_03eb;
			__obf_state_624_22:
				if (((Cfg.Popup.FacePhoto)(this)).HasBeginTime)
				{
					goto __obf_state_624_2;
				}
				goto IL_07ad;
			__obf_state_624_15:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Popup.FacePhoto)(this)).SkipParameter));
					goto IL_049f;
				}
			IL_0489:
				goto __obf_state_624_25;
			IL_054a:
				goto __obf_state_624_14;
			IL_07ad:
				goto __obf_state_624_35;
			IL_0581:
				goto __obf_state_624_39;
			IL_0375:
				goto __obf_state_624_38;
			IL_04d5:
				goto __obf_state_624_10;
			IL_0702:
				goto __obf_state_624_7;
			IL_056b:
				goto __obf_state_624_23;
			IL_049f:
				goto __obf_state_624_17;
			IL_00f8:
				goto __obf_state_624_1;
			IL_044c:
				goto __obf_state_624_36;
			IL_0555:
				goto __obf_state_624_26;
			IL_0103:
				goto __obf_state_624_9;
			IL_03eb:
				goto __obf_state_624_5;
			IL_01df:
				goto __obf_state_624_4;
			IL_023b:
				goto __obf_state_624_37;
			IL_0560:
				goto __obf_state_624_22;
			IL_070d:
				goto __obf_state_624_33;
			IL_05eb:
				goto __obf_state_624_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 23;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 28:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).MainHeading));
					goto IL_022a;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).SkipID))));
					goto IL_051f;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).Type));
					goto IL_054b;
				case 27:
					if (((Cfg.Popup.FacePhoto)(this)).ShutDownType != 0)
					{
						num = 19;
						continue;
					}
					goto IL_03c4;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).ShutDownType));
					goto IL_03c4;
				case 29:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt));
					goto IL_021f;
				case 30:
					if (((Cfg.Popup.FacePhoto)(this)).SkipParameter != 0)
					{
						num = 7;
						continue;
					}
					goto IL_07a5;
				case 33:
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 17:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).Priority));
					goto IL_0690;
				case 2:
					if (((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin != 0)
					{
						num = 34;
						continue;
					}
					goto IL_05dd;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).ActivityStyle))))));
					goto IL_03b9;
				case 14:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((Cfg.Popup.FacePhoto)(this)).Prefab));
					goto IL_05bd;
				case 24:
					if (((Cfg.Popup.FacePhoto)(this)).Prefab.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_05bd;
				case 21:
					if (((Cfg.Popup.FacePhoto)(this)).ActivityStyle != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03b9;
				case 22:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd))));
					goto IL_052a;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((Cfg.Popup.FacePhoto)(this)).EndTime));
					goto IL_0540;
				case 37:
					if (((Cfg.Popup.FacePhoto)(this)).Canshu.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02e4;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Popup.FacePhoto)(this)).Canshu));
					goto IL_02e4;
				case 11:
					if (((Cfg.Popup.FacePhoto)(this)).BtnImage.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_079a;
				case 31:
					if (((Cfg.Popup.FacePhoto)(this)).MainHeading != 0)
					{
						num = 28;
						continue;
					}
					goto IL_022a;
				case 3:
					if (((Cfg.Popup.FacePhoto)(this)).Type != 0)
					{
						num = 8;
						continue;
					}
					goto IL_054b;
				case 16:
					if (((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt != 0)
					{
						num = 29;
						continue;
					}
					goto IL_021f;
				case 36:
					if (((Cfg.Popup.FacePhoto)(this)).Priority != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0690;
				case 20:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Popup.FacePhoto)(this)).SkipLink))));
					goto IL_04f3;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).SkipParameter))));
					goto IL_07a5;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).GroupID))));
					goto IL_0535;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((Cfg.Popup.FacePhoto)(this)).BeginTime));
					goto IL_0665;
				case 26:
					if (((Cfg.Popup.FacePhoto)(this)).HasBeginTime)
					{
						num = 0;
						continue;
					}
					goto IL_0665;
				case 35:
					if (((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd != 0)
					{
						num = 22;
						continue;
					}
					goto IL_052a;
				case 9:
					if (((Cfg.Popup.FacePhoto)(this)).SkipID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_051f;
				default:
					num2 = 0;
					if (((Cfg.Popup.FacePhoto)(this)).ID != 0)
					{
						num = 32;
						continue;
					}
					goto IL_0733;
				case 32:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).ID))));
					goto IL_0733;
				case 39:
					if (((Cfg.Popup.FacePhoto)(this)).HasEndTime)
					{
						num = 13;
						continue;
					}
					goto IL_0540;
				case 4:
					if (((Cfg.Popup.FacePhoto)(this)).SkipLink.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_04f3;
				case 34:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin))));
					goto IL_05dd;
				case 38:
					if (((Cfg.Popup.FacePhoto)(this)).GroupID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0535;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Popup.FacePhoto)(this)).TxtNum))));
					goto IL_073e;
				case 15:
					if (((Cfg.Popup.FacePhoto)(this)).TxtNum != 0)
					{
						num = 12;
						continue;
					}
					goto IL_073e;
				case 25:
					{
						num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Popup.FacePhoto)(this)).BtnImage))));
						goto IL_079a;
					}
					IL_05dd:
					num = 35;
					continue;
					IL_073e:
					num = 9;
					continue;
					IL_0690:
					num = 11;
					continue;
					IL_051f:
					num = 4;
					continue;
					IL_0733:
					num = 38;
					continue;
					IL_07a5:
					num = 27;
					continue;
					IL_0665:
					num = 39;
					continue;
					IL_0535:
					num = 3;
					continue;
					IL_04f3:
					num = 30;
					continue;
					IL_021f:
					num = 15;
					continue;
					IL_022a:
					num = 16;
					continue;
					IL_079a:
					num = 24;
					continue;
					IL_03c4:
					num = 36;
					continue;
					IL_02e4:
					num = 31;
					continue;
					IL_0540:
					num = 2;
					continue;
					IL_052a:
					num = 37;
					continue;
					IL_054b:
					num = 26;
					continue;
					IL_05bd:
					num = 21;
					continue;
					IL_03b9:
					num = 33;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FacePhoto other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_625_default;
			__obf_state_625_15:
				((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt = (((Cfg.Popup.FacePhoto)(other)).ExplanatoryTxt);
				goto IL_0318;
			__obf_state_625_14:
				((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd = (((Cfg.Popup.FacePhoto)(other)).RoleLoginEnd);
				goto IL_00cd;
			__obf_state_625_24:
				((Cfg.Popup.FacePhoto)(this)).ID = (((Cfg.Popup.FacePhoto)(other)).ID);
				goto IL_027f;
			__obf_state_625_34:
				((Cfg.Popup.FacePhoto)(this)).SkipID = (((Cfg.Popup.FacePhoto)(other)).SkipID);
				goto IL_046a;
			__obf_state_625_8:
				if (((Cfg.Popup.FacePhoto)(other)).RoleLoginBegin != 0)
				{
					goto __obf_state_625_27;
				}
				goto IL_01d1;
			__obf_state_625_36:
				((Cfg.Popup.FacePhoto)(this)).Priority = (((Cfg.Popup.FacePhoto)(other)).Priority);
				goto IL_04ef;
			__obf_state_625_17:
				((Cfg.Popup.FacePhoto)(this)).Canshu = (string)(((Cfg.Popup.FacePhoto)(other)).Canshu);
				goto IL_03f6;
			__obf_state_625_20:
				if (((Cfg.Popup.FacePhoto)(other)).HasEndTime)
				{
					goto __obf_state_625_7;
				}
				goto IL_0567;
			__obf_state_625_28:
				((Cfg.Popup.FacePhoto)(this)).MainHeading = (((Cfg.Popup.FacePhoto)(other)).MainHeading);
				goto IL_037a;
			__obf_state_625_4:
				if (((Cfg.Popup.FacePhoto)(other)).BtnImage.Length != 0)
				{
					goto __obf_state_625_1;
				}
				goto IL_0390;
			__obf_state_625_7:
				((Cfg.Popup.FacePhoto)(this)).EndTime = (((Cfg.Popup.FacePhoto)(other)).EndTime);
				goto IL_0567;
			__obf_state_625_33:
				((Cfg.Popup.FacePhoto)(this)).ActivityStyle = (((Cfg.Popup.FacePhoto)(other)).ActivityStyle);
				goto IL_00f0;
			__obf_state_625_9:
				if (((Cfg.Popup.FacePhoto)(other)).Priority != 0)
				{
					goto __obf_state_625_36;
				}
				goto IL_04ef;
			__obf_state_625_18:
				((Cfg.Popup.FacePhoto)(this)).BeginTime = (((Cfg.Popup.FacePhoto)(other)).BeginTime);
				goto IL_025e;
			__obf_state_625_23:
				((Cfg.Popup.FacePhoto)(this)).ShutDownType = (((Cfg.Popup.FacePhoto)(other)).ShutDownType);
				goto IL_0233;
			__obf_state_625_30:
				((Cfg.Popup.FacePhoto)(this)).SkipLink = (string)(((Cfg.Popup.FacePhoto)(other)).SkipLink);
				goto IL_052a;
			__obf_state_625_5:
				if (((Cfg.Popup.FacePhoto)(other)).ActivityStyle != 0)
				{
					goto __obf_state_625_33;
				}
				goto IL_00f0;
			__obf_state_625_12:
				if (((Cfg.Popup.FacePhoto)(other)).ShutDownType != 0)
				{
					goto __obf_state_625_23;
				}
				goto IL_0233;
			__obf_state_625_1:
				((Cfg.Popup.FacePhoto)(this)).BtnImage = (string)(((Cfg.Popup.FacePhoto)(other)).BtnImage);
				goto IL_0390;
			__obf_state_625_38:
				if (((Cfg.Popup.FacePhoto)(other)).SkipParameter != 0)
				{
					goto __obf_state_625_11;
				}
				goto IL_02f8;
			__obf_state_625_13:
				if (((Cfg.Popup.FacePhoto)(other)).Prefab.Length != 0)
				{
					goto __obf_state_625_21;
				}
				goto IL_05c7;
			__obf_state_625_6:
				if (((Cfg.Popup.FacePhoto)(other)).SkipID != 0)
				{
					goto __obf_state_625_34;
				}
				goto IL_046a;
			__obf_state_625_16:
				if (((Cfg.Popup.FacePhoto)(other)).Canshu.Length != 0)
				{
					goto __obf_state_625_17;
				}
				goto IL_03f6;
			__obf_state_625_26:
				if (((Cfg.Popup.FacePhoto)(other)).Type != 0)
				{
					goto __obf_state_625_2;
				}
				goto IL_0202;
			__obf_state_625_3:
				if (((Cfg.Popup.FacePhoto)(other)).TxtNum != 0)
				{
					goto __obf_state_625_0;
				}
				goto IL_04b1;
			__obf_state_625_10:
				if (((Cfg.Popup.FacePhoto)(other)).ExplanatoryTxt != 0)
				{
					goto __obf_state_625_15;
				}
				goto IL_0318;
			__obf_state_625_19:
				if (((Cfg.Popup.FacePhoto)(other)).HasBeginTime)
				{
					goto __obf_state_625_18;
				}
				goto IL_025e;
			__obf_state_625_default:
				if (((Cfg.Popup.FacePhoto)(other)).ID != 0)
				{
					goto __obf_state_625_24;
				}
				goto IL_027f;
			__obf_state_625_27:
				((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin = (((Cfg.Popup.FacePhoto)(other)).RoleLoginBegin);
				goto IL_01d1;
			__obf_state_625_0:
				((Cfg.Popup.FacePhoto)(this)).TxtNum = (((Cfg.Popup.FacePhoto)(other)).TxtNum);
				goto IL_04b1;
			__obf_state_625_25:
				((Cfg.Popup.FacePhoto)(this)).GroupID = (((Cfg.Popup.FacePhoto)(other)).GroupID);
				goto IL_0401;
			__obf_state_625_32:
				if (((Cfg.Popup.FacePhoto)(other)).MainHeading != 0)
				{
					goto __obf_state_625_28;
				}
				goto IL_037a;
			__obf_state_625_11:
				((Cfg.Popup.FacePhoto)(this)).SkipParameter = (((Cfg.Popup.FacePhoto)(other)).SkipParameter);
				goto IL_02f8;
			__obf_state_625_2:
				((Cfg.Popup.FacePhoto)(this)).Type = (((Cfg.Popup.FacePhoto)(other)).Type);
				goto IL_0202;
			__obf_state_625_22:
				if (((Cfg.Popup.FacePhoto)(other)).SkipLink.Length != 0)
				{
					goto __obf_state_625_30;
				}
				goto IL_052a;
			__obf_state_625_35:
				if (((Cfg.Popup.FacePhoto)(other)).GroupID != 0)
				{
					goto __obf_state_625_25;
				}
				goto IL_0401;
			__obf_state_625_29:
				if (((Cfg.Popup.FacePhoto)(other)).RoleLoginEnd != 0)
				{
					goto __obf_state_625_14;
				}
				goto IL_00cd;
			__obf_state_625_21:
				((Cfg.Popup.FacePhoto)(this)).Prefab = (string)(((Cfg.Popup.FacePhoto)(other)).Prefab);
				goto IL_05c7;
			__obf_state_625_37:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_037a:
				goto __obf_state_625_10;
			IL_0567:
				goto __obf_state_625_8;
			IL_0401:
				goto __obf_state_625_26;
			IL_03f6:
				goto __obf_state_625_32;
			IL_04ef:
				goto __obf_state_625_4;
			IL_04b1:
				goto __obf_state_625_6;
			IL_0202:
				goto __obf_state_625_19;
			IL_0318:
				goto __obf_state_625_3;
			IL_01d1:
				goto __obf_state_625_29;
			IL_05c7:
				goto __obf_state_625_5;
			IL_046a:
				goto __obf_state_625_22;
			IL_02f8:
				goto __obf_state_625_12;
			IL_027f:
				goto __obf_state_625_35;
			IL_052a:
				goto __obf_state_625_38;
			IL_0233:
				goto __obf_state_625_9;
			IL_025e:
				goto __obf_state_625_20;
			IL_00f0:
				goto __obf_state_625_37;
			IL_00cd:
				goto __obf_state_625_16;
			IL_0390:
				goto __obf_state_625_13;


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
				int num = 29;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 44 : 40);
						continue;
					case 38:
						num = ((num2 != (uint)80) ? 34 : 43);
						continue;
					case 18:
						((Cfg.Popup.FacePhoto)(this)).TxtNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)ExprUtility.Xor((399458781), (399458647))) ? 7 : 16);
						continue;
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((-171522565), (171522685))) ? 8 : 26);
						continue;
					case 8:
						((Cfg.Popup.FacePhoto)(this)).ShutDownType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((Cfg.Popup.FacePhoto)(this)).GroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 <= (uint)32) ? 32 : 22);
						continue;
					case 21:
						((Cfg.Popup.FacePhoto)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 35;
						continue;
					case 7:
						((Cfg.Popup.FacePhoto)(this)).BtnImage = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 33:
						num = ((num2 != (uint)(537900291 ^ 0x200FB563)) ? 37 : 24);
						continue;
					case 15:
						((Cfg.Popup.FacePhoto)(this)).SkipParameter = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Popup.FacePhoto)(this)).Prefab = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 45:
						num = ((num2 > (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 33 : 38);
						continue;
					case 31:
						((Cfg.Popup.FacePhoto)(this)).RoleLoginEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.Popup.FacePhoto)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						num = ((num2 > (uint)16) ? 0 : 36);
						continue;
					case 42:
						((Cfg.Popup.FacePhoto)(this)).MainHeading = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						if (num2 != (uint)(88))
						{
							goto IL_02b3;
						}
						num = 18;
						continue;
					case 40:
						if (num2 == (uint)32)
						{
							num = 14;
							continue;
						}
						goto IL_02b3;
					case 46:
						num = ((num2 > (uint)(112)) ? 12 : 45);
						continue;
					case 26:
						if (num2 != (uint)(128))
						{
							goto IL_02b3;
						}
						num = 3;
						continue;
					case 27:
						((Cfg.Popup.FacePhoto)(this)).SkipLink = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 41:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 25:
						((Cfg.Popup.FacePhoto)(this)).Canshu = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						num = ((num2 > (uint)(128)) ? 2 : 1);
						continue;
					case 14:
						((Cfg.Popup.FacePhoto)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 13:
						if (num2 != (uint)152)
						{
							goto IL_02b3;
						}
						num = 19;
						continue;
					case 36:
						num = ((num2 != (uint)8) ? 11 : 21);
						continue;
					case 37:
						num = ((num2 != (uint)106) ? 6 : 27);
						continue;
					case 11:
						if (num2 == (uint)16)
						{
							num = 23;
							continue;
						}
						goto IL_02b3;
					case 4:
						((Cfg.Popup.FacePhoto)(this)).RoleLoginBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 != (uint)(40)) ? 5 : 20);
						continue;
					case 19:
						((Cfg.Popup.FacePhoto)(this)).ActivityStyle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 43:
						((Cfg.Popup.FacePhoto)(this)).ExplanatoryTxt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)72) ? 46 : 17);
						continue;
					case 20:
						((Cfg.Popup.FacePhoto)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 10:
						num = ((num2 == (uint)56) ? 31 : 30);
						continue;
					case 30:
						num = ((num2 != (uint)66) ? 39 : 25);
						continue;
					case 5:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_02b3;
						}
						num = 4;
						continue;
					case 16:
						num = ((num2 != (uint)(146)) ? 13 : 9);
						continue;
					case 6:
						if (num2 != (uint)(112))
						{
							goto IL_02b3;
						}
						num = 15;
						continue;
					case 44:
						((Cfg.Popup.FacePhoto)(this)).Type = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						if (num2 == (uint)72)
						{
							num = 42;
							continue;
						}
						goto IL_02b3;
					case 24:
						((Cfg.Popup.FacePhoto)(this)).SkipID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						{
							num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 28 : 10);
							continue;
						}
						IL_02b3:
						num = 41;
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Setting
{
	public sealed class CClientVersion : IMessage<CClientVersion>, IMessage, IEquatable<CClientVersion>, IDeepCloneable<CClientVersion>, IBufferMessage
	{
		private static readonly MessageParser<CClientVersion> _parser = new MessageParser<CClientVersion>(() => new CClientVersion());

		private UnknownFieldSet _unknownFields;

		public const int IdxFieldNumber = 1;

		private int idx_;

		public const int IosAppVersionFieldNumber = 2;

		private ClientVersionInfo iosAppVersion_;

		public const int IosResVersionFieldNumber = 3;

		private ClientVersionInfo iosResVersion_;

		public const int AndroidAppVersionFieldNumber = 4;

		private ClientVersionInfo androidAppVersion_;

		public const int AndroidResVersionFieldNumber = 5;

		private ClientVersionInfo androidResVersion_;

		public const int PCAppVersionFieldNumber = 6;

		private ClientVersionInfo pCAppVersion_;

		public const int PCResVersionFieldNumber = 7;

		private ClientVersionInfo pCResVersion_;

		[DebuggerNonUserCode]
		public static MessageParser<CClientVersion> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSettingReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CClientVersion.Descriptor;

		[DebuggerNonUserCode]
		public int Idx
		{
			get
			{
				return idx_;
			}
			set
			{
				idx_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo IosAppVersion
		{
			get
			{
				return iosAppVersion_;
			}
			set
			{
				iosAppVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo IosResVersion
		{
			get
			{
				return iosResVersion_;
			}
			set
			{
				iosResVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo AndroidAppVersion
		{
			get
			{
				return androidAppVersion_;
			}
			set
			{
				androidAppVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo AndroidResVersion
		{
			get
			{
				return androidResVersion_;
			}
			set
			{
				androidResVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo PCAppVersion
		{
			get
			{
				return pCAppVersion_;
			}
			set
			{
				pCAppVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientVersionInfo PCResVersion
		{
			get
			{
				return pCResVersion_;
			}
			set
			{
				pCResVersion_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CClientVersion()
		{
		}

		[DebuggerNonUserCode]
		public CClientVersion(CClientVersion other)
		{
			int num = 5;
			CClientVersion cClientVersion6 = default;
			CClientVersion cClientVersion14 = default;
			object obj10 = default;
			CClientVersion cClientVersion15 = default;
			CClientVersion cClientVersion11 = default;
			object obj7 = default;
			CClientVersion cClientVersion3 = default;
			CClientVersion cClientVersion8 = default;
			CClientVersion cClientVersion18 = default;
			CClientVersion cClientVersion10 = default;
			CClientVersion cClientVersion4 = default;
			object obj3 = default;
			CClientVersion cClientVersion9 = default;
			object obj6 = default;
			CClientVersion cClientVersion5 = default;
			object obj4 = default;
			CClientVersion cClientVersion = default;
			object obj = default;
			while (true)
			{
				CClientVersion cClientVersion12;
				object obj8;
				CClientVersion cClientVersion7;
				object obj5;
				CClientVersion cClientVersion2;
				object obj2;
				CClientVersion cClientVersion17;
				object obj12;
				CClientVersion cClientVersion16;
				object obj11;
				CClientVersion cClientVersion13;
				object obj9;
				switch (num)
				{
				case 12:
					cClientVersion12 = cClientVersion6;
					obj8 = null;
					goto IL_02a0;
				case 11:
					cClientVersion14.androidResVersion_ = (ClientVersionInfo)obj10;
					if (other.pCAppVersion_ == null)
					{
						cClientVersion15 = this;
						num = 2;
					}
					else
					{
						cClientVersion15 = this;
						num = 10;
					}
					continue;
				case 3:
					cClientVersion11.iosAppVersion_ = (ClientVersionInfo)obj7;
					if (other.iosResVersion_ == null)
					{
						cClientVersion3 = this;
						num = 14;
					}
					else
					{
						cClientVersion3 = this;
						num = 6;
					}
					continue;
				case 9:
					cClientVersion7 = cClientVersion8;
					obj5 = null;
					goto IL_0225;
				case 14:
					cClientVersion2 = cClientVersion3;
					obj2 = null;
					goto IL_01fc;
				case 1:
					cClientVersion17 = cClientVersion18;
					obj12 = null;
					goto IL_01d5;
				case 6:
					cClientVersion2 = cClientVersion3;
					obj2 = ((ClientVersionInfo)(other.iosResVersion_)).Clone();
					goto IL_01fc;
				case 2:
					cClientVersion16 = cClientVersion15;
					obj11 = null;
					goto IL_0277;
				case 13:
					cClientVersion7 = cClientVersion8;
					obj5 = ((ClientVersionInfo)(other.androidAppVersion_)).Clone();
					goto IL_0225;
				case 18:
					cClientVersion17 = cClientVersion18;
					obj12 = ((ClientVersionInfo)(other.iosAppVersion_)).Clone();
					goto IL_01d5;
				case 16:
					cClientVersion13 = cClientVersion10;
					obj9 = null;
					goto IL_024e;
				case 10:
					cClientVersion16 = cClientVersion15;
					obj11 = ((ClientVersionInfo)(other.pCAppVersion_)).Clone();
					goto IL_0277;
				case 4:
					cClientVersion4.iosResVersion_ = (ClientVersionInfo)obj3;
					if (other.androidAppVersion_ == null)
					{
						cClientVersion8 = this;
						num = 9;
					}
					else
					{
						cClientVersion8 = this;
						num = 13;
					}
					continue;
				case 15:
					cClientVersion12 = cClientVersion6;
					obj8 = ((ClientVersionInfo)(other.pCResVersion_)).Clone();
					goto IL_02a0;
				case 8:
					cClientVersion13 = cClientVersion10;
					obj9 = ((ClientVersionInfo)(other.androidResVersion_)).Clone();
					goto IL_024e;
				case 7:
					cClientVersion9.androidAppVersion_ = (ClientVersionInfo)obj6;
					if (other.androidResVersion_ == null)
					{
						cClientVersion10 = this;
						num = 16;
					}
					else
					{
						cClientVersion10 = this;
						num = 8;
					}
					continue;
				case 17:
					cClientVersion5.pCAppVersion_ = (ClientVersionInfo)obj4;
					if (other.pCResVersion_ == null)
					{
						cClientVersion6 = this;
						num = 12;
					}
					else
					{
						cClientVersion6 = this;
						num = 15;
					}
					continue;
				case 0:
					{
						cClientVersion.pCResVersion_ = (ClientVersionInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01fc:
					obj3 = obj2;
					cClientVersion4 = cClientVersion2;
					num = 4;
					continue;
					IL_0225:
					obj6 = obj5;
					cClientVersion9 = cClientVersion7;
					num = 7;
					continue;
					IL_02a0:
					obj = obj8;
					cClientVersion = cClientVersion12;
					num = 0;
					continue;
					IL_024e:
					obj10 = obj9;
					cClientVersion14 = cClientVersion13;
					num = 11;
					continue;
					IL_0277:
					obj4 = obj11;
					cClientVersion5 = cClientVersion16;
					num = 17;
					continue;
					IL_01d5:
					obj7 = obj12;
					cClientVersion11 = cClientVersion17;
					num = 3;
					continue;
				}
				this..ctor();
				idx_ = other.idx_;
				if (other.iosAppVersion_ == null)
				{
					cClientVersion18 = this;
					num = 1;
				}
				else
				{
					cClientVersion18 = this;
					num = 18;
				}
			}
		}

		[DebuggerNonUserCode]
		public CClientVersion Clone()
		{
			return new CClientVersion(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CClientVersion)(this)).Equals((CClientVersion)(other as CClientVersion));
		}

		[DebuggerNonUserCode]
		public bool Equals(CClientVersion other)
		{
			int num = ((other == null) ? 9 : 15);
			while (true)
			{
				switch (num)
				{
				case 8:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((!object.Equals(((CClientVersion)(this)).AndroidResVersion, ((CClientVersion)(other)).AndroidResVersion)) ? 14 : 4);
					break;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 13:
					num = ((!object.Equals(((CClientVersion)(this)).AndroidAppVersion, ((CClientVersion)(other)).AndroidAppVersion)) ? 7 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((CClientVersion)(this)).PCResVersion, ((CClientVersion)(other)).PCResVersion)) ? 1 : 11);
					break;
				case 12:
					num = ((((CClientVersion)(this)).Idx == ((CClientVersion)(other)).Idx) ? 16 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					num = (object.Equals(((CClientVersion)(this)).PCAppVersion, ((CClientVersion)(other)).PCAppVersion) ? 3 : 6);
					break;
				case 16:
					num = (object.Equals(((CClientVersion)(this)).IosAppVersion, ((CClientVersion)(other)).IosAppVersion) ? 10 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 15:
					num = ((other == this) ? 17 : 12);
					break;
				case 10:
					num = ((!object.Equals(((CClientVersion)(this)).IosResVersion, ((CClientVersion)(other)).IosResVersion)) ? 0 : 13);
					break;
				case 17:
					return (byte)(1) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (iosResVersion_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_0184;
				case 5:
					if (androidAppVersion_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0090;
				case 12:
					if (pCResVersion_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_01e6;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					num2 = ExprUtility.Xor((num2), (((CClientVersion)(this)).PCResVersion.GetHashCode()));
					goto IL_01e6;
				case 1:
					if (androidResVersion_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_019a;
				case 15:
					num2 ^= ((CClientVersion)(this)).IosResVersion.GetHashCode();
					goto IL_0184;
				case 13:
					if (iosAppVersion_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_01db;
				case 9:
					num2 = ExprUtility.Xor((num2), (((CClientVersion)(this)).AndroidAppVersion.GetHashCode()));
					goto IL_0090;
				case 8:
					num2 ^= ((CClientVersion)(this)).PCAppVersion.GetHashCode();
					goto IL_015b;
				default:
					num2 = 1;
					if (((CClientVersion)(this)).Idx != 0)
					{
						num = 7;
						continue;
					}
					goto IL_005e;
				case 4:
					num2 = ExprUtility.Xor((num2), (((CClientVersion)(this)).AndroidResVersion.GetHashCode()));
					goto IL_019a;
				case 0:
					if (pCAppVersion_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_015b;
				case 3:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CClientVersion)(this)).IosAppVersion.GetHashCode();
					goto IL_01db;
				case 7:
					{
						num2 = ExprUtility.Xor((num2), (((CClientVersion)(this)).Idx.GetHashCode()));
						goto IL_005e;
					}
					IL_01e6:
					num = 3;
					continue;
					IL_005e:
					num = 13;
					continue;
					IL_015b:
					num = 12;
					continue;
					IL_0184:
					num = 5;
					continue;
					IL_01db:
					num = 11;
					continue;
					IL_0090:
					num = 1;
					continue;
					IL_019a:
					num = 0;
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
						goto __obf_state_449_default;
			__obf_state_449_11:
				if (iosResVersion_ != null)
				{
					goto __obf_state_449_15;
				}
				goto IL_025b;
			__obf_state_449_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).IosAppVersion));
				goto IL_0201;
			__obf_state_449_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).PCResVersion));
				goto IL_0217;
			__obf_state_449_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CClientVersion)(this)).Idx));
				goto IL_0250;
			__obf_state_449_default:
				if (((CClientVersion)(this)).Idx != 0)
				{
					goto __obf_state_449_7;
				}
				goto IL_0250;
			__obf_state_449_2:
				if (androidAppVersion_ != null)
				{
					goto __obf_state_449_12;
				}
				goto IL_01ec;
			__obf_state_449_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).IosResVersion));
				goto IL_025b;
			__obf_state_449_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).AndroidAppVersion));
				goto IL_01ec;
			__obf_state_449_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).PCAppVersion));
				goto IL_0061;
			__obf_state_449_8:
				if (pCAppVersion_ != null)
				{
					goto __obf_state_449_5;
				}
				goto IL_0061;
			__obf_state_449_6:
				if (pCResVersion_ != null)
				{
					goto __obf_state_449_4;
				}
				goto IL_0217;
			__obf_state_449_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_449_10:
				if (iosAppVersion_ != null)
				{
					goto __obf_state_449_14;
				}
				goto IL_0201;
			__obf_state_449_1:
				if (_unknownFields != null)
				{
					goto __obf_state_449_3;
				}
				return;
			__obf_state_449_13:
				if (androidResVersion_ != null)
				{
					goto __obf_state_449_9;
				}
				goto IL_0222;
			__obf_state_449_9:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((CClientVersion)(this)).AndroidResVersion));
					goto IL_0222;
				}
			IL_0250:
				goto __obf_state_449_10;
			IL_0222:
				goto __obf_state_449_8;
			IL_0217:
				goto __obf_state_449_1;
			IL_0201:
				goto __obf_state_449_11;
			IL_0061:
				goto __obf_state_449_6;
			IL_01ec:
				goto __obf_state_449_13;
			IL_025b:
				goto __obf_state_449_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 14;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (iosResVersion_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_01c3;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).PCResVersion));
					goto IL_00ac;
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CClientVersion)(this)).Idx));
					goto IL_0170;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CClientVersion)(this)).Idx != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0170;
				case 3:
					if (pCResVersion_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_00ac;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).IosAppVersion))));
					goto IL_007e;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 1:
					if (androidAppVersion_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_01a0;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).IosResVersion));
					goto IL_01c3;
				case 13:
					if (androidResVersion_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0051;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).AndroidAppVersion))));
					goto IL_01a0;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).AndroidResVersion))));
					goto IL_0051;
				case 5:
					if (iosAppVersion_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_007e;
				case 2:
					if (pCAppVersion_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0165;
				case 4:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((CClientVersion)(this)).PCAppVersion));
						goto IL_0165;
					}
					IL_01c3:
					num = 1;
					continue;
					IL_0165:
					num = 3;
					continue;
					IL_0170:
					num = 5;
					continue;
					IL_0051:
					num = 2;
					continue;
					IL_01a0:
					num = 13;
					continue;
					IL_00ac:
					num = 0;
					continue;
					IL_007e:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CClientVersion other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_450_default;
			__obf_state_450_7:
				((ClientVersionInfo)(((CClientVersion)(this)).PCResVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).PCResVersion));
				goto IL_01fc;
			__obf_state_450_12:
				((ClientVersionInfo)(((CClientVersion)(this)).IosResVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).IosResVersion));
				goto IL_0082;
			__obf_state_450_23:
				((ClientVersionInfo)(((CClientVersion)(this)).PCAppVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).PCAppVersion));
				goto IL_01ab;
			__obf_state_450_22:
				if (pCResVersion_ == null)
				{
					goto __obf_state_450_9;
				}
				goto IL_01f1;
			__obf_state_450_11:
				((CClientVersion)(this)).IosAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_01c1;
			__obf_state_450_17:
				((CClientVersion)(this)).PCAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_03d7;
			__obf_state_450_default:
				if (((CClientVersion)(other)).Idx != 0)
				{
					goto __obf_state_450_25;
				}
				goto IL_0381;
			__obf_state_450_1:
				if (iosAppVersion_ == null)
				{
					goto __obf_state_450_11;
				}
				goto IL_01c1;
			__obf_state_450_21:
				((ClientVersionInfo)(((CClientVersion)(this)).IosAppVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).IosAppVersion));
				goto IL_032c;
			__obf_state_450_14:
				if (androidAppVersion_ == null)
				{
					goto __obf_state_450_19;
				}
				goto IL_01b6;
			__obf_state_450_10:
				if (other.iosResVersion_ != null)
				{
					goto __obf_state_450_24;
				}
				goto IL_0082;
			__obf_state_450_9:
				((CClientVersion)(this)).PCResVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_01f1;
			__obf_state_450_16:
				if (other.iosAppVersion_ != null)
				{
					goto __obf_state_450_1;
				}
				goto IL_032c;
			__obf_state_450_26:
				if (other.pCAppVersion_ != null)
				{
					goto __obf_state_450_0;
				}
				goto IL_01ab;
			__obf_state_450_8:
				if (androidResVersion_ == null)
				{
					goto __obf_state_450_15;
				}
				goto IL_0295;
			__obf_state_450_6:
				if (other.androidResVersion_ != null)
				{
					goto __obf_state_450_8;
				}
				goto IL_027f;
			__obf_state_450_3:
				((ClientVersionInfo)(((CClientVersion)(this)).AndroidResVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).AndroidResVersion));
				goto IL_027f;
			__obf_state_450_19:
				((CClientVersion)(this)).AndroidAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_01b6;
			__obf_state_450_25:
				((CClientVersion)(this)).Idx = (((CClientVersion)(other)).Idx);
				goto IL_0381;
			__obf_state_450_0:
				if (pCAppVersion_ == null)
				{
					goto __obf_state_450_17;
				}
				goto IL_03d7;
			__obf_state_450_13:
				((ClientVersionInfo)(((CClientVersion)(this)).AndroidAppVersion)).MergeFrom((ClientVersionInfo)(((CClientVersion)(other)).AndroidAppVersion));
				goto IL_0188;
			__obf_state_450_18:
				if (other.androidAppVersion_ != null)
				{
					goto __obf_state_450_14;
				}
				goto IL_0188;
			__obf_state_450_5:
				((CClientVersion)(this)).IosResVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_01a0;
			__obf_state_450_15:
				((CClientVersion)(this)).AndroidResVersion = (ClientVersionInfo)(new ClientVersionInfo());
				goto IL_0295;
			__obf_state_450_24:
				if (iosResVersion_ == null)
				{
					goto __obf_state_450_5;
				}
				goto IL_01a0;
			__obf_state_450_20:
				if (other.pCResVersion_ != null)
				{
					goto __obf_state_450_22;
				}
				goto IL_01fc;
			__obf_state_450_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_03d7:
				goto __obf_state_450_23;
			IL_01a0:
				goto __obf_state_450_12;
			IL_0188:
				goto __obf_state_450_6;
			IL_01c1:
				goto __obf_state_450_21;
			IL_027f:
				goto __obf_state_450_26;
			IL_01fc:
				goto __obf_state_450_2;
			IL_0295:
				goto __obf_state_450_3;
			IL_01f1:
				goto __obf_state_450_7;
			IL_01ab:
				goto __obf_state_450_20;
			IL_01b6:
				goto __obf_state_450_13;
			IL_032c:
				goto __obf_state_450_10;
			IL_0082:
				goto __obf_state_450_18;
			IL_0381:
				goto __obf_state_450_16;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).IosAppVersion));
						break;
					case 8:
						if (pCResVersion_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_011d;
					case 23:
						((CClientVersion)(this)).AndroidAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_012a;
					case 22:
						num = ((num2 != (uint)ExprUtility.Multiply((204414885), (71198922))) ? 25 : 7);
						continue;
					case 5:
						num = ((num2 != (uint)34) ? 11 : 26);
						continue;
					case 25:
						if (num2 != (uint)(58))
						{
							goto IL_0135;
						}
						num = 8;
						continue;
					case 10:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						if (num2 != (uint)(42))
						{
							goto IL_0135;
						}
						num = 0;
						continue;
					case 9:
						((CClientVersion)(this)).IosResVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_019f;
					case 29:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).AndroidAppVersion));
						break;
					case 4:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_0135;
						}
						num = 14;
						continue;
					case 26:
						if (androidAppVersion_ == null)
						{
							num = 23;
							continue;
						}
						goto IL_012a;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 7:
						if (pCAppVersion_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_02b9;
					case 20:
						((CClientVersion)(this)).AndroidResVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_0246;
					case 24:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).PCAppVersion));
						break;
					case 12:
						((CClientVersion)(this)).PCResVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_011d;
					case 27:
						num = ((num2 != (uint)8) ? 18 : 15);
						continue;
					case 17:
						((CClientVersion)(this)).PCAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_02b9;
					case 13:
						num = ((num2 > (uint)(42)) ? 22 : 5);
						continue;
					case 28:
						((CClientVersion)(this)).IosAppVersion = (ClientVersionInfo)(new ClientVersionInfo());
						goto IL_0438;
					default:
						num = ((num2 > (uint)(26)) ? 13 : 27);
						continue;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).IosResVersion));
						break;
					case 15:
						((CClientVersion)(this)).Idx = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (androidResVersion_ == null)
						{
							num = 20;
							continue;
						}
						goto IL_0246;
					case 18:
						num = ((num2 != (uint)18) ? 4 : 16);
						continue;
					case 19:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).PCResVersion));
						break;
					case 14:
						if (iosResVersion_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_019f;
					case 16:
						if (iosAppVersion_ == null)
						{
							num = 28;
							continue;
						}
						goto IL_0438;
					case 21:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((CClientVersion)(this)).AndroidResVersion));
							break;
						}
						IL_019f:
						num = 2;
						continue;
						IL_011d:
						num = 19;
						continue;
						IL_0438:
						num = 3;
						continue;
						IL_0135:
						num = 10;
						continue;
						IL_0246:
						num = 21;
						continue;
						IL_012a:
						num = 29;
						continue;
						IL_02b9:
						num = 24;
						continue;
					}
					break;
				}
			}
		}
	}
}

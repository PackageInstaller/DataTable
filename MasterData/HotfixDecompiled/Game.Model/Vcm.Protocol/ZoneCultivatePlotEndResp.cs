namespace Vcm.Protocol
{
	public sealed class ZoneCultivatePlotEndResp : IMessage<ZoneCultivatePlotEndResp>, IMessage, IEquatable<ZoneCultivatePlotEndResp>, IDeepCloneable<ZoneCultivatePlotEndResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivatePlotEndResp> _parser = new MessageParser<ZoneCultivatePlotEndResp>(() => new ZoneCultivatePlotEndResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int CurrentLogicFieldNumber = 2;

		private ZoneCultivatePlotStoryInfoMsg currentLogic_;

		public const int NextLogicFieldNumber = 3;

		private ZoneCultivatePlotStoryInfoMsg nextLogic_;

		public const int HasForceNextStageFieldNumber = 4;

		private bool hasForceNextStage_;

		public const int VideoKeyInfoFieldNumber = 5;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		public const int OtherChangeLogicFieldNumber = 6;

		private ZoneCultivateChangeLogicMsg otherChangeLogic_;

		public const int UnlockRpIpidListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_unlockRpIpidList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> unlockRpIpidList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivatePlotEndResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[103];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivatePlotEndResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotStoryInfoMsg CurrentLogic
		{
			get
			{
				return currentLogic_;
			}
			set
			{
				currentLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotStoryInfoMsg NextLogic
		{
			get
			{
				return nextLogic_;
			}
			set
			{
				nextLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasForceNextStage
		{
			get
			{
				return hasForceNextStage_;
			}
			set
			{
				hasForceNextStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateChangeLogicMsg OtherChangeLogic
		{
			get
			{
				return otherChangeLogic_;
			}
			set
			{
				otherChangeLogic_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> UnlockRpIpidList => unlockRpIpidList_;

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndResp()
		{
			unlockRpIpidList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndResp(ZoneCultivatePlotEndResp other)
		{
			int num = 7;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp11 = default;
			object obj8 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp12 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp15 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp7 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp14 = default;
			object obj10 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp5 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp3 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp10 = default;
			object obj7 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp8 = default;
			object obj5 = default;
			ZoneCultivatePlotEndResp zoneCultivatePlotEndResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivatePlotEndResp zoneCultivatePlotEndResp9;
				object obj6;
				ZoneCultivatePlotEndResp zoneCultivatePlotEndResp6;
				object obj4;
				ZoneCultivatePlotEndResp zoneCultivatePlotEndResp13;
				object obj9;
				ZoneCultivatePlotEndResp zoneCultivatePlotEndResp4;
				object obj3;
				ZoneCultivatePlotEndResp zoneCultivatePlotEndResp2;
				object obj2;
				switch (num)
				{
				case 10:
					zoneCultivatePlotEndResp11.retInfo_ = (RetInfo)obj8;
					if (other.currentLogic_ == null)
					{
						zoneCultivatePlotEndResp12 = this;
						num = 14;
					}
					else
					{
						zoneCultivatePlotEndResp12 = this;
						num = 15;
					}
					break;
				case 1:
					zoneCultivatePlotEndResp9 = zoneCultivatePlotEndResp15;
					obj6 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_0206;
				case 5:
					zoneCultivatePlotEndResp6 = zoneCultivatePlotEndResp7;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_018d;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneCultivatePlotEndResp7 = this;
						num = 3;
					}
					else
					{
						zoneCultivatePlotEndResp7 = this;
						num = 5;
					}
					break;
				case 9:
					zoneCultivatePlotEndResp9 = zoneCultivatePlotEndResp15;
					obj6 = null;
					goto IL_0206;
				case 15:
					zoneCultivatePlotEndResp13 = zoneCultivatePlotEndResp12;
					obj9 = ((ZoneCultivatePlotStoryInfoMsg)(other.currentLogic_)).Clone();
					goto IL_01b4;
				case 6:
					zoneCultivatePlotEndResp14.nextLogic_ = (ZoneCultivatePlotStoryInfoMsg)obj10;
					hasForceNextStage_ = other.hasForceNextStage_;
					if (other.videoKeyInfo_ == null)
					{
						zoneCultivatePlotEndResp15 = this;
						num = 9;
					}
					else
					{
						zoneCultivatePlotEndResp15 = this;
						num = 1;
					}
					break;
				case 0:
					zoneCultivatePlotEndResp4 = zoneCultivatePlotEndResp5;
					obj3 = null;
					goto IL_01dd;
				case 14:
					zoneCultivatePlotEndResp13 = zoneCultivatePlotEndResp12;
					obj9 = null;
					goto IL_01b4;
				case 4:
					zoneCultivatePlotEndResp2 = zoneCultivatePlotEndResp3;
					obj2 = ((ZoneCultivateChangeLogicMsg)(other.otherChangeLogic_)).Clone();
					goto IL_022f;
				case 12:
					zoneCultivatePlotEndResp10.currentLogic_ = (ZoneCultivatePlotStoryInfoMsg)obj7;
					if (other.nextLogic_ == null)
					{
						zoneCultivatePlotEndResp5 = this;
						num = 0;
					}
					else
					{
						zoneCultivatePlotEndResp5 = this;
						num = 13;
					}
					break;
				case 8:
					zoneCultivatePlotEndResp8.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj5;
					if (other.otherChangeLogic_ == null)
					{
						zoneCultivatePlotEndResp3 = this;
						num = 2;
					}
					else
					{
						zoneCultivatePlotEndResp3 = this;
						num = 4;
					}
					break;
				case 3:
					zoneCultivatePlotEndResp6 = zoneCultivatePlotEndResp7;
					obj4 = null;
					goto IL_018d;
				case 13:
					zoneCultivatePlotEndResp4 = zoneCultivatePlotEndResp5;
					obj3 = ((ZoneCultivatePlotStoryInfoMsg)(other.nextLogic_)).Clone();
					goto IL_01dd;
				case 2:
					zoneCultivatePlotEndResp2 = zoneCultivatePlotEndResp3;
					obj2 = null;
					goto IL_022f;
				case 11:
					{
						zoneCultivatePlotEndResp.otherChangeLogic_ = (ZoneCultivateChangeLogicMsg)obj;
						unlockRpIpidList_ = ((RepeatedField<int>)(other.unlockRpIpidList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0206:
					obj5 = obj6;
					zoneCultivatePlotEndResp8 = zoneCultivatePlotEndResp9;
					num = 8;
					break;
					IL_022f:
					obj = obj2;
					zoneCultivatePlotEndResp = zoneCultivatePlotEndResp2;
					num = 11;
					break;
					IL_01dd:
					obj10 = obj3;
					zoneCultivatePlotEndResp14 = zoneCultivatePlotEndResp4;
					num = 6;
					break;
					IL_018d:
					obj8 = obj4;
					zoneCultivatePlotEndResp11 = zoneCultivatePlotEndResp6;
					num = 10;
					break;
					IL_01b4:
					obj7 = obj9;
					zoneCultivatePlotEndResp10 = zoneCultivatePlotEndResp13;
					num = 12;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivatePlotEndResp Clone()
		{
			return new ZoneCultivatePlotEndResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivatePlotEndResp)(this)).Equals((ZoneCultivatePlotEndResp)(other as ZoneCultivatePlotEndResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivatePlotEndResp other)
		{
			int num = ((other != null) ? 4 : 14);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (((RepeatedField<int>)(unlockRpIpidList_)).Equals((RepeatedField<int>)(other.unlockRpIpidList_)) ? 12 : 9);
					break;
				case 13:
					num = (object.Equals(((ZoneCultivatePlotEndResp)(this)).RetInfo, ((ZoneCultivatePlotEndResp)(other)).RetInfo) ? 2 : 17);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((ZoneCultivatePlotEndResp)(this)).CurrentLogic, ((ZoneCultivatePlotEndResp)(other)).CurrentLogic)) ? 8 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other == this) ? 11 : 13);
					break;
				case 16:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = (object.Equals(((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic, ((ZoneCultivatePlotEndResp)(other)).OtherChangeLogic) ? 7 : 1);
					break;
				case 10:
					return (byte)(0) != 0;
				case 0:
					num = ((!object.Equals(((ZoneCultivatePlotEndResp)(this)).NextLogic, ((ZoneCultivatePlotEndResp)(other)).NextLogic)) ? 16 : 6);
					break;
				case 6:
					num = ((((ZoneCultivatePlotEndResp)(this)).HasForceNextStage != ((ZoneCultivatePlotEndResp)(other)).HasForceNextStage) ? 10 : 5);
					break;
				case 5:
					num = ((!object.Equals(((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo, ((ZoneCultivatePlotEndResp)(other)).VideoKeyInfo)) ? 3 : 15);
					break;
				case 12:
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
				case 7:
					if (videoKeyInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00b4;
				case 10:
					num2 ^= ((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo.GetHashCode();
					goto IL_00b4;
				case 0:
					num2 ^= unlockRpIpidList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 4:
					if (currentLogic_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0166;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_015b;
				case 8:
					num2 ^= ((ZoneCultivatePlotEndResp)(this)).CurrentLogic.GetHashCode();
					goto IL_0166;
				case 12:
					if (((ZoneCultivatePlotEndResp)(this)).HasForceNextStage)
					{
						num = 13;
						continue;
					}
					goto IL_00bf;
				case 6:
					num2 ^= ((ZoneCultivatePlotEndResp)(this)).RetInfo.GetHashCode();
					goto IL_015b;
				case 9:
					if (nextLogic_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0116;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotEndResp)(this)).HasForceNextStage.GetHashCode()));
					goto IL_00bf;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotEndResp)(this)).NextLogic.GetHashCode()));
					goto IL_0116;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic.GetHashCode()));
					goto IL_0145;
				case 11:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					{
						if (otherChangeLogic_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_0145;
					}
					IL_0166:
					num = 9;
					continue;
					IL_0145:
					num = 0;
					continue;
					IL_0116:
					num = 12;
					continue;
					IL_00b4:
					num = 2;
					continue;
					IL_00bf:
					num = 7;
					continue;
					IL_015b:
					num = 4;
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
						goto __obf_state_760_default;
			__obf_state_760_4:
				((RepeatedField<int>)(unlockRpIpidList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_unlockRpIpidList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_760_1;
				}
				return;
			__obf_state_760_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic));
				goto IL_015e;
			__obf_state_760_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo));
				goto IL_01a4;
			__obf_state_760_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneCultivatePlotEndResp)(this)).HasForceNextStage ? ((byte)1) : ((byte)0))) != 0);
				goto IL_01af;
			__obf_state_760_6:
				if (nextLogic_ != null)
				{
					goto __obf_state_760_13;
				}
				goto IL_00ef;
			__obf_state_760_0:
				if (((ZoneCultivatePlotEndResp)(this)).HasForceNextStage)
				{
					goto __obf_state_760_5;
				}
				goto IL_01af;
			__obf_state_760_9:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_760_3;
				}
				goto IL_01a4;
			__obf_state_760_2:
				if (currentLogic_ != null)
				{
					goto __obf_state_760_10;
				}
				goto IL_0130;
			__obf_state_760_default:
				if (retInfo_ != null)
				{
					goto __obf_state_760_12;
				}
				goto IL_0125;
			__obf_state_760_7:
				if (otherChangeLogic_ != null)
				{
					goto __obf_state_760_11;
				}
				goto IL_015e;
			__obf_state_760_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_760_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).NextLogic));
				goto IL_00ef;
			__obf_state_760_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).RetInfo));
				goto IL_0125;
			__obf_state_760_10:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).CurrentLogic));
					goto IL_0130;
				}
			IL_01af:
				goto __obf_state_760_9;
			IL_0125:
				goto __obf_state_760_2;
			IL_01a4:
				goto __obf_state_760_7;
			IL_0130:
				goto __obf_state_760_6;
			IL_015e:
				goto __obf_state_760_4;
			IL_00ef:
				goto __obf_state_760_0;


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
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndResp)(this)).NextLogic));
					goto IL_01dc;
				case 7:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0098;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo));
					goto IL_0072;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic))));
					goto IL_00a3;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					if (((ZoneCultivatePlotEndResp)(this)).HasForceNextStage)
					{
						num = 7;
						continue;
					}
					goto IL_0098;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndResp)(this)).RetInfo))))));
					goto IL_008d;
				case 2:
					if (otherChangeLogic_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_00a3;
				case 12:
					if (videoKeyInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0072;
				case 1:
					num2 += ((RepeatedField<int>)(unlockRpIpidList_)).CalculateSize((FieldCodec<int>)(_repeated_unlockRpIpidList_codec));
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 6:
					if (nextLogic_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_01dc;
				case 4:
					if (currentLogic_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0257;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivatePlotEndResp)(this)).CurrentLogic));
					goto IL_0257;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (retInfo_ != null)
						{
							num = 5;
							continue;
						}
						goto IL_008d;
					}
					IL_00a3:
					num = 1;
					continue;
					IL_0257:
					num = 6;
					continue;
					IL_0072:
					num = 2;
					continue;
					IL_0098:
					num = 12;
					continue;
					IL_008d:
					num = 4;
					continue;
					IL_01dc:
					num = 9;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivatePlotEndResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_761_default;
			__obf_state_761_20:
				((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_01fa;
			__obf_state_761_22:
				if (currentLogic_ == null)
				{
					goto __obf_state_761_4;
				}
				goto IL_0335;
			__obf_state_761_16:
				((ZoneCultivateChangeLogicMsg)(((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic)).MergeFrom((ZoneCultivateChangeLogicMsg)(((ZoneCultivatePlotEndResp)(other)).OtherChangeLogic));
				goto IL_0309;
			__obf_state_761_0:
				((VideoSecretKeyInfoMsg)(((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneCultivatePlotEndResp)(other)).VideoKeyInfo));
				goto IL_02cc;
			__obf_state_761_12:
				if (nextLogic_ == null)
				{
					goto __obf_state_761_14;
				}
				goto IL_008a;
			__obf_state_761_6:
				((RetInfo)(((ZoneCultivatePlotEndResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivatePlotEndResp)(other)).RetInfo));
				goto IL_00ab;
			__obf_state_761_14:
				((ZoneCultivatePlotEndResp)(this)).NextLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
				goto IL_008a;
			__obf_state_761_11:
				((ZoneCultivatePlotEndResp)(this)).HasForceNextStage = ((((ZoneCultivatePlotEndResp)(other)).HasForceNextStage ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0314;
			__obf_state_761_8:
				((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
				goto IL_00cc;
			__obf_state_761_3:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_761_17;
				}
				goto IL_02cc;
			__obf_state_761_15:
				if (otherChangeLogic_ == null)
				{
					goto __obf_state_761_8;
				}
				goto IL_00cc;
			__obf_state_761_21:
				((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotEndResp)(this)).CurrentLogic)).MergeFrom((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotEndResp)(other)).CurrentLogic));
				goto IL_00b6;
			__obf_state_761_2:
				if (retInfo_ == null)
				{
					goto __obf_state_761_10;
				}
				goto IL_0095;
			__obf_state_761_1:
				if (other.currentLogic_ != null)
				{
					goto __obf_state_761_22;
				}
				goto IL_00b6;
			__obf_state_761_5:
				((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotEndResp)(this)).NextLogic)).MergeFrom((ZoneCultivatePlotStoryInfoMsg)(((ZoneCultivatePlotEndResp)(other)).NextLogic));
				goto IL_007a;
			__obf_state_761_13:
				if (other.otherChangeLogic_ != null)
				{
					goto __obf_state_761_15;
				}
				goto IL_0309;
			__obf_state_761_19:
				if (other.nextLogic_ != null)
				{
					goto __obf_state_761_12;
				}
				goto IL_007a;
			__obf_state_761_9:
				if (((ZoneCultivatePlotEndResp)(other)).HasForceNextStage)
				{
					goto __obf_state_761_11;
				}
				goto IL_0314;
			__obf_state_761_17:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_761_20;
				}
				goto IL_01fa;
			__obf_state_761_10:
				((ZoneCultivatePlotEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0095;
			__obf_state_761_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_761_2;
				}
				goto IL_00ab;
			__obf_state_761_4:
				((ZoneCultivatePlotEndResp)(this)).CurrentLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
				goto IL_0335;
			__obf_state_761_18:
				{
					((RepeatedField<int>)(unlockRpIpidList_)).Add((IEnumerable<int>)(other.unlockRpIpidList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_008a:
				goto __obf_state_761_5;
			IL_02cc:
				goto __obf_state_761_13;
			IL_007a:
				goto __obf_state_761_9;
			IL_0309:
				goto __obf_state_761_18;
			IL_0095:
				goto __obf_state_761_6;
			IL_00b6:
				goto __obf_state_761_19;
			IL_01fa:
				goto __obf_state_761_0;
			IL_0335:
				goto __obf_state_761_21;
			IL_00cc:
				goto __obf_state_761_16;
			IL_0314:
				goto __obf_state_761_3;
			IL_00ab:
				goto __obf_state_761_1;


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
					case 15:
						if (retInfo_ == null)
						{
							num = 26;
							continue;
						}
						goto IL_038b;
					case 2:
						if (videoKeyInfo_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_03a1;
					case 19:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						num = ((num2 <= (uint)18) ? 0 : 9);
						continue;
					case 27:
						((RepeatedField<int>)(unlockRpIpidList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_unlockRpIpidList_codec));
						break;
					case 0:
						num = ((num2 == (uint)(10)) ? 15 : 4);
						continue;
					case 13:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo));
						break;
					case 6:
						((ZoneCultivatePlotEndResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_03a1;
					case 8:
						num = ((num2 != (uint)(42)) ? 11 : 2);
						continue;
					case 20:
						((ZoneCultivatePlotEndResp)(this)).HasForceNextStage = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 28:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).NextLogic));
						break;
					case 22:
						if (num2 == (uint)32)
						{
							num = 20;
							continue;
						}
						goto IL_0169;
					case 29:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					default:
						num = ((num2 > (uint)32) ? 7 : 14);
						continue;
					case 21:
						((ZoneCultivatePlotEndResp)(this)).NextLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
						goto IL_042a;
					case 7:
						num = ((num2 <= (uint)(50)) ? 8 : 10);
						continue;
					case 10:
						if (num2 != (uint)(88))
						{
							num = 23;
							continue;
						}
						goto IL_0298;
					case 23:
						if (num2 != (uint)90)
						{
							goto IL_0169;
						}
						goto IL_0298;
					case 26:
						((ZoneCultivatePlotEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_038b;
					case 4:
						if (num2 != (uint)18)
						{
							goto IL_0169;
						}
						num = 24;
						continue;
					case 11:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0169;
						}
						num = 3;
						continue;
					case 1:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic));
						break;
					case 24:
						if (currentLogic_ == null)
						{
							num = 16;
							continue;
						}
						goto IL_02a3;
					case 25:
						((ZoneCultivatePlotEndResp)(this)).OtherChangeLogic = (ZoneCultivateChangeLogicMsg)(new ZoneCultivateChangeLogicMsg());
						goto IL_015e;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).CurrentLogic));
						break;
					case 12:
						if (nextLogic_ == null)
						{
							num = 21;
							continue;
						}
						goto IL_042a;
					case 3:
						if (otherChangeLogic_ == null)
						{
							num = 25;
							continue;
						}
						goto IL_015e;
					case 9:
						num = ((num2 != (uint)(26)) ? 22 : 12);
						continue;
					case 16:
						((ZoneCultivatePlotEndResp)(this)).CurrentLogic = (ZoneCultivatePlotStoryInfoMsg)(new ZoneCultivatePlotStoryInfoMsg());
						goto IL_02a3;
					case 18:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivatePlotEndResp)(this)).RetInfo));
							break;
						}
						IL_03a1:
						num = 13;
						continue;
						IL_015e:
						num = 1;
						continue;
						IL_02a3:
						num = 5;
						continue;
						IL_0298:
						num = 27;
						continue;
						IL_042a:
						num = 28;
						continue;
						IL_038b:
						num = 18;
						continue;
						IL_0169:
						num = 19;
						continue;
					}
					break;
				}
			}
		}
	}
}

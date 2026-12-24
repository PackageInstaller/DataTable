namespace Vcm.Protocol
{
	public sealed class ZoneFightPveStartResp : IMessage<ZoneFightPveStartResp>, IMessage, IEquatable<ZoneFightPveStartResp>, IDeepCloneable<ZoneFightPveStartResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveStartResp> _parser = new MessageParser<ZoneFightPveStartResp>(() => new ZoneFightPveStartResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int SettingFieldNumber = 2;

		private PvpGameSetting setting_;

		public const int MonsterPackFieldNumber = 3;

		private ClientMonsterPack monsterPack_;

		public const int PlayerFieldNumber = 4;

		private FightPlayer player_;

		public const int ExtraParamFieldNumber = 5;

		private PveStartRespExtraParam extraParam_;

		public const int PatchConfigInfoFieldNumber = 6;

		private FightPatchConfigInfoMsg patchConfigInfo_;

		public const int VideoKeyInfoFieldNumber = 7;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveStartResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveStartResp.Descriptor;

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
		public PvpGameSetting Setting
		{
			get
			{
				return setting_;
			}
			set
			{
				setting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientMonsterPack MonsterPack
		{
			get
			{
				return monsterPack_;
			}
			set
			{
				monsterPack_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightPlayer Player
		{
			get
			{
				return player_;
			}
			set
			{
				player_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveStartRespExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightPatchConfigInfoMsg PatchConfigInfo
		{
			get
			{
				return patchConfigInfo_;
			}
			set
			{
				patchConfigInfo_ = value;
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
		public ZoneFightPveStartResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartResp(ZoneFightPveStartResp other)
		{
			int num = 18;
			ZoneFightPveStartResp zoneFightPveStartResp8 = default;
			object obj6 = default;
			ZoneFightPveStartResp zoneFightPveStartResp9 = default;
			ZoneFightPveStartResp zoneFightPveStartResp21 = default;
			ZoneFightPveStartResp zoneFightPveStartResp16 = default;
			ZoneFightPveStartResp zoneFightPveStartResp5 = default;
			ZoneFightPveStartResp zoneFightPveStartResp3 = default;
			ZoneFightPveStartResp zoneFightPveStartResp19 = default;
			object obj13 = default;
			ZoneFightPveStartResp zoneFightPveStartResp12 = default;
			ZoneFightPveStartResp zoneFightPveStartResp20 = default;
			object obj14 = default;
			ZoneFightPveStartResp zoneFightPveStartResp10 = default;
			ZoneFightPveStartResp zoneFightPveStartResp14 = default;
			object obj9 = default;
			ZoneFightPveStartResp zoneFightPveStartResp11 = default;
			object obj7 = default;
			ZoneFightPveStartResp zoneFightPveStartResp6 = default;
			object obj4 = default;
			ZoneFightPveStartResp zoneFightPveStartResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveStartResp zoneFightPveStartResp7;
				object obj5;
				ZoneFightPveStartResp zoneFightPveStartResp15;
				object obj10;
				ZoneFightPveStartResp zoneFightPveStartResp4;
				object obj3;
				ZoneFightPveStartResp zoneFightPveStartResp2;
				object obj2;
				ZoneFightPveStartResp zoneFightPveStartResp18;
				object obj12;
				ZoneFightPveStartResp zoneFightPveStartResp17;
				object obj11;
				ZoneFightPveStartResp zoneFightPveStartResp13;
				object obj8;
				switch (num)
				{
				case 17:
					zoneFightPveStartResp8.monsterPack_ = (ClientMonsterPack)obj6;
					if (other.player_ == null)
					{
						zoneFightPveStartResp9 = this;
						num = 2;
					}
					else
					{
						zoneFightPveStartResp9 = this;
						num = 3;
					}
					break;
				case 4:
					zoneFightPveStartResp7 = zoneFightPveStartResp21;
					obj5 = ((PveStartRespExtraParam)(other.extraParam_)).Clone();
					goto IL_02a7;
				case 11:
					zoneFightPveStartResp7 = zoneFightPveStartResp21;
					obj5 = null;
					goto IL_02a7;
				case 13:
					zoneFightPveStartResp15 = zoneFightPveStartResp16;
					obj10 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_02f9;
				case 15:
					zoneFightPveStartResp4 = zoneFightPveStartResp5;
					obj3 = ((ClientMonsterPack)(other.monsterPack_)).Clone();
					goto IL_0255;
				case 14:
					zoneFightPveStartResp2 = zoneFightPveStartResp3;
					obj2 = null;
					goto IL_0205;
				case 9:
					zoneFightPveStartResp19.patchConfigInfo_ = (FightPatchConfigInfoMsg)obj13;
					if (other.videoKeyInfo_ == null)
					{
						zoneFightPveStartResp16 = this;
						num = 8;
					}
					else
					{
						zoneFightPveStartResp16 = this;
						num = 13;
					}
					break;
				case 8:
					zoneFightPveStartResp15 = zoneFightPveStartResp16;
					obj10 = null;
					goto IL_02f9;
				case 19:
					zoneFightPveStartResp18 = zoneFightPveStartResp12;
					obj12 = ((PvpGameSetting)(other.setting_)).Clone();
					goto IL_022c;
				case 16:
					zoneFightPveStartResp20.player_ = (FightPlayer)obj14;
					if (other.extraParam_ == null)
					{
						zoneFightPveStartResp21 = this;
						num = 11;
					}
					else
					{
						zoneFightPveStartResp21 = this;
						num = 4;
					}
					break;
				case 3:
					zoneFightPveStartResp17 = zoneFightPveStartResp9;
					obj11 = ((FightPlayer)(other.player_)).Clone();
					goto IL_027e;
				case 21:
					zoneFightPveStartResp13 = zoneFightPveStartResp10;
					obj8 = null;
					goto IL_02d0;
				case 6:
					zoneFightPveStartResp18 = zoneFightPveStartResp12;
					obj12 = null;
					goto IL_022c;
				case 2:
					zoneFightPveStartResp17 = zoneFightPveStartResp9;
					obj11 = null;
					goto IL_027e;
				case 0:
					zoneFightPveStartResp14.setting_ = (PvpGameSetting)obj9;
					if (other.monsterPack_ == null)
					{
						zoneFightPveStartResp5 = this;
						num = 10;
					}
					else
					{
						zoneFightPveStartResp5 = this;
						num = 15;
					}
					break;
				case 1:
					zoneFightPveStartResp13 = zoneFightPveStartResp10;
					obj8 = ((FightPatchConfigInfoMsg)(other.patchConfigInfo_)).Clone();
					goto IL_02d0;
				case 12:
					zoneFightPveStartResp11.retInfo_ = (RetInfo)obj7;
					if (other.setting_ == null)
					{
						zoneFightPveStartResp12 = this;
						num = 6;
					}
					else
					{
						zoneFightPveStartResp12 = this;
						num = 19;
					}
					break;
				case 5:
					zoneFightPveStartResp6.extraParam_ = (PveStartRespExtraParam)obj4;
					if (other.patchConfigInfo_ == null)
					{
						zoneFightPveStartResp10 = this;
						num = 21;
					}
					else
					{
						zoneFightPveStartResp10 = this;
						num = 1;
					}
					break;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveStartResp3 = this;
						num = 14;
					}
					else
					{
						zoneFightPveStartResp3 = this;
						num = 7;
					}
					break;
				case 10:
					zoneFightPveStartResp4 = zoneFightPveStartResp5;
					obj3 = null;
					goto IL_0255;
				case 7:
					zoneFightPveStartResp2 = zoneFightPveStartResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0205;
				case 20:
					{
						zoneFightPveStartResp.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_02a7:
					obj4 = obj5;
					zoneFightPveStartResp6 = zoneFightPveStartResp7;
					num = 5;
					break;
					IL_0205:
					obj7 = obj2;
					zoneFightPveStartResp11 = zoneFightPveStartResp2;
					num = 12;
					break;
					IL_0255:
					obj6 = obj3;
					zoneFightPveStartResp8 = zoneFightPveStartResp4;
					num = 17;
					break;
					IL_02f9:
					obj = obj10;
					zoneFightPveStartResp = zoneFightPveStartResp15;
					num = 20;
					break;
					IL_02d0:
					obj13 = obj8;
					zoneFightPveStartResp19 = zoneFightPveStartResp13;
					num = 9;
					break;
					IL_027e:
					obj14 = obj11;
					zoneFightPveStartResp20 = zoneFightPveStartResp17;
					num = 16;
					break;
					IL_022c:
					obj9 = obj12;
					zoneFightPveStartResp14 = zoneFightPveStartResp18;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveStartResp Clone()
		{
			return new ZoneFightPveStartResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveStartResp)(this)).Equals((ZoneFightPveStartResp)(other as ZoneFightPveStartResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveStartResp other)
		{
			int num = ((other != null) ? 14 : 7);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneFightPveStartResp)(this)).PatchConfigInfo, ((ZoneFightPveStartResp)(other)).PatchConfigInfo)) ? 15 : 1);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((!object.Equals(((ZoneFightPveStartResp)(this)).MonsterPack, ((ZoneFightPveStartResp)(other)).MonsterPack)) ? 8 : 11);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 17:
					num = ((!object.Equals(((ZoneFightPveStartResp)(this)).Setting, ((ZoneFightPveStartResp)(other)).Setting)) ? 12 : 6);
					break;
				case 11:
					num = ((!object.Equals(((ZoneFightPveStartResp)(this)).Player, ((ZoneFightPveStartResp)(other)).Player)) ? 2 : 9);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = (object.Equals(((ZoneFightPveStartResp)(this)).VideoKeyInfo, ((ZoneFightPveStartResp)(other)).VideoKeyInfo) ? 5 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = (object.Equals(((ZoneFightPveStartResp)(this)).ExtraParam, ((ZoneFightPveStartResp)(other)).ExtraParam) ? 10 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((other == this) ? 3 : 16);
					break;
				case 16:
					num = ((!object.Equals(((ZoneFightPveStartResp)(this)).RetInfo, ((ZoneFightPveStartResp)(other)).RetInfo)) ? 13 : 17);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveStartResp)(this)).MonsterPack.GetHashCode()));
					goto IL_00ec;
				case 8:
					num2 ^= ((ZoneFightPveStartResp)(this)).PatchConfigInfo.GetHashCode();
					goto IL_0165;
				case 14:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveStartResp)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_01fd;
				case 9:
					if (monsterPack_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_00ec;
				case 0:
					if (player_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00aa;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					if (extraParam_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_00b5;
				case 5:
					num2 ^= ((ZoneFightPveStartResp)(this)).Setting.GetHashCode();
					goto IL_01b3;
				case 7:
					if (patchConfigInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0165;
				case 13:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveStartResp)(this)).RetInfo.GetHashCode()));
					goto IL_00f7;
				case 2:
					if (setting_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_01b3;
				case 10:
					num2 ^= ((ZoneFightPveStartResp)(this)).ExtraParam.GetHashCode();
					goto IL_00b5;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_00f7;
				case 11:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_01fd;
				case 3:
					{
						num2 ^= ((ZoneFightPveStartResp)(this)).Player.GetHashCode();
						goto IL_00aa;
					}
					IL_01fd:
					num = 14;
					continue;
					IL_00f7:
					num = 2;
					continue;
					IL_00ec:
					num = 0;
					continue;
					IL_01b3:
					num = 9;
					continue;
					IL_00b5:
					num = 7;
					continue;
					IL_0165:
					num = 11;
					continue;
					IL_00aa:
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
						goto __obf_state_1030_default;
			__obf_state_1030_4:
				if (setting_ != null)
				{
					goto __obf_state_1030_10;
				}
				goto IL_005e;
			__obf_state_1030_0:
				if (videoKeyInfo_ != null)
				{
					goto __obf_state_1030_13;
				}
				goto IL_00cb;
			__obf_state_1030_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).Player));
				goto IL_02b9;
			__obf_state_1030_6:
				if (patchConfigInfo_ != null)
				{
					goto __obf_state_1030_2;
				}
				goto IL_00e1;
			__obf_state_1030_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1030_9;
				}
				return;
			__obf_state_1030_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1030_14;
				}
				goto IL_0298;
			__obf_state_1030_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).PatchConfigInfo));
				goto IL_00e1;
			__obf_state_1030_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1030_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).RetInfo));
				goto IL_0298;
			__obf_state_1030_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).VideoKeyInfo));
				goto IL_00cb;
			__obf_state_1030_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).ExtraParam));
				goto IL_00d6;
			__obf_state_1030_3:
				if (extraParam_ != null)
				{
					goto __obf_state_1030_11;
				}
				goto IL_00d6;
			__obf_state_1030_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).MonsterPack));
				goto IL_01b5;
			__obf_state_1030_7:
				if (monsterPack_ != null)
				{
					goto __obf_state_1030_12;
				}
				goto IL_01b5;
			__obf_state_1030_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveStartResp)(this)).Setting));
				goto IL_005e;
			__obf_state_1030_8:
				{
					if (player_ != null)
					{
						goto __obf_state_1030_1;
					}
					goto IL_02b9;
				}
			IL_02b9:
				goto __obf_state_1030_3;
			IL_01b5:
				goto __obf_state_1030_8;
			IL_00d6:
				goto __obf_state_1030_6;
			IL_005e:
				goto __obf_state_1030_7;
			IL_0298:
				goto __obf_state_1030_4;
			IL_00cb:
				goto __obf_state_1030_5;
			IL_00e1:
				goto __obf_state_1030_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (monsterPack_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_016f;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).ExtraParam))))));
					goto IL_02fb;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).MonsterPack));
					goto IL_016f;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).VideoKeyInfo));
					goto IL_014c;
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 10:
					if (extraParam_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_02fb;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).Setting))));
					goto IL_0164;
				case 14:
					if (setting_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0164;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0120;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).PatchConfigInfo));
					goto IL_01e8;
				case 5:
					if (player_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_010a;
				case 12:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).RetInfo))))));
					goto IL_0120;
				case 15:
					if (videoKeyInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_014c;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveStartResp)(this)).Player));
					goto IL_010a;
				case 9:
					{
						if (patchConfigInfo_ != null)
						{
							num = 7;
							continue;
						}
						goto IL_01e8;
					}
					IL_014c:
					num = 12;
					continue;
					IL_010a:
					num = 10;
					continue;
					IL_01e8:
					num = 15;
					continue;
					IL_02fb:
					num = 9;
					continue;
					IL_0120:
					num = 14;
					continue;
					IL_0164:
					num = 0;
					continue;
					IL_016f:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveStartResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1031_default;
			__obf_state_1031_11:
				if (patchConfigInfo_ == null)
				{
					goto __obf_state_1031_15;
				}
				goto IL_0189;
			__obf_state_1031_19:
				((ZoneFightPveStartResp)(this)).ExtraParam = (PveStartRespExtraParam)(new PveStartRespExtraParam());
				goto IL_0337;
			__obf_state_1031_7:
				if (monsterPack_ == null)
				{
					goto __obf_state_1031_9;
				}
				goto IL_00c3;
			__obf_state_1031_4:
				((RetInfo)(((ZoneFightPveStartResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveStartResp)(other)).RetInfo));
				goto IL_009d;
			__obf_state_1031_24:
				((FightPatchConfigInfoMsg)(((ZoneFightPveStartResp)(this)).PatchConfigInfo)).MergeFrom((FightPatchConfigInfoMsg)(((ZoneFightPveStartResp)(other)).PatchConfigInfo));
				goto IL_01d4;
			__obf_state_1031_20:
				if (retInfo_ == null)
				{
					goto __obf_state_1031_13;
				}
				goto IL_0321;
			__obf_state_1031_0:
				((ZoneFightPveStartResp)(this)).Player = (FightPlayer)(new FightPlayer());
				goto IL_014d;
			__obf_state_1031_10:
				if (other.patchConfigInfo_ != null)
				{
					goto __obf_state_1031_11;
				}
				goto IL_01d4;
			__obf_state_1031_3:
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_1031_6;
				}
				goto IL_00ee;
			__obf_state_1031_27:
				if (other.extraParam_ != null)
				{
					goto __obf_state_1031_1;
				}
				goto IL_01bc;
			__obf_state_1031_12:
				if (other.setting_ != null)
				{
					goto __obf_state_1031_16;
				}
				goto IL_02ce;
			__obf_state_1031_5:
				((PveStartRespExtraParam)(((ZoneFightPveStartResp)(this)).ExtraParam)).MergeFrom((PveStartRespExtraParam)(((ZoneFightPveStartResp)(other)).ExtraParam));
				goto IL_01bc;
			__obf_state_1031_9:
				((ZoneFightPveStartResp)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
				goto IL_00c3;
			__obf_state_1031_21:
				((ClientMonsterPack)(((ZoneFightPveStartResp)(this)).MonsterPack)).MergeFrom((ClientMonsterPack)(((ZoneFightPveStartResp)(other)).MonsterPack));
				goto IL_0194;
			__obf_state_1031_13:
				((ZoneFightPveStartResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0321;
			__obf_state_1031_25:
				((PvpGameSetting)(((ZoneFightPveStartResp)(this)).Setting)).MergeFrom((PvpGameSetting)(((ZoneFightPveStartResp)(other)).Setting));
				goto IL_02ce;
			__obf_state_1031_22:
				if (other.monsterPack_ != null)
				{
					goto __obf_state_1031_7;
				}
				goto IL_0194;
			__obf_state_1031_17:
				if (player_ == null)
				{
					goto __obf_state_1031_0;
				}
				goto IL_014d;
			__obf_state_1031_23:
				((ZoneFightPveStartResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_0306;
			__obf_state_1031_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1031_20;
				}
				goto IL_009d;
			__obf_state_1031_26:
				((VideoSecretKeyInfoMsg)(((ZoneFightPveStartResp)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneFightPveStartResp)(other)).VideoKeyInfo));
				goto IL_00ee;
			__obf_state_1031_14:
				((FightPlayer)(((ZoneFightPveStartResp)(this)).Player)).MergeFrom((FightPlayer)(((ZoneFightPveStartResp)(other)).Player));
				goto IL_019f;
			__obf_state_1031_6:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_1031_23;
				}
				goto IL_0306;
			__obf_state_1031_16:
				if (setting_ == null)
				{
					goto __obf_state_1031_18;
				}
				goto IL_02e9;
			__obf_state_1031_1:
				if (extraParam_ == null)
				{
					goto __obf_state_1031_19;
				}
				goto IL_0337;
			__obf_state_1031_18:
				((ZoneFightPveStartResp)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
				goto IL_02e9;
			__obf_state_1031_15:
				((ZoneFightPveStartResp)(this)).PatchConfigInfo = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
				goto IL_0189;
			__obf_state_1031_2:
				if (other.player_ != null)
				{
					goto __obf_state_1031_17;
				}
				goto IL_019f;
			__obf_state_1031_28:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0321:
				goto __obf_state_1031_4;
			IL_02e9:
				goto __obf_state_1031_25;
			IL_01d4:
				goto __obf_state_1031_3;
			IL_019f:
				goto __obf_state_1031_27;
			IL_0306:
				goto __obf_state_1031_26;
			IL_009d:
				goto __obf_state_1031_12;
			IL_0194:
				goto __obf_state_1031_2;
			IL_0189:
				goto __obf_state_1031_24;
			IL_02ce:
				goto __obf_state_1031_22;
			IL_00c3:
				goto __obf_state_1031_21;
			IL_01bc:
				goto __obf_state_1031_10;
			IL_00ee:
				goto __obf_state_1031_28;
			IL_0337:
				goto __obf_state_1031_5;
			IL_014d:
				goto __obf_state_1031_14;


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
				int num = 28;
				while (true)
				{
					switch (num)
					{
					case 25:
						((ZoneFightPveStartResp)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_0288;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).Player));
						break;
					case 19:
						if (videoKeyInfo_ == null)
						{
							num = 25;
							continue;
						}
						goto IL_0288;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).VideoKeyInfo));
						break;
					case 27:
						num = ((num2 <= (uint)(42)) ? 30 : 10);
						continue;
					case 7:
						if (monsterPack_ == null)
						{
							num = 22;
							continue;
						}
						goto IL_0108;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).ExtraParam));
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).MonsterPack));
						break;
					case 12:
						if (retInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_0458;
					case 8:
						if (extraParam_ == null)
						{
							num = 23;
							continue;
						}
						goto IL_02bf;
					case 24:
						num = ((num2 == (uint)(10)) ? 12 : 9);
						continue;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).PatchConfigInfo));
						break;
					case 22:
						((ZoneFightPveStartResp)(this)).MonsterPack = (ClientMonsterPack)(new ClientMonsterPack());
						goto IL_0108;
					case 18:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).Setting));
						break;
					case 10:
						num = ((num2 != (uint)(50)) ? 6 : 31);
						continue;
					default:
						num = ((num2 > (uint)(26)) ? 27 : 24);
						continue;
					case 1:
						((ZoneFightPveStartResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0458;
					case 29:
						if (num2 != (uint)(26))
						{
							goto IL_01c3;
						}
						num = 7;
						continue;
					case 13:
						((ZoneFightPveStartResp)(this)).Setting = (PvpGameSetting)(new PvpGameSetting());
						goto IL_019d;
					case 9:
						num = ((num2 == (uint)18) ? 2 : 29);
						continue;
					case 2:
						if (setting_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_019d;
					case 6:
						if (num2 != (uint)(58))
						{
							goto IL_01c3;
						}
						num = 19;
						continue;
					case 4:
						if (player_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_00bb;
					case 3:
						((ZoneFightPveStartResp)(this)).Player = (FightPlayer)(new FightPlayer());
						goto IL_00bb;
					case 30:
						num = ((num2 == (uint)34) ? 4 : 11);
						continue;
					case 28:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 16;
							continue;
						}
						return;
					case 15:
						((ZoneFightPveStartResp)(this)).PatchConfigInfo = (FightPatchConfigInfoMsg)(new FightPatchConfigInfoMsg());
						goto IL_029e;
					case 26:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveStartResp)(this)).RetInfo));
						break;
					case 31:
						if (patchConfigInfo_ == null)
						{
							num = 15;
							continue;
						}
						goto IL_029e;
					case 11:
						if (num2 == (uint)(42))
						{
							num = 8;
							continue;
						}
						goto IL_01c3;
					case 23:
						{
							((ZoneFightPveStartResp)(this)).ExtraParam = (PveStartRespExtraParam)(new PveStartRespExtraParam());
							goto IL_02bf;
						}
						IL_029e:
						num = 0;
						continue;
						IL_02bf:
						num = 14;
						continue;
						IL_00bb:
						num = 20;
						continue;
						IL_0288:
						num = 21;
						continue;
						IL_0458:
						num = 26;
						continue;
						IL_019d:
						num = 18;
						continue;
						IL_01c3:
						num = 17;
						continue;
						IL_0108:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}

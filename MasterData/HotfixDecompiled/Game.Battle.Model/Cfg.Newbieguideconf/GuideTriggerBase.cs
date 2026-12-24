namespace Cfg.Newbieguideconf
{
	public sealed class GuideTriggerBase : IMessage<GuideTriggerBase>, IMessage, IEquatable<GuideTriggerBase>, IDeepCloneable<GuideTriggerBase>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None = 0,
			StoryFinishedTrigger = 1,
			GuideFinishedTrigger = 3,
			FunctionUnlockTrigger = 6,
			UIOpenTweenFinishedTrigger = 2,
			GuideNotifyTrigger = 4,
			UICloseTweenFinishedTrigger = 5
		}

		private static readonly MessageParser<GuideTriggerBase> _parser = new MessageParser<GuideTriggerBase>(() => new GuideTriggerBase());

		private UnknownFieldSet _unknownFields;

		public const int StoryFinishedTriggerFieldNumber = 1;

		public const int GuideFinishedTriggerFieldNumber = 3;

		public const int FunctionUnlockTriggerFieldNumber = 6;

		public const int UIOpenTweenFinishedTriggerFieldNumber = 2;

		public const int GuideNotifyTriggerFieldNumber = 4;

		public const int UICloseTweenFinishedTriggerFieldNumber = 5;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<GuideTriggerBase> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.GuideTriggerBase.Descriptor;

		[DebuggerNonUserCode]
		public StoryFinishedTrigger StoryFinishedTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)(1))
						{
							return null;
						}
						break;
					case 1:
						return (StoryFinishedTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 0;
						goto IL_006a;
					case 1:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_006a;
					case 0:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_006a:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 1;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GuideFinishedTrigger GuideFinishedTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)3)
						{
							return null;
						}
						break;
					case 1:
						return (GuideFinishedTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 3;
						goto IL_0064;
					case 1:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 3;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public FunctionUnlockTrigger FunctionUnlockTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)6)
						{
							return null;
						}
						break;
					case 1:
						return (FunctionUnlockTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 2:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 6;
						goto IL_005b;
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 0;
						goto IL_005b;
					case 1:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 1;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 2;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UIOpenTweenFinishedTrigger UIOpenTweenFinishedTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)2)
						{
							return null;
						}
						break;
					case 1:
						return (UIOpenTweenFinishedTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 0;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 1:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 2;
						goto IL_005b;
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 0;
						goto IL_005b;
					case 2:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_005b:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 2;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 1;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 3;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public GuideNotifyTrigger GuideNotifyTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
						{
							return null;
						}
						break;
					case 1:
						return (GuideNotifyTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 4;
						goto IL_0061;
					case 1:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 0;
						goto IL_0061;
					case 0:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 3;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public UICloseTweenFinishedTrigger UICloseTweenFinishedTrigger
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)5)
						{
							return null;
						}
						break;
					case 1:
						return (UICloseTweenFinishedTrigger)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 2;
				GuideTriggerBase guideTriggerBase3 = default;
				GuideTriggerBase guideTriggerBase = default;
				int num2 = default;
				while (true)
				{
					GuideTriggerBase guideTriggerBase2;
					int num3;
					switch (num)
					{
					case 3:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = 5;
						goto IL_0064;
					case 1:
						guideTriggerBase2 = guideTriggerBase3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 0:
						{
							guideTriggerBase.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						guideTriggerBase = guideTriggerBase2;
						num = 0;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						guideTriggerBase3 = this;
						num = 3;
					}
					else
					{
						guideTriggerBase3 = this;
						num = 1;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public GuideTriggerBase()
		{
		}

		[DebuggerNonUserCode]
		public GuideTriggerBase(GuideTriggerBase other)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger = (Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UICloseTweenFinishedTrigger)).Clone());
					goto IL_0191;
				case 6:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger = (Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UIOpenTweenFinishedTrigger)).Clone());
					goto IL_0191;
				case 7:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger = (Cfg.Newbieguideconf.FunctionUnlockTrigger)(((Cfg.Newbieguideconf.FunctionUnlockTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).FunctionUnlockTrigger)).Clone());
					goto IL_0191;
				default:
				{
					this..ctor();
					ValueOneofCase valueOneofCase = ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).ValueCase;
					switch (ExprUtility.Subtract(((int)valueOneofCase), (1)))
					{
					case 3:
						num = 2;
						goto end_IL_0007;
					case 4:
						num = 0;
						goto end_IL_0007;
					case 5:
						num = 7;
						goto end_IL_0007;
					case 0:
						num = 1;
						goto end_IL_0007;
					case 1:
						num = 6;
						goto end_IL_0007;
					case 2:
						num = 4;
						goto end_IL_0007;
					}
					goto IL_0191;
				}
				case 4:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger = (Cfg.Newbieguideconf.GuideFinishedTrigger)(((Cfg.Newbieguideconf.GuideFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideFinishedTrigger)).Clone());
					goto IL_0191;
				case 2:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger = (Cfg.Newbieguideconf.GuideNotifyTrigger)(((Cfg.Newbieguideconf.GuideNotifyTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideNotifyTrigger)).Clone());
					goto IL_0191;
				case 1:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger = (Cfg.Newbieguideconf.StoryFinishedTrigger)(((Cfg.Newbieguideconf.StoryFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).StoryFinishedTrigger)).Clone());
					goto IL_0191;
				case 3:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0191:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public GuideTriggerBase Clone()
		{
			return new GuideTriggerBase(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)ExprUtility.Multiply((-1691519837), (0));
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).Equals((Cfg.Newbieguideconf.GuideTriggerBase)(other as GuideTriggerBase));
		}

		[DebuggerNonUserCode]
		public bool Equals(GuideTriggerBase other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = (object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UIOpenTweenFinishedTrigger) ? 1 : 3);
					break;
				case 7:
					num = ((other == this) ? 14 : 4);
					break;
				case 0:
					num = ((!object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UICloseTweenFinishedTrigger)) ? 12 : 15);
					break;
				case 1:
					num = ((!object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideNotifyTrigger)) ? 5 : 0);
					break;
				case 9:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 14:
					return (byte)(1) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideFinishedTrigger) ? 16 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 16:
					num = (object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).FunctionUnlockTrigger) ? 8 : 9);
					break;
				case 15:
					num = ((((Cfg.Newbieguideconf.GuideTriggerBase)(this)).ValueCase != ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).ValueCase) ? 17 : 2);
					break;
				case 4:
					num = ((!object.Equals(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger, ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).StoryFinishedTrigger)) ? 10 : 13);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 2:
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
				case 4:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 11;
						continue;
					}
					goto IL_00f1;
				case 0:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 7;
						continue;
					}
					goto IL_017e;
				case 5:
					num2 ^= ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger.GetHashCode();
					goto IL_007b;
				case 10:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 9:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 1;
						continue;
					}
					goto IL_01b7;
				case 3:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 5;
						continue;
					}
					goto IL_007b;
				case 8:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 12;
						continue;
					}
					goto IL_0073;
				case 13:
					num2 ^= ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger.GetHashCode();
					goto IL_006b;
				case 7:
					num2 ^= ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger.GetHashCode();
					goto IL_017e;
				case 12:
					num2 ^= ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger.GetHashCode();
					goto IL_0073;
				case 11:
					num2 ^= ((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger.GetHashCode();
					goto IL_00f1;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger.GetHashCode()));
					goto IL_01b7;
				case 2:
					{
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 13;
							continue;
						}
						goto IL_006b;
					}
					IL_007b:
					num = 4;
					continue;
					IL_006b:
					num = 0;
					continue;
					IL_0073:
					num = 9;
					continue;
					IL_00f1:
					num = 2;
					continue;
					IL_017e:
					num = 10;
					continue;
					IL_01b7:
					num = 3;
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
						goto __obf_state_672_default;
			__obf_state_672_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger));
				goto IL_0180;
			__obf_state_672_9:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_672_5;
				}
				goto IL_0175;
			__obf_state_672_4:
				if (valueCase_ == (ValueOneofCase)5)
				{
					goto __obf_state_672_13;
				}
				goto IL_007c;
			__obf_state_672_8:
				if (valueCase_ == (ValueOneofCase)6)
				{
					goto __obf_state_672_11;
				}
				goto IL_00ca;
			__obf_state_672_10:
				if (_unknownFields != null)
				{
					goto __obf_state_672_2;
				}
				return;
			__obf_state_672_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger));
				goto IL_007c;
			__obf_state_672_0:
				if (valueCase_ == (ValueOneofCase)3)
				{
					goto __obf_state_672_1;
				}
				goto IL_0074;
			__obf_state_672_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_672_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger));
				goto IL_0175;
			__obf_state_672_default:
				if (valueCase_ == (ValueOneofCase)(1))
				{
					goto __obf_state_672_6;
				}
				goto IL_0288;
			__obf_state_672_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger));
				goto IL_0288;
			__obf_state_672_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger));
				goto IL_0074;
			__obf_state_672_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger));
				goto IL_00ca;
			__obf_state_672_12:
				{
					if (valueCase_ == (ValueOneofCase)(4))
					{
						goto __obf_state_672_7;
					}
					goto IL_0180;
				}
			IL_007c:
				goto __obf_state_672_8;
			IL_0288:
				goto __obf_state_672_9;
			IL_0074:
				goto __obf_state_672_12;
			IL_0180:
				goto __obf_state_672_4;
			IL_0175:
				goto __obf_state_672_0;
			IL_00ca:
				goto __obf_state_672_10;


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
				case 12:
					if (valueCase_ == (ValueOneofCase)5)
					{
						num = 7;
						continue;
					}
					goto IL_0239;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger))));
					goto IL_0073;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger))));
					goto IL_027c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (valueCase_ == (ValueOneofCase)(1))
					{
						num = 13;
						continue;
					}
					goto IL_020e;
				case 0:
					if (valueCase_ == (ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger))));
					goto IL_0239;
				case 2:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 6;
						continue;
					}
					goto IL_0203;
				case 9:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger));
					goto IL_0203;
				case 4:
					if (valueCase_ == (ValueOneofCase)6)
					{
						num = 8;
						continue;
					}
					goto IL_027c;
				case 10:
					if (valueCase_ == (ValueOneofCase)3)
					{
						num = 11;
						continue;
					}
					goto IL_00d5;
				case 13:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger))));
					goto IL_020e;
				case 11:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger));
						goto IL_00d5;
					}
					IL_027c:
					num = 2;
					continue;
					IL_00d5:
					num = 4;
					continue;
					IL_0073:
					num = 12;
					continue;
					IL_0203:
					num = 0;
					continue;
					IL_0239:
					num = 9;
					continue;
					IL_020e:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(GuideTriggerBase other)
		{
			if (other == null)
			{
				return;
			}
			int num = 15;
			while (true)
			{
				switch (num)
				{
				case 18:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger = (Cfg.Newbieguideconf.FunctionUnlockTrigger)(new FunctionUnlockTrigger());
					goto IL_0078;
				case 5:
					((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UICloseTweenFinishedTrigger));
					goto IL_01ca;
				case 2:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger == null)
					{
						num = 17;
						break;
					}
					goto IL_022f;
				case 3:
					((Cfg.Newbieguideconf.StoryFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.StoryFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).StoryFinishedTrigger));
					goto IL_01ca;
				case 7:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger = (Cfg.Newbieguideconf.StoryFinishedTrigger)(new StoryFinishedTrigger());
					goto IL_016a;
				case 6:
					((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).UIOpenTweenFinishedTrigger));
					goto IL_01ca;
				case 17:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger = (Cfg.Newbieguideconf.GuideFinishedTrigger)(new GuideFinishedTrigger());
					goto IL_022f;
				case 19:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger == null)
					{
						num = 7;
						break;
					}
					goto IL_016a;
				case 11:
					((Cfg.Newbieguideconf.GuideFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.GuideFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideFinishedTrigger));
					goto IL_01ca;
				case 14:
					((Cfg.Newbieguideconf.FunctionUnlockTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger)).MergeFrom((Cfg.Newbieguideconf.FunctionUnlockTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).FunctionUnlockTrigger));
					goto IL_01ca;
				case 4:
					((Cfg.Newbieguideconf.GuideNotifyTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger)).MergeFrom((Cfg.Newbieguideconf.GuideNotifyTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(other)).GuideNotifyTrigger));
					goto IL_01ca;
				case 12:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger = (Cfg.Newbieguideconf.GuideNotifyTrigger)(new GuideNotifyTrigger());
					goto IL_0219;
				case 1:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger == null)
					{
						num = 12;
						break;
					}
					goto IL_0219;
				case 16:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger == null)
					{
						num = 13;
						break;
					}
					goto IL_0080;
				case 10:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger = (Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(new UICloseTweenFinishedTrigger());
					goto IL_02a3;
				case 13:
					((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger = (Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(new UIOpenTweenFinishedTrigger());
					goto IL_0080;
				default:
				{
					ValueOneofCase valueOneofCase = ((Cfg.Newbieguideconf.GuideTriggerBase)(other)).ValueCase;
					switch (valueOneofCase - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ValueOneofCase.StoryFinishedTrigger:
						num = 16;
						goto end_IL_000c;
					case ValueOneofCase.UICloseTweenFinishedTrigger:
						num = 0;
						goto end_IL_000c;
					case ValueOneofCase.None:
						num = 19;
						goto end_IL_000c;
					case ValueOneofCase.GuideNotifyTrigger:
						num = 8;
						goto end_IL_000c;
					case ValueOneofCase.UIOpenTweenFinishedTrigger:
						num = 2;
						goto end_IL_000c;
					case ValueOneofCase.GuideFinishedTrigger:
						num = 1;
						goto end_IL_000c;
					}
					goto IL_01ca;
				}
				case 8:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger == null)
					{
						num = 10;
						break;
					}
					goto IL_02a3;
				case 0:
					if (((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger == null)
					{
						num = 18;
						break;
					}
					goto IL_0078;
				case 9:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0078:
					num = 14;
					break;
					IL_022f:
					num = 11;
					break;
					IL_02a3:
					num = 5;
					break;
					IL_0080:
					num = 6;
					break;
					IL_01ca:
					num = 9;
					break;
					IL_0219:
					num = 4;
					break;
					IL_016a:
					num = 3;
					break;
					end_IL_000c:
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			UICloseTweenFinishedTrigger uICloseTweenFinishedTrigger = default;
			uint num2 = default;
			UIOpenTweenFinishedTrigger uIOpenTweenFinishedTrigger = default;
			FunctionUnlockTrigger functionUnlockTrigger = default;
			GuideFinishedTrigger guideFinishedTrigger = default;
			StoryFinishedTrigger storyFinishedTrigger = default;
			GuideNotifyTrigger guideNotifyTrigger = default;
			while (true)
			{
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(uICloseTweenFinishedTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger = (Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(uICloseTweenFinishedTrigger);
						break;
					case 24:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 22 : 0);
						continue;
					case 6:
						((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(uIOpenTweenFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger));
						goto IL_02fe;
					default:
						num = ((num2 <= (uint)(26)) ? 24 : 2);
						continue;
					case 0:
						num = ((num2 != (uint)18) ? 1 : 15);
						continue;
					case 25:
						functionUnlockTrigger = new FunctionUnlockTrigger();
						if (valueCase_ == (ValueOneofCase)6)
						{
							num = 3;
							continue;
						}
						goto IL_046d;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 23:
						uICloseTweenFinishedTrigger = new UICloseTweenFinishedTrigger();
						if (valueCase_ == (ValueOneofCase)5)
						{
							num = 4;
							continue;
						}
						goto IL_00c7;
					case 14:
						guideFinishedTrigger = new GuideFinishedTrigger();
						if (valueCase_ == (ValueOneofCase)3)
						{
							num = 26;
							continue;
						}
						goto IL_02a5;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(storyFinishedTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger = (Cfg.Newbieguideconf.StoryFinishedTrigger)(storyFinishedTrigger);
						break;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(uIOpenTweenFinishedTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UIOpenTweenFinishedTrigger = (Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(uIOpenTweenFinishedTrigger);
						break;
					case 19:
						if (num2 != (uint)(50))
						{
							goto IL_010a;
						}
						num = 25;
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(guideFinishedTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger = (Cfg.Newbieguideconf.GuideFinishedTrigger)(guideFinishedTrigger);
						break;
					case 1:
						if (num2 == (uint)(26))
						{
							num = 14;
							continue;
						}
						goto IL_010a;
					case 15:
						uIOpenTweenFinishedTrigger = new UIOpenTweenFinishedTrigger();
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 6;
							continue;
						}
						goto IL_02fe;
					case 11:
						guideNotifyTrigger = new GuideNotifyTrigger();
						if (valueCase_ == (ValueOneofCase)(4))
						{
							num = 13;
							continue;
						}
						goto IL_0116;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(guideNotifyTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger = (Cfg.Newbieguideconf.GuideNotifyTrigger)(guideNotifyTrigger);
						break;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(functionUnlockTrigger));
						((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger = (Cfg.Newbieguideconf.FunctionUnlockTrigger)(functionUnlockTrigger);
						break;
					case 8:
						num = ((num2 == (uint)ExprUtility.Add((-890109571), (890109613))) ? 23 : 19);
						continue;
					case 13:
						((Cfg.Newbieguideconf.GuideNotifyTrigger)(guideNotifyTrigger)).MergeFrom((Cfg.Newbieguideconf.GuideNotifyTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideNotifyTrigger));
						goto IL_0116;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 20;
							continue;
						}
						return;
					case 22:
						storyFinishedTrigger = new StoryFinishedTrigger();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 18;
							continue;
						}
						goto IL_00bb;
					case 2:
						num = ((num2 != (uint)34) ? 8 : 11);
						continue;
					case 3:
						((Cfg.Newbieguideconf.FunctionUnlockTrigger)(functionUnlockTrigger)).MergeFrom((Cfg.Newbieguideconf.FunctionUnlockTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).FunctionUnlockTrigger));
						goto IL_046d;
					case 18:
						((Cfg.Newbieguideconf.StoryFinishedTrigger)(storyFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.StoryFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).StoryFinishedTrigger));
						goto IL_00bb;
					case 26:
						((Cfg.Newbieguideconf.GuideFinishedTrigger)(guideFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.GuideFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).GuideFinishedTrigger));
						goto IL_02a5;
					case 4:
						{
							((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(uICloseTweenFinishedTrigger)).MergeFrom((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(((Cfg.Newbieguideconf.GuideTriggerBase)(this)).UICloseTweenFinishedTrigger));
							goto IL_00c7;
						}
						IL_00c7:
						num = 7;
						continue;
						IL_00bb:
						num = 5;
						continue;
						IL_046d:
						num = 21;
						continue;
						IL_0116:
						num = 17;
						continue;
						IL_010a:
						num = 9;
						continue;
						IL_02fe:
						num = 16;
						continue;
						IL_02a5:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}

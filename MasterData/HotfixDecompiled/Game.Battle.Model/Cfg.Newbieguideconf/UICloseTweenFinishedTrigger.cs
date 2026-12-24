namespace Cfg.Newbieguideconf
{
	public sealed class UICloseTweenFinishedTrigger : IMessage<UICloseTweenFinishedTrigger>, IMessage, IEquatable<UICloseTweenFinishedTrigger>, IDeepCloneable<UICloseTweenFinishedTrigger>, IBufferMessage
	{
		private static readonly MessageParser<UICloseTweenFinishedTrigger> _parser = new MessageParser<UICloseTweenFinishedTrigger>(() => new UICloseTweenFinishedTrigger());

		private UnknownFieldSet _unknownFields;

		public const int PanelOrViewNameFieldNumber = 1;

		private string panelOrViewName_ = "";

		public const int UIPkgNameFieldNumber = 2;

		private string uIPkgName_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<UICloseTweenFinishedTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.UICloseTweenFinishedTrigger.Descriptor;

		[DebuggerNonUserCode]
		public string PanelOrViewName
		{
			get
			{
				return panelOrViewName_;
			}
			set
			{
				panelOrViewName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string UIPkgName
		{
			get
			{
				return uIPkgName_;
			}
			set
			{
				uIPkgName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public UICloseTweenFinishedTrigger()
		{
		}

		[DebuggerNonUserCode]
		public UICloseTweenFinishedTrigger(UICloseTweenFinishedTrigger other)
			: this()
		{
			panelOrViewName_ = other.panelOrViewName_;
			uIPkgName_ = other.uIPkgName_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UICloseTweenFinishedTrigger Clone()
		{
			return new UICloseTweenFinishedTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).Equals((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other as UICloseTweenFinishedTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(UICloseTweenFinishedTrigger other)
		{
			int num = ((other == null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 3 : 1);
					break;
				case 3:
					num = ((!(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName != ((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).PanelOrViewName)) ? 4 : 0);
					break;
				case 1:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					num = ((!(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName != ((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).UIPkgName)) ? 7 : 5);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName.GetHashCode()));
					goto IL_0026;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00e7;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					{
						num2 ^= ((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName.GetHashCode();
						goto IL_00e7;
					}
					IL_00e7:
					num = 2;
					continue;
					IL_0026:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName));
					break;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName));
					goto IL_00e3;
				default:
					{
						if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00e3;
					}
					IL_00e3:
					num = 1;
					continue;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName));
					goto IL_0111;
				case 0:
					if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0111;
				case 1:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName))));
						goto IL_0026;
					}
					IL_0111:
					num = 4;
					continue;
					IL_0026:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UICloseTweenFinishedTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_679_default;
			__obf_state_679_3:
				((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName = (string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).UIPkgName);
				goto IL_004d;
			__obf_state_679_2:
				((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).PanelOrViewName);
				goto IL_002c;
			__obf_state_679_default:
				if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).PanelOrViewName.Length != 0)
				{
					goto __obf_state_679_2;
				}
				goto IL_002c;
			__obf_state_679_0:
				if (((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(other)).UIPkgName.Length != 0)
				{
					goto __obf_state_679_3;
				}
				goto IL_004d;
			__obf_state_679_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_004d:
				goto __obf_state_679_1;
			IL_002c:
				goto __obf_state_679_0;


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
					case 5:
						((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 3:
						num = ((num2 == (uint)18) ? 4 : 0);
						continue;
					case 4:
						((Cfg.Newbieguideconf.UICloseTweenFinishedTrigger)(this)).UIPkgName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 3 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}

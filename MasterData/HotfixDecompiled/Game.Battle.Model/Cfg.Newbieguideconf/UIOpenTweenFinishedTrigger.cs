namespace Cfg.Newbieguideconf
{
	public sealed class UIOpenTweenFinishedTrigger : IMessage<UIOpenTweenFinishedTrigger>, IMessage, IEquatable<UIOpenTweenFinishedTrigger>, IDeepCloneable<UIOpenTweenFinishedTrigger>, IBufferMessage
	{
		private static readonly MessageParser<UIOpenTweenFinishedTrigger> _parser = new MessageParser<UIOpenTweenFinishedTrigger>(() => new UIOpenTweenFinishedTrigger());

		private UnknownFieldSet _unknownFields;

		public const int PanelOrViewNameFieldNumber = 1;

		private string panelOrViewName_ = "";

		public const int UIPkgNameFieldNumber = 2;

		private string uIPkgName_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<UIOpenTweenFinishedTrigger> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgNewbieguideconfReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger.Descriptor;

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
		public UIOpenTweenFinishedTrigger()
		{
		}

		[DebuggerNonUserCode]
		public UIOpenTweenFinishedTrigger(UIOpenTweenFinishedTrigger other)
			: this()
		{
			panelOrViewName_ = other.panelOrViewName_;
			uIPkgName_ = other.uIPkgName_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public UIOpenTweenFinishedTrigger Clone()
		{
			return new UIOpenTweenFinishedTrigger(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).Equals((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other as UIOpenTweenFinishedTrigger));
		}

		[DebuggerNonUserCode]
		public bool Equals(UIOpenTweenFinishedTrigger other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((other != this) ? 2 : 7);
					break;
				case 7:
					return (byte)(1) != 0;
				case 2:
					num = ((((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName != ((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).PanelOrViewName) ? 4 : 0);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName != ((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).UIPkgName)) ? 3 : 5);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 0:
					if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				default:
					num2 = 1;
					if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0047;
				case 3:
					num2 ^= ((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName.GetHashCode();
					goto IL_0047;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					{
						num2 ^= ((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName.GetHashCode();
						goto IL_00b8;
					}
					IL_00b8:
					num = 5;
					continue;
					IL_0047:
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
						goto __obf_state_675_default;
			__obf_state_675_default:
				if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
				{
					goto __obf_state_675_3;
				}
				goto IL_0081;
			__obf_state_675_2:
				if (_unknownFields != null)
				{
					goto __obf_state_675_0;
				}
				return;
			__obf_state_675_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_675_4:
				if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
				{
					goto __obf_state_675_1;
				}
				goto IL_0026;
			__obf_state_675_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName));
				goto IL_0026;
			__obf_state_675_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName));
					goto IL_0081;
				}
			IL_0026:
				goto __obf_state_675_2;
			IL_0081:
				goto __obf_state_675_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e9;
				case 5:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName))))));
					goto IL_00e9;
				case 4:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName))));
						goto IL_0026;
					}
					IL_0026:
					num = 5;
					continue;
					IL_00e9:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(UIOpenTweenFinishedTrigger other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_676_default;
			__obf_state_676_default:
				if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).PanelOrViewName.Length != 0)
				{
					goto __obf_state_676_1;
				}
				goto IL_0097;
			__obf_state_676_1:
				((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).PanelOrViewName);
				goto IL_0097;
			__obf_state_676_0:
				if (((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).UIPkgName.Length != 0)
				{
					goto __obf_state_676_2;
				}
				goto IL_00a8;
			__obf_state_676_2:
				((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName = (string)(((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(other)).UIPkgName);
				goto IL_00a8;
			__obf_state_676_3:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0097:
				goto __obf_state_676_0;
			IL_00a8:
				goto __obf_state_676_3;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 2:
						((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).UIPkgName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)(10)) ? 5 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 5:
						((Cfg.Newbieguideconf.UIOpenTweenFinishedTrigger)(this)).PanelOrViewName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						num = ((num2 != (uint)18) ? 4 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}

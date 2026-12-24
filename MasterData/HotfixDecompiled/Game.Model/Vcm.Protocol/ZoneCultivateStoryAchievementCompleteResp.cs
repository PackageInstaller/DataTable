namespace Vcm.Protocol
{
	public sealed class ZoneCultivateStoryAchievementCompleteResp : IMessage<ZoneCultivateStoryAchievementCompleteResp>, IMessage, IEquatable<ZoneCultivateStoryAchievementCompleteResp>, IDeepCloneable<ZoneCultivateStoryAchievementCompleteResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneCultivateStoryAchievementCompleteResp> _parser = new MessageParser<ZoneCultivateStoryAchievementCompleteResp>(() => new ZoneCultivateStoryAchievementCompleteResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateStoryAchievementCompleteResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[110];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateStoryAchievementCompleteResp.Descriptor;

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
		public ZoneCultivateStoryAchievementCompleteResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryAchievementCompleteResp(ZoneCultivateStoryAchievementCompleteResp other)
		{
			int num = 1;
			ZoneCultivateStoryAchievementCompleteResp zoneCultivateStoryAchievementCompleteResp3 = default;
			ZoneCultivateStoryAchievementCompleteResp zoneCultivateStoryAchievementCompleteResp = default;
			object obj = default;
			while (true)
			{
				ZoneCultivateStoryAchievementCompleteResp zoneCultivateStoryAchievementCompleteResp2;
				object obj2;
				switch (num)
				{
				case 3:
					zoneCultivateStoryAchievementCompleteResp2 = zoneCultivateStoryAchievementCompleteResp3;
					obj2 = null;
					goto IL_0060;
				case 2:
					zoneCultivateStoryAchievementCompleteResp2 = zoneCultivateStoryAchievementCompleteResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				case 0:
					{
						zoneCultivateStoryAchievementCompleteResp.retInfo_ = (RetInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneCultivateStoryAchievementCompleteResp = zoneCultivateStoryAchievementCompleteResp2;
					num = 0;
					continue;
				}
				this..ctor();
				if (other.retInfo_ == null)
				{
					zoneCultivateStoryAchievementCompleteResp3 = this;
					num = 3;
				}
				else
				{
					zoneCultivateStoryAchievementCompleteResp3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateStoryAchievementCompleteResp Clone()
		{
			return new ZoneCultivateStoryAchievementCompleteResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateStoryAchievementCompleteResp)(this)).Equals((ZoneCultivateStoryAchievementCompleteResp)(other as ZoneCultivateStoryAchievementCompleteResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateStoryAchievementCompleteResp other)
		{
			int num = ((other != null) ? 1 : 4);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((other == this) ? 0 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 3:
					num = ((!object.Equals(((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo, ((ZoneCultivateStoryAchievementCompleteResp)(other)).RetInfo)) ? 5 : 2);
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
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
				case 2:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo.GetHashCode()));
					goto IL_0044;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0044;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0044:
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
						goto __obf_state_774_default;
			__obf_state_774_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo));
				goto IL_006f;
			__obf_state_774_2:
				if (_unknownFields != null)
				{
					goto __obf_state_774_1;
				}
				return;
			__obf_state_774_default:
				if (retInfo_ != null)
				{
					goto __obf_state_774_0;
				}
				goto IL_006f;
			__obf_state_774_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_006f:
				goto __obf_state_774_2;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_003d;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					{
						num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo));
						goto IL_003d;
					}
					IL_003d:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateStoryAchievementCompleteResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_775_default;
			__obf_state_775_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_775_0;
				}
				goto IL_006f;
			__obf_state_775_3:
				((RetInfo)(((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneCultivateStoryAchievementCompleteResp)(other)).RetInfo));
				goto IL_006f;
			__obf_state_775_4:
				((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_0077;
			__obf_state_775_0:
				if (retInfo_ == null)
				{
					goto __obf_state_775_4;
				}
				goto IL_0077;
			__obf_state_775_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006f:
				goto __obf_state_775_1;
			IL_0077:
				goto __obf_state_775_3;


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
					default:
						num = ((num2 == (uint)(10)) ? 5 : 2);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo));
						break;
					case 5:
						if (retInfo_ == null)
						{
							num = 4;
							continue;
						}
						goto IL_0048;
					case 4:
						((ZoneCultivateStoryAchievementCompleteResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_0048;
					case 3:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0048:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}

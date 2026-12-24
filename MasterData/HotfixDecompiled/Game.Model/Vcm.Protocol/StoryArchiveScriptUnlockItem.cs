namespace Vcm.Protocol
{
	public sealed class StoryArchiveScriptUnlockItem : IMessage<StoryArchiveScriptUnlockItem>, IMessage, IEquatable<StoryArchiveScriptUnlockItem>, IDeepCloneable<StoryArchiveScriptUnlockItem>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<StoryArchiveScriptUnlockItem> _parser = new MessageParser<StoryArchiveScriptUnlockItem>(() => new StoryArchiveScriptUnlockItem());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIdFieldNumber = 1;

		private int scriptId_;

		public const int UnlockedFieldNumber = 2;

		private bool unlocked_;

		[DebuggerNonUserCode]
		public static MessageParser<StoryArchiveScriptUnlockItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleStoryArchiveReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => StoryArchiveScriptUnlockItem.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool Unlocked
		{
			get
			{
				return unlocked_;
			}
			set
			{
				unlocked_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StoryArchiveScriptUnlockItem()
		{
		}

		[DebuggerNonUserCode]
		public StoryArchiveScriptUnlockItem(StoryArchiveScriptUnlockItem other)
			: this()
		{
			scriptId_ = other.scriptId_;
			unlocked_ = other.unlocked_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StoryArchiveScriptUnlockItem Clone()
		{
			return new StoryArchiveScriptUnlockItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((StoryArchiveScriptUnlockItem)(this)).Equals((StoryArchiveScriptUnlockItem)(other as StoryArchiveScriptUnlockItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(StoryArchiveScriptUnlockItem other)
		{
			int num = ((other == null) ? 7 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((StoryArchiveScriptUnlockItem)(this)).ScriptId == ((StoryArchiveScriptUnlockItem)(other)).ScriptId) ? 0 : 1);
					break;
				case 0:
					num = ((((StoryArchiveScriptUnlockItem)(this)).Unlocked != ((StoryArchiveScriptUnlockItem)(other)).Unlocked) ? 3 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 4 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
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
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((StoryArchiveScriptUnlockItem)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0064;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					num2 ^= ((StoryArchiveScriptUnlockItem)(this)).ScriptId.GetHashCode();
					goto IL_0064;
				case 1:
					num2 ^= ((StoryArchiveScriptUnlockItem)(this)).Unlocked.GetHashCode();
					goto IL_00b1;
				case 2:
					{
						if (((StoryArchiveScriptUnlockItem)(this)).Unlocked)
						{
							num = 1;
							continue;
						}
						goto IL_00b1;
					}
					IL_00b1:
					num = 0;
					continue;
					IL_0064:
					num = 2;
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
						goto __obf_state_1116_default;
			__obf_state_1116_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1116_2;
				}
				return;
			__obf_state_1116_default:
				if (((StoryArchiveScriptUnlockItem)(this)).ScriptId != 0)
				{
					goto __obf_state_1116_4;
				}
				goto IL_0026;
			__obf_state_1116_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((StoryArchiveScriptUnlockItem)(this)).ScriptId));
				goto IL_0026;
			__obf_state_1116_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((StoryArchiveScriptUnlockItem)(this)).Unlocked ? ((byte)1) : ((byte)0))) != 0);
				goto IL_008a;
			__obf_state_1116_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1116_0:
				{
					if (((StoryArchiveScriptUnlockItem)(this)).Unlocked)
					{
						goto __obf_state_1116_1;
					}
					goto IL_008a;
				}
			IL_0026:
				goto __obf_state_1116_0;
			IL_008a:
				goto __obf_state_1116_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((StoryArchiveScriptUnlockItem)(this)).Unlocked)
					{
						num = 1;
						continue;
					}
					goto IL_009b;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					num2 += 2;
					goto IL_009b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((StoryArchiveScriptUnlockItem)(this)).ScriptId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 3:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((StoryArchiveScriptUnlockItem)(this)).ScriptId))));
						goto IL_005d;
					}
					IL_005d:
					num = 5;
					continue;
					IL_009b:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StoryArchiveScriptUnlockItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1117_default;
			__obf_state_1117_4:
				((StoryArchiveScriptUnlockItem)(this)).Unlocked = ((((StoryArchiveScriptUnlockItem)(other)).Unlocked ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0044;
			__obf_state_1117_1:
				((StoryArchiveScriptUnlockItem)(this)).ScriptId = (((StoryArchiveScriptUnlockItem)(other)).ScriptId);
				goto IL_0097;
			__obf_state_1117_default:
				if (((StoryArchiveScriptUnlockItem)(other)).ScriptId != 0)
				{
					goto __obf_state_1117_1;
				}
				goto IL_0097;
			__obf_state_1117_3:
				if (((StoryArchiveScriptUnlockItem)(other)).Unlocked)
				{
					goto __obf_state_1117_4;
				}
				goto IL_0044;
			__obf_state_1117_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0044:
				goto __obf_state_1117_0;
			IL_0097:
				goto __obf_state_1117_3;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 != (uint)8) ? 1 : 4);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						((StoryArchiveScriptUnlockItem)(this)).Unlocked = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						((StoryArchiveScriptUnlockItem)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)16) ? 2 : 3);
						continue;
					}
					break;
				}
			}
		}
	}
}

namespace Cfg.Storyarchive
{
	public sealed class ModuleScript : IMessage<ModuleScript>, IMessage, IEquatable<ModuleScript>, IDeepCloneable<ModuleScript>, IBufferMessage
	{
		private static readonly MessageParser<ModuleScript> _parser = new MessageParser<ModuleScript>(() => new ModuleScript());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		[DebuggerNonUserCode]
		public static MessageParser<ModuleScript> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.ModuleScript.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ModuleScript()
		{
		}

		[DebuggerNonUserCode]
		public ModuleScript(ModuleScript other)
			: this()
		{
			scriptID_ = other.scriptID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ModuleScript Clone()
		{
			return new ModuleScript(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.ModuleScript)(this)).Equals((Cfg.Storyarchive.ModuleScript)(other as ModuleScript));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModuleScript other)
		{
			int num = ((other == null) ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((Cfg.Storyarchive.ModuleScript)(this)).ScriptID != ((Cfg.Storyarchive.ModuleScript)(other)).ScriptID) ? 4 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((other != this) ? 1 : 0);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					return (byte)(0) != 0;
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
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = 1;
					if (((Cfg.Storyarchive.ModuleScript)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0028;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.ModuleScript)(this)).ScriptID.GetHashCode()));
						goto IL_0028;
					}
					IL_0028:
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
						goto __obf_state_429_default;
			__obf_state_429_1:
				if (_unknownFields != null)
				{
					goto __obf_state_429_2;
				}
				return;
			__obf_state_429_default:
				if (((Cfg.Storyarchive.ModuleScript)(this)).ScriptID != 0)
				{
					goto __obf_state_429_0;
				}
				goto IL_0030;
			__obf_state_429_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_429_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.ModuleScript)(this)).ScriptID));
					goto IL_0030;
				}
			IL_0030:
				goto __obf_state_429_1;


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
					num2 = 0;
					if (((Cfg.Storyarchive.ModuleScript)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0051;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.ModuleScript)(this)).ScriptID))));
					goto IL_0051;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0051:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModuleScript other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_430_default;
			__obf_state_430_0:
				((Cfg.Storyarchive.ModuleScript)(this)).ScriptID = (((Cfg.Storyarchive.ModuleScript)(other)).ScriptID);
				goto IL_002d;
			__obf_state_430_default:
				if (((Cfg.Storyarchive.ModuleScript)(other)).ScriptID != 0)
				{
					goto __obf_state_430_0;
				}
				goto IL_002d;
			__obf_state_430_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002d:
				goto __obf_state_430_1;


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
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						((Cfg.Storyarchive.ModuleScript)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 2 : 0);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}

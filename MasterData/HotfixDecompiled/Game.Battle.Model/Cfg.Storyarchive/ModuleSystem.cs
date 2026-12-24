namespace Cfg.Storyarchive
{
	public sealed class ModuleSystem : IMessage<ModuleSystem>, IMessage, IEquatable<ModuleSystem>, IDeepCloneable<ModuleSystem>, IBufferMessage
	{
		public enum ValueOneofCase
		{
			None,
			ModuleDorm,
			ModuleScript
		}

		private static readonly MessageParser<ModuleSystem> _parser = new MessageParser<ModuleSystem>(() => new ModuleSystem());

		private UnknownFieldSet _unknownFields;

		public const int ModuleDormFieldNumber = 1;

		public const int ModuleScriptFieldNumber = 2;

		private object value_;

		private ValueOneofCase valueCase_;

		[DebuggerNonUserCode]
		public static MessageParser<ModuleSystem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[4];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.ModuleSystem.Descriptor;

		[DebuggerNonUserCode]
		public ModuleDorm ModuleDorm
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (valueCase_ != (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return null;
						}
						break;
					case 1:
						return (ModuleDorm)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				ModuleSystem moduleSystem3 = default;
				ModuleSystem moduleSystem = default;
				int num2 = default;
				while (true)
				{
					ModuleSystem moduleSystem2;
					int num3;
					switch (num)
					{
					case 2:
						moduleSystem2 = moduleSystem3;
						num3 = 1;
						goto IL_0061;
					case 0:
						moduleSystem2 = moduleSystem3;
						num3 = 0;
						goto IL_0061;
					case 3:
						{
							moduleSystem.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0061:
						num2 = num3;
						moduleSystem = moduleSystem2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						moduleSystem3 = this;
						num = 2;
					}
					else
					{
						moduleSystem3 = this;
						num = 0;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ModuleScript ModuleScript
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
						return (ModuleScript)value_;
					}
					num = 1;
				}
			}
			set
			{
				int num = 1;
				ModuleSystem moduleSystem3 = default;
				ModuleSystem moduleSystem = default;
				int num2 = default;
				while (true)
				{
					ModuleSystem moduleSystem2;
					int num3;
					switch (num)
					{
					case 0:
						moduleSystem2 = moduleSystem3;
						num3 = 2;
						goto IL_0064;
					case 2:
						moduleSystem2 = moduleSystem3;
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0064;
					case 3:
						{
							moduleSystem.valueCase_ = (ValueOneofCase)num2;
							return;
						}
						IL_0064:
						num2 = num3;
						moduleSystem = moduleSystem2;
						num = 3;
						continue;
					}
					value_ = value;
					if (value != null)
					{
						moduleSystem3 = this;
						num = 0;
					}
					else
					{
						moduleSystem3 = this;
						num = 2;
					}
				}
			}
		}

		[DebuggerNonUserCode]
		public ValueOneofCase ValueCase => valueCase_;

		[DebuggerNonUserCode]
		public ModuleSystem()
		{
		}

		[DebuggerNonUserCode]
		public ModuleSystem(ModuleSystem other)
		{
			int num = 0;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (valueOneofCase == (ValueOneofCase)2)
					{
						num = 3;
						break;
					}
					goto IL_0032;
				default:
					this..ctor();
					valueOneofCase = ((Cfg.Storyarchive.ModuleSystem)(other)).ValueCase;
					num = ((valueOneofCase == (ValueOneofCase)(1)) ? 4 : 1);
					break;
				case 3:
					((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript = (Cfg.Storyarchive.ModuleScript)(((Cfg.Storyarchive.ModuleScript)(((Cfg.Storyarchive.ModuleSystem)(other)).ModuleScript)).Clone());
					goto IL_0032;
				case 4:
					((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm = (Cfg.Storyarchive.ModuleDorm)(((Cfg.Storyarchive.ModuleDorm)(((Cfg.Storyarchive.ModuleSystem)(other)).ModuleDorm)).Clone());
					goto IL_0032;
				case 2:
					{
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0032:
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ModuleSystem Clone()
		{
			return new ModuleSystem(this);
		}

		[DebuggerNonUserCode]
		public void ClearValue()
		{
			valueCase_ = (ValueOneofCase)(0);
			value_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.ModuleSystem)(this)).Equals((Cfg.Storyarchive.ModuleSystem)(other as ModuleSystem));
		}

		[DebuggerNonUserCode]
		public bool Equals(ModuleSystem other)
		{
			int num = ((other == null) ? 1 : 8);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((!object.Equals(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript, ((Cfg.Storyarchive.ModuleSystem)(other)).ModuleScript)) ? 9 : 2);
					break;
				case 8:
					num = ((other == this) ? 7 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((Cfg.Storyarchive.ModuleSystem)(this)).ValueCase == ((Cfg.Storyarchive.ModuleSystem)(other)).ValueCase) ? 0 : 5);
					break;
				case 9:
					return (byte)(0) != 0;
				case 3:
					num = (object.Equals(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm, ((Cfg.Storyarchive.ModuleSystem)(other)).ModuleDorm) ? 4 : 6);
					break;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (valueCase_ == (ValueOneofCase)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 0:
					num2 ^= ((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm.GetHashCode();
					goto IL_009c;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 ^= ((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript.GetHashCode();
					goto IL_0061;
				case 1:
					num2 ^= (int)valueCase_;
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					{
						if (valueCase_ == (ValueOneofCase)2)
						{
							num = 5;
							continue;
						}
						goto IL_0061;
					}
					IL_009c:
					num = 2;
					continue;
					IL_0061:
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
						goto __obf_state_426_default;
			__obf_state_426_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm));
				goto IL_0091;
			__obf_state_426_4:
				if (valueCase_ == (ValueOneofCase)2)
				{
					goto __obf_state_426_5;
				}
				goto IL_0086;
			__obf_state_426_2:
				if (_unknownFields != null)
				{
					goto __obf_state_426_1;
				}
				return;
			__obf_state_426_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript));
				goto IL_0086;
			__obf_state_426_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_426_default:
				{
					if (valueCase_ == (ValueOneofCase)(1))
					{
						goto __obf_state_426_0;
					}
					goto IL_0091;
				}
			IL_0086:
				goto __obf_state_426_2;
			IL_0091:
				goto __obf_state_426_4;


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
				case 2:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					if (valueCase_ == (ValueOneofCase)2)
					{
						num = 5;
						continue;
					}
					goto IL_00be;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm));
					goto IL_0090;
				case 4:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript))))));
					goto IL_00be;
				default:
					{
						num2 = 0;
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 0;
							continue;
						}
						goto IL_0090;
					}
					IL_00be:
					num = 4;
					continue;
					IL_0090:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ModuleSystem other)
		{
			if (other == null)
			{
				return;
			}
			int num = 6;
			ValueOneofCase valueOneofCase = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm = (Cfg.Storyarchive.ModuleDorm)(new ModuleDorm());
					goto IL_0115;
				case 3:
					((Cfg.Storyarchive.ModuleDorm)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm)).MergeFrom((Cfg.Storyarchive.ModuleDorm)(((Cfg.Storyarchive.ModuleSystem)(other)).ModuleDorm));
					goto IL_0061;
				case 8:
					((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript = (Cfg.Storyarchive.ModuleScript)(new ModuleScript());
					goto IL_00a8;
				case 0:
					if (valueOneofCase != (ValueOneofCase)2)
					{
						goto IL_0061;
					}
					num = 4;
					break;
				default:
					valueOneofCase = ((Cfg.Storyarchive.ModuleSystem)(other)).ValueCase;
					num = ((valueOneofCase != (ValueOneofCase)(1)) ? 0 : 1);
					break;
				case 2:
					((Cfg.Storyarchive.ModuleScript)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript)).MergeFrom((Cfg.Storyarchive.ModuleScript)(((Cfg.Storyarchive.ModuleSystem)(other)).ModuleScript));
					goto IL_0061;
				case 1:
					if (((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm == null)
					{
						num = 7;
						break;
					}
					goto IL_0115;
				case 4:
					if (((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript == null)
					{
						num = 8;
						break;
					}
					goto IL_00a8;
				case 5:
					{
						_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a8:
					num = 2;
					break;
					IL_0061:
					num = 5;
					break;
					IL_0115:
					num = 3;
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
			uint num2 = default;
			ModuleDorm moduleDorm = default;
			ModuleScript moduleScript = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					default:
						num = ((num2 != (uint)ExprUtility.Add((-201418147), (201418157))) ? 8 : 7);
						continue;
					case 7:
						moduleDorm = new ModuleDorm();
						if (valueCase_ == (ValueOneofCase)(1))
						{
							num = 0;
							continue;
						}
						goto IL_00b9;
					case 4:
						((Cfg.Storyarchive.ModuleScript)(moduleScript)).MergeFrom((Cfg.Storyarchive.ModuleScript)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript));
						goto IL_0172;
					case 8:
						num = ((num2 == (uint)18) ? 3 : 1);
						continue;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.Storyarchive.ModuleDorm)(moduleDorm)).MergeFrom((Cfg.Storyarchive.ModuleDorm)(((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm));
						goto IL_00b9;
					case 6:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(moduleScript));
						((Cfg.Storyarchive.ModuleSystem)(this)).ModuleScript = (Cfg.Storyarchive.ModuleScript)(moduleScript);
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(moduleDorm));
						((Cfg.Storyarchive.ModuleSystem)(this)).ModuleDorm = (Cfg.Storyarchive.ModuleDorm)(moduleDorm);
						break;
					case 3:
						{
							moduleScript = new ModuleScript();
							if (valueCase_ == (ValueOneofCase)2)
							{
								num = 4;
								continue;
							}
							goto IL_0172;
						}
						IL_00b9:
						num = 5;
						continue;
						IL_0172:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}

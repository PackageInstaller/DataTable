namespace Cfg.IpCharacter
{
	public sealed class CStageSceneProp : IMessage<CStageSceneProp>, IMessage, IEquatable<CStageSceneProp>, IDeepCloneable<CStageSceneProp>, IBufferMessage
	{
		private static readonly MessageParser<CStageSceneProp> _parser = new MessageParser<CStageSceneProp>(() => new CStageSceneProp());

		private UnknownFieldSet _unknownFields;

		public const int KeyFieldNumber = 1;

		private string key_ = "";

		public const int PrefabFieldNumber = 2;

		private string prefab_ = "";

		public const int ControllerFieldNumber = 3;

		private string controller_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CStageSceneProp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CStageSceneProp.Descriptor;

		[DebuggerNonUserCode]
		public string Key
		{
			get
			{
				return key_;
			}
			set
			{
				key_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Prefab
		{
			get
			{
				return prefab_;
			}
			set
			{
				prefab_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Controller
		{
			get
			{
				return controller_;
			}
			set
			{
				controller_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CStageSceneProp()
		{
		}

		[DebuggerNonUserCode]
		public CStageSceneProp(CStageSceneProp other)
			: this()
		{
			key_ = other.key_;
			prefab_ = other.prefab_;
			controller_ = other.controller_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStageSceneProp Clone()
		{
			return new CStageSceneProp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CStageSceneProp)(this)).Equals((Cfg.IpCharacter.CStageSceneProp)(other as CStageSceneProp));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStageSceneProp other)
		{
			int num = ((other != null) ? 8 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 3 : 7);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab != ((Cfg.IpCharacter.CStageSceneProp)(other)).Prefab) ? 0 : 6);
					break;
				case 7:
					num = ((!(((Cfg.IpCharacter.CStageSceneProp)(this)).Key != ((Cfg.IpCharacter.CStageSceneProp)(other)).Key)) ? 4 : 5);
					break;
				case 6:
					num = ((((Cfg.IpCharacter.CStageSceneProp)(this)).Controller != ((Cfg.IpCharacter.CStageSceneProp)(other)).Controller) ? 1 : 9);
					break;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 ^= ((Cfg.IpCharacter.CStageSceneProp)(this)).Key.GetHashCode();
					goto IL_00b9;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Key.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				case 6:
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Controller.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_010a;
				case 7:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00c4;
				case 0:
					num2 ^= ((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab.GetHashCode();
					goto IL_00c4;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					{
						num2 ^= ((Cfg.IpCharacter.CStageSceneProp)(this)).Controller.GetHashCode();
						goto IL_010a;
					}
					IL_00c4:
					num = 6;
					continue;
					IL_00b9:
					num = 3;
					continue;
					IL_010a:
					num = 7;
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
						goto __obf_state_808_default;
			__obf_state_808_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Key));
				goto IL_00f6;
			__obf_state_808_3:
				if (((Cfg.IpCharacter.CStageSceneProp)(this)).Controller.Length != 0)
				{
					goto __obf_state_808_0;
				}
				goto IL_0101;
			__obf_state_808_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab));
				goto IL_0031;
			__obf_state_808_default:
				if (((Cfg.IpCharacter.CStageSceneProp)(this)).Key.Length != 0)
				{
					goto __obf_state_808_5;
				}
				goto IL_00f6;
			__obf_state_808_4:
				if (((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab.Length != 0)
				{
					goto __obf_state_808_1;
				}
				goto IL_0031;
			__obf_state_808_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_808_7:
				if (_unknownFields != null)
				{
					goto __obf_state_808_2;
				}
				return;
			__obf_state_808_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Controller));
					goto IL_0101;
				}
			IL_00f6:
				goto __obf_state_808_4;
			IL_0101:
				goto __obf_state_808_7;
			IL_0031:
				goto __obf_state_808_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0058;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Controller.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0172;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Controller))));
					goto IL_0172;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab));
					goto IL_0058;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.IpCharacter.CStageSceneProp)(this)).Key.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0117;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CStageSceneProp)(this)).Key))));
					goto IL_0117;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0058:
					num = 4;
					continue;
					IL_0117:
					num = 7;
					continue;
					IL_0172:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStageSceneProp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_809_default;
			__obf_state_809_6:
				((Cfg.IpCharacter.CStageSceneProp)(this)).Key = (string)(((Cfg.IpCharacter.CStageSceneProp)(other)).Key);
				goto IL_00a3;
			__obf_state_809_5:
				if (((Cfg.IpCharacter.CStageSceneProp)(other)).Controller.Length != 0)
				{
					goto __obf_state_809_0;
				}
				goto IL_00b9;
			__obf_state_809_3:
				((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab = (string)(((Cfg.IpCharacter.CStageSceneProp)(other)).Prefab);
				goto IL_00dc;
			__obf_state_809_4:
				if (((Cfg.IpCharacter.CStageSceneProp)(other)).Prefab.Length != 0)
				{
					goto __obf_state_809_3;
				}
				goto IL_00dc;
			__obf_state_809_0:
				((Cfg.IpCharacter.CStageSceneProp)(this)).Controller = (string)(((Cfg.IpCharacter.CStageSceneProp)(other)).Controller);
				goto IL_00b9;
			__obf_state_809_default:
				if (((Cfg.IpCharacter.CStageSceneProp)(other)).Key.Length != 0)
				{
					goto __obf_state_809_6;
				}
				goto IL_00a3;
			__obf_state_809_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b9:
				goto __obf_state_809_2;
			IL_00dc:
				goto __obf_state_809_5;
			IL_00a3:
				goto __obf_state_809_4;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.IpCharacter.CStageSceneProp)(this)).Prefab = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						((Cfg.IpCharacter.CStageSceneProp)(this)).Key = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 4:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 2 : 7);
						continue;
					case 5:
						num = ((num2 != (uint)18) ? 4 : 1);
						continue;
					default:
						num = ((num2 != (uint)(10)) ? 5 : 0);
						continue;
					case 7:
						((Cfg.IpCharacter.CStageSceneProp)(this)).Controller = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}

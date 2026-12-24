namespace Vcm.Protocol
{
	public sealed class ClientMonsterPack : IMessage<ClientMonsterPack>, IMessage, IEquatable<ClientMonsterPack>, IDeepCloneable<ClientMonsterPack>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ClientMonsterPack> _parser = new MessageParser<ClientMonsterPack>(() => new ClientMonsterPack());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxTeamFieldNumber = 1;

		private CellBoxTeamInfo cellBoxTeam_;

		[DebuggerNonUserCode]
		public static MessageParser<ClientMonsterPack> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[0x7D30D9B4 ^ 2100353423];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ClientMonsterPack.Descriptor;

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBoxTeam
		{
			get
			{
				return cellBoxTeam_;
			}
			set
			{
				cellBoxTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ClientMonsterPack()
		{
		}

		[DebuggerNonUserCode]
		public ClientMonsterPack(ClientMonsterPack other)
		{
			int num = 3;
			ClientMonsterPack clientMonsterPack3 = default;
			ClientMonsterPack clientMonsterPack = default;
			object obj = default;
			while (true)
			{
				ClientMonsterPack clientMonsterPack2;
				object obj2;
				switch (num)
				{
				case 0:
					clientMonsterPack2 = clientMonsterPack3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_0060;
				case 1:
					clientMonsterPack2 = clientMonsterPack3;
					obj2 = null;
					goto IL_0060;
				case 2:
					{
						clientMonsterPack.cellBoxTeam_ = (CellBoxTeamInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					clientMonsterPack = clientMonsterPack2;
					num = 2;
					continue;
				}
				this..ctor();
				if (other.cellBoxTeam_ == null)
				{
					clientMonsterPack3 = this;
					num = 1;
				}
				else
				{
					clientMonsterPack3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ClientMonsterPack Clone()
		{
			return new ClientMonsterPack(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ClientMonsterPack)(this)).Equals((ClientMonsterPack)(other as ClientMonsterPack));
		}

		[DebuggerNonUserCode]
		public bool Equals(ClientMonsterPack other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!object.Equals(((ClientMonsterPack)(this)).CellBoxTeam, ((ClientMonsterPack)(other)).CellBoxTeam)) ? 3 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 1 : 0);
					break;
				case 5:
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
					if (cellBoxTeam_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0057;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ClientMonsterPack)(this)).CellBoxTeam.GetHashCode();
						goto IL_0057;
					}
					IL_0057:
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
						goto __obf_state_134_default;
			__obf_state_134_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_134_default:
				if (cellBoxTeam_ != null)
				{
					goto __obf_state_134_0;
				}
				goto IL_005d;
			__obf_state_134_1:
				if (_unknownFields != null)
				{
					goto __obf_state_134_2;
				}
				return;
			__obf_state_134_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ClientMonsterPack)(this)).CellBoxTeam));
					goto IL_005d;
				}
			IL_005d:
				goto __obf_state_134_1;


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
					if (cellBoxTeam_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_004c;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ClientMonsterPack)(this)).CellBoxTeam))));
					goto IL_004c;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_004c:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ClientMonsterPack other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_135_default;
			__obf_state_135_default:
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_135_1;
				}
				goto IL_0063;
			__obf_state_135_3:
				((ClientMonsterPack)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_002c;
			__obf_state_135_1:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_135_3;
				}
				goto IL_002c;
			__obf_state_135_0:
				((CellBoxTeamInfo)(((ClientMonsterPack)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((ClientMonsterPack)(other)).CellBoxTeam));
				goto IL_0063;
			__obf_state_135_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0063:
				goto __obf_state_135_4;
			IL_002c:
				goto __obf_state_135_0;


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
					case 0:
						((ClientMonsterPack)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_00b1;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)(10)) ? 2 : 4);
						continue;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ClientMonsterPack)(this)).CellBoxTeam));
						break;
					case 4:
						{
							if (cellBoxTeam_ == null)
							{
								num = 0;
								continue;
							}
							goto IL_00b1;
						}
						IL_00b1:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}

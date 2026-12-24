namespace Vcm.Protocol
{
	public sealed class ZoneAct2Output : IMessage<ZoneAct2Output>, IMessage, IEquatable<ZoneAct2Output>, IDeepCloneable<ZoneAct2Output>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneAct2Output> _parser = new MessageParser<ZoneAct2Output>(() => new ZoneAct2Output());

		private UnknownFieldSet _unknownFields;

		public const int CellBoxTeamFieldNumber = 1;

		private CellBoxTeamInfo cellBoxTeam_;

		public const int ExplosionPointInfoFieldNumber = 2;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneAct2Output> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleActReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneAct2Output.Descriptor;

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
		public ZoneFightExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Output()
		{
		}

		[DebuggerNonUserCode]
		public ZoneAct2Output(ZoneAct2Output other)
		{
			int num = 4;
			ZoneAct2Output zoneAct2Output3 = default;
			ZoneAct2Output zoneAct2Output6 = default;
			ZoneAct2Output zoneAct2Output2 = default;
			object obj2 = default;
			ZoneAct2Output zoneAct2Output = default;
			object obj = default;
			while (true)
			{
				ZoneAct2Output zoneAct2Output4;
				object obj3;
				ZoneAct2Output zoneAct2Output5;
				object obj4;
				switch (num)
				{
				case 3:
					zoneAct2Output4 = zoneAct2Output3;
					obj3 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_00c7;
				default:
					this..ctor();
					if (other.cellBoxTeam_ == null)
					{
						zoneAct2Output6 = this;
						num = 6;
					}
					else
					{
						zoneAct2Output6 = this;
						num = 2;
					}
					break;
				case 2:
					zoneAct2Output5 = zoneAct2Output6;
					obj4 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_00a0;
				case 1:
					zoneAct2Output4 = zoneAct2Output3;
					obj3 = null;
					goto IL_00c7;
				case 6:
					zoneAct2Output5 = zoneAct2Output6;
					obj4 = null;
					goto IL_00a0;
				case 0:
					zoneAct2Output2.cellBoxTeam_ = (CellBoxTeamInfo)obj2;
					if (other.explosionPointInfo_ == null)
					{
						zoneAct2Output3 = this;
						num = 1;
					}
					else
					{
						zoneAct2Output3 = this;
						num = 3;
					}
					break;
				case 5:
					{
						zoneAct2Output.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00c7:
					obj = obj3;
					zoneAct2Output = zoneAct2Output4;
					num = 5;
					break;
					IL_00a0:
					obj2 = obj4;
					zoneAct2Output2 = zoneAct2Output5;
					num = 0;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneAct2Output Clone()
		{
			return new ZoneAct2Output(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneAct2Output)(this)).Equals((ZoneAct2Output)(other as ZoneAct2Output));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneAct2Output other)
		{
			int num = ((other != null) ? 4 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other != this) ? 5 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((!object.Equals(((ZoneAct2Output)(this)).ExplosionPointInfo, ((ZoneAct2Output)(other)).ExplosionPointInfo)) ? 3 : 6);
					break;
				case 5:
					num = ((!object.Equals(((ZoneAct2Output)(this)).CellBoxTeam, ((ZoneAct2Output)(other)).CellBoxTeam)) ? 0 : 2);
					break;
				default:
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
				case 3:
					num2 ^= ((ZoneAct2Output)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_00c5;
				case 1:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (((ZoneAct2Output)(this)).CellBoxTeam.GetHashCode()));
					goto IL_004b;
				default:
					num2 = 1;
					if (cellBoxTeam_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_004b;
				case 2:
					if (explosionPointInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 0:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_00c5:
					num = 1;
					continue;
					IL_004b:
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
						goto __obf_state_356_default;
			__obf_state_356_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_356_5:
				if (_unknownFields != null)
				{
					goto __obf_state_356_3;
				}
				return;
			__obf_state_356_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct2Output)(this)).ExplosionPointInfo));
				goto IL_0057;
			__obf_state_356_2:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_356_4;
				}
				goto IL_0057;
			__obf_state_356_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneAct2Output)(this)).CellBoxTeam));
				goto IL_0029;
			__obf_state_356_default:
				{
					if (cellBoxTeam_ != null)
					{
						goto __obf_state_356_1;
					}
					goto IL_0029;
				}
			IL_0029:
				goto __obf_state_356_2;
			IL_0057:
				goto __obf_state_356_5;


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
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct2Output)(this)).CellBoxTeam))));
					goto IL_00f4;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneAct2Output)(this)).ExplosionPointInfo));
					goto IL_010c;
				case 1:
					if (explosionPointInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_010c;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (cellBoxTeam_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_00f4;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_00f4:
					num = 1;
					continue;
					IL_010c:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneAct2Output other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_357_default;
			__obf_state_357_6:
				((ZoneFightExplosionPointInfo)(((ZoneAct2Output)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneAct2Output)(other)).ExplosionPointInfo));
				goto IL_00fe;
			__obf_state_357_5:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_357_0;
				}
				goto IL_0093;
			__obf_state_357_1:
				((ZoneAct2Output)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_009e;
			__obf_state_357_7:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_357_1;
				}
				goto IL_009e;
			__obf_state_357_3:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_357_5;
				}
				goto IL_00fe;
			__obf_state_357_0:
				((ZoneAct2Output)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_0093;
			__obf_state_357_default:
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_357_7;
				}
				goto IL_0079;
			__obf_state_357_2:
				((CellBoxTeamInfo)(((ZoneAct2Output)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((ZoneAct2Output)(other)).CellBoxTeam));
				goto IL_0079;
			__obf_state_357_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fe:
				goto __obf_state_357_8;
			IL_0079:
				goto __obf_state_357_3;
			IL_0093:
				goto __obf_state_357_6;
			IL_009e:
				goto __obf_state_357_2;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 6:
						((ZoneAct2Output)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_0091;
					case 4:
						if (explosionPointInfo_ == null)
						{
							num = 1;
							continue;
						}
						goto IL_007e;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						num = ((num2 == (uint)18) ? 4 : 7);
						continue;
					case 1:
						((ZoneAct2Output)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_007e;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct2Output)(this)).ExplosionPointInfo));
						break;
					case 0:
						if (cellBoxTeam_ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0091;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneAct2Output)(this)).CellBoxTeam));
						break;
					default:
						{
							num = ((num2 == (uint)(10)) ? 0 : 9);
							continue;
						}
						IL_0091:
						num = 3;
						continue;
						IL_007e:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

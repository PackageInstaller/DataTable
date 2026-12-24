namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryTeamDetailReq : IMessage<ZoneGloryMemoryTeamDetailReq>, IMessage, IEquatable<ZoneGloryMemoryTeamDetailReq>, IDeepCloneable<ZoneGloryMemoryTeamDetailReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryTeamDetailReq> _parser = new MessageParser<ZoneGloryMemoryTeamDetailReq>(() => new ZoneGloryMemoryTeamDetailReq());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int FillVtuberChallengeFeatureFieldNumber = 2;

		private bool fillVtuberChallengeFeature_;

		public const int VtuberIpIdFieldNumber = 3;

		private int vtuberIpId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryTeamDetailReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[9];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryTeamDetailReq.Descriptor;

		[DebuggerNonUserCode]
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool FillVtuberChallengeFeature
		{
			get
			{
				return fillVtuberChallengeFeature_;
			}
			set
			{
				fillVtuberChallengeFeature_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int VtuberIpId
		{
			get
			{
				return vtuberIpId_;
			}
			set
			{
				vtuberIpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailReq(ZoneGloryMemoryTeamDetailReq other)
			: this()
		{
			teamId_ = other.teamId_;
			fillVtuberChallengeFeature_ = other.fillVtuberChallengeFeature_;
			vtuberIpId_ = other.vtuberIpId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailReq Clone()
		{
			return new ZoneGloryMemoryTeamDetailReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryTeamDetailReq)(this)).Equals((ZoneGloryMemoryTeamDetailReq)(other as ZoneGloryMemoryTeamDetailReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryTeamDetailReq other)
		{
			int num = ((other != null) ? 8 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature != ((ZoneGloryMemoryTeamDetailReq)(other)).FillVtuberChallengeFeature) ? 6 : 2);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((other == this) ? 7 : 5);
					break;
				case 2:
					num = ((((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId == ((ZoneGloryMemoryTeamDetailReq)(other)).VtuberIpId) ? 0 : 4);
					break;
				case 5:
					num = ((((ZoneGloryMemoryTeamDetailReq)(this)).TeamId == ((ZoneGloryMemoryTeamDetailReq)(other)).TeamId) ? 3 : 9);
					break;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 5:
					num2 ^= ((ZoneGloryMemoryTeamDetailReq)(this)).TeamId.GetHashCode();
					goto IL_00a0;
				case 4:
					if (((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature)
					{
						num = 1;
						continue;
					}
					goto IL_00f1;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId.GetHashCode()));
					goto IL_00d0;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature.GetHashCode();
					goto IL_00f1;
				case 2:
					if (((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d0;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((ZoneGloryMemoryTeamDetailReq)(this)).TeamId != 0)
						{
							num = 5;
							continue;
						}
						goto IL_00a0;
					}
					IL_00f1:
					num = 2;
					continue;
					IL_00a0:
					num = 4;
					continue;
					IL_00d0:
					num = 6;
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
						goto __obf_state_902_default;
			__obf_state_902_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamDetailReq)(this)).TeamId));
				goto IL_0059;
			__obf_state_902_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_902_0:
				if (((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature)
				{
					goto __obf_state_902_4;
				}
				goto IL_011d;
			__obf_state_902_1:
				if (((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId != 0)
				{
					goto __obf_state_902_5;
				}
				goto IL_0128;
			__obf_state_902_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0);
				goto IL_011d;
			__obf_state_902_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId));
				goto IL_0128;
			__obf_state_902_3:
				if (_unknownFields != null)
				{
					goto __obf_state_902_6;
				}
				return;
			__obf_state_902_default:
				{
					if (((ZoneGloryMemoryTeamDetailReq)(this)).TeamId != 0)
					{
						goto __obf_state_902_2;
					}
					goto IL_0059;
				}
			IL_011d:
				goto __obf_state_902_1;
			IL_0128:
				goto __obf_state_902_3;
			IL_0059:
				goto __obf_state_902_0;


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
				case 5:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0062;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamDetailReq)(this)).TeamId))))));
					goto IL_008a;
				default:
					num2 = 0;
					if (((ZoneGloryMemoryTeamDetailReq)(this)).TeamId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_008a;
				case 7:
					if (((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d8;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId))))));
					goto IL_00d8;
				case 1:
					{
						if (((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature)
						{
							num = 5;
							continue;
						}
						goto IL_0062;
					}
					IL_00d8:
					num = 6;
					continue;
					IL_0062:
					num = 7;
					continue;
					IL_008a:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryTeamDetailReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_903_default;
			__obf_state_903_5:
				((ZoneGloryMemoryTeamDetailReq)(this)).TeamId = (((ZoneGloryMemoryTeamDetailReq)(other)).TeamId);
				goto IL_0068;
			__obf_state_903_2:
				((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId = (((ZoneGloryMemoryTeamDetailReq)(other)).VtuberIpId);
				goto IL_0078;
			__obf_state_903_default:
				if (((ZoneGloryMemoryTeamDetailReq)(other)).TeamId != 0)
				{
					goto __obf_state_903_5;
				}
				goto IL_0068;
			__obf_state_903_6:
				if (((ZoneGloryMemoryTeamDetailReq)(other)).FillVtuberChallengeFeature)
				{
					goto __obf_state_903_4;
				}
				goto IL_0070;
			__obf_state_903_4:
				((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature = ((((ZoneGloryMemoryTeamDetailReq)(other)).FillVtuberChallengeFeature ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0070;
			__obf_state_903_0:
				if (((ZoneGloryMemoryTeamDetailReq)(other)).VtuberIpId != 0)
				{
					goto __obf_state_903_2;
				}
				goto IL_0078;
			__obf_state_903_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0078:
				goto __obf_state_903_1;
			IL_0070:
				goto __obf_state_903_0;
			IL_0068:
				goto __obf_state_903_6;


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
					case 0:
						((ZoneGloryMemoryTeamDetailReq)(this)).VtuberIpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 2:
						((ZoneGloryMemoryTeamDetailReq)(this)).FillVtuberChallengeFeature = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)16) ? 4 : 2);
						continue;
					case 3:
						((ZoneGloryMemoryTeamDetailReq)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 0);
						continue;
					}
					break;
				}
			}
		}
	}
}

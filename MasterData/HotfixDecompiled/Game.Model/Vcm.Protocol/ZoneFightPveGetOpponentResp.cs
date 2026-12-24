namespace Vcm.Protocol
{
	public sealed class ZoneFightPveGetOpponentResp : IMessage<ZoneFightPveGetOpponentResp>, IMessage, IEquatable<ZoneFightPveGetOpponentResp>, IDeepCloneable<ZoneFightPveGetOpponentResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveGetOpponentResp> _parser = new MessageParser<ZoneFightPveGetOpponentResp>(() => new ZoneFightPveGetOpponentResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		public const int LevelIdFieldNumber = 3;

		private int levelId_;

		public const int InfoFieldNumber = 4;

		private CellBoxTeamInfo info_;

		public const int ExplosionPointInfoFieldNumber = 5;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveGetOpponentResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveGetOpponentResp.Descriptor;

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
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LevelId
		{
			get
			{
				return levelId_;
			}
			set
			{
				levelId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo Info
		{
			get
			{
				return info_;
			}
			set
			{
				info_ = value;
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
		public ZoneFightPveGetOpponentResp()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGetOpponentResp(ZoneFightPveGetOpponentResp other)
		{
			int num = 3;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp6 = default;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp3 = default;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp9 = default;
			object obj6 = default;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp8 = default;
			object obj5 = default;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp5 = default;
			ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp7;
				object obj4;
				ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp2;
				object obj2;
				ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp4;
				object obj3;
				switch (num)
				{
				case 8:
					zoneFightPveGetOpponentResp7 = zoneFightPveGetOpponentResp6;
					obj4 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0103;
				case 7:
					zoneFightPveGetOpponentResp2 = zoneFightPveGetOpponentResp3;
					obj2 = null;
					goto IL_0153;
				case 6:
					zoneFightPveGetOpponentResp9.info_ = (CellBoxTeamInfo)obj6;
					if (other.explosionPointInfo_ == null)
					{
						zoneFightPveGetOpponentResp3 = this;
						num = 7;
					}
					else
					{
						zoneFightPveGetOpponentResp3 = this;
						num = 9;
					}
					break;
				case 4:
					zoneFightPveGetOpponentResp8.retInfo_ = (RetInfo)obj5;
					dungeonId_ = other.dungeonId_;
					levelId_ = other.levelId_;
					if (other.info_ == null)
					{
						zoneFightPveGetOpponentResp5 = this;
						num = 5;
					}
					else
					{
						zoneFightPveGetOpponentResp5 = this;
						num = 0;
					}
					break;
				case 2:
					zoneFightPveGetOpponentResp7 = zoneFightPveGetOpponentResp6;
					obj4 = null;
					goto IL_0103;
				case 0:
					zoneFightPveGetOpponentResp4 = zoneFightPveGetOpponentResp5;
					obj3 = ((CellBoxTeamInfo)(other.info_)).Clone();
					goto IL_012a;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveGetOpponentResp6 = this;
						num = 2;
					}
					else
					{
						zoneFightPveGetOpponentResp6 = this;
						num = 8;
					}
					break;
				case 5:
					zoneFightPveGetOpponentResp4 = zoneFightPveGetOpponentResp5;
					obj3 = null;
					goto IL_012a;
				case 9:
					zoneFightPveGetOpponentResp2 = zoneFightPveGetOpponentResp3;
					obj2 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0153;
				case 1:
					{
						zoneFightPveGetOpponentResp.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0103:
					obj5 = obj4;
					zoneFightPveGetOpponentResp8 = zoneFightPveGetOpponentResp7;
					num = 4;
					break;
					IL_012a:
					obj6 = obj3;
					zoneFightPveGetOpponentResp9 = zoneFightPveGetOpponentResp4;
					num = 6;
					break;
					IL_0153:
					obj = obj2;
					zoneFightPveGetOpponentResp = zoneFightPveGetOpponentResp2;
					num = 1;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveGetOpponentResp Clone()
		{
			return new ZoneFightPveGetOpponentResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveGetOpponentResp)(this)).Equals((ZoneFightPveGetOpponentResp)(other as ZoneFightPveGetOpponentResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveGetOpponentResp other)
		{
			int num = ((other != null) ? 12 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 10:
					num = ((!object.Equals(((ZoneFightPveGetOpponentResp)(this)).Info, ((ZoneFightPveGetOpponentResp)(other)).Info)) ? 4 : 2);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((ZoneFightPveGetOpponentResp)(this)).LevelId == ((ZoneFightPveGetOpponentResp)(other)).LevelId) ? 10 : 5);
					break;
				case 2:
					num = (object.Equals(((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo, ((ZoneFightPveGetOpponentResp)(other)).ExplosionPointInfo) ? 13 : 7);
					break;
				case 11:
					num = ((((ZoneFightPveGetOpponentResp)(this)).DungeonId != ((ZoneFightPveGetOpponentResp)(other)).DungeonId) ? 0 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((other != this) ? 8 : 9);
					break;
				case 9:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					num = ((!object.Equals(((ZoneFightPveGetOpponentResp)(this)).RetInfo, ((ZoneFightPveGetOpponentResp)(other)).RetInfo)) ? 3 : 11);
					break;
				case 13:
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
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_00d6;
				case 11:
					num2 ^= ((ZoneFightPveGetOpponentResp)(this)).LevelId.GetHashCode();
					goto IL_016b;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPveGetOpponentResp)(this)).RetInfo.GetHashCode()));
					goto IL_00d6;
				case 9:
					num2 ^= ((ZoneFightPveGetOpponentResp)(this)).Info.GetHashCode();
					goto IL_00e1;
				case 5:
					if (((ZoneFightPveGetOpponentResp)(this)).DungeonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_014a;
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					num2 ^= ((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_0155;
				case 4:
					if (info_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_00e1;
				case 3:
					num2 ^= ((ZoneFightPveGetOpponentResp)(this)).DungeonId.GetHashCode();
					goto IL_014a;
				case 2:
					if (explosionPointInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0155;
				case 7:
					{
						if (((ZoneFightPveGetOpponentResp)(this)).LevelId != 0)
						{
							num = 11;
							continue;
						}
						goto IL_016b;
					}
					IL_016b:
					num = 4;
					continue;
					IL_0155:
					num = 10;
					continue;
					IL_00d6:
					num = 5;
					continue;
					IL_014a:
					num = 7;
					continue;
					IL_00e1:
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
						goto __obf_state_1038_default;
			__obf_state_1038_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).Info));
				goto IL_01ee;
			__obf_state_1038_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).RetInfo));
				goto IL_016b;
			__obf_state_1038_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1038_0:
				if (((ZoneFightPveGetOpponentResp)(this)).DungeonId != 0)
				{
					goto __obf_state_1038_9;
				}
				goto IL_006c;
			__obf_state_1038_7:
				if (((ZoneFightPveGetOpponentResp)(this)).LevelId != 0)
				{
					goto __obf_state_1038_11;
				}
				goto IL_01d8;
			__obf_state_1038_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveGetOpponentResp)(this)).LevelId));
				goto IL_01d8;
			__obf_state_1038_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo));
				goto IL_0197;
			__obf_state_1038_8:
				if (info_ != null)
				{
					goto __obf_state_1038_6;
				}
				goto IL_01ee;
			__obf_state_1038_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveGetOpponentResp)(this)).DungeonId));
				goto IL_006c;
			__obf_state_1038_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1038_2;
				}
				goto IL_016b;
			__obf_state_1038_5:
				if (_unknownFields != null)
				{
					goto __obf_state_1038_3;
				}
				return;
			__obf_state_1038_10:
				{
					if (explosionPointInfo_ != null)
					{
						goto __obf_state_1038_4;
					}
					goto IL_0197;
				}
			IL_006c:
				goto __obf_state_1038_7;
			IL_016b:
				goto __obf_state_1038_0;
			IL_0197:
				goto __obf_state_1038_5;
			IL_01d8:
				goto __obf_state_1038_8;
			IL_01ee:
				goto __obf_state_1038_10;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGetOpponentResp)(this)).Info))));
					goto IL_0199;
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0154;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveGetOpponentResp)(this)).DungeonId));
					goto IL_018e;
				case 7:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo));
					goto IL_01de;
				case 6:
					if (((ZoneFightPveGetOpponentResp)(this)).DungeonId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_018e;
				case 2:
					if (explosionPointInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_01de;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveGetOpponentResp)(this)).RetInfo))));
					goto IL_0154;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveGetOpponentResp)(this)).LevelId))));
					goto IL_01d3;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					if (((ZoneFightPveGetOpponentResp)(this)).LevelId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01d3;
				case 5:
					{
						if (info_ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0199;
					}
					IL_018e:
					num = 8;
					continue;
					IL_01d3:
					num = 5;
					continue;
					IL_0199:
					num = 2;
					continue;
					IL_0154:
					num = 6;
					continue;
					IL_01de:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveGetOpponentResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1039_default;
			__obf_state_1039_10:
				if (((ZoneFightPveGetOpponentResp)(other)).LevelId != 0)
				{
					goto __obf_state_1039_16;
				}
				goto IL_01af;
			__obf_state_1039_5:
				((ZoneFightPveGetOpponentResp)(this)).Info = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_005a;
			__obf_state_1039_7:
				if (((ZoneFightPveGetOpponentResp)(other)).DungeonId != 0)
				{
					goto __obf_state_1039_1;
				}
				goto IL_0239;
			__obf_state_1039_9:
				((ZoneFightExplosionPointInfo)(((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((ZoneFightPveGetOpponentResp)(other)).ExplosionPointInfo));
				goto IL_00c5;
			__obf_state_1039_13:
				if (info_ == null)
				{
					goto __obf_state_1039_5;
				}
				goto IL_005a;
			__obf_state_1039_8:
				((CellBoxTeamInfo)(((ZoneFightPveGetOpponentResp)(this)).Info)).MergeFrom((CellBoxTeamInfo)(((ZoneFightPveGetOpponentResp)(other)).Info));
				goto IL_016c;
			__obf_state_1039_15:
				((ZoneFightPveGetOpponentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_01c4;
			__obf_state_1039_6:
				if (retInfo_ == null)
				{
					goto __obf_state_1039_15;
				}
				goto IL_01c4;
			__obf_state_1039_3:
				((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_0149;
			__obf_state_1039_12:
				if (other.info_ != null)
				{
					goto __obf_state_1039_13;
				}
				goto IL_016c;
			__obf_state_1039_1:
				((ZoneFightPveGetOpponentResp)(this)).DungeonId = (((ZoneFightPveGetOpponentResp)(other)).DungeonId);
				goto IL_0239;
			__obf_state_1039_4:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_1039_3;
				}
				goto IL_0149;
			__obf_state_1039_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1039_6;
				}
				goto IL_01cf;
			__obf_state_1039_11:
				((RetInfo)(((ZoneFightPveGetOpponentResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveGetOpponentResp)(other)).RetInfo));
				goto IL_01cf;
			__obf_state_1039_16:
				((ZoneFightPveGetOpponentResp)(this)).LevelId = (((ZoneFightPveGetOpponentResp)(other)).LevelId);
				goto IL_01af;
			__obf_state_1039_2:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_1039_4;
				}
				goto IL_00c5;
			__obf_state_1039_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01af:
				goto __obf_state_1039_12;
			IL_01cf:
				goto __obf_state_1039_7;
			IL_0239:
				goto __obf_state_1039_10;
			IL_0149:
				goto __obf_state_1039_9;
			IL_005a:
				goto __obf_state_1039_8;
			IL_01c4:
				goto __obf_state_1039_11;
			IL_016c:
				goto __obf_state_1039_2;
			IL_00c5:
				goto __obf_state_1039_0;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						((ZoneFightPveGetOpponentResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_01e0;
					case 1:
						if (retInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_01e0;
					case 12:
						((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_0062;
					case 9:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).RetInfo));
						break;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).Info));
						break;
					case 6:
						((ZoneFightPveGetOpponentResp)(this)).LevelId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 18;
						continue;
					case 10:
						num = ((num2 == (uint)(24)) ? 6 : 14);
						continue;
					case 7:
						if (num2 == (uint)16)
						{
							num = 16;
							continue;
						}
						goto IL_0145;
					default:
						num = ((num2 > (uint)16) ? 10 : 0);
						continue;
					case 3:
						if (num2 != (uint)(42))
						{
							goto IL_0145;
						}
						num = 8;
						continue;
					case 2:
						if (info_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_00eb;
					case 0:
						num = ((num2 != (uint)(10)) ? 7 : 1);
						continue;
					case 16:
						((ZoneFightPveGetOpponentResp)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveGetOpponentResp)(this)).ExplosionPointInfo));
						break;
					case 8:
						if (explosionPointInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_0062;
					case 13:
						((ZoneFightPveGetOpponentResp)(this)).Info = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_00eb;
					case 14:
						{
							num = ((num2 == (uint)34) ? 2 : 3);
							continue;
						}
						IL_01e0:
						num = 9;
						continue;
						IL_00eb:
						num = 17;
						continue;
						IL_0062:
						num = 5;
						continue;
						IL_0145:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}

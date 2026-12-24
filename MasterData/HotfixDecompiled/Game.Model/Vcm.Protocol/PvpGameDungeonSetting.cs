namespace Vcm.Protocol
{
	public sealed class PvpGameDungeonSetting : IMessage<PvpGameDungeonSetting>, IMessage, IEquatable<PvpGameDungeonSetting>, IDeepCloneable<PvpGameDungeonSetting>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpGameDungeonSetting> _parser = new MessageParser<PvpGameDungeonSetting>(() => new PvpGameDungeonSetting());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonTypeFieldNumber = 2;

		private int dungeonType_;

		public const int DifficultyFieldNumber = 3;

		private int difficulty_;

		public const int NeedVerifyFieldNumber = 4;

		private bool needVerify_;

		public const int LevelIdFieldNumber = 5;

		private int levelId_;

		public const int ExplosionPointInfoFieldNumber = 6;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpGameDungeonSetting> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1468429859), (1466438143))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpGameDungeonSetting.Descriptor;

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
		public int DungeonType
		{
			get
			{
				return dungeonType_;
			}
			set
			{
				dungeonType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool NeedVerify
		{
			get
			{
				return needVerify_;
			}
			set
			{
				needVerify_ = value;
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
		public PvpGameDungeonSetting()
		{
		}

		[DebuggerNonUserCode]
		public PvpGameDungeonSetting(PvpGameDungeonSetting other)
		{
			int num = 2;
			PvpGameDungeonSetting pvpGameDungeonSetting3 = default;
			PvpGameDungeonSetting pvpGameDungeonSetting = default;
			object obj = default;
			while (true)
			{
				PvpGameDungeonSetting pvpGameDungeonSetting2;
				object obj2;
				switch (num)
				{
				case 1:
					pvpGameDungeonSetting2 = pvpGameDungeonSetting3;
					obj2 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_00a2;
				case 3:
					pvpGameDungeonSetting2 = pvpGameDungeonSetting3;
					obj2 = null;
					goto IL_00a2;
				case 0:
					{
						pvpGameDungeonSetting.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a2:
					obj = obj2;
					pvpGameDungeonSetting = pvpGameDungeonSetting2;
					num = 0;
					continue;
				}
				this..ctor();
				dungeonId_ = other.dungeonId_;
				dungeonType_ = other.dungeonType_;
				difficulty_ = other.difficulty_;
				needVerify_ = other.needVerify_;
				levelId_ = other.levelId_;
				if (other.explosionPointInfo_ == null)
				{
					pvpGameDungeonSetting3 = this;
					num = 3;
				}
				else
				{
					pvpGameDungeonSetting3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpGameDungeonSetting Clone()
		{
			return new PvpGameDungeonSetting(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpGameDungeonSetting)(this)).Equals((PvpGameDungeonSetting)(other as PvpGameDungeonSetting));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpGameDungeonSetting other)
		{
			int num = ((other == null) ? 15 : 11);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((((PvpGameDungeonSetting)(this)).DungeonId != ((PvpGameDungeonSetting)(other)).DungeonId) ? 10 : 13);
					break;
				case 0:
					num = ((!object.Equals(((PvpGameDungeonSetting)(this)).ExplosionPointInfo, ((PvpGameDungeonSetting)(other)).ExplosionPointInfo)) ? 5 : 4);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((PvpGameDungeonSetting)(this)).Difficulty != ((PvpGameDungeonSetting)(other)).Difficulty) ? 9 : 3);
					break;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((other == this) ? 6 : 8);
					break;
				case 13:
					num = ((((PvpGameDungeonSetting)(this)).DungeonType == ((PvpGameDungeonSetting)(other)).DungeonType) ? 1 : 2);
					break;
				case 3:
					num = ((((PvpGameDungeonSetting)(this)).NeedVerify != ((PvpGameDungeonSetting)(other)).NeedVerify) ? 7 : 12);
					break;
				case 14:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((PvpGameDungeonSetting)(this)).LevelId == ((PvpGameDungeonSetting)(other)).LevelId) ? 0 : 14);
					break;
				case 6:
					return (byte)(1) != 0;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					num2 ^= ((PvpGameDungeonSetting)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_00ee;
				case 10:
					num2 = ExprUtility.Xor((num2), (((PvpGameDungeonSetting)(this)).DungeonId.GetHashCode()));
					goto IL_01a9;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((PvpGameDungeonSetting)(this)).DungeonId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01a9;
				case 0:
					if (((PvpGameDungeonSetting)(this)).DungeonType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0193;
				case 9:
					num2 ^= ((PvpGameDungeonSetting)(this)).NeedVerify.GetHashCode();
					goto IL_013b;
				case 7:
					if (((PvpGameDungeonSetting)(this)).Difficulty != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0130;
				case 2:
					if (((PvpGameDungeonSetting)(this)).NeedVerify)
					{
						num = 9;
						continue;
					}
					goto IL_013b;
				case 13:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					if (explosionPointInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_00ee;
				case 1:
					if (((PvpGameDungeonSetting)(this)).LevelId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0095;
				case 6:
					num2 ^= ((PvpGameDungeonSetting)(this)).LevelId.GetHashCode();
					goto IL_0095;
				case 4:
					num2 ^= ((PvpGameDungeonSetting)(this)).Difficulty.GetHashCode();
					goto IL_0130;
				case 3:
					{
						num2 ^= ((PvpGameDungeonSetting)(this)).DungeonType.GetHashCode();
						goto IL_0193;
					}
					IL_0095:
					num = 8;
					continue;
					IL_00ee:
					num = 13;
					continue;
					IL_01a9:
					num = 0;
					continue;
					IL_0130:
					num = 2;
					continue;
					IL_013b:
					num = 1;
					continue;
					IL_0193:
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
						goto __obf_state_92_default;
			__obf_state_92_10:
				if (_unknownFields != null)
				{
					goto __obf_state_92_11;
				}
				return;
			__obf_state_92_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_92_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameDungeonSetting)(this)).LevelId));
				goto IL_01f5;
			__obf_state_92_3:
				if (((PvpGameDungeonSetting)(this)).NeedVerify)
				{
					goto __obf_state_92_5;
				}
				goto IL_0191;
			__obf_state_92_4:
				if (((PvpGameDungeonSetting)(this)).DungeonType != 0)
				{
					goto __obf_state_92_12;
				}
				goto IL_019c;
			__obf_state_92_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameDungeonSetting)(this)).DungeonId));
				goto IL_017b;
			__obf_state_92_8:
				if (((PvpGameDungeonSetting)(this)).LevelId != 0)
				{
					goto __obf_state_92_1;
				}
				goto IL_01f5;
			__obf_state_92_13:
				if (((PvpGameDungeonSetting)(this)).Difficulty != 0)
				{
					goto __obf_state_92_9;
				}
				goto IL_0170;
			__obf_state_92_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameDungeonSetting)(this)).Difficulty));
				goto IL_0170;
			__obf_state_92_default:
				if (((PvpGameDungeonSetting)(this)).DungeonId != 0)
				{
					goto __obf_state_92_2;
				}
				goto IL_017b;
			__obf_state_92_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpGameDungeonSetting)(this)).ExplosionPointInfo));
				goto IL_015a;
			__obf_state_92_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PvpGameDungeonSetting)(this)).NeedVerify ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0191;
			__obf_state_92_6:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_92_7;
				}
				goto IL_015a;
			__obf_state_92_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameDungeonSetting)(this)).DungeonType));
					goto IL_019c;
				}
			IL_015a:
				goto __obf_state_92_10;
			IL_0191:
				goto __obf_state_92_8;
			IL_0170:
				goto __obf_state_92_3;
			IL_01f5:
				goto __obf_state_92_6;
			IL_017b:
				goto __obf_state_92_4;
			IL_019c:
				goto __obf_state_92_13;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpGameDungeonSetting)(this)).DungeonType));
					goto IL_00a0;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpGameDungeonSetting)(this)).LevelId));
					goto IL_0095;
				case 10:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((PvpGameDungeonSetting)(this)).Difficulty));
					goto IL_0224;
				default:
					num2 = 0;
					if (((PvpGameDungeonSetting)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0160;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpGameDungeonSetting)(this)).DungeonId))));
					goto IL_0160;
				case 8:
					if (explosionPointInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_020a;
				case 6:
					if (((PvpGameDungeonSetting)(this)).DungeonType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a0;
				case 0:
					if (((PvpGameDungeonSetting)(this)).NeedVerify)
					{
						num = 12;
						continue;
					}
					goto IL_01df;
				case 2:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 5:
					if (((PvpGameDungeonSetting)(this)).LevelId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0095;
				case 12:
					num2 += 2;
					goto IL_01df;
				case 13:
					if (((PvpGameDungeonSetting)(this)).Difficulty != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0224;
				case 7:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((PvpGameDungeonSetting)(this)).ExplosionPointInfo))));
						goto IL_020a;
					}
					IL_0224:
					num = 0;
					continue;
					IL_01df:
					num = 5;
					continue;
					IL_0095:
					num = 8;
					continue;
					IL_020a:
					num = 2;
					continue;
					IL_00a0:
					num = 13;
					continue;
					IL_0160:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpGameDungeonSetting other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_93_default;
			__obf_state_93_11:
				if (((PvpGameDungeonSetting)(other)).DungeonType != 0)
				{
					goto __obf_state_93_8;
				}
				goto IL_01c0;
			__obf_state_93_13:
				((PvpGameDungeonSetting)(this)).Difficulty = (((PvpGameDungeonSetting)(other)).Difficulty);
				goto IL_0198;
			__obf_state_93_5:
				((ZoneFightExplosionPointInfo)(((PvpGameDungeonSetting)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((PvpGameDungeonSetting)(other)).ExplosionPointInfo));
				goto IL_007f;
			__obf_state_93_0:
				((PvpGameDungeonSetting)(this)).NeedVerify = ((((PvpGameDungeonSetting)(other)).NeedVerify ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0067;
			__obf_state_93_4:
				if (((PvpGameDungeonSetting)(other)).Difficulty != 0)
				{
					goto __obf_state_93_13;
				}
				goto IL_0198;
			__obf_state_93_default:
				if (((PvpGameDungeonSetting)(other)).DungeonId != 0)
				{
					goto __obf_state_93_7;
				}
				goto IL_01dd;
			__obf_state_93_8:
				((PvpGameDungeonSetting)(this)).DungeonType = (((PvpGameDungeonSetting)(other)).DungeonType);
				goto IL_01c0;
			__obf_state_93_7:
				((PvpGameDungeonSetting)(this)).DungeonId = (((PvpGameDungeonSetting)(other)).DungeonId);
				goto IL_01dd;
			__obf_state_93_2:
				((PvpGameDungeonSetting)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_01a3;
			__obf_state_93_10:
				if (((PvpGameDungeonSetting)(other)).LevelId != 0)
				{
					goto __obf_state_93_12;
				}
				goto IL_018d;
			__obf_state_93_3:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_93_2;
				}
				goto IL_01a3;
			__obf_state_93_12:
				((PvpGameDungeonSetting)(this)).LevelId = (((PvpGameDungeonSetting)(other)).LevelId);
				goto IL_018d;
			__obf_state_93_14:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_93_3;
				}
				goto IL_007f;
			__obf_state_93_9:
				if (((PvpGameDungeonSetting)(other)).NeedVerify)
				{
					goto __obf_state_93_0;
				}
				goto IL_0067;
			__obf_state_93_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_007f:
				goto __obf_state_93_6;
			IL_0198:
				goto __obf_state_93_9;
			IL_018d:
				goto __obf_state_93_14;
			IL_01a3:
				goto __obf_state_93_5;
			IL_01dd:
				goto __obf_state_93_11;
			IL_01c0:
				goto __obf_state_93_4;
			IL_0067:
				goto __obf_state_93_10;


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
				int num = 13;
				while (true)
				{
					switch (num)
					{
					case 7:
						((PvpGameDungeonSetting)(this)).DungeonType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((PvpGameDungeonSetting)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)32) ? 12 : 6);
						continue;
					case 4:
						num = ((num2 == (uint)8) ? 14 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((PvpGameDungeonSetting)(this)).LevelId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((PvpGameDungeonSetting)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_00f9;
					default:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 5 : 4);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 7 : 16);
						continue;
					case 10:
						if (explosionPointInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_00f9;
					case 12:
						((PvpGameDungeonSetting)(this)).NeedVerify = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 3 : 1);
						continue;
					case 14:
						((PvpGameDungeonSetting)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 == (uint)(24))
						{
							num = 8;
							continue;
						}
						goto IL_01e3;
					case 3:
						if (num2 == (uint)(50))
						{
							num = 10;
							continue;
						}
						goto IL_01e3;
					case 13:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 11;
							continue;
						}
						return;
					case 15:
						{
							((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpGameDungeonSetting)(this)).ExplosionPointInfo));
							break;
						}
						IL_01e3:
						num = 0;
						continue;
						IL_00f9:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}

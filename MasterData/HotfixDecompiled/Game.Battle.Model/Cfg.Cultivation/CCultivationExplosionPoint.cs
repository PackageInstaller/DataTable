namespace Cfg.Cultivation
{
	public sealed class CCultivationExplosionPoint : IMessage<CCultivationExplosionPoint>, IMessage, IEquatable<CCultivationExplosionPoint>, IDeepCloneable<CCultivationExplosionPoint>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationExplosionPoint> _parser = new MessageParser<CCultivationExplosionPoint>(() => new CCultivationExplosionPoint());

		private UnknownFieldSet _unknownFields;

		public const int StoryIDFieldNumber = 1;

		private int storyID_;

		public const int ExplosionPointIDFieldNumber = 2;

		private int explosionPointID_;

		public const int RoundFieldNumber = 3;

		private int round_;

		public const int UnlockedFieldNumber = 4;

		private int unlocked_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationExplosionPoint> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[0x7FE0CA88 ^ 2145438343];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationExplosionPoint.Descriptor;

		[DebuggerNonUserCode]
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExplosionPointID
		{
			get
			{
				return explosionPointID_;
			}
			set
			{
				explosionPointID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Round
		{
			get
			{
				return round_;
			}
			set
			{
				round_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Unlocked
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
		public CCultivationExplosionPoint()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationExplosionPoint(CCultivationExplosionPoint other)
			: this()
		{
			storyID_ = other.storyID_;
			explosionPointID_ = other.explosionPointID_;
			round_ = other.round_;
			unlocked_ = other.unlocked_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationExplosionPoint Clone()
		{
			return new CCultivationExplosionPoint(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationExplosionPoint)(this)).Equals((CCultivationExplosionPoint)(other as CCultivationExplosionPoint));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationExplosionPoint other)
		{
			int num = ((other == null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((other != this) ? 11 : 6);
					break;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((((CCultivationExplosionPoint)(this)).StoryID != ((CCultivationExplosionPoint)(other)).StoryID) ? 5 : 3);
					break;
				case 6:
					return (byte)(1) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((CCultivationExplosionPoint)(this)).ExplosionPointID == ((CCultivationExplosionPoint)(other)).ExplosionPointID) ? 10 : 8);
					break;
				case 1:
					num = ((((CCultivationExplosionPoint)(this)).Unlocked == ((CCultivationExplosionPoint)(other)).Unlocked) ? 0 : 9);
					break;
				default:
					return (byte)(0) != 0;
				case 10:
					num = ((((CCultivationExplosionPoint)(this)).Round != ((CCultivationExplosionPoint)(other)).Round) ? 7 : 1);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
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
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CCultivationExplosionPoint)(this)).StoryID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00db;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					if (((CCultivationExplosionPoint)(this)).Round != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0109;
				case 5:
					num2 ^= ((CCultivationExplosionPoint)(this)).ExplosionPointID.GetHashCode();
					goto IL_0135;
				case 0:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					num2 ^= ((CCultivationExplosionPoint)(this)).StoryID.GetHashCode();
					goto IL_00db;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CCultivationExplosionPoint)(this)).Round.GetHashCode()));
					goto IL_0109;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CCultivationExplosionPoint)(this)).Unlocked.GetHashCode()));
					goto IL_00fe;
				case 4:
					if (((CCultivationExplosionPoint)(this)).Unlocked != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00fe;
				case 7:
					{
						if (((CCultivationExplosionPoint)(this)).ExplosionPointID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0135;
					}
					IL_0109:
					num = 4;
					continue;
					IL_00fe:
					num = 0;
					continue;
					IL_0135:
					num = 9;
					continue;
					IL_00db:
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
						goto __obf_state_931_default;
			__obf_state_931_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationExplosionPoint)(this)).Round));
				goto IL_00fe;
			__obf_state_931_1:
				if (((CCultivationExplosionPoint)(this)).Unlocked != 0)
				{
					goto __obf_state_931_6;
				}
				goto IL_00f3;
			__obf_state_931_7:
				if (((CCultivationExplosionPoint)(this)).ExplosionPointID != 0)
				{
					goto __obf_state_931_3;
				}
				goto IL_013c;
			__obf_state_931_8:
				if (((CCultivationExplosionPoint)(this)).Round != 0)
				{
					goto __obf_state_931_4;
				}
				goto IL_00fe;
			__obf_state_931_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationExplosionPoint)(this)).Unlocked));
				goto IL_00f3;
			__obf_state_931_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_931_default:
				if (((CCultivationExplosionPoint)(this)).StoryID != 0)
				{
					goto __obf_state_931_5;
				}
				goto IL_011f;
			__obf_state_931_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationExplosionPoint)(this)).StoryID));
				goto IL_011f;
			__obf_state_931_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationExplosionPoint)(this)).ExplosionPointID));
				goto IL_013c;
			__obf_state_931_9:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_931_0;
					}
					return;
				}
			IL_00fe:
				goto __obf_state_931_1;
			IL_011f:
				goto __obf_state_931_7;
			IL_00f3:
				goto __obf_state_931_9;
			IL_013c:
				goto __obf_state_931_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationExplosionPoint)(this)).Round));
					goto IL_0140;
				case 7:
					if (((CCultivationExplosionPoint)(this)).Unlocked != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 1:
					if (((CCultivationExplosionPoint)(this)).Round != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0140;
				case 4:
					if (((CCultivationExplosionPoint)(this)).ExplosionPointID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0041;
				case 3:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationExplosionPoint)(this)).ExplosionPointID))));
					goto IL_0041;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationExplosionPoint)(this)).StoryID))))));
					goto IL_00ce;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationExplosionPoint)(this)).Unlocked));
					goto IL_0082;
				default:
					{
						num2 = 0;
						if (((CCultivationExplosionPoint)(this)).StoryID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_00ce;
					}
					IL_0082:
					num = 8;
					continue;
					IL_00ce:
					num = 4;
					continue;
					IL_0041:
					num = 1;
					continue;
					IL_0140:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationExplosionPoint other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_932_default;
			__obf_state_932_1:
				if (((CCultivationExplosionPoint)(other)).Unlocked != 0)
				{
					goto __obf_state_932_0;
				}
				goto IL_003a;
			__obf_state_932_8:
				((CCultivationExplosionPoint)(this)).Round = (((CCultivationExplosionPoint)(other)).Round);
				goto IL_011b;
			__obf_state_932_5:
				((CCultivationExplosionPoint)(this)).StoryID = (((CCultivationExplosionPoint)(other)).StoryID);
				goto IL_0131;
			__obf_state_932_0:
				((CCultivationExplosionPoint)(this)).Unlocked = (((CCultivationExplosionPoint)(other)).Unlocked);
				goto IL_003a;
			__obf_state_932_2:
				if (((CCultivationExplosionPoint)(other)).Round != 0)
				{
					goto __obf_state_932_8;
				}
				goto IL_011b;
			__obf_state_932_7:
				((CCultivationExplosionPoint)(this)).ExplosionPointID = (((CCultivationExplosionPoint)(other)).ExplosionPointID);
				goto IL_004a;
			__obf_state_932_default:
				if (((CCultivationExplosionPoint)(other)).StoryID != 0)
				{
					goto __obf_state_932_5;
				}
				goto IL_0131;
			__obf_state_932_3:
				if (((CCultivationExplosionPoint)(other)).ExplosionPointID != 0)
				{
					goto __obf_state_932_7;
				}
				goto IL_004a;
			__obf_state_932_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_011b:
				goto __obf_state_932_1;
			IL_004a:
				goto __obf_state_932_2;
			IL_003a:
				goto __obf_state_932_4;
			IL_0131:
				goto __obf_state_932_3;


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
						((CCultivationExplosionPoint)(this)).Round = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((CCultivationExplosionPoint)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((CCultivationExplosionPoint)(this)).Unlocked = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					default:
						num = ((num2 > (uint)16) ? 8 : 7);
						continue;
					case 1:
						if (num2 != (uint)32)
						{
							goto IL_00ee;
						}
						num = 4;
						continue;
					case 8:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 0 : 1);
						continue;
					case 3:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_00ee;
					case 9:
						((CCultivationExplosionPoint)(this)).ExplosionPointID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 10;
								continue;
							}
							return;
						}
						IL_00ee:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}

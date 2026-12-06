using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class StageBattle : IMessage<StageBattle>, IMessage, IEquatable<StageBattle>, IDeepCloneable<StageBattle>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class Types
	{
		public sealed class SLGAddtionalEvent : IMessage<SLGAddtionalEvent>, IMessage, IEquatable<SLGAddtionalEvent>, IDeepCloneable<SLGAddtionalEvent>, IBufferMessage
		{
			public enum FieldOneofCase
			{
				None = 0,
				Enemy = 7
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class Types
			{
				public enum SLGAddtionalEventType
				{
					[OriginalName("None")]
					None,
					[OriginalName("RefreshMonster")]
					RefreshMonster,
					[OriginalName("RunIntoMonster")]
					RunIntoMonster
				}
			}

			private static readonly MessageParser<SLGAddtionalEvent> _parser = new MessageParser<SLGAddtionalEvent>(() => new SLGAddtionalEvent());

			private UnknownFieldSet _unknownFields;

			public const int PriorityFieldNumber = 1;

			private int priority_;

			public const int TriggerStageSideFieldNumber = 2;

			private uint triggerStageSide_;

			public const int TriggerRoundFieldNumber = 3;

			private uint triggerRound_;

			public const int TriggerCountLimitFieldNumber = 4;

			private uint triggerCountLimit_;

			public const int TriggerCheckTimeFieldNumber = 5;

			private uint triggerCheckTime_;

			public const int EventTypeFieldNumber = 6;

			private Types.SLGAddtionalEventType eventType_;

			public const int EnemyFieldNumber = 7;

			public const int SlgRefreshIdFieldNumber = 8;

			private uint slgRefreshId_;

			private object field_;

			private FieldOneofCase fieldCase_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<SLGAddtionalEvent> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => StageBattle.Descriptor.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Priority
			{
				get
				{
					return priority_;
				}
				set
				{
					priority_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint TriggerStageSide
			{
				get
				{
					return triggerStageSide_;
				}
				set
				{
					triggerStageSide_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint TriggerRound
			{
				get
				{
					return triggerRound_;
				}
				set
				{
					triggerRound_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint TriggerCountLimit
			{
				get
				{
					return triggerCountLimit_;
				}
				set
				{
					triggerCountLimit_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint TriggerCheckTime
			{
				get
				{
					return triggerCheckTime_;
				}
				set
				{
					triggerCheckTime_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.SLGAddtionalEventType EventType
			{
				get
				{
					return eventType_;
				}
				set
				{
					eventType_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HFMDMMDOOMO Enemy
			{
				get
				{
					if (fieldCase_ != FieldOneofCase.Enemy)
					{
						return null;
					}
					return (HFMDMMDOOMO)field_;
				}
				set
				{
					field_ = value;
					fieldCase_ = ((value != null) ? FieldOneofCase.Enemy : FieldOneofCase.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint SlgRefreshId
			{
				get
				{
					return slgRefreshId_;
				}
				set
				{
					slgRefreshId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FieldOneofCase FieldCase => fieldCase_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public SLGAddtionalEvent()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SLGAddtionalEvent(SLGAddtionalEvent other)
				: this()
			{
				priority_ = other.priority_;
				triggerStageSide_ = other.triggerStageSide_;
				triggerRound_ = other.triggerRound_;
				triggerCountLimit_ = other.triggerCountLimit_;
				triggerCheckTime_ = other.triggerCheckTime_;
				eventType_ = other.eventType_;
				slgRefreshId_ = other.slgRefreshId_;
				FieldOneofCase fieldCase = other.FieldCase;
				if (fieldCase == FieldOneofCase.Enemy)
				{
					Enemy = other.Enemy.Clone();
				}
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public SLGAddtionalEvent Clone()
			{
				return new SLGAddtionalEvent(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void ClearField()
			{
				fieldCase_ = FieldOneofCase.None;
				field_ = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as SLGAddtionalEvent);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(SLGAddtionalEvent other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Priority != other.Priority)
				{
					return false;
				}
				if (TriggerStageSide != other.TriggerStageSide)
				{
					return false;
				}
				if (TriggerRound != other.TriggerRound)
				{
					return false;
				}
				if (TriggerCountLimit != other.TriggerCountLimit)
				{
					return false;
				}
				if (TriggerCheckTime != other.TriggerCheckTime)
				{
					return false;
				}
				if (EventType != other.EventType)
				{
					return false;
				}
				if (!object.Equals(Enemy, other.Enemy))
				{
					return false;
				}
				if (SlgRefreshId != other.SlgRefreshId)
				{
					return false;
				}
				if (FieldCase != other.FieldCase)
				{
					return false;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (Priority != 0)
				{
					num ^= Priority.GetHashCode();
				}
				if (TriggerStageSide != 0)
				{
					num ^= TriggerStageSide.GetHashCode();
				}
				if (TriggerRound != 0)
				{
					num ^= TriggerRound.GetHashCode();
				}
				if (TriggerCountLimit != 0)
				{
					num ^= TriggerCountLimit.GetHashCode();
				}
				if (TriggerCheckTime != 0)
				{
					num ^= TriggerCheckTime.GetHashCode();
				}
				if (EventType != Types.SLGAddtionalEventType.None)
				{
					num ^= EventType.GetHashCode();
				}
				if (fieldCase_ == FieldOneofCase.Enemy)
				{
					num ^= Enemy.GetHashCode();
				}
				if (SlgRefreshId != 0)
				{
					num ^= SlgRefreshId.GetHashCode();
				}
				num ^= (int)fieldCase_;
				if (_unknownFields != null)
				{
					num ^= _unknownFields.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (Priority != 0)
				{
					output.WriteRawTag(8);
					output.WriteInt32(Priority);
				}
				if (TriggerStageSide != 0)
				{
					output.WriteRawTag(16);
					output.WriteUInt32(TriggerStageSide);
				}
				if (TriggerRound != 0)
				{
					output.WriteRawTag(24);
					output.WriteUInt32(TriggerRound);
				}
				if (TriggerCountLimit != 0)
				{
					output.WriteRawTag(32);
					output.WriteUInt32(TriggerCountLimit);
				}
				if (TriggerCheckTime != 0)
				{
					output.WriteRawTag(40);
					output.WriteUInt32(TriggerCheckTime);
				}
				if (EventType != Types.SLGAddtionalEventType.None)
				{
					output.WriteRawTag(48);
					output.WriteEnum((int)EventType);
				}
				if (fieldCase_ == FieldOneofCase.Enemy)
				{
					output.WriteRawTag(58);
					output.WriteMessage(Enemy);
				}
				if (SlgRefreshId != 0)
				{
					output.WriteRawTag(64);
					output.WriteUInt32(SlgRefreshId);
				}
				if (_unknownFields != null)
				{
					_unknownFields.WriteTo(ref output);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (Priority != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
				}
				if (TriggerStageSide != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(TriggerStageSide);
				}
				if (TriggerRound != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(TriggerRound);
				}
				if (TriggerCountLimit != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(TriggerCountLimit);
				}
				if (TriggerCheckTime != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(TriggerCheckTime);
				}
				if (EventType != Types.SLGAddtionalEventType.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
				}
				if (fieldCase_ == FieldOneofCase.Enemy)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(Enemy);
				}
				if (SlgRefreshId != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(SlgRefreshId);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(SLGAddtionalEvent other)
			{
				if (other == null)
				{
					return;
				}
				if (other.Priority != 0)
				{
					Priority = other.Priority;
				}
				if (other.TriggerStageSide != 0)
				{
					TriggerStageSide = other.TriggerStageSide;
				}
				if (other.TriggerRound != 0)
				{
					TriggerRound = other.TriggerRound;
				}
				if (other.TriggerCountLimit != 0)
				{
					TriggerCountLimit = other.TriggerCountLimit;
				}
				if (other.TriggerCheckTime != 0)
				{
					TriggerCheckTime = other.TriggerCheckTime;
				}
				if (other.EventType != Types.SLGAddtionalEventType.None)
				{
					EventType = other.EventType;
				}
				if (other.SlgRefreshId != 0)
				{
					SlgRefreshId = other.SlgRefreshId;
				}
				FieldOneofCase fieldCase = other.FieldCase;
				if (fieldCase == FieldOneofCase.Enemy)
				{
					if (Enemy == null)
					{
						Enemy = new HFMDMMDOOMO();
					}
					Enemy.MergeFrom(other.Enemy);
				}
				_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream input)
			{
				input.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
				uint num;
				while ((num = input.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						Priority = input.ReadInt32();
						break;
					case 16u:
						TriggerStageSide = input.ReadUInt32();
						break;
					case 24u:
						TriggerRound = input.ReadUInt32();
						break;
					case 32u:
						TriggerCountLimit = input.ReadUInt32();
						break;
					case 40u:
						TriggerCheckTime = input.ReadUInt32();
						break;
					case 48u:
						EventType = (Types.SLGAddtionalEventType)input.ReadEnum();
						break;
					case 58u:
					{
						HFMDMMDOOMO hFMDMMDOOMO = new HFMDMMDOOMO();
						if (fieldCase_ == FieldOneofCase.Enemy)
						{
							hFMDMMDOOMO.MergeFrom(Enemy);
						}
						input.ReadMessage(hFMDMMDOOMO);
						Enemy = hFMDMMDOOMO;
						break;
					}
					case 64u:
						SlgRefreshId = input.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class ViceBattleInfo : IMessage<ViceBattleInfo>, IMessage, IEquatable<ViceBattleInfo>, IDeepCloneable<ViceBattleInfo>, IBufferMessage
		{
			private static readonly MessageParser<ViceBattleInfo> _parser = new MessageParser<ViceBattleInfo>(() => new ViceBattleInfo());

			private UnknownFieldSet _unknownFields;

			public const int BattleLevelFieldNumber = 1;

			private uint battleLevel_;

			public const int PropertyValueFieldNumber = 2;

			private static readonly MapField<int, int>.Codec _map_propertyValue_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

			private readonly MapField<int, int> propertyValue_ = new MapField<int, int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ViceBattleInfo> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => StageBattle.Descriptor.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BattleLevel
			{
				get
				{
					return battleLevel_;
				}
				set
				{
					battleLevel_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<int, int> PropertyValue => propertyValue_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ViceBattleInfo()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ViceBattleInfo(ViceBattleInfo other)
				: this()
			{
				battleLevel_ = other.battleLevel_;
				propertyValue_ = other.propertyValue_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ViceBattleInfo Clone()
			{
				return new ViceBattleInfo(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as ViceBattleInfo);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(ViceBattleInfo other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (BattleLevel != other.BattleLevel)
				{
					return false;
				}
				if (!PropertyValue.Equals(other.PropertyValue))
				{
					return false;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BattleLevel != 0)
				{
					num ^= BattleLevel.GetHashCode();
				}
				num ^= PropertyValue.GetHashCode();
				if (_unknownFields != null)
				{
					num ^= _unknownFields.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (BattleLevel != 0)
				{
					output.WriteRawTag(8);
					output.WriteUInt32(BattleLevel);
				}
				propertyValue_.WriteTo(ref output, _map_propertyValue_codec);
				if (_unknownFields != null)
				{
					_unknownFields.WriteTo(ref output);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BattleLevel != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BattleLevel);
				}
				num += propertyValue_.CalculateSize(_map_propertyValue_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ViceBattleInfo other)
			{
				if (other != null)
				{
					if (other.BattleLevel != 0)
					{
						BattleLevel = other.BattleLevel;
					}
					propertyValue_.Add(other.propertyValue_);
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream input)
			{
				input.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
				uint num;
				while ((num = input.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						BattleLevel = input.ReadUInt32();
						break;
					case 18u:
						propertyValue_.AddEntriesFrom(ref input, _map_propertyValue_codec);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<StageBattle> _parser = new MessageParser<StageBattle>(() => new StageBattle());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private long id_;

	public const int StcStageIdFieldNumber = 2;

	private uint stcStageId_;

	public const int StageClassFieldNumber = 3;

	private INMIOHIAHLM stageClass_;

	public const int RandomSeedFieldNumber = 4;

	private long randomSeed_;

	public const int BattleLevelFieldNumber = 5;

	private uint battleLevel_;

	public const int SideFieldNumber = 7;

	private DFPALOMGKIL side_;

	public const int UserSidesFieldNumber = 8;

	private static readonly MapField<ulong, DFPALOMGKIL>.Codec _map_userSides_codec = new MapField<ulong, DFPALOMGKIL>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForEnum<DFPALOMGKIL>(16u, (DFPALOMGKIL x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, (int x) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}, DFPALOMGKIL.Player0), 66u);

	private readonly MapField<ulong, DFPALOMGKIL> userSides_ = new MapField<ulong, DFPALOMGKIL>();

	public const int BattleEnchantmentsFieldNumber = 6;

	private static readonly FieldCodec<uint> _repeated_battleEnchantments_codec = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> battleEnchantments_ = new RepeatedField<uint>();

	public const int CampsFieldNumber = 9;

	private static readonly FieldCodec<FCLLMKKDFJD> _repeated_camps_codec = FieldCodec.ForMessage(74u, FCLLMKKDFJD.IDHIIDONIOL);

	private readonly RepeatedField<FCLLMKKDFJD> camps_ = new RepeatedField<FCLLMKKDFJD>();

	public const int ResultFieldNumber = 10;

	private EGAHAJMOIEO result_;

	public const int AutoFieldNumber = 11;

	private bool auto_;

	public const int EventsFieldNumber = 12;

	private static readonly FieldCodec<Types.SLGAddtionalEvent> _repeated_events_codec = FieldCodec.ForMessage(98u, Types.SLGAddtionalEvent.Parser);

	private readonly RepeatedField<Types.SLGAddtionalEvent> events_ = new RepeatedField<Types.SLGAddtionalEvent>();

	public const int MonsterOffensiveFieldNumber = 13;

	private bool monsterOffensive_;

	public const int ExtraSlgUndoTimesFieldNumber = 14;

	private uint extraSlgUndoTimes_;

	public const int DzPropertyValueFieldNumber = 15;

	private static readonly MapField<uint, uint>.Codec _map_dzPropertyValue_codec = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 122u);

	private readonly MapField<uint, uint> dzPropertyValue_ = new MapField<uint, uint>();

	public const int PredeploymentComplatedFieldNumber = 16;

	private bool predeploymentComplated_;

	public const int LeaderIdFieldNumber = 17;

	private uint leaderId_;

	public const int BattleTypeFieldNumber = 18;

	private MEJLCHINNMA battleType_;

	public const int WeaponWeakFieldNumber = 19;

	private static readonly FieldCodec<uint> _repeated_weaponWeak_codec = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> weaponWeak_ = new RepeatedField<uint>();

	public const int ElementWeakFieldNumber = 20;

	private static readonly FieldCodec<uint> _repeated_elementWeak_codec = FieldCodec.ForUInt32(162u);

	private readonly RepeatedField<uint> elementWeak_ = new RepeatedField<uint>();

	public const int FormationIdFieldNumber = 21;

	private uint formationId_;

	public const int NeedSyncFormationFieldNumber = 22;

	private bool needSyncFormation_;

	public const int SpBuffChoosenFieldNumber = 23;

	private static readonly FieldCodec<uint> _repeated_spBuffChoosen_codec = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> spBuffChoosen_ = new RepeatedField<uint>();

	public const int IsPassFieldNumber = 24;

	private bool isPass_;

	public const int KilledChestMonsterFieldNumber = 25;

	private bool killedChestMonster_;

	public const int ViceBattleInfoFieldNumber = 26;

	private Types.ViceBattleInfo viceBattleInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StageBattle> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StcStageId
	{
		get
		{
			return stcStageId_;
		}
		set
		{
			stcStageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INMIOHIAHLM StageClass
	{
		get
		{
			return stageClass_;
		}
		set
		{
			stageClass_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long RandomSeed
	{
		get
		{
			return randomSeed_;
		}
		set
		{
			randomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BattleLevel
	{
		get
		{
			return battleLevel_;
		}
		set
		{
			battleLevel_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFPALOMGKIL Side
	{
		get
		{
			return side_;
		}
		set
		{
			side_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, DFPALOMGKIL> UserSides => userSides_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> BattleEnchantments => battleEnchantments_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCLLMKKDFJD> Camps => camps_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGAHAJMOIEO Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Auto
	{
		get
		{
			return auto_;
		}
		set
		{
			auto_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<Types.SLGAddtionalEvent> Events => events_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool MonsterOffensive
	{
		get
		{
			return monsterOffensive_;
		}
		set
		{
			monsterOffensive_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ExtraSlgUndoTimes
	{
		get
		{
			return extraSlgUndoTimes_;
		}
		set
		{
			extraSlgUndoTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DzPropertyValue => dzPropertyValue_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PredeploymentComplated
	{
		get
		{
			return predeploymentComplated_;
		}
		set
		{
			predeploymentComplated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LeaderId
	{
		get
		{
			return leaderId_;
		}
		set
		{
			leaderId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MEJLCHINNMA BattleType
	{
		get
		{
			return battleType_;
		}
		set
		{
			battleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> WeaponWeak => weaponWeak_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ElementWeak => elementWeak_;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FormationId
	{
		get
		{
			return formationId_;
		}
		set
		{
			formationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedSyncFormation
	{
		get
		{
			return needSyncFormation_;
		}
		set
		{
			needSyncFormation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> SpBuffChoosen => spBuffChoosen_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPass
	{
		get
		{
			return isPass_;
		}
		set
		{
			isPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KilledChestMonster
	{
		get
		{
			return killedChestMonster_;
		}
		set
		{
			killedChestMonster_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.ViceBattleInfo ViceBattleInfo
	{
		get
		{
			return viceBattleInfo_;
		}
		set
		{
			viceBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageBattle()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public StageBattle(StageBattle other)
		: this()
	{
		id_ = other.id_;
		stcStageId_ = other.stcStageId_;
		stageClass_ = other.stageClass_;
		randomSeed_ = other.randomSeed_;
		battleLevel_ = other.battleLevel_;
		side_ = other.side_;
		userSides_ = other.userSides_.Clone();
		battleEnchantments_ = other.battleEnchantments_.Clone();
		camps_ = other.camps_.Clone();
		result_ = other.result_;
		auto_ = other.auto_;
		events_ = other.events_.Clone();
		monsterOffensive_ = other.monsterOffensive_;
		extraSlgUndoTimes_ = other.extraSlgUndoTimes_;
		dzPropertyValue_ = other.dzPropertyValue_.Clone();
		predeploymentComplated_ = other.predeploymentComplated_;
		leaderId_ = other.leaderId_;
		battleType_ = other.battleType_;
		weaponWeak_ = other.weaponWeak_.Clone();
		elementWeak_ = other.elementWeak_.Clone();
		formationId_ = other.formationId_;
		needSyncFormation_ = other.needSyncFormation_;
		spBuffChoosen_ = other.spBuffChoosen_.Clone();
		isPass_ = other.isPass_;
		killedChestMonster_ = other.killedChestMonster_;
		viceBattleInfo_ = ((other.viceBattleInfo_ != null) ? other.viceBattleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StageBattle Clone()
	{
		return new StageBattle(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as StageBattle);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(StageBattle other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (StcStageId != other.StcStageId)
		{
			return false;
		}
		if (StageClass != other.StageClass)
		{
			return false;
		}
		if (RandomSeed != other.RandomSeed)
		{
			return false;
		}
		if (BattleLevel != other.BattleLevel)
		{
			return false;
		}
		if (Side != other.Side)
		{
			return false;
		}
		if (!UserSides.Equals(other.UserSides))
		{
			return false;
		}
		if (!battleEnchantments_.Equals(other.battleEnchantments_))
		{
			return false;
		}
		if (!camps_.Equals(other.camps_))
		{
			return false;
		}
		if (Result != other.Result)
		{
			return false;
		}
		if (Auto != other.Auto)
		{
			return false;
		}
		if (!events_.Equals(other.events_))
		{
			return false;
		}
		if (MonsterOffensive != other.MonsterOffensive)
		{
			return false;
		}
		if (ExtraSlgUndoTimes != other.ExtraSlgUndoTimes)
		{
			return false;
		}
		if (!DzPropertyValue.Equals(other.DzPropertyValue))
		{
			return false;
		}
		if (PredeploymentComplated != other.PredeploymentComplated)
		{
			return false;
		}
		if (LeaderId != other.LeaderId)
		{
			return false;
		}
		if (BattleType != other.BattleType)
		{
			return false;
		}
		if (!weaponWeak_.Equals(other.weaponWeak_))
		{
			return false;
		}
		if (!elementWeak_.Equals(other.elementWeak_))
		{
			return false;
		}
		if (FormationId != other.FormationId)
		{
			return false;
		}
		if (NeedSyncFormation != other.NeedSyncFormation)
		{
			return false;
		}
		if (!spBuffChoosen_.Equals(other.spBuffChoosen_))
		{
			return false;
		}
		if (IsPass != other.IsPass)
		{
			return false;
		}
		if (KilledChestMonster != other.KilledChestMonster)
		{
			return false;
		}
		if (!object.Equals(ViceBattleInfo, other.ViceBattleInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (StcStageId != 0)
		{
			num ^= StcStageId.GetHashCode();
		}
		if (StageClass != INMIOHIAHLM.Pve)
		{
			num ^= StageClass.GetHashCode();
		}
		if (RandomSeed != 0L)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (BattleLevel != 0)
		{
			num ^= BattleLevel.GetHashCode();
		}
		if (Side != DFPALOMGKIL.Player0)
		{
			num ^= Side.GetHashCode();
		}
		num ^= UserSides.GetHashCode();
		num ^= battleEnchantments_.GetHashCode();
		num ^= camps_.GetHashCode();
		if (Result != EGAHAJMOIEO.None)
		{
			num ^= Result.GetHashCode();
		}
		if (Auto)
		{
			num ^= Auto.GetHashCode();
		}
		num ^= events_.GetHashCode();
		if (MonsterOffensive)
		{
			num ^= MonsterOffensive.GetHashCode();
		}
		if (ExtraSlgUndoTimes != 0)
		{
			num ^= ExtraSlgUndoTimes.GetHashCode();
		}
		num ^= DzPropertyValue.GetHashCode();
		if (PredeploymentComplated)
		{
			num ^= PredeploymentComplated.GetHashCode();
		}
		if (LeaderId != 0)
		{
			num ^= LeaderId.GetHashCode();
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			num ^= BattleType.GetHashCode();
		}
		num ^= weaponWeak_.GetHashCode();
		num ^= elementWeak_.GetHashCode();
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
		}
		if (NeedSyncFormation)
		{
			num ^= NeedSyncFormation.GetHashCode();
		}
		num ^= spBuffChoosen_.GetHashCode();
		if (IsPass)
		{
			num ^= IsPass.GetHashCode();
		}
		if (KilledChestMonster)
		{
			num ^= KilledChestMonster.GetHashCode();
		}
		if (viceBattleInfo_ != null)
		{
			num ^= ViceBattleInfo.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Id != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(Id);
		}
		if (StcStageId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(StcStageId);
		}
		if (StageClass != INMIOHIAHLM.Pve)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)StageClass);
		}
		if (RandomSeed != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(RandomSeed);
		}
		if (BattleLevel != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(BattleLevel);
		}
		battleEnchantments_.WriteTo(ref output, _repeated_battleEnchantments_codec);
		if (Side != DFPALOMGKIL.Player0)
		{
			output.WriteRawTag(56);
			output.WriteEnum((int)Side);
		}
		userSides_.WriteTo(ref output, _map_userSides_codec);
		camps_.WriteTo(ref output, _repeated_camps_codec);
		if (Result != EGAHAJMOIEO.None)
		{
			output.WriteRawTag(80);
			output.WriteEnum((int)Result);
		}
		if (Auto)
		{
			output.WriteRawTag(88);
			output.WriteBool(Auto);
		}
		events_.WriteTo(ref output, _repeated_events_codec);
		if (MonsterOffensive)
		{
			output.WriteRawTag(104);
			output.WriteBool(MonsterOffensive);
		}
		if (ExtraSlgUndoTimes != 0)
		{
			output.WriteRawTag(112);
			output.WriteUInt32(ExtraSlgUndoTimes);
		}
		dzPropertyValue_.WriteTo(ref output, _map_dzPropertyValue_codec);
		if (PredeploymentComplated)
		{
			output.WriteRawTag(128, 1);
			output.WriteBool(PredeploymentComplated);
		}
		if (LeaderId != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt32(LeaderId);
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			output.WriteRawTag(144, 1);
			output.WriteEnum((int)BattleType);
		}
		weaponWeak_.WriteTo(ref output, _repeated_weaponWeak_codec);
		elementWeak_.WriteTo(ref output, _repeated_elementWeak_codec);
		if (FormationId != 0)
		{
			output.WriteRawTag(168, 1);
			output.WriteUInt32(FormationId);
		}
		if (NeedSyncFormation)
		{
			output.WriteRawTag(176, 1);
			output.WriteBool(NeedSyncFormation);
		}
		spBuffChoosen_.WriteTo(ref output, _repeated_spBuffChoosen_codec);
		if (IsPass)
		{
			output.WriteRawTag(192, 1);
			output.WriteBool(IsPass);
		}
		if (KilledChestMonster)
		{
			output.WriteRawTag(200, 1);
			output.WriteBool(KilledChestMonster);
		}
		if (viceBattleInfo_ != null)
		{
			output.WriteRawTag(210, 1);
			output.WriteMessage(ViceBattleInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (StcStageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(StcStageId);
		}
		if (StageClass != INMIOHIAHLM.Pve)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)StageClass);
		}
		if (RandomSeed != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RandomSeed);
		}
		if (BattleLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BattleLevel);
		}
		if (Side != DFPALOMGKIL.Player0)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Side);
		}
		num += userSides_.CalculateSize(_map_userSides_codec);
		num += battleEnchantments_.CalculateSize(_repeated_battleEnchantments_codec);
		num += camps_.CalculateSize(_repeated_camps_codec);
		if (Result != EGAHAJMOIEO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Result);
		}
		if (Auto)
		{
			num += 2;
		}
		num += events_.CalculateSize(_repeated_events_codec);
		if (MonsterOffensive)
		{
			num += 2;
		}
		if (ExtraSlgUndoTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ExtraSlgUndoTimes);
		}
		num += dzPropertyValue_.CalculateSize(_map_dzPropertyValue_codec);
		if (PredeploymentComplated)
		{
			num += 3;
		}
		if (LeaderId != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LeaderId);
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BattleType);
		}
		num += weaponWeak_.CalculateSize(_repeated_weaponWeak_codec);
		num += elementWeak_.CalculateSize(_repeated_elementWeak_codec);
		if (FormationId != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FormationId);
		}
		if (NeedSyncFormation)
		{
			num += 3;
		}
		num += spBuffChoosen_.CalculateSize(_repeated_spBuffChoosen_codec);
		if (IsPass)
		{
			num += 3;
		}
		if (KilledChestMonster)
		{
			num += 3;
		}
		if (viceBattleInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ViceBattleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(StageBattle other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.StcStageId != 0)
		{
			StcStageId = other.StcStageId;
		}
		if (other.StageClass != INMIOHIAHLM.Pve)
		{
			StageClass = other.StageClass;
		}
		if (other.RandomSeed != 0L)
		{
			RandomSeed = other.RandomSeed;
		}
		if (other.BattleLevel != 0)
		{
			BattleLevel = other.BattleLevel;
		}
		if (other.Side != DFPALOMGKIL.Player0)
		{
			Side = other.Side;
		}
		userSides_.Add(other.userSides_);
		battleEnchantments_.Add(other.battleEnchantments_);
		camps_.Add(other.camps_);
		if (other.Result != EGAHAJMOIEO.None)
		{
			Result = other.Result;
		}
		if (other.Auto)
		{
			Auto = other.Auto;
		}
		events_.Add(other.events_);
		if (other.MonsterOffensive)
		{
			MonsterOffensive = other.MonsterOffensive;
		}
		if (other.ExtraSlgUndoTimes != 0)
		{
			ExtraSlgUndoTimes = other.ExtraSlgUndoTimes;
		}
		dzPropertyValue_.Add(other.dzPropertyValue_);
		if (other.PredeploymentComplated)
		{
			PredeploymentComplated = other.PredeploymentComplated;
		}
		if (other.LeaderId != 0)
		{
			LeaderId = other.LeaderId;
		}
		if (other.BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			BattleType = other.BattleType;
		}
		weaponWeak_.Add(other.weaponWeak_);
		elementWeak_.Add(other.elementWeak_);
		if (other.FormationId != 0)
		{
			FormationId = other.FormationId;
		}
		if (other.NeedSyncFormation)
		{
			NeedSyncFormation = other.NeedSyncFormation;
		}
		spBuffChoosen_.Add(other.spBuffChoosen_);
		if (other.IsPass)
		{
			IsPass = other.IsPass;
		}
		if (other.KilledChestMonster)
		{
			KilledChestMonster = other.KilledChestMonster;
		}
		if (other.viceBattleInfo_ != null)
		{
			if (viceBattleInfo_ == null)
			{
				ViceBattleInfo = new Types.ViceBattleInfo();
			}
			ViceBattleInfo.MergeFrom(other.ViceBattleInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Id = input.ReadInt64();
				break;
			case 16u:
				StcStageId = input.ReadUInt32();
				break;
			case 24u:
				StageClass = (INMIOHIAHLM)input.ReadEnum();
				break;
			case 32u:
				RandomSeed = input.ReadInt64();
				break;
			case 40u:
				BattleLevel = input.ReadUInt32();
				break;
			case 48u:
			case 50u:
				battleEnchantments_.AddEntriesFrom(ref input, _repeated_battleEnchantments_codec);
				break;
			case 56u:
				Side = (DFPALOMGKIL)input.ReadEnum();
				break;
			case 66u:
				userSides_.AddEntriesFrom(ref input, _map_userSides_codec);
				break;
			case 74u:
				camps_.AddEntriesFrom(ref input, _repeated_camps_codec);
				break;
			case 80u:
				Result = (EGAHAJMOIEO)input.ReadEnum();
				break;
			case 88u:
				Auto = input.ReadBool();
				break;
			case 98u:
				events_.AddEntriesFrom(ref input, _repeated_events_codec);
				break;
			case 104u:
				MonsterOffensive = input.ReadBool();
				break;
			case 112u:
				ExtraSlgUndoTimes = input.ReadUInt32();
				break;
			case 122u:
				dzPropertyValue_.AddEntriesFrom(ref input, _map_dzPropertyValue_codec);
				break;
			case 128u:
				PredeploymentComplated = input.ReadBool();
				break;
			case 136u:
				LeaderId = input.ReadUInt32();
				break;
			case 144u:
				BattleType = (MEJLCHINNMA)input.ReadEnum();
				break;
			case 152u:
			case 154u:
				weaponWeak_.AddEntriesFrom(ref input, _repeated_weaponWeak_codec);
				break;
			case 160u:
			case 162u:
				elementWeak_.AddEntriesFrom(ref input, _repeated_elementWeak_codec);
				break;
			case 168u:
				FormationId = input.ReadUInt32();
				break;
			case 176u:
				NeedSyncFormation = input.ReadBool();
				break;
			case 184u:
			case 186u:
				spBuffChoosen_.AddEntriesFrom(ref input, _repeated_spBuffChoosen_codec);
				break;
			case 192u:
				IsPass = input.ReadBool();
				break;
			case 200u:
				KilledChestMonster = input.ReadBool();
				break;
			case 210u:
				if (viceBattleInfo_ == null)
				{
					ViceBattleInfo = new Types.ViceBattleInfo();
				}
				input.ReadMessage(ViceBattleInfo);
				break;
			}
		}
	}
}

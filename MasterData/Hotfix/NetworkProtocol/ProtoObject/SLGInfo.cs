using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;

namespace ProtoObject;

public sealed class SLGInfo : IMessage<SLGInfo>, IMessage, IEquatable<SLGInfo>, IDeepCloneable<SLGInfo>, IBufferMessage
{
	public enum DefendOneofCase
	{
		None = 0,
		Monster = 6,
		DefendUser = 7
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		public enum Status
		{
			[OriginalName("None")]
			None,
			[OriginalName("Running")]
			Running,
			[OriginalName("Finish")]
			Finish
		}

		public sealed class Prepare : IMessage<Prepare>, IMessage, IEquatable<Prepare>, IDeepCloneable<Prepare>, IBufferMessage
		{
			private static readonly MessageParser<Prepare> _parser = new MessageParser<Prepare>(() => new Prepare());

			private UnknownFieldSet _unknownFields;

			public const int UidFieldNumber = 1;

			private ulong uid_;

			public const int SideFieldNumber = 2;

			private DFPALOMGKIL side_;

			public const int BirthFieldNumber = 4;

			private static readonly FieldCodec<KCCPANJEOFE> _repeated_birth_codec = FieldCodec.ForMessage(34u, KCCPANJEOFE.IDHIIDONIOL);

			private readonly RepeatedField<KCCPANJEOFE> birth_ = new RepeatedField<KCCPANJEOFE>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<Prepare> Parser => _parser;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => SLGInfo.Descriptor.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong Uid
			{
				get
				{
					return uid_;
				}
				set
				{
					uid_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<KCCPANJEOFE> Birth => birth_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Prepare()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Prepare(Prepare other)
				: this()
			{
				uid_ = other.uid_;
				side_ = other.side_;
				birth_ = other.birth_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Prepare Clone()
			{
				return new Prepare(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Prepare);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(Prepare other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Uid != other.Uid)
				{
					return false;
				}
				if (Side != other.Side)
				{
					return false;
				}
				if (!birth_.Equals(other.birth_))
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
				if (Uid != 0L)
				{
					num ^= Uid.GetHashCode();
				}
				if (Side != DFPALOMGKIL.Player0)
				{
					num ^= Side.GetHashCode();
				}
				num ^= birth_.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (Uid != 0L)
				{
					output.WriteRawTag(8);
					output.WriteUInt64(Uid);
				}
				if (Side != DFPALOMGKIL.Player0)
				{
					output.WriteRawTag(16);
					output.WriteEnum((int)Side);
				}
				birth_.WriteTo(ref output, _repeated_birth_codec);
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
				if (Uid != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(Uid);
				}
				if (Side != DFPALOMGKIL.Player0)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)Side);
				}
				num += birth_.CalculateSize(_repeated_birth_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Prepare other)
			{
				if (other != null)
				{
					if (other.Uid != 0L)
					{
						Uid = other.Uid;
					}
					if (other.Side != DFPALOMGKIL.Player0)
					{
						Side = other.Side;
					}
					birth_.Add(other.birth_);
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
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
						Uid = input.ReadUInt64();
						break;
					case 16u:
						Side = (DFPALOMGKIL)input.ReadEnum();
						break;
					case 34u:
						birth_.AddEntriesFrom(ref input, _repeated_birth_codec);
						break;
					}
				}
			}
		}

		public sealed class MonsterInfo : IMessage<MonsterInfo>, IMessage, IEquatable<MonsterInfo>, IDeepCloneable<MonsterInfo>, IBufferMessage
		{
			private static readonly MessageParser<MonsterInfo> _parser = new MessageParser<MonsterInfo>(() => new MonsterInfo());

			private UnknownFieldSet _unknownFields;

			public const int MonsterIdFieldNumber = 1;

			private uint monsterId_;

			public const int EnemiesFieldNumber = 2;

			private static readonly FieldCodec<HFMDMMDOOMO> _repeated_enemies_codec = FieldCodec.ForMessage(18u, HFMDMMDOOMO.IDHIIDONIOL);

			private readonly RepeatedField<HFMDMMDOOMO> enemies_ = new RepeatedField<HFMDMMDOOMO>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MonsterInfo> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => SLGInfo.Descriptor.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MonsterId
			{
				get
				{
					return monsterId_;
				}
				set
				{
					monsterId_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<HFMDMMDOOMO> Enemies => enemies_;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MonsterInfo()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MonsterInfo(MonsterInfo other)
				: this()
			{
				monsterId_ = other.monsterId_;
				enemies_ = other.enemies_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MonsterInfo Clone()
			{
				return new MonsterInfo(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as MonsterInfo);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MonsterInfo other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (MonsterId != other.MonsterId)
				{
					return false;
				}
				if (!enemies_.Equals(other.enemies_))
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
				if (MonsterId != 0)
				{
					num ^= MonsterId.GetHashCode();
				}
				num ^= enemies_.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (MonsterId != 0)
				{
					output.WriteRawTag(8);
					output.WriteUInt32(MonsterId);
				}
				enemies_.WriteTo(ref output, _repeated_enemies_codec);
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
				if (MonsterId != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MonsterId);
				}
				num += enemies_.CalculateSize(_repeated_enemies_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MonsterInfo other)
			{
				if (other != null)
				{
					if (other.MonsterId != 0)
					{
						MonsterId = other.MonsterId;
					}
					enemies_.Add(other.enemies_);
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						MonsterId = input.ReadUInt32();
						break;
					case 18u:
						enemies_.AddEntriesFrom(ref input, _repeated_enemies_codec);
						break;
					}
				}
			}
		}

		public sealed class AttackDamage : IMessage<AttackDamage>, IMessage, IEquatable<AttackDamage>, IDeepCloneable<AttackDamage>, IBufferMessage
		{
			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static class Types
			{
				public enum DamageCharacter
				{
					[OriginalName("Monster")]
					Monster,
					[OriginalName("PlayerLeader")]
					PlayerLeader,
					[OriginalName("Car")]
					Car
				}
			}

			private static readonly MessageParser<AttackDamage> _parser = new MessageParser<AttackDamage>(() => new AttackDamage());

			private UnknownFieldSet _unknownFields;

			public const int CharacterFieldNumber = 1;

			private Types.DamageCharacter character_;

			public const int DamageFieldNumber = 2;

			private static readonly FieldCodec<HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG> _repeated_damage_codec = FieldCodec.ForMessage(18u, HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG.IDHIIDONIOL);

			private readonly RepeatedField<HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG> damage_ = new RepeatedField<HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AttackDamage> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => SLGInfo.Descriptor.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Types.DamageCharacter Character
			{
				get
				{
					return character_;
				}
				set
				{
					character_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<HFMDMMDOOMO.IFACELONOPO.AIMHJKLJOGG> Damage => damage_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AttackDamage()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AttackDamage(AttackDamage other)
				: this()
			{
				character_ = other.character_;
				damage_ = other.damage_.Clone();
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AttackDamage Clone()
			{
				return new AttackDamage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as AttackDamage);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AttackDamage other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Character != other.Character)
				{
					return false;
				}
				if (!damage_.Equals(other.damage_))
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
				if (Character != Types.DamageCharacter.Monster)
				{
					num ^= Character.GetHashCode();
				}
				num ^= damage_.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (Character != Types.DamageCharacter.Monster)
				{
					output.WriteRawTag(8);
					output.WriteEnum((int)Character);
				}
				damage_.WriteTo(ref output, _repeated_damage_codec);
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
				if (Character != Types.DamageCharacter.Monster)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)Character);
				}
				num += damage_.CalculateSize(_repeated_damage_codec);
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AttackDamage other)
			{
				if (other != null)
				{
					if (other.Character != Types.DamageCharacter.Monster)
					{
						Character = other.Character;
					}
					damage_.Add(other.damage_);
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
						Character = (Types.DamageCharacter)input.ReadEnum();
						break;
					case 18u:
						damage_.AddEntriesFrom(ref input, _repeated_damage_codec);
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<SLGInfo> _parser = new MessageParser<SLGInfo>(() => new SLGInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private uint id_;

	public const int PointFieldNumber = 2;

	private uint point_;

	public const int XFieldNumber = 3;

	private uint x_;

	public const int YFieldNumber = 4;

	private uint y_;

	public const int MapIndexFieldNumber = 9;

	private uint mapIndex_;

	public const int AttackUserFieldNumber = 5;

	private Types.Prepare attackUser_;

	public const int MonsterFieldNumber = 6;

	public const int DefendUserFieldNumber = 7;

	public const int StatusFieldNumber = 8;

	private Types.Status status_;

	public const int StartTimeFieldNumber = 10;

	private Timestamp startTime_;

	public const int MonsterOffensiveFieldNumber = 11;

	private bool monsterOffensive_;

	public const int StartParamsFieldNumber = 12;

	private FOLMHPNMKNO startParams_;

	public const int TransferFieldNumber = 14;

	private ABJEDIEEDJO transfer_;

	public const int BattleTypeFieldNumber = 16;

	private MEJLCHINNMA battleType_;

	public const int StageIdFieldNumber = 17;

	private uint stageId_;

	public const int DamagesFieldNumber = 18;

	private static readonly FieldCodec<Types.AttackDamage> _repeated_damages_codec = FieldCodec.ForMessage(146u, Types.AttackDamage.Parser);

	private readonly RepeatedField<Types.AttackDamage> damages_ = new RepeatedField<Types.AttackDamage>();

	private object defend_;

	private DefendOneofCase defendCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SLGInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => DarkZoneReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Id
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
	public uint Point
	{
		get
		{
			return point_;
		}
		set
		{
			point_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint X
	{
		get
		{
			return x_;
		}
		set
		{
			x_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint Y
	{
		get
		{
			return y_;
		}
		set
		{
			y_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MapIndex
	{
		get
		{
			return mapIndex_;
		}
		set
		{
			mapIndex_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.Prepare AttackUser
	{
		get
		{
			return attackUser_;
		}
		set
		{
			attackUser_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.MonsterInfo Monster
	{
		get
		{
			if (defendCase_ != DefendOneofCase.Monster)
			{
				return null;
			}
			return (Types.MonsterInfo)defend_;
		}
		set
		{
			defend_ = value;
			defendCase_ = ((value != null) ? DefendOneofCase.Monster : DefendOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Prepare DefendUser
	{
		get
		{
			if (defendCase_ != DefendOneofCase.DefendUser)
			{
				return null;
			}
			return (Types.Prepare)defend_;
		}
		set
		{
			defend_ = value;
			defendCase_ = ((value != null) ? DefendOneofCase.DefendUser : DefendOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Types.Status Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOLMHPNMKNO StartParams
	{
		get
		{
			return startParams_;
		}
		set
		{
			startParams_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ABJEDIEEDJO Transfer
	{
		get
		{
			return transfer_;
		}
		set
		{
			transfer_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint StageId
	{
		get
		{
			return stageId_;
		}
		set
		{
			stageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.AttackDamage> Damages => damages_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DefendOneofCase DefendCase => defendCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SLGInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SLGInfo(SLGInfo other)
		: this()
	{
		id_ = other.id_;
		point_ = other.point_;
		x_ = other.x_;
		y_ = other.y_;
		mapIndex_ = other.mapIndex_;
		attackUser_ = ((other.attackUser_ != null) ? other.attackUser_.Clone() : null);
		status_ = other.status_;
		startTime_ = ((other.startTime_ != null) ? other.startTime_.Clone() : null);
		monsterOffensive_ = other.monsterOffensive_;
		startParams_ = ((other.startParams_ != null) ? other.startParams_.Clone() : null);
		transfer_ = ((other.transfer_ != null) ? other.transfer_.Clone() : null);
		battleType_ = other.battleType_;
		stageId_ = other.stageId_;
		damages_ = other.damages_.Clone();
		switch (other.DefendCase)
		{
		case DefendOneofCase.Monster:
			Monster = other.Monster.Clone();
			break;
		case DefendOneofCase.DefendUser:
			DefendUser = other.DefendUser.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SLGInfo Clone()
	{
		return new SLGInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefend()
	{
		defendCase_ = DefendOneofCase.None;
		defend_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SLGInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SLGInfo other)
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
		if (Point != other.Point)
		{
			return false;
		}
		if (X != other.X)
		{
			return false;
		}
		if (Y != other.Y)
		{
			return false;
		}
		if (MapIndex != other.MapIndex)
		{
			return false;
		}
		if (!object.Equals(AttackUser, other.AttackUser))
		{
			return false;
		}
		if (!object.Equals(Monster, other.Monster))
		{
			return false;
		}
		if (!object.Equals(DefendUser, other.DefendUser))
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (!object.Equals(StartTime, other.StartTime))
		{
			return false;
		}
		if (MonsterOffensive != other.MonsterOffensive)
		{
			return false;
		}
		if (!object.Equals(StartParams, other.StartParams))
		{
			return false;
		}
		if (!object.Equals(Transfer, other.Transfer))
		{
			return false;
		}
		if (BattleType != other.BattleType)
		{
			return false;
		}
		if (StageId != other.StageId)
		{
			return false;
		}
		if (!damages_.Equals(other.damages_))
		{
			return false;
		}
		if (DefendCase != other.DefendCase)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Point != 0)
		{
			num ^= Point.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (MapIndex != 0)
		{
			num ^= MapIndex.GetHashCode();
		}
		if (attackUser_ != null)
		{
			num ^= AttackUser.GetHashCode();
		}
		if (defendCase_ == DefendOneofCase.Monster)
		{
			num ^= Monster.GetHashCode();
		}
		if (defendCase_ == DefendOneofCase.DefendUser)
		{
			num ^= DefendUser.GetHashCode();
		}
		if (Status != Types.Status.None)
		{
			num ^= Status.GetHashCode();
		}
		if (startTime_ != null)
		{
			num ^= StartTime.GetHashCode();
		}
		if (MonsterOffensive)
		{
			num ^= MonsterOffensive.GetHashCode();
		}
		if (startParams_ != null)
		{
			num ^= StartParams.GetHashCode();
		}
		if (transfer_ != null)
		{
			num ^= Transfer.GetHashCode();
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			num ^= BattleType.GetHashCode();
		}
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		num ^= damages_.GetHashCode();
		num ^= (int)defendCase_;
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Id);
		}
		if (Point != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Point);
		}
		if (X != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(X);
		}
		if (Y != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(Y);
		}
		if (attackUser_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(AttackUser);
		}
		if (defendCase_ == DefendOneofCase.Monster)
		{
			output.WriteRawTag(50);
			output.WriteMessage(Monster);
		}
		if (defendCase_ == DefendOneofCase.DefendUser)
		{
			output.WriteRawTag(58);
			output.WriteMessage(DefendUser);
		}
		if (Status != Types.Status.None)
		{
			output.WriteRawTag(64);
			output.WriteEnum((int)Status);
		}
		if (MapIndex != 0)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(MapIndex);
		}
		if (startTime_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(StartTime);
		}
		if (MonsterOffensive)
		{
			output.WriteRawTag(88);
			output.WriteBool(MonsterOffensive);
		}
		if (startParams_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(StartParams);
		}
		if (transfer_ != null)
		{
			output.WriteRawTag(114);
			output.WriteMessage(Transfer);
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			output.WriteRawTag(128, 1);
			output.WriteEnum((int)BattleType);
		}
		if (StageId != 0)
		{
			output.WriteRawTag(136, 1);
			output.WriteUInt32(StageId);
		}
		damages_.WriteTo(ref output, _repeated_damages_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Id);
		}
		if (Point != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Point);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Y);
		}
		if (MapIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MapIndex);
		}
		if (attackUser_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackUser);
		}
		if (defendCase_ == DefendOneofCase.Monster)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Monster);
		}
		if (defendCase_ == DefendOneofCase.DefendUser)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DefendUser);
		}
		if (Status != Types.Status.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (startTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StartTime);
		}
		if (MonsterOffensive)
		{
			num += 2;
		}
		if (startParams_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StartParams);
		}
		if (transfer_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Transfer);
		}
		if (BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BattleType);
		}
		if (StageId != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(StageId);
		}
		num += damages_.CalculateSize(_repeated_damages_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SLGInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.Point != 0)
		{
			Point = other.Point;
		}
		if (other.X != 0)
		{
			X = other.X;
		}
		if (other.Y != 0)
		{
			Y = other.Y;
		}
		if (other.MapIndex != 0)
		{
			MapIndex = other.MapIndex;
		}
		if (other.attackUser_ != null)
		{
			if (attackUser_ == null)
			{
				AttackUser = new Types.Prepare();
			}
			AttackUser.MergeFrom(other.AttackUser);
		}
		if (other.Status != Types.Status.None)
		{
			Status = other.Status;
		}
		if (other.startTime_ != null)
		{
			if (startTime_ == null)
			{
				StartTime = new Timestamp();
			}
			StartTime.MergeFrom(other.StartTime);
		}
		if (other.MonsterOffensive)
		{
			MonsterOffensive = other.MonsterOffensive;
		}
		if (other.startParams_ != null)
		{
			if (startParams_ == null)
			{
				StartParams = new FOLMHPNMKNO();
			}
			StartParams.MergeFrom(other.StartParams);
		}
		if (other.transfer_ != null)
		{
			if (transfer_ == null)
			{
				Transfer = new ABJEDIEEDJO();
			}
			Transfer.MergeFrom(other.Transfer);
		}
		if (other.BattleType != MEJLCHINNMA.DzBattleTypePlayer)
		{
			BattleType = other.BattleType;
		}
		if (other.StageId != 0)
		{
			StageId = other.StageId;
		}
		damages_.Add(other.damages_);
		switch (other.DefendCase)
		{
		case DefendOneofCase.Monster:
			if (Monster == null)
			{
				Monster = new Types.MonsterInfo();
			}
			Monster.MergeFrom(other.Monster);
			break;
		case DefendOneofCase.DefendUser:
			if (DefendUser == null)
			{
				DefendUser = new Types.Prepare();
			}
			DefendUser.MergeFrom(other.DefendUser);
			break;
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
				Id = input.ReadUInt32();
				break;
			case 16u:
				Point = input.ReadUInt32();
				break;
			case 24u:
				X = input.ReadUInt32();
				break;
			case 32u:
				Y = input.ReadUInt32();
				break;
			case 42u:
				if (attackUser_ == null)
				{
					AttackUser = new Types.Prepare();
				}
				input.ReadMessage(AttackUser);
				break;
			case 50u:
			{
				Types.MonsterInfo monsterInfo = new Types.MonsterInfo();
				if (defendCase_ == DefendOneofCase.Monster)
				{
					monsterInfo.MergeFrom(Monster);
				}
				input.ReadMessage(monsterInfo);
				Monster = monsterInfo;
				break;
			}
			case 58u:
			{
				Types.Prepare prepare = new Types.Prepare();
				if (defendCase_ == DefendOneofCase.DefendUser)
				{
					prepare.MergeFrom(DefendUser);
				}
				input.ReadMessage(prepare);
				DefendUser = prepare;
				break;
			}
			case 64u:
				Status = (Types.Status)input.ReadEnum();
				break;
			case 72u:
				MapIndex = input.ReadUInt32();
				break;
			case 82u:
				if (startTime_ == null)
				{
					StartTime = new Timestamp();
				}
				input.ReadMessage(StartTime);
				break;
			case 88u:
				MonsterOffensive = input.ReadBool();
				break;
			case 98u:
				if (startParams_ == null)
				{
					StartParams = new FOLMHPNMKNO();
				}
				input.ReadMessage(StartParams);
				break;
			case 114u:
				if (transfer_ == null)
				{
					Transfer = new ABJEDIEEDJO();
				}
				input.ReadMessage(Transfer);
				break;
			case 128u:
				BattleType = (MEJLCHINNMA)input.ReadEnum();
				break;
			case 136u:
				StageId = input.ReadUInt32();
				break;
			case 146u:
				damages_.AddEntriesFrom(ref input, _repeated_damages_codec);
				break;
			}
		}
	}
}

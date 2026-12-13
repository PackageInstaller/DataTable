using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HotSpringDataSectionNtf : IMessage<HotSpringDataSectionNtf>, IMessage, IEquatable<HotSpringDataSectionNtf>, IDeepCloneable<HotSpringDataSectionNtf>
{
	private static readonly MessageParser<HotSpringDataSectionNtf> _parser = new MessageParser<HotSpringDataSectionNtf>(() => new HotSpringDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int LevelScoresFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_LevelScores_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> LevelScores_ = new MapField<int, int>();

	public const int RoleInfosFieldNumber = 3;

	private static readonly FieldCodec<ProHotSpringRoleInfo> _repeated_RoleInfos_codec = FieldCodec.ForMessage(26u, ProHotSpringRoleInfo.Parser);

	private readonly RepeatedField<ProHotSpringRoleInfo> RoleInfos_ = new RepeatedField<ProHotSpringRoleInfo>();

	public const int StartLevelIdFieldNumber = 4;

	private int StartLevelId_;

	public const int StartRandomSeedFieldNumber = 5;

	private int StartRandomSeed_;

	public const int RandomRolesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RandomRoles_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> RandomRoles_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HotSpringDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(91);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> LevelScores => LevelScores_;

	[DebuggerNonUserCode]
	public RepeatedField<ProHotSpringRoleInfo> RoleInfos => RoleInfos_;

	[DebuggerNonUserCode]
	public int StartLevelId
	{
		get
		{
			return StartLevelId_;
		}
		set
		{
			StartLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartRandomSeed
	{
		get
		{
			return StartRandomSeed_;
		}
		set
		{
			StartRandomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomRoles => RandomRoles_;

	[DebuggerNonUserCode]
	public HotSpringDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public HotSpringDataSectionNtf(HotSpringDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		LevelScores_ = _1.LevelScores_.Clone();
		RoleInfos_ = _1.RoleInfos_.Clone();
		StartLevelId_ = _1.StartLevelId_;
		StartRandomSeed_ = _1.StartRandomSeed_;
		RandomRoles_ = _1.RandomRoles_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HotSpringDataSectionNtf Clone()
	{
		return new HotSpringDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HotSpringDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HotSpringDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!LevelScores.Equals(_1.LevelScores))
		{
			return false;
		}
		if (!RoleInfos_.Equals(_1.RoleInfos_))
		{
			return false;
		}
		if (StartLevelId != _1.StartLevelId)
		{
			return false;
		}
		if (StartRandomSeed != _1.StartRandomSeed)
		{
			return false;
		}
		if (!RandomRoles_.Equals(_1.RandomRoles_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= LevelScores.GetHashCode();
		num ^= RoleInfos_.GetHashCode();
		if (StartLevelId != 0)
		{
			num ^= StartLevelId.GetHashCode();
		}
		if (StartRandomSeed != 0)
		{
			num ^= StartRandomSeed.GetHashCode();
		}
		num ^= RandomRoles_.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		LevelScores_.WriteTo(_1, _map_LevelScores_codec);
		RoleInfos_.WriteTo(_1, _repeated_RoleInfos_codec);
		if (StartLevelId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StartLevelId);
		}
		if (StartRandomSeed != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StartRandomSeed);
		}
		RandomRoles_.WriteTo(_1, _repeated_RandomRoles_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += LevelScores_.CalculateSize(_map_LevelScores_codec);
		num += RoleInfos_.CalculateSize(_repeated_RoleInfos_codec);
		if (StartLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartLevelId);
		}
		if (StartRandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRandomSeed);
		}
		num += RandomRoles_.CalculateSize(_repeated_RandomRoles_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HotSpringDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			LevelScores_.Add(_1.LevelScores_);
			RoleInfos_.Add(_1.RoleInfos_);
			if (_1.StartLevelId != 0)
			{
				StartLevelId = _1.StartLevelId;
			}
			if (_1.StartRandomSeed != 0)
			{
				StartRandomSeed = _1.StartRandomSeed;
			}
			RandomRoles_.Add(_1.RandomRoles_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				LevelScores_.AddEntriesFrom(_1, _map_LevelScores_codec);
				break;
			case 26u:
				RoleInfos_.AddEntriesFrom(_1, _repeated_RoleInfos_codec);
				break;
			case 32u:
				StartLevelId = _1.ReadInt32();
				break;
			case 40u:
				StartRandomSeed = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				RandomRoles_.AddEntriesFrom(_1, _repeated_RandomRoles_codec);
				break;
			}
		}
	}
}

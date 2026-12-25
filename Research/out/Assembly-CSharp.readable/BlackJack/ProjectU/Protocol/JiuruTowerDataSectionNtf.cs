using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruTowerDataSectionNtf : IMessage<JiuruTowerDataSectionNtf>, IMessage, IEquatable<JiuruTowerDataSectionNtf>, IDeepCloneable<JiuruTowerDataSectionNtf>
{
	private static readonly MessageParser<JiuruTowerDataSectionNtf> _parser = new MessageParser<JiuruTowerDataSectionNtf>(() => new JiuruTowerDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int MainChallengeTimesFieldNumber = 2;

	private int MainChallengeTimes_;

	public const int PropertyChallengeTimesFieldNumber = 3;

	private int PropertyChallengeTimes_;

	public const int TowerLevelsFieldNumber = 4;

	private static readonly MapField<int, int>.Codec _map_TowerLevels_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<int, int> TowerLevels_ = new MapField<int, int>();

	public const int FormationsFieldNumber = 5;

	private static readonly MapField<int, ProJiuruTowerFormationInfo>.Codec _map_Formations_codec = new MapField<int, ProJiuruTowerFormationInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProJiuruTowerFormationInfo.Parser), 42u);

	private readonly MapField<int, ProJiuruTowerFormationInfo> Formations_ = new MapField<int, ProJiuruTowerFormationInfo>();

	public const int MainLeftChallengeTimesFieldNumber = 6;

	private int MainLeftChallengeTimes_;

	public const int PropertyLeftChallengeTimesFieldNumber = 7;

	private int PropertyLeftChallengeTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuruTowerDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(48);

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
	public int MainChallengeTimes
	{
		get
		{
			return MainChallengeTimes_;
		}
		set
		{
			MainChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PropertyChallengeTimes
	{
		get
		{
			return PropertyChallengeTimes_;
		}
		set
		{
			PropertyChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> TowerLevels => TowerLevels_;

	[DebuggerNonUserCode]
	public MapField<int, ProJiuruTowerFormationInfo> Formations => Formations_;

	[DebuggerNonUserCode]
	public int MainLeftChallengeTimes
	{
		get
		{
			return MainLeftChallengeTimes_;
		}
		set
		{
			MainLeftChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PropertyLeftChallengeTimes
	{
		get
		{
			return PropertyLeftChallengeTimes_;
		}
		set
		{
			PropertyLeftChallengeTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JiuruTowerDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public JiuruTowerDataSectionNtf(JiuruTowerDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		MainChallengeTimes_ = p1.MainChallengeTimes_;
		PropertyChallengeTimes_ = p1.PropertyChallengeTimes_;
		TowerLevels_ = p1.TowerLevels_.Clone();
		Formations_ = p1.Formations_.Clone();
		MainLeftChallengeTimes_ = p1.MainLeftChallengeTimes_;
		PropertyLeftChallengeTimes_ = p1.PropertyLeftChallengeTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruTowerDataSectionNtf Clone()
	{
		return new JiuruTowerDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruTowerDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruTowerDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (MainChallengeTimes != p1.MainChallengeTimes)
		{
			return false;
		}
		if (PropertyChallengeTimes != p1.PropertyChallengeTimes)
		{
			return false;
		}
		if (!TowerLevels.Equals(p1.TowerLevels))
		{
			return false;
		}
		if (!Formations.Equals(p1.Formations))
		{
			return false;
		}
		if (MainLeftChallengeTimes != p1.MainLeftChallengeTimes)
		{
			return false;
		}
		if (PropertyLeftChallengeTimes != p1.PropertyLeftChallengeTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (MainChallengeTimes != 0)
		{
			num ^= MainChallengeTimes.GetHashCode();
		}
		if (PropertyChallengeTimes != 0)
		{
			num ^= PropertyChallengeTimes.GetHashCode();
		}
		num ^= TowerLevels.GetHashCode();
		num ^= Formations.GetHashCode();
		if (MainLeftChallengeTimes != 0)
		{
			num ^= MainLeftChallengeTimes.GetHashCode();
		}
		if (PropertyLeftChallengeTimes != 0)
		{
			num ^= PropertyLeftChallengeTimes.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (MainChallengeTimes != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MainChallengeTimes);
		}
		if (PropertyChallengeTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PropertyChallengeTimes);
		}
		TowerLevels_.WriteTo(p1, _map_TowerLevels_codec);
		Formations_.WriteTo(p1, _map_Formations_codec);
		if (MainLeftChallengeTimes != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MainLeftChallengeTimes);
		}
		if (PropertyLeftChallengeTimes != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PropertyLeftChallengeTimes);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (MainChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainChallengeTimes);
		}
		if (PropertyChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyChallengeTimes);
		}
		num += TowerLevels_.CalculateSize(_map_TowerLevels_codec);
		num += Formations_.CalculateSize(_map_Formations_codec);
		if (MainLeftChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainLeftChallengeTimes);
		}
		if (PropertyLeftChallengeTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyLeftChallengeTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruTowerDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.MainChallengeTimes != 0)
			{
				MainChallengeTimes = p1.MainChallengeTimes;
			}
			if (p1.PropertyChallengeTimes != 0)
			{
				PropertyChallengeTimes = p1.PropertyChallengeTimes;
			}
			TowerLevels_.Add(p1.TowerLevels_);
			Formations_.Add(p1.Formations_);
			if (p1.MainLeftChallengeTimes != 0)
			{
				MainLeftChallengeTimes = p1.MainLeftChallengeTimes;
			}
			if (p1.PropertyLeftChallengeTimes != 0)
			{
				PropertyLeftChallengeTimes = p1.PropertyLeftChallengeTimes;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 16u:
				MainChallengeTimes = p1.ReadInt32();
				break;
			case 24u:
				PropertyChallengeTimes = p1.ReadInt32();
				break;
			case 34u:
				TowerLevels_.AddEntriesFrom(p1, _map_TowerLevels_codec);
				break;
			case 42u:
				Formations_.AddEntriesFrom(p1, _map_Formations_codec);
				break;
			case 48u:
				MainLeftChallengeTimes = p1.ReadInt32();
				break;
			case 56u:
				PropertyLeftChallengeTimes = p1.ReadInt32();
				break;
			}
		}
	}
}

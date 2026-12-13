using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSimulationGameInfo : IMessage<ProSimulationGameInfo>, IMessage, IEquatable<ProSimulationGameInfo>, IDeepCloneable<ProSimulationGameInfo>
{
	private static readonly MessageParser<ProSimulationGameInfo> _parser = new MessageParser<ProSimulationGameInfo>(() => new ProSimulationGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int HallTechsFieldNumber = 2;

	private static readonly MapField<int, ProSimulationGameHallTechInfo>.Codec _map_HallTechs_codec = new MapField<int, ProSimulationGameHallTechInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProSimulationGameHallTechInfo.Parser), 18u);

	private readonly MapField<int, ProSimulationGameHallTechInfo> HallTechs_ = new MapField<int, ProSimulationGameHallTechInfo>();

	public const int UnlockedTuneTitlesFieldNumber = 3;

	private static readonly MapField<int, ProSimulationGameTuneTitleInfo>.Codec _map_UnlockedTuneTitles_codec = new MapField<int, ProSimulationGameTuneTitleInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProSimulationGameTuneTitleInfo.Parser), 26u);

	private readonly MapField<int, ProSimulationGameTuneTitleInfo> UnlockedTuneTitles_ = new MapField<int, ProSimulationGameTuneTitleInfo>();

	public const int UnlockedActorIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UnlockedActorIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UnlockedActorIds_ = new RepeatedField<int>();

	public const int RecuritActorIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RecuritActorIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> RecuritActorIds_ = new RepeatedField<int>();

	public const int UnlockCommentsFieldNumber = 6;

	private static readonly MapField<int, bool>.Codec _map_UnlockComments_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 50u);

	private readonly MapField<int, bool> UnlockComments_ = new MapField<int, bool>();

	public const int CurFameInfoFieldNumber = 7;

	private int CurFameInfo_;

	public const int CurDayFieldNumber = 8;

	private int CurDay_;

	public const int CurFamePointsFieldNumber = 9;

	private int CurFamePoints_;

	public const int CurInComesFieldNumber = 10;

	private int CurInComes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSimulationGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProSimulationGameHallTechInfo> HallTechs => HallTechs_;

	[DebuggerNonUserCode]
	public MapField<int, ProSimulationGameTuneTitleInfo> UnlockedTuneTitles => UnlockedTuneTitles_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedActorIds => UnlockedActorIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RecuritActorIds => RecuritActorIds_;

	[DebuggerNonUserCode]
	public MapField<int, bool> UnlockComments => UnlockComments_;

	[DebuggerNonUserCode]
	public int CurFameInfo
	{
		get
		{
			return CurFameInfo_;
		}
		set
		{
			CurFameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurDay
	{
		get
		{
			return CurDay_;
		}
		set
		{
			CurDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurFamePoints
	{
		get
		{
			return CurFamePoints_;
		}
		set
		{
			CurFamePoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurInComes
	{
		get
		{
			return CurInComes_;
		}
		set
		{
			CurInComes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSimulationGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSimulationGameInfo(ProSimulationGameInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		HallTechs_ = _1.HallTechs_.Clone();
		UnlockedTuneTitles_ = _1.UnlockedTuneTitles_.Clone();
		UnlockedActorIds_ = _1.UnlockedActorIds_.Clone();
		RecuritActorIds_ = _1.RecuritActorIds_.Clone();
		UnlockComments_ = _1.UnlockComments_.Clone();
		CurFameInfo_ = _1.CurFameInfo_;
		CurDay_ = _1.CurDay_;
		CurFamePoints_ = _1.CurFamePoints_;
		CurInComes_ = _1.CurInComes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSimulationGameInfo Clone()
	{
		return new ProSimulationGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSimulationGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSimulationGameInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!HallTechs.Equals(_1.HallTechs))
		{
			return false;
		}
		if (!UnlockedTuneTitles.Equals(_1.UnlockedTuneTitles))
		{
			return false;
		}
		if (!UnlockedActorIds_.Equals(_1.UnlockedActorIds_))
		{
			return false;
		}
		if (!RecuritActorIds_.Equals(_1.RecuritActorIds_))
		{
			return false;
		}
		if (!UnlockComments.Equals(_1.UnlockComments))
		{
			return false;
		}
		if (CurFameInfo != _1.CurFameInfo)
		{
			return false;
		}
		if (CurDay != _1.CurDay)
		{
			return false;
		}
		if (CurFamePoints != _1.CurFamePoints)
		{
			return false;
		}
		if (CurInComes != _1.CurInComes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		num ^= HallTechs.GetHashCode();
		num ^= UnlockedTuneTitles.GetHashCode();
		num ^= UnlockedActorIds_.GetHashCode();
		num ^= RecuritActorIds_.GetHashCode();
		num ^= UnlockComments.GetHashCode();
		if (CurFameInfo != 0)
		{
			num ^= CurFameInfo.GetHashCode();
		}
		if (CurDay != 0)
		{
			num ^= CurDay.GetHashCode();
		}
		if (CurFamePoints != 0)
		{
			num ^= CurFamePoints.GetHashCode();
		}
		if (CurInComes != 0)
		{
			num ^= CurInComes.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		HallTechs_.WriteTo(_1, _map_HallTechs_codec);
		UnlockedTuneTitles_.WriteTo(_1, _map_UnlockedTuneTitles_codec);
		UnlockedActorIds_.WriteTo(_1, _repeated_UnlockedActorIds_codec);
		RecuritActorIds_.WriteTo(_1, _repeated_RecuritActorIds_codec);
		UnlockComments_.WriteTo(_1, _map_UnlockComments_codec);
		if (CurFameInfo != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CurFameInfo);
		}
		if (CurDay != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CurDay);
		}
		if (CurFamePoints != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CurFamePoints);
		}
		if (CurInComes != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(CurInComes);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		num += HallTechs_.CalculateSize(_map_HallTechs_codec);
		num += UnlockedTuneTitles_.CalculateSize(_map_UnlockedTuneTitles_codec);
		num += UnlockedActorIds_.CalculateSize(_repeated_UnlockedActorIds_codec);
		num += RecuritActorIds_.CalculateSize(_repeated_RecuritActorIds_codec);
		num += UnlockComments_.CalculateSize(_map_UnlockComments_codec);
		if (CurFameInfo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurFameInfo);
		}
		if (CurDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDay);
		}
		if (CurFamePoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurFamePoints);
		}
		if (CurInComes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurInComes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSimulationGameInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			HallTechs_.Add(_1.HallTechs_);
			UnlockedTuneTitles_.Add(_1.UnlockedTuneTitles_);
			UnlockedActorIds_.Add(_1.UnlockedActorIds_);
			RecuritActorIds_.Add(_1.RecuritActorIds_);
			UnlockComments_.Add(_1.UnlockComments_);
			if (_1.CurFameInfo != 0)
			{
				CurFameInfo = _1.CurFameInfo;
			}
			if (_1.CurDay != 0)
			{
				CurDay = _1.CurDay;
			}
			if (_1.CurFamePoints != 0)
			{
				CurFamePoints = _1.CurFamePoints;
			}
			if (_1.CurInComes != 0)
			{
				CurInComes = _1.CurInComes;
			}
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
				EntryId = _1.ReadInt32();
				break;
			case 18u:
				HallTechs_.AddEntriesFrom(_1, _map_HallTechs_codec);
				break;
			case 26u:
				UnlockedTuneTitles_.AddEntriesFrom(_1, _map_UnlockedTuneTitles_codec);
				break;
			case 32u:
			case 34u:
				UnlockedActorIds_.AddEntriesFrom(_1, _repeated_UnlockedActorIds_codec);
				break;
			case 40u:
			case 42u:
				RecuritActorIds_.AddEntriesFrom(_1, _repeated_RecuritActorIds_codec);
				break;
			case 50u:
				UnlockComments_.AddEntriesFrom(_1, _map_UnlockComments_codec);
				break;
			case 56u:
				CurFameInfo = _1.ReadInt32();
				break;
			case 64u:
				CurDay = _1.ReadInt32();
				break;
			case 72u:
				CurFamePoints = _1.ReadInt32();
				break;
			case 80u:
				CurInComes = _1.ReadInt32();
				break;
			}
		}
	}
}

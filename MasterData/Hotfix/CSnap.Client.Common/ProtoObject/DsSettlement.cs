using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class DsSettlement : IMessage<DsSettlement>, IMessage, IEquatable<DsSettlement>, IDeepCloneable<DsSettlement>
{
	private static readonly MessageParser<DsSettlement> _parser = new MessageParser<DsSettlement>(() => new DsSettlement());

	private UnknownFieldSet _unknownFields;

	public const int MembersFieldNumber = 1;

	private static readonly MapField<uint, UserSettlement>.Codec _map_members_codec = new MapField<uint, UserSettlement>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, UserSettlement.Parser), 10u);

	private readonly MapField<uint, UserSettlement> members_ = new MapField<uint, UserSettlement>();

	public const int WinnerCampFieldNumber = 2;

	private int winnerCamp_;

	public const int CampStatisticFieldNumber = 3;

	private static readonly MapField<int, CampStatistic>.Codec _map_campStatistic_codec = new MapField<int, CampStatistic>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProtoObject.CampStatistic.Parser), 26u);

	private readonly MapField<int, CampStatistic> campStatistic_ = new MapField<int, CampStatistic>();

	public const int DuringTimeFieldNumber = 4;

	private int duringTime_;

	[DebuggerNonUserCode]
	public static MessageParser<DsSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<uint, UserSettlement> Members => members_;

	[DebuggerNonUserCode]
	public int WinnerCamp
	{
		get
		{
			return winnerCamp_;
		}
		set
		{
			winnerCamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, CampStatistic> CampStatistic => campStatistic_;

	[DebuggerNonUserCode]
	public int DuringTime
	{
		get
		{
			return duringTime_;
		}
		set
		{
			duringTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DsSettlement()
	{
	}

	[DebuggerNonUserCode]
	public DsSettlement(DsSettlement other)
		: this()
	{
		members_ = other.members_.Clone();
		winnerCamp_ = other.winnerCamp_;
		campStatistic_ = other.campStatistic_.Clone();
		duringTime_ = other.duringTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public DsSettlement Clone()
	{
		return new DsSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as DsSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(DsSettlement other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Members.Equals(other.Members))
		{
			return false;
		}
		if (WinnerCamp != other.WinnerCamp)
		{
			return false;
		}
		if (!CampStatistic.Equals(other.CampStatistic))
		{
			return false;
		}
		if (DuringTime != other.DuringTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Members.GetHashCode();
		if (WinnerCamp != 0)
		{
			num ^= WinnerCamp.GetHashCode();
		}
		num ^= CampStatistic.GetHashCode();
		if (DuringTime != 0)
		{
			num ^= DuringTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		members_.WriteTo(output, _map_members_codec);
		if (WinnerCamp != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(WinnerCamp);
		}
		campStatistic_.WriteTo(output, _map_campStatistic_codec);
		if (DuringTime != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(DuringTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += members_.CalculateSize(_map_members_codec);
		if (WinnerCamp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinnerCamp);
		}
		num += campStatistic_.CalculateSize(_map_campStatistic_codec);
		if (DuringTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DuringTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DsSettlement other)
	{
		if (other != null)
		{
			members_.Add(other.members_);
			if (other.WinnerCamp != 0)
			{
				WinnerCamp = other.WinnerCamp;
			}
			campStatistic_.Add(other.campStatistic_);
			if (other.DuringTime != 0)
			{
				DuringTime = other.DuringTime;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				members_.AddEntriesFrom(input, _map_members_codec);
				break;
			case 16u:
				WinnerCamp = input.ReadInt32();
				break;
			case 26u:
				campStatistic_.AddEntriesFrom(input, _map_campStatistic_codec);
				break;
			case 32u:
				DuringTime = input.ReadInt32();
				break;
			}
		}
	}
}

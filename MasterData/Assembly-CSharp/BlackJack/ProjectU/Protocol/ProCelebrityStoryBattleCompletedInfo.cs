using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCelebrityStoryBattleCompletedInfo : IMessage<ProCelebrityStoryBattleCompletedInfo>, IMessage, IEquatable<ProCelebrityStoryBattleCompletedInfo>, IDeepCloneable<ProCelebrityStoryBattleCompletedInfo>
{
	private static readonly MessageParser<ProCelebrityStoryBattleCompletedInfo> _parser = new MessageParser<ProCelebrityStoryBattleCompletedInfo>(() => new ProCelebrityStoryBattleCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CelebrityPropsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_CelebrityProps_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> CelebrityProps_ = new MapField<int, int>();

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SubRankFieldNumber = 3;

	private int SubRank_;

	public const int BackgroupPicFieldNumber = 4;

	private int BackgroupPic_;

	public const int CurAgeFieldNumber = 5;

	private int CurAge_;

	public const int SpineIdFieldNumber = 6;

	private int SpineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCelebrityStoryBattleCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> CelebrityProps => CelebrityProps_;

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
	public int SubRank
	{
		get
		{
			return SubRank_;
		}
		set
		{
			SubRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BackgroupPic
	{
		get
		{
			return BackgroupPic_;
		}
		set
		{
			BackgroupPic_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurAge
	{
		get
		{
			return CurAge_;
		}
		set
		{
			CurAge_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpineId
	{
		get
		{
			return SpineId_;
		}
		set
		{
			SpineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryBattleCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryBattleCompletedInfo(ProCelebrityStoryBattleCompletedInfo p1)
		: this()
	{
		CelebrityProps_ = p1.CelebrityProps_.Clone();
		EntryId_ = p1.EntryId_;
		SubRank_ = p1.SubRank_;
		BackgroupPic_ = p1.BackgroupPic_;
		CurAge_ = p1.CurAge_;
		SpineId_ = p1.SpineId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryBattleCompletedInfo Clone()
	{
		return new ProCelebrityStoryBattleCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCelebrityStoryBattleCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCelebrityStoryBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CelebrityProps.Equals(p1.CelebrityProps))
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SubRank != p1.SubRank)
		{
			return false;
		}
		if (BackgroupPic != p1.BackgroupPic)
		{
			return false;
		}
		if (CurAge != p1.CurAge)
		{
			return false;
		}
		if (SpineId != p1.SpineId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CelebrityProps.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SubRank != 0)
		{
			num ^= SubRank.GetHashCode();
		}
		if (BackgroupPic != 0)
		{
			num ^= BackgroupPic.GetHashCode();
		}
		if (CurAge != 0)
		{
			num ^= CurAge.GetHashCode();
		}
		if (SpineId != 0)
		{
			num ^= SpineId.GetHashCode();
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
		CelebrityProps_.WriteTo(p1, _map_CelebrityProps_codec);
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (SubRank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SubRank);
		}
		if (BackgroupPic != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BackgroupPic);
		}
		if (CurAge != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CurAge);
		}
		if (SpineId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SpineId);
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
		num += CelebrityProps_.CalculateSize(_map_CelebrityProps_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SubRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubRank);
		}
		if (BackgroupPic != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackgroupPic);
		}
		if (CurAge != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurAge);
		}
		if (SpineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCelebrityStoryBattleCompletedInfo p1)
	{
		if (p1 != null)
		{
			CelebrityProps_.Add(p1.CelebrityProps_);
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.SubRank != 0)
			{
				SubRank = p1.SubRank;
			}
			if (p1.BackgroupPic != 0)
			{
				BackgroupPic = p1.BackgroupPic;
			}
			if (p1.CurAge != 0)
			{
				CurAge = p1.CurAge;
			}
			if (p1.SpineId != 0)
			{
				SpineId = p1.SpineId;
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
			case 10u:
				CelebrityProps_.AddEntriesFrom(p1, _map_CelebrityProps_codec);
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				SubRank = p1.ReadInt32();
				break;
			case 32u:
				BackgroupPic = p1.ReadInt32();
				break;
			case 40u:
				CurAge = p1.ReadInt32();
				break;
			case 48u:
				SpineId = p1.ReadInt32();
				break;
			}
		}
	}
}

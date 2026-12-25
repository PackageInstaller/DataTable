using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildTalentSetRecommendationReq : IMessage<GuildTalentSetRecommendationReq>, IMessage, IEquatable<GuildTalentSetRecommendationReq>, IDeepCloneable<GuildTalentSetRecommendationReq>
{
	private static readonly MessageParser<GuildTalentSetRecommendationReq> _parser = new MessageParser<GuildTalentSetRecommendationReq>(() => new GuildTalentSetRecommendationReq());

	private UnknownFieldSet _unknownFields;

	public const int TalentIDFieldNumber = 1;

	private int TalentID_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildTalentSetRecommendationReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(106);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TalentID
	{
		get
		{
			return TalentID_;
		}
		set
		{
			TalentID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildTalentSetRecommendationReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildTalentSetRecommendationReq(GuildTalentSetRecommendationReq p1)
		: this()
	{
		TalentID_ = p1.TalentID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildTalentSetRecommendationReq Clone()
	{
		return new GuildTalentSetRecommendationReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildTalentSetRecommendationReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildTalentSetRecommendationReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TalentID != p1.TalentID)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TalentID != 0)
		{
			num ^= TalentID.GetHashCode();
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
		if (TalentID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TalentID);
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
		if (TalentID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildTalentSetRecommendationReq p1)
	{
		if (p1 != null)
		{
			if (p1.TalentID != 0)
			{
				TalentID = p1.TalentID;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				TalentID = p1.ReadInt32();
			}
		}
	}
}

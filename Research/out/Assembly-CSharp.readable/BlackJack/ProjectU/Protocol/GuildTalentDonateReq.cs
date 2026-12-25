using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildTalentDonateReq : IMessage<GuildTalentDonateReq>, IMessage, IEquatable<GuildTalentDonateReq>, IDeepCloneable<GuildTalentDonateReq>
{
	private static readonly MessageParser<GuildTalentDonateReq> _parser = new MessageParser<GuildTalentDonateReq>(() => new GuildTalentDonateReq());

	private UnknownFieldSet _unknownFields;

	public const int TalentIDFieldNumber = 1;

	private int TalentID_;

	public const int IsItemFieldNumber = 2;

	private bool IsItem_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildTalentDonateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(104);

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
	public bool IsItem
	{
		get
		{
			return IsItem_;
		}
		set
		{
			IsItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateReq(GuildTalentDonateReq p1)
		: this()
	{
		TalentID_ = p1.TalentID_;
		IsItem_ = p1.IsItem_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateReq Clone()
	{
		return new GuildTalentDonateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildTalentDonateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildTalentDonateReq p1)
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
		if (IsItem != p1.IsItem)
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
		if (IsItem)
		{
			num ^= IsItem.GetHashCode();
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
		if (IsItem)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsItem);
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
		if (IsItem)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildTalentDonateReq p1)
	{
		if (p1 != null)
		{
			if (p1.TalentID != 0)
			{
				TalentID = p1.TalentID;
			}
			if (p1.IsItem)
			{
				IsItem = p1.IsItem;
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
				TalentID = p1.ReadInt32();
				break;
			case 16u:
				IsItem = p1.ReadBool();
				break;
			}
		}
	}
}

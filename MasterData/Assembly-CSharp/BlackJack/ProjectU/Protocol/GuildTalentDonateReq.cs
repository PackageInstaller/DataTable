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
	public GuildTalentDonateReq(GuildTalentDonateReq _1)
		: this()
	{
		TalentID_ = _1.TalentID_;
		IsItem_ = _1.IsItem_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateReq Clone()
	{
		return new GuildTalentDonateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildTalentDonateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildTalentDonateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TalentID != _1.TalentID)
		{
			return false;
		}
		if (IsItem != _1.IsItem)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TalentID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TalentID);
		}
		if (IsItem)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsItem);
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
	public void MergeFrom(GuildTalentDonateReq _1)
	{
		if (_1 != null)
		{
			if (_1.TalentID != 0)
			{
				TalentID = _1.TalentID;
			}
			if (_1.IsItem)
			{
				IsItem = _1.IsItem;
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
				TalentID = _1.ReadInt32();
				break;
			case 16u:
				IsItem = _1.ReadBool();
				break;
			}
		}
	}
}

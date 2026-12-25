using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildTalentDonateAck : IMessage<GuildTalentDonateAck>, IMessage, IEquatable<GuildTalentDonateAck>, IDeepCloneable<GuildTalentDonateAck>
{
	private static readonly MessageParser<GuildTalentDonateAck> _parser = new MessageParser<GuildTalentDonateAck>(() => new GuildTalentDonateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TalentIDFieldNumber = 2;

	private int TalentID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int ExperienceFieldNumber = 4;

	private int Experience_;

	public const int UsedItemFieldNumber = 5;

	private ProItemInfo UsedItem_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildTalentDonateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(105);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Experience
	{
		get
		{
			return Experience_;
		}
		set
		{
			Experience_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProItemInfo UsedItem
	{
		get
		{
			return UsedItem_;
		}
		set
		{
			UsedItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateAck(GuildTalentDonateAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TalentID_ = p1.TalentID_;
		Level_ = p1.Level_;
		Experience_ = p1.Experience_;
		UsedItem_ = ((p1.UsedItem_ != null) ? p1.UsedItem_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateAck Clone()
	{
		return new GuildTalentDonateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildTalentDonateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildTalentDonateAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TalentID != p1.TalentID)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Experience != p1.Experience)
		{
			return false;
		}
		if (!object.Equals(UsedItem, p1.UsedItem))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TalentID != 0)
		{
			num ^= TalentID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Experience != 0)
		{
			num ^= Experience.GetHashCode();
		}
		if (UsedItem_ != null)
		{
			num ^= UsedItem.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TalentID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TalentID);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (Experience != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Experience);
		}
		if (UsedItem_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(UsedItem);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TalentID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Experience != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Experience);
		}
		if (UsedItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UsedItem);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildTalentDonateAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TalentID != 0)
		{
			TalentID = p1.TalentID;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Experience != 0)
		{
			Experience = p1.Experience;
		}
		if (p1.UsedItem_ != null)
		{
			if (UsedItem_ == null)
			{
				UsedItem_ = new ProItemInfo();
			}
			UsedItem.MergeFrom(p1.UsedItem);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TalentID = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 32u:
				Experience = p1.ReadInt32();
				break;
			case 42u:
				if (UsedItem_ == null)
				{
					UsedItem_ = new ProItemInfo();
				}
				p1.ReadMessage(UsedItem_);
				break;
			}
		}
	}
}

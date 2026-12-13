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
	public GuildTalentDonateAck(GuildTalentDonateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TalentID_ = _1.TalentID_;
		Level_ = _1.Level_;
		Experience_ = _1.Experience_;
		UsedItem_ = ((_1.UsedItem_ != null) ? _1.UsedItem_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildTalentDonateAck Clone()
	{
		return new GuildTalentDonateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildTalentDonateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildTalentDonateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TalentID != _1.TalentID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Experience != _1.Experience)
		{
			return false;
		}
		if (!object.Equals(UsedItem, _1.UsedItem))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TalentID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TalentID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (Experience != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Experience);
		}
		if (UsedItem_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(UsedItem);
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
	public void MergeFrom(GuildTalentDonateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TalentID != 0)
		{
			TalentID = _1.TalentID;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Experience != 0)
		{
			Experience = _1.Experience;
		}
		if (_1.UsedItem_ != null)
		{
			if (UsedItem_ == null)
			{
				UsedItem_ = new ProItemInfo();
			}
			UsedItem.MergeFrom(_1.UsedItem);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TalentID = _1.ReadInt32();
				break;
			case 24u:
				Level = _1.ReadInt32();
				break;
			case 32u:
				Experience = _1.ReadInt32();
				break;
			case 42u:
				if (UsedItem_ == null)
				{
					UsedItem_ = new ProItemInfo();
				}
				_1.ReadMessage(UsedItem_);
				break;
			}
		}
	}
}

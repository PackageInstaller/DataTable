using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCharacterLevelInfo : IMessage<ConfigDataHomeTravelCharacterLevelInfo>, IMessage, IEquatable<ConfigDataHomeTravelCharacterLevelInfo>, IDeepCloneable<ConfigDataHomeTravelCharacterLevelInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCharacterLevelInfo> _parser = new MessageParser<ConfigDataHomeTravelCharacterLevelInfo>(() => new ConfigDataHomeTravelCharacterLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NextLevelNeedExpFieldNumber = 3;

	private int NextLevelNeedExp_;

	public const int TravelTimeFieldNumber = 4;

	private int TravelTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCharacterLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCharacterLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NextLevelNeedExp
	{
		get
		{
			return NextLevelNeedExp_;
		}
		set
		{
			NextLevelNeedExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TravelTime
	{
		get
		{
			return TravelTime_;
		}
		set
		{
			TravelTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterLevelInfo(ConfigDataHomeTravelCharacterLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NextLevelNeedExp_ = p1.NextLevelNeedExp_;
		TravelTime_ = p1.TravelTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterLevelInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelCharacterLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (NextLevelNeedExp != p1.NextLevelNeedExp)
		{
			return false;
		}
		if (TravelTime != p1.TravelTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (NextLevelNeedExp != 0)
		{
			num ^= NextLevelNeedExp.GetHashCode();
		}
		if (TravelTime != 0)
		{
			num ^= TravelTime.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NextLevelNeedExp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NextLevelNeedExp);
		}
		if (TravelTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TravelTime);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (NextLevelNeedExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextLevelNeedExp);
		}
		if (TravelTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TravelTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCharacterLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NextLevelNeedExp != 0)
			{
				NextLevelNeedExp = p1.NextLevelNeedExp;
			}
			if (p1.TravelTime != 0)
			{
				TravelTime = p1.TravelTime;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				NextLevelNeedExp = p1.ReadInt32();
				break;
			case 32u:
				TravelTime = p1.ReadInt32();
				break;
			}
		}
	}
}

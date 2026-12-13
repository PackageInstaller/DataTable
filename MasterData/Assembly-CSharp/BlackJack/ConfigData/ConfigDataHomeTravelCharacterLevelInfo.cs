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
	public ConfigDataHomeTravelCharacterLevelInfo(ConfigDataHomeTravelCharacterLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NextLevelNeedExp_ = _1.NextLevelNeedExp_;
		TravelTime_ = _1.TravelTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterLevelInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelCharacterLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (NextLevelNeedExp != _1.NextLevelNeedExp)
		{
			return false;
		}
		if (TravelTime != _1.TravelTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NextLevelNeedExp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NextLevelNeedExp);
		}
		if (TravelTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(TravelTime);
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
	public void MergeFrom(ConfigDataHomeTravelCharacterLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NextLevelNeedExp != 0)
			{
				NextLevelNeedExp = _1.NextLevelNeedExp;
			}
			if (_1.TravelTime != 0)
			{
				TravelTime = _1.TravelTime;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				NextLevelNeedExp = _1.ReadInt32();
				break;
			case 32u:
				TravelTime = _1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharBodyInfo : IMessage<ConfigDataCharBodyInfo>, IMessage, IEquatable<ConfigDataCharBodyInfo>, IDeepCloneable<ConfigDataCharBodyInfo>
{
	private static readonly MessageParser<ConfigDataCharBodyInfo> _parser = new MessageParser<ConfigDataCharBodyInfo>(() => new ConfigDataCharBodyInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DropSoundEventNameFieldNumber = 3;

	private string DropSoundEventName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharBodyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharBodyInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DropSoundEventName
	{
		get
		{
			return DropSoundEventName_;
		}
		set
		{
			DropSoundEventName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharBodyInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharBodyInfo(ConfigDataCharBodyInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DropSoundEventName_ = _1.DropSoundEventName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharBodyInfo Clone()
	{
		return new ConfigDataCharBodyInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharBodyInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharBodyInfo _1)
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
		if (DropSoundEventName != _1.DropSoundEventName)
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
		if (DropSoundEventName.Length != 0)
		{
			num ^= DropSoundEventName.GetHashCode();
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
		if (DropSoundEventName.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(DropSoundEventName);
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
		if (DropSoundEventName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DropSoundEventName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharBodyInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.DropSoundEventName.Length != 0)
			{
				DropSoundEventName = _1.DropSoundEventName;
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
			case 26u:
				DropSoundEventName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

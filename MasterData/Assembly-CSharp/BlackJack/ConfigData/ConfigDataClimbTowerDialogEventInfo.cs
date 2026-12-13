using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerDialogEventInfo : IMessage<ConfigDataClimbTowerDialogEventInfo>, IMessage, IEquatable<ConfigDataClimbTowerDialogEventInfo>, IDeepCloneable<ConfigDataClimbTowerDialogEventInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerDialogEventInfo> _parser = new MessageParser<ConfigDataClimbTowerDialogEventInfo>(() => new ConfigDataClimbTowerDialogEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DialogFieldNumber = 3;

	private int Dialog_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerDialogEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerDialogEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Dialog
	{
		get
		{
			return Dialog_;
		}
		set
		{
			Dialog_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDialogEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDialogEventInfo(ConfigDataClimbTowerDialogEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Dialog_ = _1.Dialog_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerDialogEventInfo Clone()
	{
		return new ConfigDataClimbTowerDialogEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerDialogEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerDialogEventInfo _1)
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
		if (Dialog != _1.Dialog)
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
		if (Dialog != 0)
		{
			num ^= Dialog.GetHashCode();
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
		if (Dialog != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Dialog);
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
		if (Dialog != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dialog);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerDialogEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Dialog != 0)
			{
				Dialog = _1.Dialog;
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
				Dialog = _1.ReadInt32();
				break;
			}
		}
	}
}

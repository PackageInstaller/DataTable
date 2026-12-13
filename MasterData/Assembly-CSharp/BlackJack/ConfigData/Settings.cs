using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class Settings : IMessage<Settings>, IMessage, IEquatable<Settings>, IDeepCloneable<Settings>
{
	private static readonly MessageParser<Settings> _parser = new MessageParser<Settings>(() => new Settings());

	private UnknownFieldSet _unknownFields;

	public const int SettingTypeFieldNumber = 1;

	private PVPLobbyRoomTagRulesType SettingType_;

	public const int SettingValueFieldNumber = 2;

	private int SettingValue_;

	[DebuggerNonUserCode]
	public static MessageParser<Settings> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(182);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public PVPLobbyRoomTagRulesType SettingType
	{
		get
		{
			return SettingType_;
		}
		set
		{
			SettingType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SettingValue
	{
		get
		{
			return SettingValue_;
		}
		set
		{
			SettingValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Settings()
	{
	}

	[DebuggerNonUserCode]
	public Settings(Settings _1)
		: this()
	{
		SettingType_ = _1.SettingType_;
		SettingValue_ = _1.SettingValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Settings Clone()
	{
		return new Settings(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as Settings);
	}

	[DebuggerNonUserCode]
	public bool Equals(Settings _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SettingType != _1.SettingType)
		{
			return false;
		}
		if (SettingValue != _1.SettingValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			num ^= SettingType.GetHashCode();
		}
		if (SettingValue != 0)
		{
			num ^= SettingValue.GetHashCode();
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
		if (SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)SettingType);
		}
		if (SettingValue != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SettingValue);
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
		if (SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SettingType);
		}
		if (SettingValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SettingValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(Settings _1)
	{
		if (_1 != null)
		{
			if (_1.SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
			{
				SettingType = _1.SettingType;
			}
			if (_1.SettingValue != 0)
			{
				SettingValue = _1.SettingValue;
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
				SettingType_ = (PVPLobbyRoomTagRulesType)_1.ReadEnum();
				break;
			case 16u:
				SettingValue = _1.ReadInt32();
				break;
			}
		}
	}
}

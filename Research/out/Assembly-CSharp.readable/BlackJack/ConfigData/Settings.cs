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
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(185);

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
	public Settings(Settings p1)
		: this()
	{
		SettingType_ = p1.SettingType_;
		SettingValue_ = p1.SettingValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public Settings Clone()
	{
		return new Settings(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as Settings);
	}

	[DebuggerNonUserCode]
	public bool Equals(Settings p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SettingType != p1.SettingType)
		{
			return false;
		}
		if (SettingValue != p1.SettingValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)SettingType);
		}
		if (SettingValue != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SettingValue);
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
	public void MergeFrom(Settings p1)
	{
		if (p1 != null)
		{
			if (p1.SettingType != PVPLobbyRoomTagRulesType.PVPLobbyRoomTagRulesType_Unknow)
			{
				SettingType = p1.SettingType;
			}
			if (p1.SettingValue != 0)
			{
				SettingValue = p1.SettingValue;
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
				SettingType_ = (PVPLobbyRoomTagRulesType)p1.ReadEnum();
				break;
			case 16u:
				SettingValue = p1.ReadInt32();
				break;
			}
		}
	}
}

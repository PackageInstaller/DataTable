using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterSkinInCamp : IMessage<ConfigDataCharacterSkinInCamp>, IMessage, IEquatable<ConfigDataCharacterSkinInCamp>, IDeepCloneable<ConfigDataCharacterSkinInCamp>
{
	private static readonly MessageParser<ConfigDataCharacterSkinInCamp> _parser = new MessageParser<ConfigDataCharacterSkinInCamp>(() => new ConfigDataCharacterSkinInCamp());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ReplaceCharacterIDFieldNumber = 3;

	private int ReplaceCharacterID_;

	public const int SkinCharacterIDFieldNumber = 4;

	private int SkinCharacterID_;

	public const int PriorityFieldNumber = 5;

	private int Priority_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterSkinInCamp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterSkinInCampReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ReplaceCharacterID
	{
		get
		{
			return ReplaceCharacterID_;
		}
		set
		{
			ReplaceCharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinCharacterID
	{
		get
		{
			return SkinCharacterID_;
		}
		set
		{
			SkinCharacterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInCamp()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInCamp(ConfigDataCharacterSkinInCamp _1)
		: this()
	{
		ID_ = _1.ID_;
		ReplaceCharacterID_ = _1.ReplaceCharacterID_;
		SkinCharacterID_ = _1.SkinCharacterID_;
		Priority_ = _1.Priority_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterSkinInCamp Clone()
	{
		return new ConfigDataCharacterSkinInCamp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterSkinInCamp);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterSkinInCamp _1)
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
		if (ReplaceCharacterID != _1.ReplaceCharacterID)
		{
			return false;
		}
		if (SkinCharacterID != _1.SkinCharacterID)
		{
			return false;
		}
		if (Priority != _1.Priority)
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
		if (ReplaceCharacterID != 0)
		{
			num ^= ReplaceCharacterID.GetHashCode();
		}
		if (SkinCharacterID != 0)
		{
			num ^= SkinCharacterID.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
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
		if (ReplaceCharacterID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ReplaceCharacterID);
		}
		if (SkinCharacterID != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SkinCharacterID);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Priority);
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
		if (ReplaceCharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceCharacterID);
		}
		if (SkinCharacterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinCharacterID);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterSkinInCamp _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ReplaceCharacterID != 0)
			{
				ReplaceCharacterID = _1.ReplaceCharacterID;
			}
			if (_1.SkinCharacterID != 0)
			{
				SkinCharacterID = _1.SkinCharacterID;
			}
			if (_1.Priority != 0)
			{
				Priority = _1.Priority;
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
				ReplaceCharacterID = _1.ReadInt32();
				break;
			case 32u:
				SkinCharacterID = _1.ReadInt32();
				break;
			case 40u:
				Priority = _1.ReadInt32();
				break;
			}
		}
	}
}

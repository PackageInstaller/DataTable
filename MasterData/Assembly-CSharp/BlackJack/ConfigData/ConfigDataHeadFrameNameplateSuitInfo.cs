using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHeadFrameNameplateSuitInfo : IMessage<ConfigDataHeadFrameNameplateSuitInfo>, IMessage, IEquatable<ConfigDataHeadFrameNameplateSuitInfo>, IDeepCloneable<ConfigDataHeadFrameNameplateSuitInfo>
{
	private static readonly MessageParser<ConfigDataHeadFrameNameplateSuitInfo> _parser = new MessageParser<ConfigDataHeadFrameNameplateSuitInfo>(() => new ConfigDataHeadFrameNameplateSuitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int CustomCharIdFieldNumber = 4;

	private int CustomCharId_;

	public const int HeadFrameIdFieldNumber = 5;

	private int HeadFrameId_;

	public const int NameplateIdFieldNumber = 6;

	private int NameplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHeadFrameNameplateSuitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHeadFrameNameplateSuitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CustomCharId
	{
		get
		{
			return CustomCharId_;
		}
		set
		{
			CustomCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HeadFrameId
	{
		get
		{
			return HeadFrameId_;
		}
		set
		{
			HeadFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NameplateId
	{
		get
		{
			return NameplateId_;
		}
		set
		{
			NameplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameNameplateSuitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameNameplateSuitInfo(ConfigDataHeadFrameNameplateSuitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		CustomCharId_ = _1.CustomCharId_;
		HeadFrameId_ = _1.HeadFrameId_;
		NameplateId_ = _1.NameplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameNameplateSuitInfo Clone()
	{
		return new ConfigDataHeadFrameNameplateSuitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHeadFrameNameplateSuitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFrameNameplateSuitInfo _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (CustomCharId != _1.CustomCharId)
		{
			return false;
		}
		if (HeadFrameId != _1.HeadFrameId)
		{
			return false;
		}
		if (NameplateId != _1.NameplateId)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (CustomCharId != 0)
		{
			num ^= CustomCharId.GetHashCode();
		}
		if (HeadFrameId != 0)
		{
			num ^= HeadFrameId.GetHashCode();
		}
		if (NameplateId != 0)
		{
			num ^= NameplateId.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (CustomCharId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CustomCharId);
		}
		if (HeadFrameId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HeadFrameId);
		}
		if (NameplateId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NameplateId);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (CustomCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CustomCharId);
		}
		if (HeadFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadFrameId);
		}
		if (NameplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NameplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.CustomCharId != 0)
			{
				CustomCharId = _1.CustomCharId;
			}
			if (_1.HeadFrameId != 0)
			{
				HeadFrameId = _1.HeadFrameId;
			}
			if (_1.NameplateId != 0)
			{
				NameplateId = _1.NameplateId;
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				CustomCharId = _1.ReadInt32();
				break;
			case 40u:
				HeadFrameId = _1.ReadInt32();
				break;
			case 48u:
				NameplateId = _1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaAnniversaryActionInfo : IMessage<ConfigDataUnrealSeaAnniversaryActionInfo>, IMessage, IEquatable<ConfigDataUnrealSeaAnniversaryActionInfo>, IDeepCloneable<ConfigDataUnrealSeaAnniversaryActionInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaAnniversaryActionInfo> _parser = new MessageParser<ConfigDataUnrealSeaAnniversaryActionInfo>(() => new ConfigDataUnrealSeaAnniversaryActionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockLevelIdFieldNumber = 3;

	private int UnlockLevelId_;

	public ConfigDataUnrealSeaAnniversaryExtInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaAnniversaryActionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaAnniversaryActionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnlockLevelId
	{
		get
		{
			return UnlockLevelId_;
		}
		set
		{
			UnlockLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryActionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryActionInfo(ConfigDataUnrealSeaAnniversaryActionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockLevelId_ = p1.UnlockLevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaAnniversaryActionInfo Clone()
	{
		return new ConfigDataUnrealSeaAnniversaryActionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaAnniversaryActionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaAnniversaryActionInfo p1)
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
		if (UnlockLevelId != p1.UnlockLevelId)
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
		if (UnlockLevelId != 0)
		{
			num ^= UnlockLevelId.GetHashCode();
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
		if (UnlockLevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnlockLevelId);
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
		if (UnlockLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaAnniversaryActionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnlockLevelId != 0)
			{
				UnlockLevelId = p1.UnlockLevelId;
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
				UnlockLevelId = p1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExtraHpBarEfxShowInfo : IMessage<ConfigDataExtraHpBarEfxShowInfo>, IMessage, IEquatable<ConfigDataExtraHpBarEfxShowInfo>, IDeepCloneable<ConfigDataExtraHpBarEfxShowInfo>
{
	public ConfigDataExtraHpBarShowCondInfo ShowConditionConfig;

	private static readonly MessageParser<ConfigDataExtraHpBarEfxShowInfo> _parser = new MessageParser<ConfigDataExtraHpBarEfxShowInfo>(() => new ConfigDataExtraHpBarEfxShowInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int IsShowFieldNumber = 4;

	private int IsShow_;

	public const int HpBarEfxShowConditionFieldNumber = 5;

	private int HpBarEfxShowCondition_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExtraHpBarEfxShowInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExtraHpBarEfxShowInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int IsShow
	{
		get
		{
			return IsShow_;
		}
		set
		{
			IsShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HpBarEfxShowCondition
	{
		get
		{
			return HpBarEfxShowCondition_;
		}
		set
		{
			HpBarEfxShowCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarEfxShowInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarEfxShowInfo(ConfigDataExtraHpBarEfxShowInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		IsShow_ = p1.IsShow_;
		HpBarEfxShowCondition_ = p1.HpBarEfxShowCondition_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarEfxShowInfo Clone()
	{
		return new ConfigDataExtraHpBarEfxShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExtraHpBarEfxShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarEfxShowInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (IsShow != p1.IsShow)
		{
			return false;
		}
		if (HpBarEfxShowCondition != p1.HpBarEfxShowCondition)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (IsShow != 0)
		{
			num ^= IsShow.GetHashCode();
		}
		if (HpBarEfxShowCondition != 0)
		{
			num ^= HpBarEfxShowCondition.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (IsShow != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(IsShow);
		}
		if (HpBarEfxShowCondition != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HpBarEfxShowCondition);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (IsShow != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IsShow);
		}
		if (HpBarEfxShowCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpBarEfxShowCondition);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExtraHpBarEfxShowInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.IsShow != 0)
			{
				IsShow = p1.IsShow;
			}
			if (p1.HpBarEfxShowCondition != 0)
			{
				HpBarEfxShowCondition = p1.HpBarEfxShowCondition;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				IsShow = p1.ReadInt32();
				break;
			case 40u:
				HpBarEfxShowCondition = p1.ReadInt32();
				break;
			}
		}
	}
}

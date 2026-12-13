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
	public ConfigDataExtraHpBarEfxShowInfo(ConfigDataExtraHpBarEfxShowInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		IsShow_ = _1.IsShow_;
		HpBarEfxShowCondition_ = _1.HpBarEfxShowCondition_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarEfxShowInfo Clone()
	{
		return new ConfigDataExtraHpBarEfxShowInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExtraHpBarEfxShowInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarEfxShowInfo _1)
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
		if (IsShow != _1.IsShow)
		{
			return false;
		}
		if (HpBarEfxShowCondition != _1.HpBarEfxShowCondition)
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
		if (IsShow != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(IsShow);
		}
		if (HpBarEfxShowCondition != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HpBarEfxShowCondition);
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
	public void MergeFrom(ConfigDataExtraHpBarEfxShowInfo _1)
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
			if (_1.IsShow != 0)
			{
				IsShow = _1.IsShow;
			}
			if (_1.HpBarEfxShowCondition != 0)
			{
				HpBarEfxShowCondition = _1.HpBarEfxShowCondition;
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
				IsShow = _1.ReadInt32();
				break;
			case 40u:
				HpBarEfxShowCondition = _1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXianJianGenerateBuff : IMessage<ConfigDataXianJianGenerateBuff>, IMessage, IEquatable<ConfigDataXianJianGenerateBuff>, IDeepCloneable<ConfigDataXianJianGenerateBuff>
{
	private static readonly MessageParser<ConfigDataXianJianGenerateBuff> _parser = new MessageParser<ConfigDataXianJianGenerateBuff>(() => new ConfigDataXianJianGenerateBuff());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuffGenerateListFieldNumber = 3;

	private static readonly FieldCodec<XianJianGenerateBuff> _repeated_BuffGenerateList_codec = FieldCodec.ForMessage(26u, XianJianGenerateBuff.Parser);

	private RepeatedField<XianJianGenerateBuff> BuffGenerateList_ = CommonFields.DefaultXianJianGenerateBuffs;

	public const int SecondFieldNumber = 4;

	private int Second_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXianJianGenerateBuff> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXianJianGenerateBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<XianJianGenerateBuff> BuffGenerateList => BuffGenerateList_;

	[DebuggerNonUserCode]
	public int Second
	{
		get
		{
			return Second_;
		}
		set
		{
			Second_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateBuff()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateBuff(ConfigDataXianJianGenerateBuff _1)
		: this()
	{
		ID_ = _1.ID_;
		BuffGenerateList_ = _1.BuffGenerateList_.Clone();
		Second_ = _1.Second_;
		Group_ = _1.Group_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateBuff Clone()
	{
		return new ConfigDataXianJianGenerateBuff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXianJianGenerateBuff);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGenerateBuff _1)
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
		if (!BuffGenerateList_.Equals(_1.BuffGenerateList_))
		{
			return false;
		}
		if (Second != _1.Second)
		{
			return false;
		}
		if (Group != _1.Group)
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
		num ^= BuffGenerateList_.GetHashCode();
		if (Second != 0)
		{
			num ^= Second.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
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
		BuffGenerateList_.WriteTo(_1, _repeated_BuffGenerateList_codec);
		if (Second != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Second);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Group);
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
		num += BuffGenerateList_.CalculateSize(_repeated_BuffGenerateList_codec);
		if (Second != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Second);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXianJianGenerateBuff _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BuffGenerateList_ == CommonFields.DefaultXianJianGenerateBuffs)
		{
			BuffGenerateList_ = CommonFields.TempXianJianGenerateBuffs;
			BuffGenerateList_.Add(_1.BuffGenerateList_);
			if (BuffGenerateList_.Count != 0)
			{
				CommonFields.TempXianJianGenerateBuffs = new RepeatedField<XianJianGenerateBuff>();
			}
			else
			{
				BuffGenerateList_ = CommonFields.DefaultXianJianGenerateBuffs;
			}
		}
		else
		{
			BuffGenerateList_.Add(_1.BuffGenerateList_);
		}
		if (_1.Second != 0)
		{
			Second = _1.Second;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (BuffGenerateList_ == CommonFields.DefaultXianJianGenerateBuffs)
				{
					BuffGenerateList_ = CommonFields.TempXianJianGenerateBuffs;
					BuffGenerateList_.AddEntriesFrom(_1, _repeated_BuffGenerateList_codec);
					if (BuffGenerateList_.Count != 0)
					{
						CommonFields.TempXianJianGenerateBuffs = new RepeatedField<XianJianGenerateBuff>();
					}
					else
					{
						BuffGenerateList_ = CommonFields.DefaultXianJianGenerateBuffs;
					}
				}
				else
				{
					BuffGenerateList_.AddEntriesFrom(_1, _repeated_BuffGenerateList_codec);
				}
				break;
			case 32u:
				Second = _1.ReadInt32();
				break;
			case 40u:
				Group = _1.ReadInt32();
				break;
			}
		}
	}
}

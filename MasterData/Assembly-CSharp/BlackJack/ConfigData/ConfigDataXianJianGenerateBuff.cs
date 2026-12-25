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
	public ConfigDataXianJianGenerateBuff(ConfigDataXianJianGenerateBuff p1)
		: this()
	{
		ID_ = p1.ID_;
		BuffGenerateList_ = p1.BuffGenerateList_.Clone();
		Second_ = p1.Second_;
		Group_ = p1.Group_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateBuff Clone()
	{
		return new ConfigDataXianJianGenerateBuff(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXianJianGenerateBuff);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGenerateBuff p1)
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
		if (!BuffGenerateList_.Equals(p1.BuffGenerateList_))
		{
			return false;
		}
		if (Second != p1.Second)
		{
			return false;
		}
		if (Group != p1.Group)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		BuffGenerateList_.WriteTo(p1, _repeated_BuffGenerateList_codec);
		if (Second != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Second);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Group);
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
	public void MergeFrom(ConfigDataXianJianGenerateBuff p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BuffGenerateList_ == CommonFields.DefaultXianJianGenerateBuffs)
		{
			BuffGenerateList_ = CommonFields.TempXianJianGenerateBuffs;
			BuffGenerateList_.Add(p1.BuffGenerateList_);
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
			BuffGenerateList_.Add(p1.BuffGenerateList_);
		}
		if (p1.Second != 0)
		{
			Second = p1.Second;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 26u:
				if (BuffGenerateList_ == CommonFields.DefaultXianJianGenerateBuffs)
				{
					BuffGenerateList_ = CommonFields.TempXianJianGenerateBuffs;
					BuffGenerateList_.AddEntriesFrom(p1, _repeated_BuffGenerateList_codec);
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
					BuffGenerateList_.AddEntriesFrom(p1, _repeated_BuffGenerateList_codec);
				}
				break;
			case 32u:
				Second = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCopySkillInheritBufFilterInfo : IMessage<ConfigDataCopySkillInheritBufFilterInfo>, IMessage, IEquatable<ConfigDataCopySkillInheritBufFilterInfo>, IDeepCloneable<ConfigDataCopySkillInheritBufFilterInfo>
{
	private static readonly MessageParser<ConfigDataCopySkillInheritBufFilterInfo> _parser = new MessageParser<ConfigDataCopySkillInheritBufFilterInfo>(() => new ConfigDataCopySkillInheritBufFilterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufFuncTypesFieldNumber = 3;

	private static readonly FieldCodec<BufFuncType> _repeated_BufFuncTypes_codec = FieldCodec.ForEnum(26u, (BufFuncType p1) => (int)p1, (int p1) => (BufFuncType)p1);

	private RepeatedField<BufFuncType> BufFuncTypes_ = CommonFields.DefaultBufFuncTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCopySkillInheritBufFilterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCopySkillInheritBufFilterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<BufFuncType> BufFuncTypes => BufFuncTypes_;

	[DebuggerNonUserCode]
	public ConfigDataCopySkillInheritBufFilterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillInheritBufFilterInfo(ConfigDataCopySkillInheritBufFilterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufFuncTypes_ = p1.BufFuncTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillInheritBufFilterInfo Clone()
	{
		return new ConfigDataCopySkillInheritBufFilterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCopySkillInheritBufFilterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCopySkillInheritBufFilterInfo p1)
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
		if (!BufFuncTypes_.Equals(p1.BufFuncTypes_))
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
		num ^= BufFuncTypes_.GetHashCode();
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
		BufFuncTypes_.WriteTo(p1, _repeated_BufFuncTypes_codec);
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
		num += BufFuncTypes_.CalculateSize(_repeated_BufFuncTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCopySkillInheritBufFilterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BufFuncTypes_ == CommonFields.DefaultBufFuncTypes)
		{
			BufFuncTypes_ = CommonFields.TempBufFuncTypes;
			BufFuncTypes_.Add(p1.BufFuncTypes_);
			if (BufFuncTypes_.Count != 0)
			{
				CommonFields.TempBufFuncTypes = new RepeatedField<BufFuncType>();
			}
			else
			{
				BufFuncTypes_ = CommonFields.DefaultBufFuncTypes;
			}
		}
		else
		{
			BufFuncTypes_.Add(p1.BufFuncTypes_);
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
			case 24u:
			case 26u:
				if (BufFuncTypes_ == CommonFields.DefaultBufFuncTypes)
				{
					BufFuncTypes_ = CommonFields.TempBufFuncTypes;
					BufFuncTypes_.AddEntriesFrom(p1, _repeated_BufFuncTypes_codec);
					if (BufFuncTypes_.Count != 0)
					{
						CommonFields.TempBufFuncTypes = new RepeatedField<BufFuncType>();
					}
					else
					{
						BufFuncTypes_ = CommonFields.DefaultBufFuncTypes;
					}
				}
				else
				{
					BufFuncTypes_.AddEntriesFrom(p1, _repeated_BufFuncTypes_codec);
				}
				break;
			}
		}
	}
}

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

	private static readonly FieldCodec<BufFuncType> _repeated_BufFuncTypes_codec = FieldCodec.ForEnum(26u, (BufFuncType result) => (int)result, (int result) => (BufFuncType)result);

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
	public ConfigDataCopySkillInheritBufFilterInfo(ConfigDataCopySkillInheritBufFilterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BufFuncTypes_ = _1.BufFuncTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCopySkillInheritBufFilterInfo Clone()
	{
		return new ConfigDataCopySkillInheritBufFilterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCopySkillInheritBufFilterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCopySkillInheritBufFilterInfo _1)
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
		if (!BufFuncTypes_.Equals(_1.BufFuncTypes_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		BufFuncTypes_.WriteTo(_1, _repeated_BufFuncTypes_codec);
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
		num += BufFuncTypes_.CalculateSize(_repeated_BufFuncTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCopySkillInheritBufFilterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BufFuncTypes_ == CommonFields.DefaultBufFuncTypes)
		{
			BufFuncTypes_ = CommonFields.TempBufFuncTypes;
			BufFuncTypes_.Add(_1.BufFuncTypes_);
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
			BufFuncTypes_.Add(_1.BufFuncTypes_);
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
			case 24u:
			case 26u:
				if (BufFuncTypes_ == CommonFields.DefaultBufFuncTypes)
				{
					BufFuncTypes_ = CommonFields.TempBufFuncTypes;
					BufFuncTypes_.AddEntriesFrom(_1, _repeated_BufFuncTypes_codec);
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
					BufFuncTypes_.AddEntriesFrom(_1, _repeated_BufFuncTypes_codec);
				}
				break;
			}
		}
	}
}

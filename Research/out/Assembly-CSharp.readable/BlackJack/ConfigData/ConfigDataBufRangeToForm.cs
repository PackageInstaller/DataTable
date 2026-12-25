using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBufRangeToForm : IMessage<ConfigDataBufRangeToForm>, IMessage, IEquatable<ConfigDataBufRangeToForm>, IDeepCloneable<ConfigDataBufRangeToForm>
{
	private static readonly MessageParser<ConfigDataBufRangeToForm> _parser = new MessageParser<ConfigDataBufRangeToForm>(() => new ConfigDataBufRangeToForm());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FormTypeFieldNumber = 3;

	private SkillFormType FormType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBufRangeToForm> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBufRangeToFormReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SkillFormType FormType
	{
		get
		{
			return FormType_;
		}
		set
		{
			FormType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRangeToForm()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRangeToForm(ConfigDataBufRangeToForm p1)
		: this()
	{
		ID_ = p1.ID_;
		FormType_ = p1.FormType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRangeToForm Clone()
	{
		return new ConfigDataBufRangeToForm(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBufRangeToForm);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBufRangeToForm p1)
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
		if (FormType != p1.FormType)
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
		if (FormType != SkillFormType.SkillFormType_None)
		{
			num ^= FormType.GetHashCode();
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
		if (FormType != SkillFormType.SkillFormType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)FormType);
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
		if (FormType != SkillFormType.SkillFormType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FormType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBufRangeToForm p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FormType != SkillFormType.SkillFormType_None)
			{
				FormType = p1.FormType;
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
				FormType_ = (SkillFormType)p1.ReadEnum();
				break;
			}
		}
	}
}

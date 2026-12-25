using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFacilitieSuppressRule : IMessage<ConfigDataFacilitieSuppressRule>, IMessage, IEquatable<ConfigDataFacilitieSuppressRule>, IDeepCloneable<ConfigDataFacilitieSuppressRule>
{
	private static readonly MessageParser<ConfigDataFacilitieSuppressRule> _parser = new MessageParser<ConfigDataFacilitieSuppressRule>(() => new ConfigDataFacilitieSuppressRule());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SuppressCategorysFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SuppressCategorys_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SuppressCategorys_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFacilitieSuppressRule> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFacilitieSuppressRuleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SuppressCategorys => SuppressCategorys_;

	[DebuggerNonUserCode]
	public ConfigDataFacilitieSuppressRule()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieSuppressRule(ConfigDataFacilitieSuppressRule p1)
		: this()
	{
		ID_ = p1.ID_;
		SuppressCategorys_ = p1.SuppressCategorys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieSuppressRule Clone()
	{
		return new ConfigDataFacilitieSuppressRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFacilitieSuppressRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFacilitieSuppressRule p1)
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
		if (!SuppressCategorys_.Equals(p1.SuppressCategorys_))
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
		num ^= SuppressCategorys_.GetHashCode();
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
		SuppressCategorys_.WriteTo(p1, _repeated_SuppressCategorys_codec);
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
		num += SuppressCategorys_.CalculateSize(_repeated_SuppressCategorys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFacilitieSuppressRule p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SuppressCategorys_ == CommonFields.DefaultInts)
		{
			SuppressCategorys_ = CommonFields.TempInts;
			SuppressCategorys_.Add(p1.SuppressCategorys_);
			if (SuppressCategorys_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SuppressCategorys_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SuppressCategorys_.Add(p1.SuppressCategorys_);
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
				if (SuppressCategorys_ == CommonFields.DefaultInts)
				{
					SuppressCategorys_ = CommonFields.TempInts;
					SuppressCategorys_.AddEntriesFrom(p1, _repeated_SuppressCategorys_codec);
					if (SuppressCategorys_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SuppressCategorys_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SuppressCategorys_.AddEntriesFrom(p1, _repeated_SuppressCategorys_codec);
				}
				break;
			}
		}
	}
}

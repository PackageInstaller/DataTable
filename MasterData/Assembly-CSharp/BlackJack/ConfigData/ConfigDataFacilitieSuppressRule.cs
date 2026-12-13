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
	public ConfigDataFacilitieSuppressRule(ConfigDataFacilitieSuppressRule _1)
		: this()
	{
		ID_ = _1.ID_;
		SuppressCategorys_ = _1.SuppressCategorys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFacilitieSuppressRule Clone()
	{
		return new ConfigDataFacilitieSuppressRule(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFacilitieSuppressRule);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFacilitieSuppressRule _1)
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
		if (!SuppressCategorys_.Equals(_1.SuppressCategorys_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		SuppressCategorys_.WriteTo(_1, _repeated_SuppressCategorys_codec);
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
		num += SuppressCategorys_.CalculateSize(_repeated_SuppressCategorys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFacilitieSuppressRule _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SuppressCategorys_ == CommonFields.DefaultInts)
		{
			SuppressCategorys_ = CommonFields.TempInts;
			SuppressCategorys_.Add(_1.SuppressCategorys_);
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
			SuppressCategorys_.Add(_1.SuppressCategorys_);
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
				if (SuppressCategorys_ == CommonFields.DefaultInts)
				{
					SuppressCategorys_ = CommonFields.TempInts;
					SuppressCategorys_.AddEntriesFrom(_1, _repeated_SuppressCategorys_codec);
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
					SuppressCategorys_.AddEntriesFrom(_1, _repeated_SuppressCategorys_codec);
				}
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInheritPropertyGroupInfo : IMessage<ConfigDataInheritPropertyGroupInfo>, IMessage, IEquatable<ConfigDataInheritPropertyGroupInfo>, IDeepCloneable<ConfigDataInheritPropertyGroupInfo>
{
	private static readonly MessageParser<ConfigDataInheritPropertyGroupInfo> _parser = new MessageParser<ConfigDataInheritPropertyGroupInfo>(() => new ConfigDataInheritPropertyGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InheritPercentFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InheritPercent_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InheritPercent_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInheritPropertyGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInheritPropertyGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InheritPercent => InheritPercent_;

	[DebuggerNonUserCode]
	public ConfigDataInheritPropertyGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInheritPropertyGroupInfo(ConfigDataInheritPropertyGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InheritPercent_ = _1.InheritPercent_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInheritPropertyGroupInfo Clone()
	{
		return new ConfigDataInheritPropertyGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInheritPropertyGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInheritPropertyGroupInfo _1)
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
		if (!InheritPercent_.Equals(_1.InheritPercent_))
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
		num ^= InheritPercent_.GetHashCode();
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
		InheritPercent_.WriteTo(_1, _repeated_InheritPercent_codec);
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
		num += InheritPercent_.CalculateSize(_repeated_InheritPercent_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInheritPropertyGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (InheritPercent_ == CommonFields.DefaultInts)
		{
			InheritPercent_ = CommonFields.TempInts;
			InheritPercent_.Add(_1.InheritPercent_);
			if (InheritPercent_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InheritPercent_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InheritPercent_.Add(_1.InheritPercent_);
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
				if (InheritPercent_ == CommonFields.DefaultInts)
				{
					InheritPercent_ = CommonFields.TempInts;
					InheritPercent_.AddEntriesFrom(_1, _repeated_InheritPercent_codec);
					if (InheritPercent_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InheritPercent_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InheritPercent_.AddEntriesFrom(_1, _repeated_InheritPercent_codec);
				}
				break;
			}
		}
	}
}

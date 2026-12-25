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
	public ConfigDataInheritPropertyGroupInfo(ConfigDataInheritPropertyGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InheritPercent_ = p1.InheritPercent_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInheritPropertyGroupInfo Clone()
	{
		return new ConfigDataInheritPropertyGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInheritPropertyGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInheritPropertyGroupInfo p1)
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
		if (!InheritPercent_.Equals(p1.InheritPercent_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		InheritPercent_.WriteTo(p1, _repeated_InheritPercent_codec);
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
		num += InheritPercent_.CalculateSize(_repeated_InheritPercent_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInheritPropertyGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InheritPercent_ == CommonFields.DefaultInts)
		{
			InheritPercent_ = CommonFields.TempInts;
			InheritPercent_.Add(p1.InheritPercent_);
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
			InheritPercent_.Add(p1.InheritPercent_);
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
				if (InheritPercent_ == CommonFields.DefaultInts)
				{
					InheritPercent_ = CommonFields.TempInts;
					InheritPercent_.AddEntriesFrom(p1, _repeated_InheritPercent_codec);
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
					InheritPercent_.AddEntriesFrom(p1, _repeated_InheritPercent_codec);
				}
				break;
			}
		}
	}
}

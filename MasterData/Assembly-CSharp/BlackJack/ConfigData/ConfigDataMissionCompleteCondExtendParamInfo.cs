using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMissionCompleteCondExtendParamInfo : IMessage<ConfigDataMissionCompleteCondExtendParamInfo>, IMessage, IEquatable<ConfigDataMissionCompleteCondExtendParamInfo>, IDeepCloneable<ConfigDataMissionCompleteCondExtendParamInfo>
{
	private static readonly MessageParser<ConfigDataMissionCompleteCondExtendParamInfo> _parser = new MessageParser<ConfigDataMissionCompleteCondExtendParamInfo>(() => new ConfigDataMissionCompleteCondExtendParamInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExtendListParamFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExtendListParam_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ExtendListParam_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMissionCompleteCondExtendParamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMissionCompleteCondExtendParamInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ExtendListParam => ExtendListParam_;

	[DebuggerNonUserCode]
	public ConfigDataMissionCompleteCondExtendParamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionCompleteCondExtendParamInfo(ConfigDataMissionCompleteCondExtendParamInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExtendListParam_ = p1.ExtendListParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionCompleteCondExtendParamInfo Clone()
	{
		return new ConfigDataMissionCompleteCondExtendParamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMissionCompleteCondExtendParamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMissionCompleteCondExtendParamInfo p1)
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
		if (!ExtendListParam_.Equals(p1.ExtendListParam_))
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
		num ^= ExtendListParam_.GetHashCode();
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
		ExtendListParam_.WriteTo(p1, _repeated_ExtendListParam_codec);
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
		num += ExtendListParam_.CalculateSize(_repeated_ExtendListParam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMissionCompleteCondExtendParamInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ExtendListParam_ == CommonFields.DefaultInts)
		{
			ExtendListParam_ = CommonFields.TempInts;
			ExtendListParam_.Add(p1.ExtendListParam_);
			if (ExtendListParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtendListParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtendListParam_.Add(p1.ExtendListParam_);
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
				if (ExtendListParam_ == CommonFields.DefaultInts)
				{
					ExtendListParam_ = CommonFields.TempInts;
					ExtendListParam_.AddEntriesFrom(p1, _repeated_ExtendListParam_codec);
					if (ExtendListParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtendListParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtendListParam_.AddEntriesFrom(p1, _repeated_ExtendListParam_codec);
				}
				break;
			}
		}
	}
}

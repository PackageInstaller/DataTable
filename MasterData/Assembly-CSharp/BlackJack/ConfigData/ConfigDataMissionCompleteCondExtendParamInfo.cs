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
	public ConfigDataMissionCompleteCondExtendParamInfo(ConfigDataMissionCompleteCondExtendParamInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ExtendListParam_ = _1.ExtendListParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMissionCompleteCondExtendParamInfo Clone()
	{
		return new ConfigDataMissionCompleteCondExtendParamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMissionCompleteCondExtendParamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMissionCompleteCondExtendParamInfo _1)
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
		if (!ExtendListParam_.Equals(_1.ExtendListParam_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ExtendListParam_.WriteTo(_1, _repeated_ExtendListParam_codec);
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
		num += ExtendListParam_.CalculateSize(_repeated_ExtendListParam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMissionCompleteCondExtendParamInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ExtendListParam_ == CommonFields.DefaultInts)
		{
			ExtendListParam_ = CommonFields.TempInts;
			ExtendListParam_.Add(_1.ExtendListParam_);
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
			ExtendListParam_.Add(_1.ExtendListParam_);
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
				if (ExtendListParam_ == CommonFields.DefaultInts)
				{
					ExtendListParam_ = CommonFields.TempInts;
					ExtendListParam_.AddEntriesFrom(_1, _repeated_ExtendListParam_codec);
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
					ExtendListParam_.AddEntriesFrom(_1, _repeated_ExtendListParam_codec);
				}
				break;
			}
		}
	}
}

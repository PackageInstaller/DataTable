using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonOrderFireInfo : IMessage<ConfigDataRefineDemonOrderFireInfo>, IMessage, IEquatable<ConfigDataRefineDemonOrderFireInfo>, IDeepCloneable<ConfigDataRefineDemonOrderFireInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonOrderFireInfo> _parser = new MessageParser<ConfigDataRefineDemonOrderFireInfo>(() => new ConfigDataRefineDemonOrderFireInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FireLevelFieldNumber = 3;

	private RefineDemonFireLevel FireLevel_;

	public const int RefineTimeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RefineTime_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> RefineTime_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonOrderFireInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonOrderFireInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RefineDemonFireLevel FireLevel
	{
		get
		{
			return FireLevel_;
		}
		set
		{
			FireLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RefineTime => RefineTime_;

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderFireInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderFireInfo(ConfigDataRefineDemonOrderFireInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FireLevel_ = _1.FireLevel_;
		RefineTime_ = _1.RefineTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderFireInfo Clone()
	{
		return new ConfigDataRefineDemonOrderFireInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonOrderFireInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderFireInfo _1)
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
		if (FireLevel != _1.FireLevel)
		{
			return false;
		}
		if (!RefineTime_.Equals(_1.RefineTime_))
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
		if (FireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			num ^= FireLevel.GetHashCode();
		}
		num ^= RefineTime_.GetHashCode();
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
		if (FireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FireLevel);
		}
		RefineTime_.WriteTo(_1, _repeated_RefineTime_codec);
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
		if (FireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FireLevel);
		}
		num += RefineTime_.CalculateSize(_repeated_RefineTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonOrderFireInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FireLevel != RefineDemonFireLevel.RefineDemonFireLevel_Unknow)
		{
			FireLevel = _1.FireLevel;
		}
		if (RefineTime_ == CommonFields.DefaultInts)
		{
			RefineTime_ = CommonFields.TempInts;
			RefineTime_.Add(_1.RefineTime_);
			if (RefineTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RefineTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RefineTime_.Add(_1.RefineTime_);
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
				FireLevel_ = (RefineDemonFireLevel)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (RefineTime_ == CommonFields.DefaultInts)
				{
					RefineTime_ = CommonFields.TempInts;
					RefineTime_.AddEntriesFrom(_1, _repeated_RefineTime_codec);
					if (RefineTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RefineTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RefineTime_.AddEntriesFrom(_1, _repeated_RefineTime_codec);
				}
				break;
			}
		}
	}
}

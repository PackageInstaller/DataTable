using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRefineDemonOrderRecipeFireInfo : IMessage<ConfigDataRefineDemonOrderRecipeFireInfo>, IMessage, IEquatable<ConfigDataRefineDemonOrderRecipeFireInfo>, IDeepCloneable<ConfigDataRefineDemonOrderRecipeFireInfo>
{
	private static readonly MessageParser<ConfigDataRefineDemonOrderRecipeFireInfo> _parser = new MessageParser<ConfigDataRefineDemonOrderRecipeFireInfo>(() => new ConfigDataRefineDemonOrderRecipeFireInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MaterialCountFieldNumber = 3;

	private int MaterialCount_;

	public const int LowFireRefineTimeFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LowFireRefineTime_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LowFireRefineTime_ = CommonFields.DefaultInts;

	public const int MediumFireRefineTimeFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MediumFireRefineTime_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MediumFireRefineTime_ = CommonFields.DefaultInts;

	public const int HighFireRefineTimeFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_HighFireRefineTime_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> HighFireRefineTime_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRefineDemonOrderRecipeFireInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRefineDemonOrderRecipeFireInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MaterialCount
	{
		get
		{
			return MaterialCount_;
		}
		set
		{
			MaterialCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LowFireRefineTime => LowFireRefineTime_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MediumFireRefineTime => MediumFireRefineTime_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HighFireRefineTime => HighFireRefineTime_;

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderRecipeFireInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderRecipeFireInfo(ConfigDataRefineDemonOrderRecipeFireInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MaterialCount_ = _1.MaterialCount_;
		LowFireRefineTime_ = _1.LowFireRefineTime_.Clone();
		MediumFireRefineTime_ = _1.MediumFireRefineTime_.Clone();
		HighFireRefineTime_ = _1.HighFireRefineTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRefineDemonOrderRecipeFireInfo Clone()
	{
		return new ConfigDataRefineDemonOrderRecipeFireInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRefineDemonOrderRecipeFireInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRefineDemonOrderRecipeFireInfo _1)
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
		if (MaterialCount != _1.MaterialCount)
		{
			return false;
		}
		if (!LowFireRefineTime_.Equals(_1.LowFireRefineTime_))
		{
			return false;
		}
		if (!MediumFireRefineTime_.Equals(_1.MediumFireRefineTime_))
		{
			return false;
		}
		if (!HighFireRefineTime_.Equals(_1.HighFireRefineTime_))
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
		if (MaterialCount != 0)
		{
			num ^= MaterialCount.GetHashCode();
		}
		num ^= LowFireRefineTime_.GetHashCode();
		num ^= MediumFireRefineTime_.GetHashCode();
		num ^= HighFireRefineTime_.GetHashCode();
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
		if (MaterialCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MaterialCount);
		}
		LowFireRefineTime_.WriteTo(_1, _repeated_LowFireRefineTime_codec);
		MediumFireRefineTime_.WriteTo(_1, _repeated_MediumFireRefineTime_codec);
		HighFireRefineTime_.WriteTo(_1, _repeated_HighFireRefineTime_codec);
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
		if (MaterialCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaterialCount);
		}
		num += LowFireRefineTime_.CalculateSize(_repeated_LowFireRefineTime_codec);
		num += MediumFireRefineTime_.CalculateSize(_repeated_MediumFireRefineTime_codec);
		num += HighFireRefineTime_.CalculateSize(_repeated_HighFireRefineTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRefineDemonOrderRecipeFireInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MaterialCount != 0)
		{
			MaterialCount = _1.MaterialCount;
		}
		if (LowFireRefineTime_ == CommonFields.DefaultInts)
		{
			LowFireRefineTime_ = CommonFields.TempInts;
			LowFireRefineTime_.Add(_1.LowFireRefineTime_);
			if (LowFireRefineTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LowFireRefineTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LowFireRefineTime_.Add(_1.LowFireRefineTime_);
		}
		if (MediumFireRefineTime_ == CommonFields.DefaultInts)
		{
			MediumFireRefineTime_ = CommonFields.TempInts;
			MediumFireRefineTime_.Add(_1.MediumFireRefineTime_);
			if (MediumFireRefineTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MediumFireRefineTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MediumFireRefineTime_.Add(_1.MediumFireRefineTime_);
		}
		if (HighFireRefineTime_ == CommonFields.DefaultInts)
		{
			HighFireRefineTime_ = CommonFields.TempInts;
			HighFireRefineTime_.Add(_1.HighFireRefineTime_);
			if (HighFireRefineTime_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HighFireRefineTime_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HighFireRefineTime_.Add(_1.HighFireRefineTime_);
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
				MaterialCount = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (LowFireRefineTime_ == CommonFields.DefaultInts)
				{
					LowFireRefineTime_ = CommonFields.TempInts;
					LowFireRefineTime_.AddEntriesFrom(_1, _repeated_LowFireRefineTime_codec);
					if (LowFireRefineTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LowFireRefineTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LowFireRefineTime_.AddEntriesFrom(_1, _repeated_LowFireRefineTime_codec);
				}
				break;
			case 40u:
			case 42u:
				if (MediumFireRefineTime_ == CommonFields.DefaultInts)
				{
					MediumFireRefineTime_ = CommonFields.TempInts;
					MediumFireRefineTime_.AddEntriesFrom(_1, _repeated_MediumFireRefineTime_codec);
					if (MediumFireRefineTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MediumFireRefineTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MediumFireRefineTime_.AddEntriesFrom(_1, _repeated_MediumFireRefineTime_codec);
				}
				break;
			case 48u:
			case 50u:
				if (HighFireRefineTime_ == CommonFields.DefaultInts)
				{
					HighFireRefineTime_ = CommonFields.TempInts;
					HighFireRefineTime_.AddEntriesFrom(_1, _repeated_HighFireRefineTime_codec);
					if (HighFireRefineTime_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HighFireRefineTime_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HighFireRefineTime_.AddEntriesFrom(_1, _repeated_HighFireRefineTime_codec);
				}
				break;
			}
		}
	}
}

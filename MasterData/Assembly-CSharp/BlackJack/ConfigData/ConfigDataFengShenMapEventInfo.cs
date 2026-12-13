using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenMapEventInfo : IMessage<ConfigDataFengShenMapEventInfo>, IMessage, IEquatable<ConfigDataFengShenMapEventInfo>, IDeepCloneable<ConfigDataFengShenMapEventInfo>
{
	private static readonly MessageParser<ConfigDataFengShenMapEventInfo> _parser = new MessageParser<ConfigDataFengShenMapEventInfo>(() => new ConfigDataFengShenMapEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DialogIdFieldNumber = 3;

	private int DialogId_;

	public const int DialogSelectedEffectsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DialogSelectedEffects_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DialogSelectedEffects_ = CommonFields.DefaultInts;

	public const int DialogSelectedEffectLifeTimesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DialogSelectedEffectLifeTimes_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DialogSelectedEffectLifeTimes_ = CommonFields.DefaultInts;

	public const int MustHandleFieldNumber = 6;

	private bool MustHandle_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenMapEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenMapEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DialogSelectedEffects => DialogSelectedEffects_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DialogSelectedEffectLifeTimes => DialogSelectedEffectLifeTimes_;

	[DebuggerNonUserCode]
	public bool MustHandle
	{
		get
		{
			return MustHandle_;
		}
		set
		{
			MustHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenMapEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenMapEventInfo(ConfigDataFengShenMapEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DialogId_ = _1.DialogId_;
		DialogSelectedEffects_ = _1.DialogSelectedEffects_.Clone();
		DialogSelectedEffectLifeTimes_ = _1.DialogSelectedEffectLifeTimes_.Clone();
		MustHandle_ = _1.MustHandle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenMapEventInfo Clone()
	{
		return new ConfigDataFengShenMapEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenMapEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenMapEventInfo _1)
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
		if (DialogId != _1.DialogId)
		{
			return false;
		}
		if (!DialogSelectedEffects_.Equals(_1.DialogSelectedEffects_))
		{
			return false;
		}
		if (!DialogSelectedEffectLifeTimes_.Equals(_1.DialogSelectedEffectLifeTimes_))
		{
			return false;
		}
		if (MustHandle != _1.MustHandle)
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
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
		}
		num ^= DialogSelectedEffects_.GetHashCode();
		num ^= DialogSelectedEffectLifeTimes_.GetHashCode();
		if (MustHandle)
		{
			num ^= MustHandle.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (DialogId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(DialogId);
		}
		DialogSelectedEffects_.WriteTo(_1, _repeated_DialogSelectedEffects_codec);
		DialogSelectedEffectLifeTimes_.WriteTo(_1, _repeated_DialogSelectedEffectLifeTimes_codec);
		if (MustHandle)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(MustHandle);
		}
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
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
		}
		num += DialogSelectedEffects_.CalculateSize(_repeated_DialogSelectedEffects_codec);
		num += DialogSelectedEffectLifeTimes_.CalculateSize(_repeated_DialogSelectedEffectLifeTimes_codec);
		if (MustHandle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenMapEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DialogId != 0)
		{
			DialogId = _1.DialogId;
		}
		if (DialogSelectedEffects_ == CommonFields.DefaultInts)
		{
			DialogSelectedEffects_ = CommonFields.TempInts;
			DialogSelectedEffects_.Add(_1.DialogSelectedEffects_);
			if (DialogSelectedEffects_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DialogSelectedEffects_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DialogSelectedEffects_.Add(_1.DialogSelectedEffects_);
		}
		if (DialogSelectedEffectLifeTimes_ == CommonFields.DefaultInts)
		{
			DialogSelectedEffectLifeTimes_ = CommonFields.TempInts;
			DialogSelectedEffectLifeTimes_.Add(_1.DialogSelectedEffectLifeTimes_);
			if (DialogSelectedEffectLifeTimes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DialogSelectedEffectLifeTimes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DialogSelectedEffectLifeTimes_.Add(_1.DialogSelectedEffectLifeTimes_);
		}
		if (_1.MustHandle)
		{
			MustHandle = _1.MustHandle;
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
				DialogId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DialogSelectedEffects_ == CommonFields.DefaultInts)
				{
					DialogSelectedEffects_ = CommonFields.TempInts;
					DialogSelectedEffects_.AddEntriesFrom(_1, _repeated_DialogSelectedEffects_codec);
					if (DialogSelectedEffects_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DialogSelectedEffects_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DialogSelectedEffects_.AddEntriesFrom(_1, _repeated_DialogSelectedEffects_codec);
				}
				break;
			case 40u:
			case 42u:
				if (DialogSelectedEffectLifeTimes_ == CommonFields.DefaultInts)
				{
					DialogSelectedEffectLifeTimes_ = CommonFields.TempInts;
					DialogSelectedEffectLifeTimes_.AddEntriesFrom(_1, _repeated_DialogSelectedEffectLifeTimes_codec);
					if (DialogSelectedEffectLifeTimes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DialogSelectedEffectLifeTimes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DialogSelectedEffectLifeTimes_.AddEntriesFrom(_1, _repeated_DialogSelectedEffectLifeTimes_codec);
				}
				break;
			case 48u:
				MustHandle = _1.ReadBool();
				break;
			}
		}
	}
}

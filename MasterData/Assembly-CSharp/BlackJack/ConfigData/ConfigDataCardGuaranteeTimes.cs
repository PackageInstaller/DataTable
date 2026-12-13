using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardGuaranteeTimes : IMessage<ConfigDataCardGuaranteeTimes>, IMessage, IEquatable<ConfigDataCardGuaranteeTimes>, IDeepCloneable<ConfigDataCardGuaranteeTimes>
{
	private static readonly MessageParser<ConfigDataCardGuaranteeTimes> _parser = new MessageParser<ConfigDataCardGuaranteeTimes>(() => new ConfigDataCardGuaranteeTimes());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TimesFieldNumber = 3;

	private static readonly FieldCodec<IntPair> _repeated_Times_codec = FieldCodec.ForMessage(26u, IntPair.Parser);

	private RepeatedField<IntPair> Times_ = CommonFields.DefaultIntPairs;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardGuaranteeTimes> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardGuaranteeTimesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<IntPair> Times => Times_;

	[DebuggerNonUserCode]
	public ConfigDataCardGuaranteeTimes()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardGuaranteeTimes(ConfigDataCardGuaranteeTimes _1)
		: this()
	{
		ID_ = _1.ID_;
		Times_ = _1.Times_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardGuaranteeTimes Clone()
	{
		return new ConfigDataCardGuaranteeTimes(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardGuaranteeTimes);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardGuaranteeTimes _1)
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
		if (!Times_.Equals(_1.Times_))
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
		num ^= Times_.GetHashCode();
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
		Times_.WriteTo(_1, _repeated_Times_codec);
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
		num += Times_.CalculateSize(_repeated_Times_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardGuaranteeTimes _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Times_ == CommonFields.DefaultIntPairs)
		{
			Times_ = CommonFields.TempIntPairs;
			Times_.Add(_1.Times_);
			if (Times_.Count != 0)
			{
				CommonFields.TempIntPairs = new RepeatedField<IntPair>();
			}
			else
			{
				Times_ = CommonFields.DefaultIntPairs;
			}
		}
		else
		{
			Times_.Add(_1.Times_);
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
			case 26u:
				if (Times_ == CommonFields.DefaultIntPairs)
				{
					Times_ = CommonFields.TempIntPairs;
					Times_.AddEntriesFrom(_1, _repeated_Times_codec);
					if (Times_.Count != 0)
					{
						CommonFields.TempIntPairs = new RepeatedField<IntPair>();
					}
					else
					{
						Times_ = CommonFields.DefaultIntPairs;
					}
				}
				else
				{
					Times_.AddEntriesFrom(_1, _repeated_Times_codec);
				}
				break;
			}
		}
	}
}

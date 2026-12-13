using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTreasureEventInfo : IMessage<ConfigDataTreasureEventInfo>, IMessage, IEquatable<ConfigDataTreasureEventInfo>, IDeepCloneable<ConfigDataTreasureEventInfo>
{
	private static readonly MessageParser<ConfigDataTreasureEventInfo> _parser = new MessageParser<ConfigDataTreasureEventInfo>(() => new ConfigDataTreasureEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EventIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> EventIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTreasureEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTreasureEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> EventIds => EventIds_;

	[DebuggerNonUserCode]
	public ConfigDataTreasureEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureEventInfo(ConfigDataTreasureEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventIds_ = _1.EventIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTreasureEventInfo Clone()
	{
		return new ConfigDataTreasureEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTreasureEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTreasureEventInfo _1)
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
		if (!EventIds_.Equals(_1.EventIds_))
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
		num ^= EventIds_.GetHashCode();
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
		EventIds_.WriteTo(_1, _repeated_EventIds_codec);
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
		num += EventIds_.CalculateSize(_repeated_EventIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTreasureEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (EventIds_ == CommonFields.DefaultInts)
		{
			EventIds_ = CommonFields.TempInts;
			EventIds_.Add(_1.EventIds_);
			if (EventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventIds_.Add(_1.EventIds_);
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
				if (EventIds_ == CommonFields.DefaultInts)
				{
					EventIds_ = CommonFields.TempInts;
					EventIds_.AddEntriesFrom(_1, _repeated_EventIds_codec);
					if (EventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventIds_.AddEntriesFrom(_1, _repeated_EventIds_codec);
				}
				break;
			}
		}
	}
}

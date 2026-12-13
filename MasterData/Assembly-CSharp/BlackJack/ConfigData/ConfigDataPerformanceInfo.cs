using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPerformanceInfo : IMessage<ConfigDataPerformanceInfo>, IMessage, IEquatable<ConfigDataPerformanceInfo>, IDeepCloneable<ConfigDataPerformanceInfo>
{
	private static readonly MessageParser<ConfigDataPerformanceInfo> _parser = new MessageParser<ConfigDataPerformanceInfo>(() => new ConfigDataPerformanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterPerformances_IDFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharacterPerformances_ID_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharacterPerformances_ID_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPerformanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPerformanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CharacterPerformances_ID => CharacterPerformances_ID_;

	[DebuggerNonUserCode]
	public ConfigDataPerformanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPerformanceInfo(ConfigDataPerformanceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterPerformances_ID_ = _1.CharacterPerformances_ID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPerformanceInfo Clone()
	{
		return new ConfigDataPerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPerformanceInfo _1)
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
		if (!CharacterPerformances_ID_.Equals(_1.CharacterPerformances_ID_))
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
		num ^= CharacterPerformances_ID_.GetHashCode();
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
		CharacterPerformances_ID_.WriteTo(_1, _repeated_CharacterPerformances_ID_codec);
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
		num += CharacterPerformances_ID_.CalculateSize(_repeated_CharacterPerformances_ID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPerformanceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CharacterPerformances_ID_ == CommonFields.DefaultInts)
		{
			CharacterPerformances_ID_ = CommonFields.TempInts;
			CharacterPerformances_ID_.Add(_1.CharacterPerformances_ID_);
			if (CharacterPerformances_ID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharacterPerformances_ID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharacterPerformances_ID_.Add(_1.CharacterPerformances_ID_);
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
				if (CharacterPerformances_ID_ == CommonFields.DefaultInts)
				{
					CharacterPerformances_ID_ = CommonFields.TempInts;
					CharacterPerformances_ID_.AddEntriesFrom(_1, _repeated_CharacterPerformances_ID_codec);
					if (CharacterPerformances_ID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharacterPerformances_ID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharacterPerformances_ID_.AddEntriesFrom(_1, _repeated_CharacterPerformances_ID_codec);
				}
				break;
			}
		}
	}
}

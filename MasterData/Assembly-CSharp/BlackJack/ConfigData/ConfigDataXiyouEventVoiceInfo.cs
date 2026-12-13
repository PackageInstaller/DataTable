using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouEventVoiceInfo : IMessage<ConfigDataXiyouEventVoiceInfo>, IMessage, IEquatable<ConfigDataXiyouEventVoiceInfo>, IDeepCloneable<ConfigDataXiyouEventVoiceInfo>
{
	private static readonly MessageParser<ConfigDataXiyouEventVoiceInfo> _parser = new MessageParser<ConfigDataXiyouEventVoiceInfo>(() => new ConfigDataXiyouEventVoiceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VoicesFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_Voices_codec = FieldCodec.ForString(26u);

	private RepeatedField<string> Voices_ = CommonFields.DefaultStrings;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouEventVoiceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouEventVoiceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> Voices => Voices_;

	[DebuggerNonUserCode]
	public ConfigDataXiyouEventVoiceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouEventVoiceInfo(ConfigDataXiyouEventVoiceInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Voices_ = _1.Voices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouEventVoiceInfo Clone()
	{
		return new ConfigDataXiyouEventVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouEventVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouEventVoiceInfo _1)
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
		if (!Voices_.Equals(_1.Voices_))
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
		num ^= Voices_.GetHashCode();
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
		Voices_.WriteTo(_1, _repeated_Voices_codec);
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
		num += Voices_.CalculateSize(_repeated_Voices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouEventVoiceInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Voices_ == CommonFields.DefaultStrings)
		{
			Voices_ = CommonFields.TempStrings;
			Voices_.Add(_1.Voices_);
			if (Voices_.Count != 0)
			{
				CommonFields.TempStrings = new RepeatedField<string>();
			}
			else
			{
				Voices_ = CommonFields.DefaultStrings;
			}
		}
		else
		{
			Voices_.Add(_1.Voices_);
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
				if (Voices_ == CommonFields.DefaultStrings)
				{
					Voices_ = CommonFields.TempStrings;
					Voices_.AddEntriesFrom(_1, _repeated_Voices_codec);
					if (Voices_.Count != 0)
					{
						CommonFields.TempStrings = new RepeatedField<string>();
					}
					else
					{
						Voices_ = CommonFields.DefaultStrings;
					}
				}
				else
				{
					Voices_.AddEntriesFrom(_1, _repeated_Voices_codec);
				}
				break;
			}
		}
	}
}

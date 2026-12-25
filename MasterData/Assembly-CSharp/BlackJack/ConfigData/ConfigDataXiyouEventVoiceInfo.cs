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
	public ConfigDataXiyouEventVoiceInfo(ConfigDataXiyouEventVoiceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Voices_ = p1.Voices_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouEventVoiceInfo Clone()
	{
		return new ConfigDataXiyouEventVoiceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouEventVoiceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouEventVoiceInfo p1)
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
		if (!Voices_.Equals(p1.Voices_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Voices_.WriteTo(p1, _repeated_Voices_codec);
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
		num += Voices_.CalculateSize(_repeated_Voices_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouEventVoiceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Voices_ == CommonFields.DefaultStrings)
		{
			Voices_ = CommonFields.TempStrings;
			Voices_.Add(p1.Voices_);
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
			Voices_.Add(p1.Voices_);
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
			case 26u:
				if (Voices_ == CommonFields.DefaultStrings)
				{
					Voices_ = CommonFields.TempStrings;
					Voices_.AddEntriesFrom(p1, _repeated_Voices_codec);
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
					Voices_.AddEntriesFrom(p1, _repeated_Voices_codec);
				}
				break;
			}
		}
	}
}

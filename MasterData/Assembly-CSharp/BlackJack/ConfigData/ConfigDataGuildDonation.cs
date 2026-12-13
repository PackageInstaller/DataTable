using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildDonation : IMessage<ConfigDataGuildDonation>, IMessage, IEquatable<ConfigDataGuildDonation>, IDeepCloneable<ConfigDataGuildDonation>
{
	private static readonly MessageParser<ConfigDataGuildDonation> _parser = new MessageParser<ConfigDataGuildDonation>(() => new ConfigDataGuildDonation());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GetExpListFieldNumber = 3;

	private static readonly FieldCodec<DonationData> _repeated_GetExpList_codec = FieldCodec.ForMessage(26u, DonationData.Parser);

	private RepeatedField<DonationData> GetExpList_ = CommonFields.DefaultDonationDatas;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildDonation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildDonationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<DonationData> GetExpList => GetExpList_;

	[DebuggerNonUserCode]
	public ConfigDataGuildDonation()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildDonation(ConfigDataGuildDonation _1)
		: this()
	{
		ID_ = _1.ID_;
		GetExpList_ = _1.GetExpList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildDonation Clone()
	{
		return new ConfigDataGuildDonation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildDonation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildDonation _1)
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
		if (!GetExpList_.Equals(_1.GetExpList_))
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
		num ^= GetExpList_.GetHashCode();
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
		GetExpList_.WriteTo(_1, _repeated_GetExpList_codec);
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
		num += GetExpList_.CalculateSize(_repeated_GetExpList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildDonation _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (GetExpList_ == CommonFields.DefaultDonationDatas)
		{
			GetExpList_ = CommonFields.TempDonationDatas;
			GetExpList_.Add(_1.GetExpList_);
			if (GetExpList_.Count != 0)
			{
				CommonFields.TempDonationDatas = new RepeatedField<DonationData>();
			}
			else
			{
				GetExpList_ = CommonFields.DefaultDonationDatas;
			}
		}
		else
		{
			GetExpList_.Add(_1.GetExpList_);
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
				if (GetExpList_ == CommonFields.DefaultDonationDatas)
				{
					GetExpList_ = CommonFields.TempDonationDatas;
					GetExpList_.AddEntriesFrom(_1, _repeated_GetExpList_codec);
					if (GetExpList_.Count != 0)
					{
						CommonFields.TempDonationDatas = new RepeatedField<DonationData>();
					}
					else
					{
						GetExpList_ = CommonFields.DefaultDonationDatas;
					}
				}
				else
				{
					GetExpList_.AddEntriesFrom(_1, _repeated_GetExpList_codec);
				}
				break;
			}
		}
	}
}

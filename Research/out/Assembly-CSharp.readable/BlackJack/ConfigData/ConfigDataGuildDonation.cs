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
	public ConfigDataGuildDonation(ConfigDataGuildDonation p1)
		: this()
	{
		ID_ = p1.ID_;
		GetExpList_ = p1.GetExpList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildDonation Clone()
	{
		return new ConfigDataGuildDonation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildDonation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildDonation p1)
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
		if (!GetExpList_.Equals(p1.GetExpList_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		GetExpList_.WriteTo(p1, _repeated_GetExpList_codec);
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
		num += GetExpList_.CalculateSize(_repeated_GetExpList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildDonation p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (GetExpList_ == CommonFields.DefaultDonationDatas)
		{
			GetExpList_ = CommonFields.TempDonationDatas;
			GetExpList_.Add(p1.GetExpList_);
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
			GetExpList_.Add(p1.GetExpList_);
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
				if (GetExpList_ == CommonFields.DefaultDonationDatas)
				{
					GetExpList_ = CommonFields.TempDonationDatas;
					GetExpList_.AddEntriesFrom(p1, _repeated_GetExpList_codec);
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
					GetExpList_.AddEntriesFrom(p1, _repeated_GetExpList_codec);
				}
				break;
			}
		}
	}
}

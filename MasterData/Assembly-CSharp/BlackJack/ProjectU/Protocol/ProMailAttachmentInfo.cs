using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMailAttachmentInfo : IMessage<ProMailAttachmentInfo>, IMessage, IEquatable<ProMailAttachmentInfo>, IDeepCloneable<ProMailAttachmentInfo>
{
	private static readonly MessageParser<ProMailAttachmentInfo> _parser = new MessageParser<ProMailAttachmentInfo>(() => new ProMailAttachmentInfo());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int AttachmentFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Attachment_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Attachment_ = new RepeatedField<ProBagItemInfo>();

	public const int AddCurrencyRulesFieldNumber = 3;

	private static readonly FieldCodec<ProAddCurrencyRule> _repeated_AddCurrencyRules_codec = FieldCodec.ForMessage(26u, ProAddCurrencyRule.Parser);

	private readonly RepeatedField<ProAddCurrencyRule> AddCurrencyRules_ = new RepeatedField<ProAddCurrencyRule>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMailAttachmentInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Attachment => Attachment_;

	[DebuggerNonUserCode]
	public RepeatedField<ProAddCurrencyRule> AddCurrencyRules => AddCurrencyRules_;

	[DebuggerNonUserCode]
	public ProMailAttachmentInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMailAttachmentInfo(ProMailAttachmentInfo _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Attachment_ = _1.Attachment_.Clone();
		AddCurrencyRules_ = _1.AddCurrencyRules_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMailAttachmentInfo Clone()
	{
		return new ProMailAttachmentInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMailAttachmentInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMailAttachmentInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!Attachment_.Equals(_1.Attachment_))
		{
			return false;
		}
		if (!AddCurrencyRules_.Equals(_1.AddCurrencyRules_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= Attachment_.GetHashCode();
		num ^= AddCurrencyRules_.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		Attachment_.WriteTo(_1, _repeated_Attachment_codec);
		AddCurrencyRules_.WriteTo(_1, _repeated_AddCurrencyRules_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		num += Attachment_.CalculateSize(_repeated_Attachment_codec);
		num += AddCurrencyRules_.CalculateSize(_repeated_AddCurrencyRules_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMailAttachmentInfo _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			Attachment_.Add(_1.Attachment_);
			AddCurrencyRules_.Add(_1.AddCurrencyRules_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				InstanceId = _1.ReadUInt64();
				break;
			case 18u:
				Attachment_.AddEntriesFrom(_1, _repeated_Attachment_codec);
				break;
			case 26u:
				AddCurrencyRules_.AddEntriesFrom(_1, _repeated_AddCurrencyRules_codec);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMail : IMessage<ProMail>, IMessage, IEquatable<ProMail>, IDeepCloneable<ProMail>
{
	private static readonly MessageParser<ProMail> _parser = new MessageParser<ProMail>(() => new ProMail());

	private UnknownFieldSet _unknownFields;

	public const int MailTypeFieldNumber = 1;

	private int MailType_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int StatusFieldNumber = 3;

	private int Status_;

	public const int SendTimeFieldNumber = 4;

	private long SendTime_;

	public const int TargetTypeIdFieldNumber = 5;

	private int TargetTypeId_;

	public const int ReadedOrGotAttachmentTimeFieldNumber = 6;

	private long ReadedOrGotAttachmentTime_;

	public const int CustomInfoFieldNumber = 7;

	private ProCustomMailInfo CustomInfo_;

	public const int TemplateInfoFieldNumber = 8;

	private ProTemplateMailInfo TemplateInfo_;

	public const int ExtParamsFieldNumber = 9;

	private string ExtParams_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ProMail> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(81);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MailType
	{
		get
		{
			return MailType_;
		}
		set
		{
			MailType_ = value;
		}
	}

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
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SendTime
	{
		get
		{
			return SendTime_;
		}
		set
		{
			SendTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetTypeId
	{
		get
		{
			return TargetTypeId_;
		}
		set
		{
			TargetTypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ReadedOrGotAttachmentTime
	{
		get
		{
			return ReadedOrGotAttachmentTime_;
		}
		set
		{
			ReadedOrGotAttachmentTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCustomMailInfo CustomInfo
	{
		get
		{
			return CustomInfo_;
		}
		set
		{
			CustomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTemplateMailInfo TemplateInfo
	{
		get
		{
			return TemplateInfo_;
		}
		set
		{
			TemplateInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ExtParams
	{
		get
		{
			return ExtParams_;
		}
		set
		{
			ExtParams_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ProMail()
	{
	}

	[DebuggerNonUserCode]
	public ProMail(ProMail _1)
		: this()
	{
		MailType_ = _1.MailType_;
		InstanceId_ = _1.InstanceId_;
		Status_ = _1.Status_;
		SendTime_ = _1.SendTime_;
		TargetTypeId_ = _1.TargetTypeId_;
		ReadedOrGotAttachmentTime_ = _1.ReadedOrGotAttachmentTime_;
		CustomInfo_ = ((_1.CustomInfo_ != null) ? _1.CustomInfo_.Clone() : null);
		TemplateInfo_ = ((_1.TemplateInfo_ != null) ? _1.TemplateInfo_.Clone() : null);
		ExtParams_ = _1.ExtParams_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMail Clone()
	{
		return new ProMail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMail);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMail _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MailType != _1.MailType)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (Status != _1.Status)
		{
			return false;
		}
		if (SendTime != _1.SendTime)
		{
			return false;
		}
		if (TargetTypeId != _1.TargetTypeId)
		{
			return false;
		}
		if (ReadedOrGotAttachmentTime != _1.ReadedOrGotAttachmentTime)
		{
			return false;
		}
		if (!object.Equals(CustomInfo, _1.CustomInfo))
		{
			return false;
		}
		if (!object.Equals(TemplateInfo, _1.TemplateInfo))
		{
			return false;
		}
		if (ExtParams != _1.ExtParams)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MailType != 0)
		{
			num ^= MailType.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (SendTime != 0L)
		{
			num ^= SendTime.GetHashCode();
		}
		if (TargetTypeId != 0)
		{
			num ^= TargetTypeId.GetHashCode();
		}
		if (ReadedOrGotAttachmentTime != 0L)
		{
			num ^= ReadedOrGotAttachmentTime.GetHashCode();
		}
		if (CustomInfo_ != null)
		{
			num ^= CustomInfo.GetHashCode();
		}
		if (TemplateInfo_ != null)
		{
			num ^= TemplateInfo.GetHashCode();
		}
		if (ExtParams.Length != 0)
		{
			num ^= ExtParams.GetHashCode();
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
		if (MailType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MailType);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (Status != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Status);
		}
		if (SendTime != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(SendTime);
		}
		if (TargetTypeId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TargetTypeId);
		}
		if (ReadedOrGotAttachmentTime != 0L)
		{
			_1.WriteRawTag(48);
			_1.WriteInt64(ReadedOrGotAttachmentTime);
		}
		if (CustomInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(CustomInfo);
		}
		if (TemplateInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(TemplateInfo);
		}
		if (ExtParams.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(ExtParams);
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
		if (MailType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailType);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (SendTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SendTime);
		}
		if (TargetTypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetTypeId);
		}
		if (ReadedOrGotAttachmentTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReadedOrGotAttachmentTime);
		}
		if (CustomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CustomInfo);
		}
		if (TemplateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TemplateInfo);
		}
		if (ExtParams.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ExtParams);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMail _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.MailType != 0)
		{
			MailType = _1.MailType;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.Status != 0)
		{
			Status = _1.Status;
		}
		if (_1.SendTime != 0L)
		{
			SendTime = _1.SendTime;
		}
		if (_1.TargetTypeId != 0)
		{
			TargetTypeId = _1.TargetTypeId;
		}
		if (_1.ReadedOrGotAttachmentTime != 0L)
		{
			ReadedOrGotAttachmentTime = _1.ReadedOrGotAttachmentTime;
		}
		if (_1.CustomInfo_ != null)
		{
			if (CustomInfo_ == null)
			{
				CustomInfo_ = new ProCustomMailInfo();
			}
			CustomInfo.MergeFrom(_1.CustomInfo);
		}
		if (_1.TemplateInfo_ != null)
		{
			if (TemplateInfo_ == null)
			{
				TemplateInfo_ = new ProTemplateMailInfo();
			}
			TemplateInfo.MergeFrom(_1.TemplateInfo);
		}
		if (_1.ExtParams.Length != 0)
		{
			ExtParams = _1.ExtParams;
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
			case 8u:
				MailType = _1.ReadInt32();
				break;
			case 16u:
				InstanceId = _1.ReadUInt64();
				break;
			case 24u:
				Status = _1.ReadInt32();
				break;
			case 32u:
				SendTime = _1.ReadInt64();
				break;
			case 40u:
				TargetTypeId = _1.ReadInt32();
				break;
			case 48u:
				ReadedOrGotAttachmentTime = _1.ReadInt64();
				break;
			case 58u:
				if (CustomInfo_ == null)
				{
					CustomInfo_ = new ProCustomMailInfo();
				}
				_1.ReadMessage(CustomInfo_);
				break;
			case 66u:
				if (TemplateInfo_ == null)
				{
					TemplateInfo_ = new ProTemplateMailInfo();
				}
				_1.ReadMessage(TemplateInfo_);
				break;
			case 74u:
				ExtParams = _1.ReadString();
				break;
			}
		}
	}
}

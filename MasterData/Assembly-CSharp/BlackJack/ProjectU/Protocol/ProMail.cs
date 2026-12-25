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
	public ProMail(ProMail p1)
		: this()
	{
		MailType_ = p1.MailType_;
		InstanceId_ = p1.InstanceId_;
		Status_ = p1.Status_;
		SendTime_ = p1.SendTime_;
		TargetTypeId_ = p1.TargetTypeId_;
		ReadedOrGotAttachmentTime_ = p1.ReadedOrGotAttachmentTime_;
		CustomInfo_ = ((p1.CustomInfo_ != null) ? p1.CustomInfo_.Clone() : null);
		TemplateInfo_ = ((p1.TemplateInfo_ != null) ? p1.TemplateInfo_.Clone() : null);
		ExtParams_ = p1.ExtParams_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMail Clone()
	{
		return new ProMail(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMail);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMail p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MailType != p1.MailType)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (SendTime != p1.SendTime)
		{
			return false;
		}
		if (TargetTypeId != p1.TargetTypeId)
		{
			return false;
		}
		if (ReadedOrGotAttachmentTime != p1.ReadedOrGotAttachmentTime)
		{
			return false;
		}
		if (!object.Equals(CustomInfo, p1.CustomInfo))
		{
			return false;
		}
		if (!object.Equals(TemplateInfo, p1.TemplateInfo))
		{
			return false;
		}
		if (ExtParams != p1.ExtParams)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MailType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MailType);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(InstanceId);
		}
		if (Status != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Status);
		}
		if (SendTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(SendTime);
		}
		if (TargetTypeId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TargetTypeId);
		}
		if (ReadedOrGotAttachmentTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(ReadedOrGotAttachmentTime);
		}
		if (CustomInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(CustomInfo);
		}
		if (TemplateInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(TemplateInfo);
		}
		if (ExtParams.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(ExtParams);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProMail p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.MailType != 0)
		{
			MailType = p1.MailType;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.Status != 0)
		{
			Status = p1.Status;
		}
		if (p1.SendTime != 0L)
		{
			SendTime = p1.SendTime;
		}
		if (p1.TargetTypeId != 0)
		{
			TargetTypeId = p1.TargetTypeId;
		}
		if (p1.ReadedOrGotAttachmentTime != 0L)
		{
			ReadedOrGotAttachmentTime = p1.ReadedOrGotAttachmentTime;
		}
		if (p1.CustomInfo_ != null)
		{
			if (CustomInfo_ == null)
			{
				CustomInfo_ = new ProCustomMailInfo();
			}
			CustomInfo.MergeFrom(p1.CustomInfo);
		}
		if (p1.TemplateInfo_ != null)
		{
			if (TemplateInfo_ == null)
			{
				TemplateInfo_ = new ProTemplateMailInfo();
			}
			TemplateInfo.MergeFrom(p1.TemplateInfo);
		}
		if (p1.ExtParams.Length != 0)
		{
			ExtParams = p1.ExtParams;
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
			case 8u:
				MailType = p1.ReadInt32();
				break;
			case 16u:
				InstanceId = p1.ReadUInt64();
				break;
			case 24u:
				Status = p1.ReadInt32();
				break;
			case 32u:
				SendTime = p1.ReadInt64();
				break;
			case 40u:
				TargetTypeId = p1.ReadInt32();
				break;
			case 48u:
				ReadedOrGotAttachmentTime = p1.ReadInt64();
				break;
			case 58u:
				if (CustomInfo_ == null)
				{
					CustomInfo_ = new ProCustomMailInfo();
				}
				p1.ReadMessage(CustomInfo_);
				break;
			case 66u:
				if (TemplateInfo_ == null)
				{
					TemplateInfo_ = new ProTemplateMailInfo();
				}
				p1.ReadMessage(TemplateInfo_);
				break;
			case 74u:
				ExtParams = p1.ReadString();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCustomMailInfo : IMessage<ProCustomMailInfo>, IMessage, IEquatable<ProCustomMailInfo>, IDeepCloneable<ProCustomMailInfo>
{
	private static readonly MessageParser<ProCustomMailInfo> _parser = new MessageParser<ProCustomMailInfo>(() => new ProCustomMailInfo());

	private UnknownFieldSet _unknownFields;

	public const int TitleFieldNumber = 1;

	private string Title_ = "";

	public const int ContentFieldNumber = 2;

	private string Content_ = "";

	public const int ExpiredTimeFieldNumber = 3;

	private uint ExpiredTime_;

	public const int ReadExpiredTimeFieldNumber = 4;

	private uint ReadExpiredTime_;

	public const int GotDeletedFieldNumber = 5;

	private bool GotDeleted_;

	public const int JumpFuncTypeFieldNumber = 6;

	private int JumpFuncType_;

	public const int AttachmentsFieldNumber = 7;

	private static readonly FieldCodec<ProItemInfo> _repeated_Attachments_codec = FieldCodec.ForMessage(58u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> Attachments_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCustomMailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Title
	{
		get
		{
			return Title_;
		}
		set
		{
			Title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Content
	{
		get
		{
			return Content_;
		}
		set
		{
			Content_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ExpiredTime
	{
		get
		{
			return ExpiredTime_;
		}
		set
		{
			ExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ReadExpiredTime
	{
		get
		{
			return ReadExpiredTime_;
		}
		set
		{
			ReadExpiredTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GotDeleted
	{
		get
		{
			return GotDeleted_;
		}
		set
		{
			GotDeleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JumpFuncType
	{
		get
		{
			return JumpFuncType_;
		}
		set
		{
			JumpFuncType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> Attachments => Attachments_;

	[DebuggerNonUserCode]
	public ProCustomMailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCustomMailInfo(ProCustomMailInfo p1)
		: this()
	{
		Title_ = p1.Title_;
		Content_ = p1.Content_;
		ExpiredTime_ = p1.ExpiredTime_;
		ReadExpiredTime_ = p1.ReadExpiredTime_;
		GotDeleted_ = p1.GotDeleted_;
		JumpFuncType_ = p1.JumpFuncType_;
		Attachments_ = p1.Attachments_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCustomMailInfo Clone()
	{
		return new ProCustomMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCustomMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCustomMailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Title != p1.Title)
		{
			return false;
		}
		if (Content != p1.Content)
		{
			return false;
		}
		if (ExpiredTime != p1.ExpiredTime)
		{
			return false;
		}
		if (ReadExpiredTime != p1.ReadExpiredTime)
		{
			return false;
		}
		if (GotDeleted != p1.GotDeleted)
		{
			return false;
		}
		if (JumpFuncType != p1.JumpFuncType)
		{
			return false;
		}
		if (!Attachments_.Equals(p1.Attachments_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (ExpiredTime != 0)
		{
			num ^= ExpiredTime.GetHashCode();
		}
		if (ReadExpiredTime != 0)
		{
			num ^= ReadExpiredTime.GetHashCode();
		}
		if (GotDeleted)
		{
			num ^= GotDeleted.GetHashCode();
		}
		if (JumpFuncType != 0)
		{
			num ^= JumpFuncType.GetHashCode();
		}
		num ^= Attachments_.GetHashCode();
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
		if (Title.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(Title);
		}
		if (Content.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Content);
		}
		if (ExpiredTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteUInt32(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteUInt32(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(GotDeleted);
		}
		if (JumpFuncType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(JumpFuncType);
		}
		Attachments_.WriteTo(p1, _repeated_Attachments_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (ExpiredTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			num += 2;
		}
		if (JumpFuncType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JumpFuncType);
		}
		num += Attachments_.CalculateSize(_repeated_Attachments_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCustomMailInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Title.Length != 0)
			{
				Title = p1.Title;
			}
			if (p1.Content.Length != 0)
			{
				Content = p1.Content;
			}
			if (p1.ExpiredTime != 0)
			{
				ExpiredTime = p1.ExpiredTime;
			}
			if (p1.ReadExpiredTime != 0)
			{
				ReadExpiredTime = p1.ReadExpiredTime;
			}
			if (p1.GotDeleted)
			{
				GotDeleted = p1.GotDeleted;
			}
			if (p1.JumpFuncType != 0)
			{
				JumpFuncType = p1.JumpFuncType;
			}
			Attachments_.Add(p1.Attachments_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 10u:
				Title = p1.ReadString();
				break;
			case 18u:
				Content = p1.ReadString();
				break;
			case 24u:
				ExpiredTime = p1.ReadUInt32();
				break;
			case 32u:
				ReadExpiredTime = p1.ReadUInt32();
				break;
			case 40u:
				GotDeleted = p1.ReadBool();
				break;
			case 48u:
				JumpFuncType = p1.ReadInt32();
				break;
			case 58u:
				Attachments_.AddEntriesFrom(p1, _repeated_Attachments_codec);
				break;
			}
		}
	}
}

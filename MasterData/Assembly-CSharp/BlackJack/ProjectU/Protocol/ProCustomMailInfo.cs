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
	public ProCustomMailInfo(ProCustomMailInfo _1)
		: this()
	{
		Title_ = _1.Title_;
		Content_ = _1.Content_;
		ExpiredTime_ = _1.ExpiredTime_;
		ReadExpiredTime_ = _1.ReadExpiredTime_;
		GotDeleted_ = _1.GotDeleted_;
		JumpFuncType_ = _1.JumpFuncType_;
		Attachments_ = _1.Attachments_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCustomMailInfo Clone()
	{
		return new ProCustomMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCustomMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCustomMailInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Title != _1.Title)
		{
			return false;
		}
		if (Content != _1.Content)
		{
			return false;
		}
		if (ExpiredTime != _1.ExpiredTime)
		{
			return false;
		}
		if (ReadExpiredTime != _1.ReadExpiredTime)
		{
			return false;
		}
		if (GotDeleted != _1.GotDeleted)
		{
			return false;
		}
		if (JumpFuncType != _1.JumpFuncType)
		{
			return false;
		}
		if (!Attachments_.Equals(_1.Attachments_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Title.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Title);
		}
		if (Content.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Content);
		}
		if (ExpiredTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteUInt32(ExpiredTime);
		}
		if (ReadExpiredTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteUInt32(ReadExpiredTime);
		}
		if (GotDeleted)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(GotDeleted);
		}
		if (JumpFuncType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(JumpFuncType);
		}
		Attachments_.WriteTo(_1, _repeated_Attachments_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProCustomMailInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Title.Length != 0)
			{
				Title = _1.Title;
			}
			if (_1.Content.Length != 0)
			{
				Content = _1.Content;
			}
			if (_1.ExpiredTime != 0)
			{
				ExpiredTime = _1.ExpiredTime;
			}
			if (_1.ReadExpiredTime != 0)
			{
				ReadExpiredTime = _1.ReadExpiredTime;
			}
			if (_1.GotDeleted)
			{
				GotDeleted = _1.GotDeleted;
			}
			if (_1.JumpFuncType != 0)
			{
				JumpFuncType = _1.JumpFuncType;
			}
			Attachments_.Add(_1.Attachments_);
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
			case 10u:
				Title = _1.ReadString();
				break;
			case 18u:
				Content = _1.ReadString();
				break;
			case 24u:
				ExpiredTime = _1.ReadUInt32();
				break;
			case 32u:
				ReadExpiredTime = _1.ReadUInt32();
				break;
			case 40u:
				GotDeleted = _1.ReadBool();
				break;
			case 48u:
				JumpFuncType = _1.ReadInt32();
				break;
			case 58u:
				Attachments_.AddEntriesFrom(_1, _repeated_Attachments_codec);
				break;
			}
		}
	}
}

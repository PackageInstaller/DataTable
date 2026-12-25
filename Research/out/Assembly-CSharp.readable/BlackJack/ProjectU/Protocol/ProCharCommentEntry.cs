using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharCommentEntry : IMessage<ProCharCommentEntry>, IMessage, IEquatable<ProCharCommentEntry>, IDeepCloneable<ProCharCommentEntry>
{
	private static readonly MessageParser<ProCharCommentEntry> _parser = new MessageParser<ProCharCommentEntry>(() => new ProCharCommentEntry());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int ContentFieldNumber = 2;

	private string Content_ = "";

	public const int UserIdFieldNumber = 3;

	private string UserId_ = "";

	public const int NameFieldNumber = 4;

	private string Name_ = "";

	public const int LevelFieldNumber = 5;

	private int Level_;

	public const int LikeNumsFieldNumber = 6;

	private int LikeNums_;

	public const int CommentTimeFieldNumber = 7;

	private long CommentTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCharCommentEntry> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(140);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LikeNums
	{
		get
		{
			return LikeNums_;
		}
		set
		{
			LikeNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CommentTime
	{
		get
		{
			return CommentTime_;
		}
		set
		{
			CommentTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCharCommentEntry()
	{
	}

	[DebuggerNonUserCode]
	public ProCharCommentEntry(ProCharCommentEntry p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Content_ = p1.Content_;
		UserId_ = p1.UserId_;
		Name_ = p1.Name_;
		Level_ = p1.Level_;
		LikeNums_ = p1.LikeNums_;
		CommentTime_ = p1.CommentTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharCommentEntry Clone()
	{
		return new ProCharCommentEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharCommentEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharCommentEntry p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Content != p1.Content)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (Name != p1.Name)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (LikeNums != p1.LikeNums)
		{
			return false;
		}
		if (CommentTime != p1.CommentTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (LikeNums != 0)
		{
			num ^= LikeNums.GetHashCode();
		}
		if (CommentTime != 0L)
		{
			num ^= CommentTime.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (Content.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(Content);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Name);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Level);
		}
		if (LikeNums != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LikeNums);
		}
		if (CommentTime != 0L)
		{
			p1.WriteRawTag(56);
			p1.WriteInt64(CommentTime);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (LikeNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikeNums);
		}
		if (CommentTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CommentTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharCommentEntry p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Content.Length != 0)
			{
				Content = p1.Content;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.LikeNums != 0)
			{
				LikeNums = p1.LikeNums;
			}
			if (p1.CommentTime != 0L)
			{
				CommentTime = p1.CommentTime;
			}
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
			case 8u:
				InstanceId = p1.ReadUInt64();
				break;
			case 18u:
				Content = p1.ReadString();
				break;
			case 26u:
				UserId = p1.ReadString();
				break;
			case 34u:
				Name = p1.ReadString();
				break;
			case 40u:
				Level = p1.ReadInt32();
				break;
			case 48u:
				LikeNums = p1.ReadInt32();
				break;
			case 56u:
				CommentTime = p1.ReadInt64();
				break;
			}
		}
	}
}

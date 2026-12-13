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
	public ProCharCommentEntry(ProCharCommentEntry _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Content_ = _1.Content_;
		UserId_ = _1.UserId_;
		Name_ = _1.Name_;
		Level_ = _1.Level_;
		LikeNums_ = _1.LikeNums_;
		CommentTime_ = _1.CommentTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharCommentEntry Clone()
	{
		return new ProCharCommentEntry(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharCommentEntry);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharCommentEntry _1)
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
		if (Content != _1.Content)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (LikeNums != _1.LikeNums)
		{
			return false;
		}
		if (CommentTime != _1.CommentTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (Content.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Content);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(UserId);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Name);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Level);
		}
		if (LikeNums != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(LikeNums);
		}
		if (CommentTime != 0L)
		{
			_1.WriteRawTag(56);
			_1.WriteInt64(CommentTime);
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
	public void MergeFrom(ProCharCommentEntry _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.Content.Length != 0)
			{
				Content = _1.Content;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.LikeNums != 0)
			{
				LikeNums = _1.LikeNums;
			}
			if (_1.CommentTime != 0L)
			{
				CommentTime = _1.CommentTime;
			}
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
				Content = _1.ReadString();
				break;
			case 26u:
				UserId = _1.ReadString();
				break;
			case 34u:
				Name = _1.ReadString();
				break;
			case 40u:
				Level = _1.ReadInt32();
				break;
			case 48u:
				LikeNums = _1.ReadInt32();
				break;
			case 56u:
				CommentTime = _1.ReadInt64();
				break;
			}
		}
	}
}

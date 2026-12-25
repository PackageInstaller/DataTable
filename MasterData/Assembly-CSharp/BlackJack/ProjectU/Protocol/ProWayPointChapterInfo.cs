using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWayPointChapterInfo : IMessage<ProWayPointChapterInfo>, IMessage, IEquatable<ProWayPointChapterInfo>, IDeepCloneable<ProWayPointChapterInfo>
{
	private static readonly MessageParser<ProWayPointChapterInfo> _parser = new MessageParser<ProWayPointChapterInfo>(() => new ProWayPointChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	public const int OnceUnlockFieldNumber = 2;

	private bool OnceUnlock_;

	public const int IsCompletedFieldNumber = 3;

	private bool IsCompleted_;

	public const int IsRewardReceivedFieldNumber = 4;

	private bool IsRewardReceived_;

	[DebuggerNonUserCode]
	public static MessageParser<ProWayPointChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OnceUnlock
	{
		get
		{
			return OnceUnlock_;
		}
		set
		{
			OnceUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCompleted
	{
		get
		{
			return IsCompleted_;
		}
		set
		{
			IsCompleted_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRewardReceived
	{
		get
		{
			return IsRewardReceived_;
		}
		set
		{
			IsRewardReceived_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProWayPointChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWayPointChapterInfo(ProWayPointChapterInfo p1)
		: this()
	{
		ChapterId_ = p1.ChapterId_;
		OnceUnlock_ = p1.OnceUnlock_;
		IsCompleted_ = p1.IsCompleted_;
		IsRewardReceived_ = p1.IsRewardReceived_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWayPointChapterInfo Clone()
	{
		return new ProWayPointChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWayPointChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWayPointChapterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (OnceUnlock != p1.OnceUnlock)
		{
			return false;
		}
		if (IsCompleted != p1.IsCompleted)
		{
			return false;
		}
		if (IsRewardReceived != p1.IsRewardReceived)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		if (OnceUnlock)
		{
			num ^= OnceUnlock.GetHashCode();
		}
		if (IsCompleted)
		{
			num ^= IsCompleted.GetHashCode();
		}
		if (IsRewardReceived)
		{
			num ^= IsRewardReceived.GetHashCode();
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
		if (ChapterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChapterId);
		}
		if (OnceUnlock)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(OnceUnlock);
		}
		if (IsCompleted)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsCompleted);
		}
		if (IsRewardReceived)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsRewardReceived);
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
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (OnceUnlock)
		{
			num += 2;
		}
		if (IsCompleted)
		{
			num += 2;
		}
		if (IsRewardReceived)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWayPointChapterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
			}
			if (p1.OnceUnlock)
			{
				OnceUnlock = p1.OnceUnlock;
			}
			if (p1.IsCompleted)
			{
				IsCompleted = p1.IsCompleted;
			}
			if (p1.IsRewardReceived)
			{
				IsRewardReceived = p1.IsRewardReceived;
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
				ChapterId = p1.ReadInt32();
				break;
			case 16u:
				OnceUnlock = p1.ReadBool();
				break;
			case 24u:
				IsCompleted = p1.ReadBool();
				break;
			case 32u:
				IsRewardReceived = p1.ReadBool();
				break;
			}
		}
	}
}

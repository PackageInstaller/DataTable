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
	public ProWayPointChapterInfo(ProWayPointChapterInfo _1)
		: this()
	{
		ChapterId_ = _1.ChapterId_;
		OnceUnlock_ = _1.OnceUnlock_;
		IsCompleted_ = _1.IsCompleted_;
		IsRewardReceived_ = _1.IsRewardReceived_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWayPointChapterInfo Clone()
	{
		return new ProWayPointChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProWayPointChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWayPointChapterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		if (OnceUnlock != _1.OnceUnlock)
		{
			return false;
		}
		if (IsCompleted != _1.IsCompleted)
		{
			return false;
		}
		if (IsRewardReceived != _1.IsRewardReceived)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ChapterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChapterId);
		}
		if (OnceUnlock)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(OnceUnlock);
		}
		if (IsCompleted)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsCompleted);
		}
		if (IsRewardReceived)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsRewardReceived);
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
	public void MergeFrom(ProWayPointChapterInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
			}
			if (_1.OnceUnlock)
			{
				OnceUnlock = _1.OnceUnlock;
			}
			if (_1.IsCompleted)
			{
				IsCompleted = _1.IsCompleted;
			}
			if (_1.IsRewardReceived)
			{
				IsRewardReceived = _1.IsRewardReceived;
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
				ChapterId = _1.ReadInt32();
				break;
			case 16u:
				OnceUnlock = _1.ReadBool();
				break;
			case 24u:
				IsCompleted = _1.ReadBool();
				break;
			case 32u:
				IsRewardReceived = _1.ReadBool();
				break;
			}
		}
	}
}

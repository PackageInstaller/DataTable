using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LevelDanmakuPostReq : IMessage<LevelDanmakuPostReq>, IMessage, IEquatable<LevelDanmakuPostReq>, IDeepCloneable<LevelDanmakuPostReq>
{
	private static readonly MessageParser<LevelDanmakuPostReq> _parser = new MessageParser<LevelDanmakuPostReq>(() => new LevelDanmakuPostReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 2;

	private int BattleSceneId_;

	public const int EntryFieldNumber = 3;

	private ProPostDanmakuEntry Entry_;

	[DebuggerNonUserCode]
	public static MessageParser<LevelDanmakuPostReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DanmakuReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPostDanmakuEntry Entry
	{
		get
		{
			return Entry_;
		}
		set
		{
			Entry_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostReq()
	{
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostReq(LevelDanmakuPostReq _1)
		: this()
	{
		BattleType_ = _1.BattleType_;
		BattleSceneId_ = _1.BattleSceneId_;
		Entry_ = ((_1.Entry_ != null) ? _1.Entry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LevelDanmakuPostReq Clone()
	{
		return new LevelDanmakuPostReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LevelDanmakuPostReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LevelDanmakuPostReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (!object.Equals(Entry, _1.Entry))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (Entry_ != null)
		{
			num ^= Entry.GetHashCode();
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
		if (BattleType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleSceneId);
		}
		if (Entry_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Entry);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (Entry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Entry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LevelDanmakuPostReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.Entry_ != null)
		{
			if (Entry_ == null)
			{
				Entry_ = new ProPostDanmakuEntry();
			}
			Entry.MergeFrom(_1.Entry);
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
				BattleType = _1.ReadInt32();
				break;
			case 16u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 26u:
				if (Entry_ == null)
				{
					Entry_ = new ProPostDanmakuEntry();
				}
				_1.ReadMessage(Entry_);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryStoryBattleStartReq : IMessage<MotseTheoryStoryBattleStartReq>, IMessage, IEquatable<MotseTheoryStoryBattleStartReq>, IDeepCloneable<MotseTheoryStoryBattleStartReq>
{
	private static readonly MessageParser<MotseTheoryStoryBattleStartReq> _parser = new MessageParser<MotseTheoryStoryBattleStartReq>(() => new MotseTheoryStoryBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryStoryBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MotseTheoryStoryBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryStoryBattleStartReq(MotseTheoryStoryBattleStartReq _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryStoryBattleStartReq Clone()
	{
		return new MotseTheoryStoryBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MotseTheoryStoryBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryStoryBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryStoryBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				LevelId = _1.ReadInt32();
			}
		}
	}
}

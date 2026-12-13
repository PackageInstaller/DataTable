using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryBossBattleStartReq : IMessage<MotseTheoryBossBattleStartReq>, IMessage, IEquatable<MotseTheoryBossBattleStartReq>, IDeepCloneable<MotseTheoryBossBattleStartReq>
{
	private static readonly MessageParser<MotseTheoryBossBattleStartReq> _parser = new MessageParser<MotseTheoryBossBattleStartReq>(() => new MotseTheoryBossBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int BossBattleIdFieldNumber = 2;

	private int BossBattleId_;

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryBossBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossBattleId
	{
		get
		{
			return BossBattleId_;
		}
		set
		{
			BossBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartReq(MotseTheoryBossBattleStartReq _1)
		: this()
	{
		Type_ = _1.Type_;
		BossBattleId_ = _1.BossBattleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartReq Clone()
	{
		return new MotseTheoryBossBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MotseTheoryBossBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryBossBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (BossBattleId != _1.BossBattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (BossBattleId != 0)
		{
			num ^= BossBattleId.GetHashCode();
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
		if (Type != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Type);
		}
		if (BossBattleId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BossBattleId);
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
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (BossBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MotseTheoryBossBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.BossBattleId != 0)
			{
				BossBattleId = _1.BossBattleId;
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
				Type = _1.ReadInt32();
				break;
			case 16u:
				BossBattleId = _1.ReadInt32();
				break;
			}
		}
	}
}

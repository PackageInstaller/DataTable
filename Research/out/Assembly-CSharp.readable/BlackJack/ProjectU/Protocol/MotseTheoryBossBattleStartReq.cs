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
	public MotseTheoryBossBattleStartReq(MotseTheoryBossBattleStartReq p1)
		: this()
	{
		Type_ = p1.Type_;
		BossBattleId_ = p1.BossBattleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleStartReq Clone()
	{
		return new MotseTheoryBossBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MotseTheoryBossBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryBossBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (BossBattleId != p1.BossBattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Type != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Type);
		}
		if (BossBattleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossBattleId);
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
	public void MergeFrom(MotseTheoryBossBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.Type != 0)
			{
				Type = p1.Type;
			}
			if (p1.BossBattleId != 0)
			{
				BossBattleId = p1.BossBattleId;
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
				Type = p1.ReadInt32();
				break;
			case 16u:
				BossBattleId = p1.ReadInt32();
				break;
			}
		}
	}
}

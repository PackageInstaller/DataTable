using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenPVPCancelMatchingReq : IMessage<SouShenPVPCancelMatchingReq>, IMessage, IEquatable<SouShenPVPCancelMatchingReq>, IDeepCloneable<SouShenPVPCancelMatchingReq>
{
	private static readonly MessageParser<SouShenPVPCancelMatchingReq> _parser = new MessageParser<SouShenPVPCancelMatchingReq>(() => new SouShenPVPCancelMatchingReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenPVPCancelMatchingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(60);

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
	public SouShenPVPCancelMatchingReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenPVPCancelMatchingReq(SouShenPVPCancelMatchingReq p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenPVPCancelMatchingReq Clone()
	{
		return new SouShenPVPCancelMatchingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenPVPCancelMatchingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenPVPCancelMatchingReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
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
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenPVPCancelMatchingReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				BattleType = p1.ReadInt32();
			}
		}
	}
}

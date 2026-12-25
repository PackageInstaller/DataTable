using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattlePassBuyLevelReq : IMessage<BattlePassBuyLevelReq>, IMessage, IEquatable<BattlePassBuyLevelReq>, IDeepCloneable<BattlePassBuyLevelReq>
{
	private static readonly MessageParser<BattlePassBuyLevelReq> _parser = new MessageParser<BattlePassBuyLevelReq>(() => new BattlePassBuyLevelReq());

	private UnknownFieldSet _unknownFields;

	public const int TargetLevelFieldNumber = 1;

	private int TargetLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassBuyLevelReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TargetLevel
	{
		get
		{
			return TargetLevel_;
		}
		set
		{
			TargetLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelReq()
	{
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelReq(BattlePassBuyLevelReq p1)
		: this()
	{
		TargetLevel_ = p1.TargetLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelReq Clone()
	{
		return new BattlePassBuyLevelReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattlePassBuyLevelReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassBuyLevelReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TargetLevel != p1.TargetLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TargetLevel != 0)
		{
			num ^= TargetLevel.GetHashCode();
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
		if (TargetLevel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TargetLevel);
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
		if (TargetLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattlePassBuyLevelReq p1)
	{
		if (p1 != null)
		{
			if (p1.TargetLevel != 0)
			{
				TargetLevel = p1.TargetLevel;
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
				TargetLevel = p1.ReadInt32();
			}
		}
	}
}

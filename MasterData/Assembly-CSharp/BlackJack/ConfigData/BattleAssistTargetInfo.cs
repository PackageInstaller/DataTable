using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleAssistTargetInfo : IMessage<BattleAssistTargetInfo>, IMessage, IEquatable<BattleAssistTargetInfo>, IDeepCloneable<BattleAssistTargetInfo>
{
	private static readonly MessageParser<BattleAssistTargetInfo> _parser = new MessageParser<BattleAssistTargetInfo>(() => new BattleAssistTargetInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattleAssistIdFieldNumber = 1;

	private int BattleAssistId_;

	public const int TargetTypeFieldNumber = 2;

	private int TargetType_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleAssistTargetInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetType
	{
		get
		{
			return TargetType_;
		}
		set
		{
			TargetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleAssistTargetInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleAssistTargetInfo(BattleAssistTargetInfo p1)
		: this()
	{
		BattleAssistId_ = p1.BattleAssistId_;
		TargetType_ = p1.TargetType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleAssistTargetInfo Clone()
	{
		return new BattleAssistTargetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleAssistTargetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleAssistTargetInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (TargetType != p1.TargetType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (TargetType != 0)
		{
			num ^= TargetType.GetHashCode();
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
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleAssistId);
		}
		if (TargetType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TargetType);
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
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (TargetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleAssistTargetInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			if (p1.TargetType != 0)
			{
				TargetType = p1.TargetType;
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
				BattleAssistId = p1.ReadInt32();
				break;
			case 16u:
				TargetType = p1.ReadInt32();
				break;
			}
		}
	}
}

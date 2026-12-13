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
	public BattleAssistTargetInfo(BattleAssistTargetInfo _1)
		: this()
	{
		BattleAssistId_ = _1.BattleAssistId_;
		TargetType_ = _1.TargetType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleAssistTargetInfo Clone()
	{
		return new BattleAssistTargetInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleAssistTargetInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleAssistTargetInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (TargetType != _1.TargetType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BattleAssistId);
		}
		if (TargetType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TargetType);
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
	public void MergeFrom(BattleAssistTargetInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
			}
			if (_1.TargetType != 0)
			{
				TargetType = _1.TargetType;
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
				BattleAssistId = _1.ReadInt32();
				break;
			case 16u:
				TargetType = _1.ReadInt32();
				break;
			}
		}
	}
}

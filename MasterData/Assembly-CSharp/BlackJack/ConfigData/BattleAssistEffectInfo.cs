using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleAssistEffectInfo : IMessage<BattleAssistEffectInfo>, IMessage, IEquatable<BattleAssistEffectInfo>, IDeepCloneable<BattleAssistEffectInfo>
{
	private static readonly MessageParser<BattleAssistEffectInfo> _parser = new MessageParser<BattleAssistEffectInfo>(() => new BattleAssistEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int BuffIdFieldNumber = 1;

	private int BuffId_;

	public const int BuffTargetFieldNumber = 2;

	private BattleAssistBufTargetType BuffTarget_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleAssistEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BuffId
	{
		get
		{
			return BuffId_;
		}
		set
		{
			BuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleAssistBufTargetType BuffTarget
	{
		get
		{
			return BuffTarget_;
		}
		set
		{
			BuffTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleAssistEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleAssistEffectInfo(BattleAssistEffectInfo _1)
		: this()
	{
		BuffId_ = _1.BuffId_;
		BuffTarget_ = _1.BuffTarget_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleAssistEffectInfo Clone()
	{
		return new BattleAssistEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleAssistEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleAssistEffectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BuffId != _1.BuffId)
		{
			return false;
		}
		if (BuffTarget != _1.BuffTarget)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuffId != 0)
		{
			num ^= BuffId.GetHashCode();
		}
		if (BuffTarget != BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC)
		{
			num ^= BuffTarget.GetHashCode();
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
		if (BuffId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BuffId);
		}
		if (BuffTarget != BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC)
		{
			_1.WriteRawTag(16);
			_1.WriteEnum((int)BuffTarget);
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
		if (BuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffId);
		}
		if (BuffTarget != BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BuffTarget);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleAssistEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.BuffId != 0)
			{
				BuffId = _1.BuffId;
			}
			if (_1.BuffTarget != BattleAssistBufTargetType.BattleAssistBufTargetType_PlayerAndNPC)
			{
				BuffTarget = _1.BuffTarget;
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
				BuffId = _1.ReadInt32();
				break;
			case 16u:
				BuffTarget_ = (BattleAssistBufTargetType)_1.ReadEnum();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMountainBattleNodeInfo : IMessage<ProMountainBattleNodeInfo>, IMessage, IEquatable<ProMountainBattleNodeInfo>, IDeepCloneable<ProMountainBattleNodeInfo>
{
	private static readonly MessageParser<ProMountainBattleNodeInfo> _parser = new MessageParser<ProMountainBattleNodeInfo>(() => new ProMountainBattleNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeFieldNumber = 1;

	private int Node_;

	public const int BattleIdFieldNumber = 2;

	private int BattleId_;

	public const int BattleAssistIdFieldNumber = 3;

	private int BattleAssistId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProMountainBattleNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(142);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Node
	{
		get
		{
			return Node_;
		}
		set
		{
			Node_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return BattleId_;
		}
		set
		{
			BattleId_ = value;
		}
	}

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
	public ProMountainBattleNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMountainBattleNodeInfo(ProMountainBattleNodeInfo _1)
		: this()
	{
		Node_ = _1.Node_;
		BattleId_ = _1.BattleId_;
		BattleAssistId_ = _1.BattleAssistId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMountainBattleNodeInfo Clone()
	{
		return new ProMountainBattleNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMountainBattleNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMountainBattleNodeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Node != _1.Node)
		{
			return false;
		}
		if (BattleId != _1.BattleId)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Node != 0)
		{
			num ^= Node.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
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
		if (Node != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Node);
		}
		if (BattleId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleId);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleAssistId);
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
		if (Node != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Node);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMountainBattleNodeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Node != 0)
			{
				Node = _1.Node;
			}
			if (_1.BattleId != 0)
			{
				BattleId = _1.BattleId;
			}
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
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
				Node = _1.ReadInt32();
				break;
			case 16u:
				BattleId = _1.ReadInt32();
				break;
			case 24u:
				BattleAssistId = _1.ReadInt32();
				break;
			}
		}
	}
}

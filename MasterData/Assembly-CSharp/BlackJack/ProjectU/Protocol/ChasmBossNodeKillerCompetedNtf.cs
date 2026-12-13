using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChasmBossNodeKillerCompetedNtf : IMessage<ChasmBossNodeKillerCompetedNtf>, IMessage, IEquatable<ChasmBossNodeKillerCompetedNtf>, IDeepCloneable<ChasmBossNodeKillerCompetedNtf>
{
	private static readonly MessageParser<ChasmBossNodeKillerCompetedNtf> _parser = new MessageParser<ChasmBossNodeKillerCompetedNtf>(() => new ChasmBossNodeKillerCompetedNtf());

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int NodeId_;

	public const int killerUserIdFieldNumber = 2;

	private string killerUserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ChasmBossNodeKillerCompetedNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int NodeId
	{
		get
		{
			return NodeId_;
		}
		set
		{
			NodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string killerUserId
	{
		get
		{
			return killerUserId_;
		}
		set
		{
			killerUserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ChasmBossNodeKillerCompetedNtf()
	{
	}

	[DebuggerNonUserCode]
	public ChasmBossNodeKillerCompetedNtf(ChasmBossNodeKillerCompetedNtf _1)
		: this()
	{
		NodeId_ = _1.NodeId_;
		killerUserId_ = _1.killerUserId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChasmBossNodeKillerCompetedNtf Clone()
	{
		return new ChasmBossNodeKillerCompetedNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChasmBossNodeKillerCompetedNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChasmBossNodeKillerCompetedNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (NodeId != _1.NodeId)
		{
			return false;
		}
		if (killerUserId != _1.killerUserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (killerUserId.Length != 0)
		{
			num ^= killerUserId.GetHashCode();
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
		if (NodeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(NodeId);
		}
		if (killerUserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(killerUserId);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (killerUserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(killerUserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChasmBossNodeKillerCompetedNtf _1)
	{
		if (_1 != null)
		{
			if (_1.NodeId != 0)
			{
				NodeId = _1.NodeId;
			}
			if (_1.killerUserId.Length != 0)
			{
				killerUserId = _1.killerUserId;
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
				NodeId = _1.ReadInt32();
				break;
			case 18u:
				killerUserId = _1.ReadString();
				break;
			}
		}
	}
}

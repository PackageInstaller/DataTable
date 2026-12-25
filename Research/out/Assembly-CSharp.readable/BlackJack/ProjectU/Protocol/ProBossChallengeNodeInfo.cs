using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeNodeInfo : IMessage<ProBossChallengeNodeInfo>, IMessage, IEquatable<ProBossChallengeNodeInfo>, IDeepCloneable<ProBossChallengeNodeInfo>
{
	private static readonly MessageParser<ProBossChallengeNodeInfo> _parser = new MessageParser<ProBossChallengeNodeInfo>(() => new ProBossChallengeNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeIdFieldNumber = 1;

	private int NodeId_;

	public const int UsedCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UsedCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UsedCharIds_ = new RepeatedField<int>();

	public const int NodeScoreFieldNumber = 3;

	private int NodeScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(206);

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
	public RepeatedField<int> UsedCharIds => UsedCharIds_;

	[DebuggerNonUserCode]
	public int NodeScore
	{
		get
		{
			return NodeScore_;
		}
		set
		{
			NodeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBossChallengeNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeNodeInfo(ProBossChallengeNodeInfo p1)
		: this()
	{
		NodeId_ = p1.NodeId_;
		UsedCharIds_ = p1.UsedCharIds_.Clone();
		NodeScore_ = p1.NodeScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeNodeInfo Clone()
	{
		return new ProBossChallengeNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeNodeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NodeId != p1.NodeId)
		{
			return false;
		}
		if (!UsedCharIds_.Equals(p1.UsedCharIds_))
		{
			return false;
		}
		if (NodeScore != p1.NodeScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		num ^= UsedCharIds_.GetHashCode();
		if (NodeScore != 0)
		{
			num ^= NodeScore.GetHashCode();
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
		if (NodeId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(NodeId);
		}
		UsedCharIds_.WriteTo(p1, _repeated_UsedCharIds_codec);
		if (NodeScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NodeScore);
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
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		num += UsedCharIds_.CalculateSize(_repeated_UsedCharIds_codec);
		if (NodeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeNodeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.NodeId != 0)
			{
				NodeId = p1.NodeId;
			}
			UsedCharIds_.Add(p1.UsedCharIds_);
			if (p1.NodeScore != 0)
			{
				NodeScore = p1.NodeScore;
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
				NodeId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				UsedCharIds_.AddEntriesFrom(p1, _repeated_UsedCharIds_codec);
				break;
			case 24u:
				NodeScore = p1.ReadInt32();
				break;
			}
		}
	}
}

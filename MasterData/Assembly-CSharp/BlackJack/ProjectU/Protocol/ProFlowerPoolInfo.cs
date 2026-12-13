using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFlowerPoolInfo : IMessage<ProFlowerPoolInfo>, IMessage, IEquatable<ProFlowerPoolInfo>, IDeepCloneable<ProFlowerPoolInfo>
{
	private static readonly MessageParser<ProFlowerPoolInfo> _parser = new MessageParser<ProFlowerPoolInfo>(() => new ProFlowerPoolInfo());

	private UnknownFieldSet _unknownFields;

	public const int UnlockNodesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_UnlockNodes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> UnlockNodes_ = new RepeatedField<int>();

	public const int ProcessingUnlockNodeFieldNumber = 2;

	private int ProcessingUnlockNode_;

	public const int UnlockEndTimeFieldNumber = 3;

	private long UnlockEndTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFlowerPoolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(277);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockNodes => UnlockNodes_;

	[DebuggerNonUserCode]
	public int ProcessingUnlockNode
	{
		get
		{
			return ProcessingUnlockNode_;
		}
		set
		{
			ProcessingUnlockNode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long UnlockEndTime
	{
		get
		{
			return UnlockEndTime_;
		}
		set
		{
			UnlockEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFlowerPoolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFlowerPoolInfo(ProFlowerPoolInfo _1)
		: this()
	{
		UnlockNodes_ = _1.UnlockNodes_.Clone();
		ProcessingUnlockNode_ = _1.ProcessingUnlockNode_;
		UnlockEndTime_ = _1.UnlockEndTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFlowerPoolInfo Clone()
	{
		return new ProFlowerPoolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFlowerPoolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFlowerPoolInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UnlockNodes_.Equals(_1.UnlockNodes_))
		{
			return false;
		}
		if (ProcessingUnlockNode != _1.ProcessingUnlockNode)
		{
			return false;
		}
		if (UnlockEndTime != _1.UnlockEndTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UnlockNodes_.GetHashCode();
		if (ProcessingUnlockNode != 0)
		{
			num ^= ProcessingUnlockNode.GetHashCode();
		}
		if (UnlockEndTime != 0L)
		{
			num ^= UnlockEndTime.GetHashCode();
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
		UnlockNodes_.WriteTo(_1, _repeated_UnlockNodes_codec);
		if (ProcessingUnlockNode != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ProcessingUnlockNode);
		}
		if (UnlockEndTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(UnlockEndTime);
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
		num += UnlockNodes_.CalculateSize(_repeated_UnlockNodes_codec);
		if (ProcessingUnlockNode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProcessingUnlockNode);
		}
		if (UnlockEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFlowerPoolInfo _1)
	{
		if (_1 != null)
		{
			UnlockNodes_.Add(_1.UnlockNodes_);
			if (_1.ProcessingUnlockNode != 0)
			{
				ProcessingUnlockNode = _1.ProcessingUnlockNode;
			}
			if (_1.UnlockEndTime != 0L)
			{
				UnlockEndTime = _1.UnlockEndTime;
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
			case 10u:
				UnlockNodes_.AddEntriesFrom(_1, _repeated_UnlockNodes_codec);
				break;
			case 16u:
				ProcessingUnlockNode = _1.ReadInt32();
				break;
			case 24u:
				UnlockEndTime = _1.ReadInt64();
				break;
			}
		}
	}
}

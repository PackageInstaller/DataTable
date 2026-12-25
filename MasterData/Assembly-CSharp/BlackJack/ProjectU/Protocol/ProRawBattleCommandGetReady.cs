using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandGetReady : IMessage<ProRawBattleCommandGetReady>, IMessage, IEquatable<ProRawBattleCommandGetReady>, IDeepCloneable<ProRawBattleCommandGetReady>
{
	private static readonly MessageParser<ProRawBattleCommandGetReady> _parser = new MessageParser<ProRawBattleCommandGetReady>(() => new ProRawBattleCommandGetReady());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int GetReadyTimeFieldNumber = 2;

	private long GetReadyTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandGetReady> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GetReadyTime
	{
		get
		{
			return GetReadyTime_;
		}
		set
		{
			GetReadyTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGetReady()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGetReady(ProRawBattleCommandGetReady p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		GetReadyTime_ = p1.GetReadyTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGetReady Clone()
	{
		return new ProRawBattleCommandGetReady(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandGetReady);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGetReady p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (GetReadyTime != p1.GetReadyTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (GetReadyTime != 0L)
		{
			num ^= GetReadyTime.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (GetReadyTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(GetReadyTime);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (GetReadyTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GetReadyTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandGetReady p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.GetReadyTime != 0L)
			{
				GetReadyTime = p1.GetReadyTime;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				GetReadyTime = p1.ReadInt64();
				break;
			}
		}
	}
}

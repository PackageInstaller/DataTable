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
	public ProRawBattleCommandGetReady(ProRawBattleCommandGetReady _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		GetReadyTime_ = _1.GetReadyTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandGetReady Clone()
	{
		return new ProRawBattleCommandGetReady(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandGetReady);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandGetReady _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (GetReadyTime != _1.GetReadyTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		if (GetReadyTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(GetReadyTime);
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
	public void MergeFrom(ProRawBattleCommandGetReady _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.GetReadyTime != 0L)
			{
				GetReadyTime = _1.GetReadyTime;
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
				GetReadyTime = _1.ReadInt64();
				break;
			}
		}
	}
}

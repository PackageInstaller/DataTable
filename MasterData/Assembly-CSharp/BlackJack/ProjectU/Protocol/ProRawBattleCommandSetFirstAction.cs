using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandSetFirstAction : IMessage<ProRawBattleCommandSetFirstAction>, IMessage, IEquatable<ProRawBattleCommandSetFirstAction>, IDeepCloneable<ProRawBattleCommandSetFirstAction>
{
	private static readonly MessageParser<ProRawBattleCommandSetFirstAction> _parser = new MessageParser<ProRawBattleCommandSetFirstAction>(() => new ProRawBattleCommandSetFirstAction());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int IsFirstActionFieldNumber = 2;

	private bool IsFirstAction_;

	public const int ExecuteTimeFieldNumber = 3;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandSetFirstAction> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(29);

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
	public bool IsFirstAction
	{
		get
		{
			return IsFirstAction_;
		}
		set
		{
			IsFirstAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExecuteTime
	{
		get
		{
			return ExecuteTime_;
		}
		set
		{
			ExecuteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetFirstAction()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetFirstAction(ProRawBattleCommandSetFirstAction _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		IsFirstAction_ = _1.IsFirstAction_;
		ExecuteTime_ = _1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetFirstAction Clone()
	{
		return new ProRawBattleCommandSetFirstAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandSetFirstAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandSetFirstAction _1)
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
		if (IsFirstAction != _1.IsFirstAction)
		{
			return false;
		}
		if (ExecuteTime != _1.ExecuteTime)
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
		if (IsFirstAction)
		{
			num ^= IsFirstAction.GetHashCode();
		}
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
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
		if (IsFirstAction)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsFirstAction);
		}
		if (ExecuteTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ExecuteTime);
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
		if (IsFirstAction)
		{
			num += 2;
		}
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandSetFirstAction _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.IsFirstAction)
			{
				IsFirstAction = _1.IsFirstAction;
			}
			if (_1.ExecuteTime != 0L)
			{
				ExecuteTime = _1.ExecuteTime;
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
				IsFirstAction = _1.ReadBool();
				break;
			case 24u:
				ExecuteTime = _1.ReadInt64();
				break;
			}
		}
	}
}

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
	public ProRawBattleCommandSetFirstAction(ProRawBattleCommandSetFirstAction p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		IsFirstAction_ = p1.IsFirstAction_;
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetFirstAction Clone()
	{
		return new ProRawBattleCommandSetFirstAction(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandSetFirstAction);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandSetFirstAction p1)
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
		if (IsFirstAction != p1.IsFirstAction)
		{
			return false;
		}
		if (ExecuteTime != p1.ExecuteTime)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (IsFirstAction)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsFirstAction);
		}
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ExecuteTime);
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
	public void MergeFrom(ProRawBattleCommandSetFirstAction p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.IsFirstAction)
			{
				IsFirstAction = p1.IsFirstAction;
			}
			if (p1.ExecuteTime != 0L)
			{
				ExecuteTime = p1.ExecuteTime;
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
				IsFirstAction = p1.ReadBool();
				break;
			case 24u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}

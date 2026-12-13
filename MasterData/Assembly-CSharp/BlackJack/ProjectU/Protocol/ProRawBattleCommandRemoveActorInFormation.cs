using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandRemoveActorInFormation : IMessage<ProRawBattleCommandRemoveActorInFormation>, IMessage, IEquatable<ProRawBattleCommandRemoveActorInFormation>, IDeepCloneable<ProRawBattleCommandRemoveActorInFormation>
{
	private static readonly MessageParser<ProRawBattleCommandRemoveActorInFormation> _parser = new MessageParser<ProRawBattleCommandRemoveActorInFormation>(() => new ProRawBattleCommandRemoveActorInFormation());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandRemoveActorInFormation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandRemoveActorInFormation()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandRemoveActorInFormation(ProRawBattleCommandRemoveActorInFormation _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		ActorId_ = _1.ActorId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandRemoveActorInFormation Clone()
	{
		return new ProRawBattleCommandRemoveActorInFormation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandRemoveActorInFormation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandRemoveActorInFormation _1)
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
		if (ActorId != _1.ActorId)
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
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActorId);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandRemoveActorInFormation _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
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
				ActorId = _1.ReadInt32();
				break;
			}
		}
	}
}

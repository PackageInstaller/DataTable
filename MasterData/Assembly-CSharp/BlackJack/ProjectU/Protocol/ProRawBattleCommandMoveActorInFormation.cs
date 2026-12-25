using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandMoveActorInFormation : IMessage<ProRawBattleCommandMoveActorInFormation>, IMessage, IEquatable<ProRawBattleCommandMoveActorInFormation>, IDeepCloneable<ProRawBattleCommandMoveActorInFormation>
{
	private static readonly MessageParser<ProRawBattleCommandMoveActorInFormation> _parser = new MessageParser<ProRawBattleCommandMoveActorInFormation>(() => new ProRawBattleCommandMoveActorInFormation());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int ActorIdFieldNumber = 2;

	private int ActorId_;

	public const int LocationFieldNumber = 3;

	private ProGrid2D Location_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandMoveActorInFormation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(12);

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
	public ProGrid2D Location
	{
		get
		{
			return Location_;
		}
		set
		{
			Location_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveActorInFormation()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveActorInFormation(ProRawBattleCommandMoveActorInFormation p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		ActorId_ = p1.ActorId_;
		Location_ = ((p1.Location_ != null) ? p1.Location_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandMoveActorInFormation Clone()
	{
		return new ProRawBattleCommandMoveActorInFormation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandMoveActorInFormation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandMoveActorInFormation p1)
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
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (!object.Equals(Location, p1.Location))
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
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (Location_ != null)
		{
			num ^= Location.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActorId);
		}
		if (Location_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Location);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (Location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Location);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandMoveActorInFormation p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ControllerId != 0)
		{
			ControllerId = p1.ControllerId;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
		}
		if (p1.Location_ != null)
		{
			if (Location_ == null)
			{
				Location_ = new ProGrid2D();
			}
			Location.MergeFrom(p1.Location);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				ActorId = p1.ReadInt32();
				break;
			case 26u:
				if (Location_ == null)
				{
					Location_ = new ProGrid2D();
				}
				p1.ReadMessage(Location_);
				break;
			}
		}
	}
}

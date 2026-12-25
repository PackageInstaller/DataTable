using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandSetActorInFormation : IMessage<ProRawBattleCommandSetActorInFormation>, IMessage, IEquatable<ProRawBattleCommandSetActorInFormation>, IDeepCloneable<ProRawBattleCommandSetActorInFormation>
{
	private static readonly MessageParser<ProRawBattleCommandSetActorInFormation> _parser = new MessageParser<ProRawBattleCommandSetActorInFormation>(() => new ProRawBattleCommandSetActorInFormation());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int CharInstanceInfoFieldNumber = 2;

	private ProCharInstanceInfo CharInstanceInfo_;

	public const int LocationFieldNumber = 3;

	private ProGrid2D Location_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandSetActorInFormation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(10);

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
	public ProCharInstanceInfo CharInstanceInfo
	{
		get
		{
			return CharInstanceInfo_;
		}
		set
		{
			CharInstanceInfo_ = value;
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
	public ProRawBattleCommandSetActorInFormation()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetActorInFormation(ProRawBattleCommandSetActorInFormation p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		CharInstanceInfo_ = ((p1.CharInstanceInfo_ != null) ? p1.CharInstanceInfo_.Clone() : null);
		Location_ = ((p1.Location_ != null) ? p1.Location_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandSetActorInFormation Clone()
	{
		return new ProRawBattleCommandSetActorInFormation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandSetActorInFormation);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandSetActorInFormation p1)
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
		if (!object.Equals(CharInstanceInfo, p1.CharInstanceInfo))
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
		if (CharInstanceInfo_ != null)
		{
			num ^= CharInstanceInfo.GetHashCode();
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
		if (CharInstanceInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(CharInstanceInfo);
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
		if (CharInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInstanceInfo);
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
	public void MergeFrom(ProRawBattleCommandSetActorInFormation p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ControllerId != 0)
		{
			ControllerId = p1.ControllerId;
		}
		if (p1.CharInstanceInfo_ != null)
		{
			if (CharInstanceInfo_ == null)
			{
				CharInstanceInfo_ = new ProCharInstanceInfo();
			}
			CharInstanceInfo.MergeFrom(p1.CharInstanceInfo);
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
			case 18u:
				if (CharInstanceInfo_ == null)
				{
					CharInstanceInfo_ = new ProCharInstanceInfo();
				}
				p1.ReadMessage(CharInstanceInfo_);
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

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerTeamBattleFormationMember : IMessage<ProPlayerTeamBattleFormationMember>, IMessage, IEquatable<ProPlayerTeamBattleFormationMember>, IDeepCloneable<ProPlayerTeamBattleFormationMember>
{
	private static readonly MessageParser<ProPlayerTeamBattleFormationMember> _parser = new MessageParser<ProPlayerTeamBattleFormationMember>(() => new ProPlayerTeamBattleFormationMember());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int CharInstanceInfoFieldNumber = 2;

	private ProCharInstanceInfo CharInstanceInfo_;

	public const int LocationFieldNumber = 3;

	private ProGrid2D Location_;

	public const int ActionValueFieldNumber = 4;

	private int ActionValue_;

	public const int AiTacticIdFieldNumber = 5;

	private int AiTacticId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerTeamBattleFormationMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ActionValue
	{
		get
		{
			return ActionValue_;
		}
		set
		{
			ActionValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AiTacticId
	{
		get
		{
			return AiTacticId_;
		}
		set
		{
			AiTacticId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationMember()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationMember(ProPlayerTeamBattleFormationMember p1)
		: this()
	{
		ActorId_ = p1.ActorId_;
		CharInstanceInfo_ = ((p1.CharInstanceInfo_ != null) ? p1.CharInstanceInfo_.Clone() : null);
		Location_ = ((p1.Location_ != null) ? p1.Location_.Clone() : null);
		ActionValue_ = p1.ActionValue_;
		AiTacticId_ = p1.AiTacticId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationMember Clone()
	{
		return new ProPlayerTeamBattleFormationMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerTeamBattleFormationMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationMember p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActorId != p1.ActorId)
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
		if (ActionValue != p1.ActionValue)
		{
			return false;
		}
		if (AiTacticId != p1.AiTacticId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (CharInstanceInfo_ != null)
		{
			num ^= CharInstanceInfo.GetHashCode();
		}
		if (Location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (ActionValue != 0)
		{
			num ^= ActionValue.GetHashCode();
		}
		if (AiTacticId != 0)
		{
			num ^= AiTacticId.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActorId);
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
		if (ActionValue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ActionValue);
		}
		if (AiTacticId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AiTacticId);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (CharInstanceInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharInstanceInfo);
		}
		if (Location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Location);
		}
		if (ActionValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActionValue);
		}
		if (AiTacticId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiTacticId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerTeamBattleFormationMember p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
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
		if (p1.ActionValue != 0)
		{
			ActionValue = p1.ActionValue;
		}
		if (p1.AiTacticId != 0)
		{
			AiTacticId = p1.AiTacticId;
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
				ActorId = p1.ReadInt32();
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
			case 32u:
				ActionValue = p1.ReadInt32();
				break;
			case 40u:
				AiTacticId = p1.ReadInt32();
				break;
			}
		}
	}
}

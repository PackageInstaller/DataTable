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
	public ProPlayerTeamBattleFormationMember(ProPlayerTeamBattleFormationMember _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		CharInstanceInfo_ = ((_1.CharInstanceInfo_ != null) ? _1.CharInstanceInfo_.Clone() : null);
		Location_ = ((_1.Location_ != null) ? _1.Location_.Clone() : null);
		ActionValue_ = _1.ActionValue_;
		AiTacticId_ = _1.AiTacticId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationMember Clone()
	{
		return new ProPlayerTeamBattleFormationMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerTeamBattleFormationMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationMember _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (!object.Equals(CharInstanceInfo, _1.CharInstanceInfo))
		{
			return false;
		}
		if (!object.Equals(Location, _1.Location))
		{
			return false;
		}
		if (ActionValue != _1.ActionValue)
		{
			return false;
		}
		if (AiTacticId != _1.AiTacticId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (CharInstanceInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(CharInstanceInfo);
		}
		if (Location_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Location);
		}
		if (ActionValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActionValue);
		}
		if (AiTacticId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AiTacticId);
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
	public void MergeFrom(ProPlayerTeamBattleFormationMember _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.CharInstanceInfo_ != null)
		{
			if (CharInstanceInfo_ == null)
			{
				CharInstanceInfo_ = new ProCharInstanceInfo();
			}
			CharInstanceInfo.MergeFrom(_1.CharInstanceInfo);
		}
		if (_1.Location_ != null)
		{
			if (Location_ == null)
			{
				Location_ = new ProGrid2D();
			}
			Location.MergeFrom(_1.Location);
		}
		if (_1.ActionValue != 0)
		{
			ActionValue = _1.ActionValue;
		}
		if (_1.AiTacticId != 0)
		{
			AiTacticId = _1.AiTacticId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				ActorId = _1.ReadInt32();
				break;
			case 18u:
				if (CharInstanceInfo_ == null)
				{
					CharInstanceInfo_ = new ProCharInstanceInfo();
				}
				_1.ReadMessage(CharInstanceInfo_);
				break;
			case 26u:
				if (Location_ == null)
				{
					Location_ = new ProGrid2D();
				}
				_1.ReadMessage(Location_);
				break;
			case 32u:
				ActionValue = _1.ReadInt32();
				break;
			case 40u:
				AiTacticId = _1.ReadInt32();
				break;
			}
		}
	}
}

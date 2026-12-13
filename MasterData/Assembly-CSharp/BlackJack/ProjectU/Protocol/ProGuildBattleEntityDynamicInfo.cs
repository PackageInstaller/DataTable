using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityDynamicInfo : IMessage<ProGuildBattleEntityDynamicInfo>, IMessage, IEquatable<ProGuildBattleEntityDynamicInfo>, IDeepCloneable<ProGuildBattleEntityDynamicInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityDynamicInfo> _parser = new MessageParser<ProGuildBattleEntityDynamicInfo>(() => new ProGuildBattleEntityDynamicInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonInfoFieldNumber = 1;

	private ProGuildBattleEntitySeasonInfo SeasonInfo_;

	public const int ScoreInfoFieldNumber = 2;

	private ProGuildBattleEntityScoreInfo ScoreInfo_;

	public const int GroupInfoFieldNumber = 3;

	private ProGuildBattleEntityGroupInfo GroupInfo_;

	public const int FormationInfoFieldNumber = 4;

	private ProGuildBattleEntityDefFormationInfo FormationInfo_;

	public const int AttackInfoFieldNumber = 5;

	private ProGuildBattleEntityAttackInfo AttackInfo_;

	public const int PveGlobalInfoFieldNumber = 6;

	private ProGuildBattlePveGlobalInfo PveGlobalInfo_;

	public const int PveUserInfoFieldNumber = 7;

	private ProGuildBattlePveUserInfo PveUserInfo_;

	public const int AttackInstructionInfoFieldNumber = 8;

	private ProGuildBattleEntityAttackInstructionInfo AttackInstructionInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityDynamicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(258);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySeasonInfo SeasonInfo
	{
		get
		{
			return SeasonInfo_;
		}
		set
		{
			SeasonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityScoreInfo ScoreInfo
	{
		get
		{
			return ScoreInfo_;
		}
		set
		{
			ScoreInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityGroupInfo GroupInfo
	{
		get
		{
			return GroupInfo_;
		}
		set
		{
			GroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDefFormationInfo FormationInfo
	{
		get
		{
			return FormationInfo_;
		}
		set
		{
			FormationInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInfo AttackInfo
	{
		get
		{
			return AttackInfo_;
		}
		set
		{
			AttackInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveGlobalInfo PveGlobalInfo
	{
		get
		{
			return PveGlobalInfo_;
		}
		set
		{
			PveGlobalInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveUserInfo PveUserInfo
	{
		get
		{
			return PveUserInfo_;
		}
		set
		{
			PveUserInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityAttackInstructionInfo AttackInstructionInfo
	{
		get
		{
			return AttackInstructionInfo_;
		}
		set
		{
			AttackInstructionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDynamicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDynamicInfo(ProGuildBattleEntityDynamicInfo _1)
		: this()
	{
		SeasonInfo_ = ((_1.SeasonInfo_ != null) ? _1.SeasonInfo_.Clone() : null);
		ScoreInfo_ = ((_1.ScoreInfo_ != null) ? _1.ScoreInfo_.Clone() : null);
		GroupInfo_ = ((_1.GroupInfo_ != null) ? _1.GroupInfo_.Clone() : null);
		FormationInfo_ = ((_1.FormationInfo_ != null) ? _1.FormationInfo_.Clone() : null);
		AttackInfo_ = ((_1.AttackInfo_ != null) ? _1.AttackInfo_.Clone() : null);
		PveGlobalInfo_ = ((_1.PveGlobalInfo_ != null) ? _1.PveGlobalInfo_.Clone() : null);
		PveUserInfo_ = ((_1.PveUserInfo_ != null) ? _1.PveUserInfo_.Clone() : null);
		AttackInstructionInfo_ = ((_1.AttackInstructionInfo_ != null) ? _1.AttackInstructionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDynamicInfo Clone()
	{
		return new ProGuildBattleEntityDynamicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityDynamicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityDynamicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SeasonInfo, _1.SeasonInfo))
		{
			return false;
		}
		if (!object.Equals(ScoreInfo, _1.ScoreInfo))
		{
			return false;
		}
		if (!object.Equals(GroupInfo, _1.GroupInfo))
		{
			return false;
		}
		if (!object.Equals(FormationInfo, _1.FormationInfo))
		{
			return false;
		}
		if (!object.Equals(AttackInfo, _1.AttackInfo))
		{
			return false;
		}
		if (!object.Equals(PveGlobalInfo, _1.PveGlobalInfo))
		{
			return false;
		}
		if (!object.Equals(PveUserInfo, _1.PveUserInfo))
		{
			return false;
		}
		if (!object.Equals(AttackInstructionInfo, _1.AttackInstructionInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonInfo_ != null)
		{
			num ^= SeasonInfo.GetHashCode();
		}
		if (ScoreInfo_ != null)
		{
			num ^= ScoreInfo.GetHashCode();
		}
		if (GroupInfo_ != null)
		{
			num ^= GroupInfo.GetHashCode();
		}
		if (FormationInfo_ != null)
		{
			num ^= FormationInfo.GetHashCode();
		}
		if (AttackInfo_ != null)
		{
			num ^= AttackInfo.GetHashCode();
		}
		if (PveGlobalInfo_ != null)
		{
			num ^= PveGlobalInfo.GetHashCode();
		}
		if (PveUserInfo_ != null)
		{
			num ^= PveUserInfo.GetHashCode();
		}
		if (AttackInstructionInfo_ != null)
		{
			num ^= AttackInstructionInfo.GetHashCode();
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
		if (SeasonInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SeasonInfo);
		}
		if (ScoreInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ScoreInfo);
		}
		if (GroupInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(GroupInfo);
		}
		if (FormationInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(FormationInfo);
		}
		if (AttackInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(AttackInfo);
		}
		if (PveGlobalInfo_ != null)
		{
			_1.WriteRawTag(50);
			_1.WriteMessage(PveGlobalInfo);
		}
		if (PveUserInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(PveUserInfo);
		}
		if (AttackInstructionInfo_ != null)
		{
			_1.WriteRawTag(66);
			_1.WriteMessage(AttackInstructionInfo);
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
		if (SeasonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SeasonInfo);
		}
		if (ScoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ScoreInfo);
		}
		if (GroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GroupInfo);
		}
		if (FormationInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FormationInfo);
		}
		if (AttackInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackInfo);
		}
		if (PveGlobalInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PveGlobalInfo);
		}
		if (PveUserInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PveUserInfo);
		}
		if (AttackInstructionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AttackInstructionInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityDynamicInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SeasonInfo_ != null)
		{
			if (SeasonInfo_ == null)
			{
				SeasonInfo_ = new ProGuildBattleEntitySeasonInfo();
			}
			SeasonInfo.MergeFrom(_1.SeasonInfo);
		}
		if (_1.ScoreInfo_ != null)
		{
			if (ScoreInfo_ == null)
			{
				ScoreInfo_ = new ProGuildBattleEntityScoreInfo();
			}
			ScoreInfo.MergeFrom(_1.ScoreInfo);
		}
		if (_1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProGuildBattleEntityGroupInfo();
			}
			GroupInfo.MergeFrom(_1.GroupInfo);
		}
		if (_1.FormationInfo_ != null)
		{
			if (FormationInfo_ == null)
			{
				FormationInfo_ = new ProGuildBattleEntityDefFormationInfo();
			}
			FormationInfo.MergeFrom(_1.FormationInfo);
		}
		if (_1.AttackInfo_ != null)
		{
			if (AttackInfo_ == null)
			{
				AttackInfo_ = new ProGuildBattleEntityAttackInfo();
			}
			AttackInfo.MergeFrom(_1.AttackInfo);
		}
		if (_1.PveGlobalInfo_ != null)
		{
			if (PveGlobalInfo_ == null)
			{
				PveGlobalInfo_ = new ProGuildBattlePveGlobalInfo();
			}
			PveGlobalInfo.MergeFrom(_1.PveGlobalInfo);
		}
		if (_1.PveUserInfo_ != null)
		{
			if (PveUserInfo_ == null)
			{
				PveUserInfo_ = new ProGuildBattlePveUserInfo();
			}
			PveUserInfo.MergeFrom(_1.PveUserInfo);
		}
		if (_1.AttackInstructionInfo_ != null)
		{
			if (AttackInstructionInfo_ == null)
			{
				AttackInstructionInfo_ = new ProGuildBattleEntityAttackInstructionInfo();
			}
			AttackInstructionInfo.MergeFrom(_1.AttackInstructionInfo);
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
			case 10u:
				if (SeasonInfo_ == null)
				{
					SeasonInfo_ = new ProGuildBattleEntitySeasonInfo();
				}
				_1.ReadMessage(SeasonInfo_);
				break;
			case 18u:
				if (ScoreInfo_ == null)
				{
					ScoreInfo_ = new ProGuildBattleEntityScoreInfo();
				}
				_1.ReadMessage(ScoreInfo_);
				break;
			case 26u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProGuildBattleEntityGroupInfo();
				}
				_1.ReadMessage(GroupInfo_);
				break;
			case 34u:
				if (FormationInfo_ == null)
				{
					FormationInfo_ = new ProGuildBattleEntityDefFormationInfo();
				}
				_1.ReadMessage(FormationInfo_);
				break;
			case 42u:
				if (AttackInfo_ == null)
				{
					AttackInfo_ = new ProGuildBattleEntityAttackInfo();
				}
				_1.ReadMessage(AttackInfo_);
				break;
			case 50u:
				if (PveGlobalInfo_ == null)
				{
					PveGlobalInfo_ = new ProGuildBattlePveGlobalInfo();
				}
				_1.ReadMessage(PveGlobalInfo_);
				break;
			case 58u:
				if (PveUserInfo_ == null)
				{
					PveUserInfo_ = new ProGuildBattlePveUserInfo();
				}
				_1.ReadMessage(PveUserInfo_);
				break;
			case 66u:
				if (AttackInstructionInfo_ == null)
				{
					AttackInstructionInfo_ = new ProGuildBattleEntityAttackInstructionInfo();
				}
				_1.ReadMessage(AttackInstructionInfo_);
				break;
			}
		}
	}
}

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
	public ProGuildBattleEntityDynamicInfo(ProGuildBattleEntityDynamicInfo p1)
		: this()
	{
		SeasonInfo_ = ((p1.SeasonInfo_ != null) ? p1.SeasonInfo_.Clone() : null);
		ScoreInfo_ = ((p1.ScoreInfo_ != null) ? p1.ScoreInfo_.Clone() : null);
		GroupInfo_ = ((p1.GroupInfo_ != null) ? p1.GroupInfo_.Clone() : null);
		FormationInfo_ = ((p1.FormationInfo_ != null) ? p1.FormationInfo_.Clone() : null);
		AttackInfo_ = ((p1.AttackInfo_ != null) ? p1.AttackInfo_.Clone() : null);
		PveGlobalInfo_ = ((p1.PveGlobalInfo_ != null) ? p1.PveGlobalInfo_.Clone() : null);
		PveUserInfo_ = ((p1.PveUserInfo_ != null) ? p1.PveUserInfo_.Clone() : null);
		AttackInstructionInfo_ = ((p1.AttackInstructionInfo_ != null) ? p1.AttackInstructionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityDynamicInfo Clone()
	{
		return new ProGuildBattleEntityDynamicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityDynamicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityDynamicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SeasonInfo, p1.SeasonInfo))
		{
			return false;
		}
		if (!object.Equals(ScoreInfo, p1.ScoreInfo))
		{
			return false;
		}
		if (!object.Equals(GroupInfo, p1.GroupInfo))
		{
			return false;
		}
		if (!object.Equals(FormationInfo, p1.FormationInfo))
		{
			return false;
		}
		if (!object.Equals(AttackInfo, p1.AttackInfo))
		{
			return false;
		}
		if (!object.Equals(PveGlobalInfo, p1.PveGlobalInfo))
		{
			return false;
		}
		if (!object.Equals(PveUserInfo, p1.PveUserInfo))
		{
			return false;
		}
		if (!object.Equals(AttackInstructionInfo, p1.AttackInstructionInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SeasonInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SeasonInfo);
		}
		if (ScoreInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(ScoreInfo);
		}
		if (GroupInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(GroupInfo);
		}
		if (FormationInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(FormationInfo);
		}
		if (AttackInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(AttackInfo);
		}
		if (PveGlobalInfo_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(PveGlobalInfo);
		}
		if (PveUserInfo_ != null)
		{
			p1.WriteRawTag(58);
			p1.WriteMessage(PveUserInfo);
		}
		if (AttackInstructionInfo_ != null)
		{
			p1.WriteRawTag(66);
			p1.WriteMessage(AttackInstructionInfo);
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
	public void MergeFrom(ProGuildBattleEntityDynamicInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SeasonInfo_ != null)
		{
			if (SeasonInfo_ == null)
			{
				SeasonInfo_ = new ProGuildBattleEntitySeasonInfo();
			}
			SeasonInfo.MergeFrom(p1.SeasonInfo);
		}
		if (p1.ScoreInfo_ != null)
		{
			if (ScoreInfo_ == null)
			{
				ScoreInfo_ = new ProGuildBattleEntityScoreInfo();
			}
			ScoreInfo.MergeFrom(p1.ScoreInfo);
		}
		if (p1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProGuildBattleEntityGroupInfo();
			}
			GroupInfo.MergeFrom(p1.GroupInfo);
		}
		if (p1.FormationInfo_ != null)
		{
			if (FormationInfo_ == null)
			{
				FormationInfo_ = new ProGuildBattleEntityDefFormationInfo();
			}
			FormationInfo.MergeFrom(p1.FormationInfo);
		}
		if (p1.AttackInfo_ != null)
		{
			if (AttackInfo_ == null)
			{
				AttackInfo_ = new ProGuildBattleEntityAttackInfo();
			}
			AttackInfo.MergeFrom(p1.AttackInfo);
		}
		if (p1.PveGlobalInfo_ != null)
		{
			if (PveGlobalInfo_ == null)
			{
				PveGlobalInfo_ = new ProGuildBattlePveGlobalInfo();
			}
			PveGlobalInfo.MergeFrom(p1.PveGlobalInfo);
		}
		if (p1.PveUserInfo_ != null)
		{
			if (PveUserInfo_ == null)
			{
				PveUserInfo_ = new ProGuildBattlePveUserInfo();
			}
			PveUserInfo.MergeFrom(p1.PveUserInfo);
		}
		if (p1.AttackInstructionInfo_ != null)
		{
			if (AttackInstructionInfo_ == null)
			{
				AttackInstructionInfo_ = new ProGuildBattleEntityAttackInstructionInfo();
			}
			AttackInstructionInfo.MergeFrom(p1.AttackInstructionInfo);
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
			case 10u:
				if (SeasonInfo_ == null)
				{
					SeasonInfo_ = new ProGuildBattleEntitySeasonInfo();
				}
				p1.ReadMessage(SeasonInfo_);
				break;
			case 18u:
				if (ScoreInfo_ == null)
				{
					ScoreInfo_ = new ProGuildBattleEntityScoreInfo();
				}
				p1.ReadMessage(ScoreInfo_);
				break;
			case 26u:
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProGuildBattleEntityGroupInfo();
				}
				p1.ReadMessage(GroupInfo_);
				break;
			case 34u:
				if (FormationInfo_ == null)
				{
					FormationInfo_ = new ProGuildBattleEntityDefFormationInfo();
				}
				p1.ReadMessage(FormationInfo_);
				break;
			case 42u:
				if (AttackInfo_ == null)
				{
					AttackInfo_ = new ProGuildBattleEntityAttackInfo();
				}
				p1.ReadMessage(AttackInfo_);
				break;
			case 50u:
				if (PveGlobalInfo_ == null)
				{
					PveGlobalInfo_ = new ProGuildBattlePveGlobalInfo();
				}
				p1.ReadMessage(PveGlobalInfo_);
				break;
			case 58u:
				if (PveUserInfo_ == null)
				{
					PveUserInfo_ = new ProGuildBattlePveUserInfo();
				}
				p1.ReadMessage(PveUserInfo_);
				break;
			case 66u:
				if (AttackInstructionInfo_ == null)
				{
					AttackInstructionInfo_ = new ProGuildBattleEntityAttackInstructionInfo();
				}
				p1.ReadMessage(AttackInstructionInfo_);
				break;
			}
		}
	}
}

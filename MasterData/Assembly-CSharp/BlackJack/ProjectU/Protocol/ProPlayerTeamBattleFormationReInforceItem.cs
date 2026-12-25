using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerTeamBattleFormationReInforceItem : IMessage<ProPlayerTeamBattleFormationReInforceItem>, IMessage, IEquatable<ProPlayerTeamBattleFormationReInforceItem>, IDeepCloneable<ProPlayerTeamBattleFormationReInforceItem>
{
	private static readonly MessageParser<ProPlayerTeamBattleFormationReInforceItem> _parser = new MessageParser<ProPlayerTeamBattleFormationReInforceItem>(() => new ProPlayerTeamBattleFormationReInforceItem());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int SkillIdFieldNumber = 2;

	private int SkillId_;

	public const int SkinIdFieldNumber = 3;

	private int SkinId_;

	public const int StarFieldNumber = 4;

	private int Star_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerTeamBattleFormationReInforceItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(347);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkillId
	{
		get
		{
			return SkillId_;
		}
		set
		{
			SkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SkinId
	{
		get
		{
			return SkinId_;
		}
		set
		{
			SkinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Star
	{
		get
		{
			return Star_;
		}
		set
		{
			Star_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationReInforceItem()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationReInforceItem(ProPlayerTeamBattleFormationReInforceItem p1)
		: this()
	{
		CharId_ = p1.CharId_;
		SkillId_ = p1.SkillId_;
		SkinId_ = p1.SkinId_;
		Star_ = p1.Star_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerTeamBattleFormationReInforceItem Clone()
	{
		return new ProPlayerTeamBattleFormationReInforceItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerTeamBattleFormationReInforceItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerTeamBattleFormationReInforceItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (SkillId != p1.SkillId)
		{
			return false;
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		if (Star != p1.Star)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (SkillId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SkillId);
		}
		if (SkinId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SkinId);
		}
		if (Star != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Star);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerTeamBattleFormationReInforceItem p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.SkillId != 0)
			{
				SkillId = p1.SkillId;
			}
			if (p1.SkinId != 0)
			{
				SkinId = p1.SkinId;
			}
			if (p1.Star != 0)
			{
				Star = p1.Star;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				SkillId = p1.ReadInt32();
				break;
			case 24u:
				SkinId = p1.ReadInt32();
				break;
			case 32u:
				Star = p1.ReadInt32();
				break;
			}
		}
	}
}

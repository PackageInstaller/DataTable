using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattlePveStartAck : IMessage<GuildBattlePveStartAck>, IMessage, IEquatable<GuildBattlePveStartAck>, IDeepCloneable<GuildBattlePveStartAck>
{
	private static readonly MessageParser<GuildBattlePveStartAck> _parser = new MessageParser<GuildBattlePveStartAck>(() => new GuildBattlePveStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TeamIndexFieldNumber = 2;

	private int TeamIndex_;

	public const int BattleInfoFieldNumber = 3;

	private ProGuildBattlePVEBattleInfo BattleInfo_;

	public const int BeginInfoFieldNumber = 4;

	private ProBattleBeginInfo BeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattlePveStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(25);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamIndex
	{
		get
		{
			return TeamIndex_;
		}
		set
		{
			TeamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePVEBattleInfo BattleInfo
	{
		get
		{
			return BattleInfo_;
		}
		set
		{
			BattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartAck(GuildBattlePveStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TeamIndex_ = p1.TeamIndex_;
		BattleInfo_ = ((p1.BattleInfo_ != null) ? p1.BattleInfo_.Clone() : null);
		BeginInfo_ = ((p1.BeginInfo_ != null) ? p1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartAck Clone()
	{
		return new GuildBattlePveStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattlePveStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (TeamIndex != p1.TeamIndex)
		{
			return false;
		}
		if (!object.Equals(BattleInfo, p1.BattleInfo))
		{
			return false;
		}
		if (!object.Equals(BeginInfo, p1.BeginInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
		}
		if (BattleInfo_ != null)
		{
			num ^= BattleInfo.GetHashCode();
		}
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TeamIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TeamIndex);
		}
		if (BattleInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleInfo);
		}
		if (BeginInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BeginInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIndex);
		}
		if (BattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleInfo);
		}
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattlePveStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TeamIndex != 0)
		{
			TeamIndex = p1.TeamIndex;
		}
		if (p1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProGuildBattlePVEBattleInfo();
			}
			BattleInfo.MergeFrom(p1.BattleInfo);
		}
		if (p1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(p1.BeginInfo);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				TeamIndex = p1.ReadInt32();
				break;
			case 26u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProGuildBattlePVEBattleInfo();
				}
				p1.ReadMessage(BattleInfo_);
				break;
			case 34u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BeginInfo_);
				break;
			}
		}
	}
}

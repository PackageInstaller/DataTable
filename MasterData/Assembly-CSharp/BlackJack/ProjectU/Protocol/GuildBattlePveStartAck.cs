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
	public GuildBattlePveStartAck(GuildBattlePveStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TeamIndex_ = _1.TeamIndex_;
		BattleInfo_ = ((_1.BattleInfo_ != null) ? _1.BattleInfo_.Clone() : null);
		BeginInfo_ = ((_1.BeginInfo_ != null) ? _1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattlePveStartAck Clone()
	{
		return new GuildBattlePveStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattlePveStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattlePveStartAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TeamIndex != _1.TeamIndex)
		{
			return false;
		}
		if (!object.Equals(BattleInfo, _1.BattleInfo))
		{
			return false;
		}
		if (!object.Equals(BeginInfo, _1.BeginInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TeamIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TeamIndex);
		}
		if (BattleInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleInfo);
		}
		if (BeginInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(BeginInfo);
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
	public void MergeFrom(GuildBattlePveStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TeamIndex != 0)
		{
			TeamIndex = _1.TeamIndex;
		}
		if (_1.BattleInfo_ != null)
		{
			if (BattleInfo_ == null)
			{
				BattleInfo_ = new ProGuildBattlePVEBattleInfo();
			}
			BattleInfo.MergeFrom(_1.BattleInfo);
		}
		if (_1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(_1.BeginInfo);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TeamIndex = _1.ReadInt32();
				break;
			case 26u:
				if (BattleInfo_ == null)
				{
					BattleInfo_ = new ProGuildBattlePVEBattleInfo();
				}
				_1.ReadMessage(BattleInfo_);
				break;
			case 34u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BeginInfo_);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BotBattleRewardInfo : IMessage<BotBattleRewardInfo>, IMessage, IEquatable<BotBattleRewardInfo>, IDeepCloneable<BotBattleRewardInfo>
{
	private static readonly MessageParser<BotBattleRewardInfo> _parser = new MessageParser<BotBattleRewardInfo>(() => new BotBattleRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int Score_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	public const int RarityFieldNumber = 3;

	private Rarity Rarity_;

	[DebuggerNonUserCode]
	public static MessageParser<BotBattleRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotBattleRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public BotBattleRewardInfo(BotBattleRewardInfo p1)
		: this()
	{
		Score_ = p1.Score_;
		DropId_ = p1.DropId_;
		Rarity_ = p1.Rarity_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotBattleRewardInfo Clone()
	{
		return new BotBattleRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotBattleRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotBattleRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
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
		if (Score != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Score);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DropId);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Rarity);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotBattleRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
			}
			if (p1.Rarity != Rarity.Rarity_None)
			{
				Rarity = p1.Rarity;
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
				Score = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			case 24u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			}
		}
	}
}

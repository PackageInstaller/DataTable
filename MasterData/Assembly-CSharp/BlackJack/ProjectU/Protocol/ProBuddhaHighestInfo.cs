using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBuddhaHighestInfo : IMessage<ProBuddhaHighestInfo>, IMessage, IEquatable<ProBuddhaHighestInfo>, IDeepCloneable<ProBuddhaHighestInfo>
{
	private static readonly MessageParser<ProBuddhaHighestInfo> _parser = new MessageParser<ProBuddhaHighestInfo>(() => new ProBuddhaHighestInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int DifficultyFieldNumber = 2;

	private int Difficulty_;

	public const int BattleAchievementIndexesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleAchievementIndexes_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> BattleAchievementIndexes_ = new RepeatedField<int>();

	public const int MissionIndexesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MissionIndexes_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> MissionIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBuddhaHighestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Difficulty
	{
		get
		{
			return Difficulty_;
		}
		set
		{
			Difficulty_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleAchievementIndexes => BattleAchievementIndexes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionIndexes => MissionIndexes_;

	[DebuggerNonUserCode]
	public ProBuddhaHighestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBuddhaHighestInfo(ProBuddhaHighestInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Difficulty_ = _1.Difficulty_;
		BattleAchievementIndexes_ = _1.BattleAchievementIndexes_.Clone();
		MissionIndexes_ = _1.MissionIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBuddhaHighestInfo Clone()
	{
		return new ProBuddhaHighestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBuddhaHighestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBuddhaHighestInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Difficulty != _1.Difficulty)
		{
			return false;
		}
		if (!BattleAchievementIndexes_.Equals(_1.BattleAchievementIndexes_))
		{
			return false;
		}
		if (!MissionIndexes_.Equals(_1.MissionIndexes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		num ^= BattleAchievementIndexes_.GetHashCode();
		num ^= MissionIndexes_.GetHashCode();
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
		if (Type != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Type);
		}
		if (Difficulty != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Difficulty);
		}
		BattleAchievementIndexes_.WriteTo(_1, _repeated_BattleAchievementIndexes_codec);
		MissionIndexes_.WriteTo(_1, _repeated_MissionIndexes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		num += BattleAchievementIndexes_.CalculateSize(_repeated_BattleAchievementIndexes_codec);
		num += MissionIndexes_.CalculateSize(_repeated_MissionIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBuddhaHighestInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.Difficulty != 0)
			{
				Difficulty = _1.Difficulty;
			}
			BattleAchievementIndexes_.Add(_1.BattleAchievementIndexes_);
			MissionIndexes_.Add(_1.MissionIndexes_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				Type = _1.ReadInt32();
				break;
			case 16u:
				Difficulty = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				BattleAchievementIndexes_.AddEntriesFrom(_1, _repeated_BattleAchievementIndexes_codec);
				break;
			case 32u:
			case 34u:
				MissionIndexes_.AddEntriesFrom(_1, _repeated_MissionIndexes_codec);
				break;
			}
		}
	}
}

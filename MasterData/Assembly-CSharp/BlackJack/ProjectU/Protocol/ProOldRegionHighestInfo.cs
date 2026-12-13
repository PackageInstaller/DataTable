using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProOldRegionHighestInfo : IMessage<ProOldRegionHighestInfo>, IMessage, IEquatable<ProOldRegionHighestInfo>, IDeepCloneable<ProOldRegionHighestInfo>
{
	private static readonly MessageParser<ProOldRegionHighestInfo> _parser = new MessageParser<ProOldRegionHighestInfo>(() => new ProOldRegionHighestInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private int Type_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int BattleAchievementIndexesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BattleAchievementIndexes_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> BattleAchievementIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProOldRegionHighestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(202);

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
	public RepeatedField<int> BattleAchievementIndexes => BattleAchievementIndexes_;

	[DebuggerNonUserCode]
	public ProOldRegionHighestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProOldRegionHighestInfo(ProOldRegionHighestInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Score_ = _1.Score_;
		BattleAchievementIndexes_ = _1.BattleAchievementIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOldRegionHighestInfo Clone()
	{
		return new ProOldRegionHighestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProOldRegionHighestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOldRegionHighestInfo _1)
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
		if (Score != _1.Score)
		{
			return false;
		}
		if (!BattleAchievementIndexes_.Equals(_1.BattleAchievementIndexes_))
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
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= BattleAchievementIndexes_.GetHashCode();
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
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		BattleAchievementIndexes_.WriteTo(_1, _repeated_BattleAchievementIndexes_codec);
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
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += BattleAchievementIndexes_.CalculateSize(_repeated_BattleAchievementIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProOldRegionHighestInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != 0)
			{
				Type = _1.Type;
			}
			if (_1.Score != 0)
			{
				Score = _1.Score;
			}
			BattleAchievementIndexes_.Add(_1.BattleAchievementIndexes_);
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
				Score = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				BattleAchievementIndexes_.AddEntriesFrom(_1, _repeated_BattleAchievementIndexes_codec);
				break;
			}
		}
	}
}

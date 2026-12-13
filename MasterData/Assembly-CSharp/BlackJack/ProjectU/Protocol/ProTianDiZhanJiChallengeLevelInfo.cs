using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiZhanJiChallengeLevelInfo : IMessage<ProTianDiZhanJiChallengeLevelInfo>, IMessage, IEquatable<ProTianDiZhanJiChallengeLevelInfo>, IDeepCloneable<ProTianDiZhanJiChallengeLevelInfo>
{
	private static readonly MessageParser<ProTianDiZhanJiChallengeLevelInfo> _parser = new MessageParser<ProTianDiZhanJiChallengeLevelInfo>(() => new ProTianDiZhanJiChallengeLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int ScoreFieldNumber = 2;

	private int Score_;

	public const int PickAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PickAffixIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PickAffixIds_ = new RepeatedField<int>();

	public const int BattleSceneLevelFieldNumber = 4;

	private int BattleSceneLevel_;

	public const int DetailScoreInfoFieldNumber = 5;

	private ProTianDiZhanJiChallengeLevelDetailScoreInfo DetailScoreInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiZhanJiChallengeLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(323);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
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
	public RepeatedField<int> PickAffixIds => PickAffixIds_;

	[DebuggerNonUserCode]
	public int BattleSceneLevel
	{
		get
		{
			return BattleSceneLevel_;
		}
		set
		{
			BattleSceneLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelDetailScoreInfo DetailScoreInfo
	{
		get
		{
			return DetailScoreInfo_;
		}
		set
		{
			DetailScoreInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelInfo(ProTianDiZhanJiChallengeLevelInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Score_ = _1.Score_;
		PickAffixIds_ = _1.PickAffixIds_.Clone();
		BattleSceneLevel_ = _1.BattleSceneLevel_;
		DetailScoreInfo_ = ((_1.DetailScoreInfo_ != null) ? _1.DetailScoreInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelInfo Clone()
	{
		return new ProTianDiZhanJiChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiZhanJiChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (!PickAffixIds_.Equals(_1.PickAffixIds_))
		{
			return false;
		}
		if (BattleSceneLevel != _1.BattleSceneLevel)
		{
			return false;
		}
		if (!object.Equals(DetailScoreInfo, _1.DetailScoreInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= PickAffixIds_.GetHashCode();
		if (BattleSceneLevel != 0)
		{
			num ^= BattleSceneLevel.GetHashCode();
		}
		if (DetailScoreInfo_ != null)
		{
			num ^= DetailScoreInfo.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Score);
		}
		PickAffixIds_.WriteTo(_1, _repeated_PickAffixIds_codec);
		if (BattleSceneLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleSceneLevel);
		}
		if (DetailScoreInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(DetailScoreInfo);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += PickAffixIds_.CalculateSize(_repeated_PickAffixIds_codec);
		if (BattleSceneLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneLevel);
		}
		if (DetailScoreInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DetailScoreInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiZhanJiChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		PickAffixIds_.Add(_1.PickAffixIds_);
		if (_1.BattleSceneLevel != 0)
		{
			BattleSceneLevel = _1.BattleSceneLevel;
		}
		if (_1.DetailScoreInfo_ != null)
		{
			if (DetailScoreInfo_ == null)
			{
				DetailScoreInfo_ = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
			}
			DetailScoreInfo.MergeFrom(_1.DetailScoreInfo);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				Score = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PickAffixIds_.AddEntriesFrom(_1, _repeated_PickAffixIds_codec);
				break;
			case 32u:
				BattleSceneLevel = _1.ReadInt32();
				break;
			case 42u:
				if (DetailScoreInfo_ == null)
				{
					DetailScoreInfo_ = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
				}
				_1.ReadMessage(DetailScoreInfo_);
				break;
			}
		}
	}
}

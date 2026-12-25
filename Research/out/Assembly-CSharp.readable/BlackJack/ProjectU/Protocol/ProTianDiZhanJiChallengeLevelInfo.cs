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
	public ProTianDiZhanJiChallengeLevelInfo(ProTianDiZhanJiChallengeLevelInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Score_ = p1.Score_;
		PickAffixIds_ = p1.PickAffixIds_.Clone();
		BattleSceneLevel_ = p1.BattleSceneLevel_;
		DetailScoreInfo_ = ((p1.DetailScoreInfo_ != null) ? p1.DetailScoreInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiChallengeLevelInfo Clone()
	{
		return new ProTianDiZhanJiChallengeLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiZhanJiChallengeLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!PickAffixIds_.Equals(p1.PickAffixIds_))
		{
			return false;
		}
		if (BattleSceneLevel != p1.BattleSceneLevel)
		{
			return false;
		}
		if (!object.Equals(DetailScoreInfo, p1.DetailScoreInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Score);
		}
		PickAffixIds_.WriteTo(p1, _repeated_PickAffixIds_codec);
		if (BattleSceneLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleSceneLevel);
		}
		if (DetailScoreInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(DetailScoreInfo);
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
	public void MergeFrom(ProTianDiZhanJiChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		PickAffixIds_.Add(p1.PickAffixIds_);
		if (p1.BattleSceneLevel != 0)
		{
			BattleSceneLevel = p1.BattleSceneLevel;
		}
		if (p1.DetailScoreInfo_ != null)
		{
			if (DetailScoreInfo_ == null)
			{
				DetailScoreInfo_ = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
			}
			DetailScoreInfo.MergeFrom(p1.DetailScoreInfo);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				Score = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PickAffixIds_.AddEntriesFrom(p1, _repeated_PickAffixIds_codec);
				break;
			case 32u:
				BattleSceneLevel = p1.ReadInt32();
				break;
			case 42u:
				if (DetailScoreInfo_ == null)
				{
					DetailScoreInfo_ = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
				}
				p1.ReadMessage(DetailScoreInfo_);
				break;
			}
		}
	}
}

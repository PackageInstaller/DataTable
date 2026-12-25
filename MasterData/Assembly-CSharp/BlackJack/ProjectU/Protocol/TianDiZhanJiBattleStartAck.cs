using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiZhanJiBattleStartAck : IMessage<TianDiZhanJiBattleStartAck>, IMessage, IEquatable<TianDiZhanJiBattleStartAck>, IDeepCloneable<TianDiZhanJiBattleStartAck>
{
	private static readonly MessageParser<TianDiZhanJiBattleStartAck> _parser = new MessageParser<TianDiZhanJiBattleStartAck>(() => new TianDiZhanJiBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int BattleSceneLevelFieldNumber = 3;

	private int BattleSceneLevel_;

	public const int PickAffixIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PickAffixIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> PickAffixIds_ = new RepeatedField<int>();

	public const int BeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TianDiZhanJiBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiZhanJiReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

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
	public RepeatedField<int> PickAffixIds => PickAffixIds_;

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
	public TianDiZhanJiBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleStartAck(TianDiZhanJiBattleStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		BattleSceneLevel_ = p1.BattleSceneLevel_;
		PickAffixIds_ = p1.PickAffixIds_.Clone();
		BeginInfo_ = ((p1.BeginInfo_ != null) ? p1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleStartAck Clone()
	{
		return new TianDiZhanJiBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiZhanJiBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiZhanJiBattleStartAck p1)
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
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (BattleSceneLevel != p1.BattleSceneLevel)
		{
			return false;
		}
		if (!PickAffixIds_.Equals(p1.PickAffixIds_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (BattleSceneLevel != 0)
		{
			num ^= BattleSceneLevel.GetHashCode();
		}
		num ^= PickAffixIds_.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		if (BattleSceneLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneLevel);
		}
		PickAffixIds_.WriteTo(p1, _repeated_PickAffixIds_codec);
		if (BeginInfo_ != null)
		{
			p1.WriteRawTag(42);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (BattleSceneLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneLevel);
		}
		num += PickAffixIds_.CalculateSize(_repeated_PickAffixIds_codec);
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
	public void MergeFrom(TianDiZhanJiBattleStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.BattleSceneLevel != 0)
		{
			BattleSceneLevel = p1.BattleSceneLevel;
		}
		PickAffixIds_.Add(p1.PickAffixIds_);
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
				LevelId = p1.ReadInt32();
				break;
			case 24u:
				BattleSceneLevel = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				PickAffixIds_.AddEntriesFrom(p1, _repeated_PickAffixIds_codec);
				break;
			case 42u:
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

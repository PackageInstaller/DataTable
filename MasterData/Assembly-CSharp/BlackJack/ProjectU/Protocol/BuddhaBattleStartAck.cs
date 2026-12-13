using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuddhaBattleStartAck : IMessage<BuddhaBattleStartAck>, IMessage, IEquatable<BuddhaBattleStartAck>, IDeepCloneable<BuddhaBattleStartAck>
{
	private static readonly MessageParser<BuddhaBattleStartAck> _parser = new MessageParser<BuddhaBattleStartAck>(() => new BuddhaBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int OurAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_OurAffixIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> OurAffixIds_ = new RepeatedField<int>();

	public const int EnemyAffixIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_EnemyAffixIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> EnemyAffixIds_ = new RepeatedField<int>();

	public const int BeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BuddhaBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<int> OurAffixIds => OurAffixIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EnemyAffixIds => EnemyAffixIds_;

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
	public BuddhaBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public BuddhaBattleStartAck(BuddhaBattleStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		LevelId_ = _1.LevelId_;
		OurAffixIds_ = _1.OurAffixIds_.Clone();
		EnemyAffixIds_ = _1.EnemyAffixIds_.Clone();
		BeginInfo_ = ((_1.BeginInfo_ != null) ? _1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBattleStartAck Clone()
	{
		return new BuddhaBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuddhaBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBattleStartAck _1)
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
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (!OurAffixIds_.Equals(_1.OurAffixIds_))
		{
			return false;
		}
		if (!EnemyAffixIds_.Equals(_1.EnemyAffixIds_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= OurAffixIds_.GetHashCode();
		num ^= EnemyAffixIds_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		OurAffixIds_.WriteTo(_1, _repeated_OurAffixIds_codec);
		EnemyAffixIds_.WriteTo(_1, _repeated_EnemyAffixIds_codec);
		if (BeginInfo_ != null)
		{
			_1.WriteRawTag(42);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += OurAffixIds_.CalculateSize(_repeated_OurAffixIds_codec);
		num += EnemyAffixIds_.CalculateSize(_repeated_EnemyAffixIds_codec);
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
	public void MergeFrom(BuddhaBattleStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		OurAffixIds_.Add(_1.OurAffixIds_);
		EnemyAffixIds_.Add(_1.EnemyAffixIds_);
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				OurAffixIds_.AddEntriesFrom(_1, _repeated_OurAffixIds_codec);
				break;
			case 32u:
			case 34u:
				EnemyAffixIds_.AddEntriesFrom(_1, _repeated_EnemyAffixIds_codec);
				break;
			case 42u:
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

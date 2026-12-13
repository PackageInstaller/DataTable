using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuddhaBattleStartReq : IMessage<BuddhaBattleStartReq>, IMessage, IEquatable<BuddhaBattleStartReq>, IDeepCloneable<BuddhaBattleStartReq>
{
	private static readonly MessageParser<BuddhaBattleStartReq> _parser = new MessageParser<BuddhaBattleStartReq>(() => new BuddhaBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int OurAffixIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_OurAffixIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> OurAffixIds_ = new RepeatedField<int>();

	public const int EnemyAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EnemyAffixIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> EnemyAffixIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BuddhaBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuddhaReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BuddhaBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public BuddhaBattleStartReq(BuddhaBattleStartReq _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		OurAffixIds_ = _1.OurAffixIds_.Clone();
		EnemyAffixIds_ = _1.EnemyAffixIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaBattleStartReq Clone()
	{
		return new BuddhaBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuddhaBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= OurAffixIds_.GetHashCode();
		num ^= EnemyAffixIds_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		OurAffixIds_.WriteTo(_1, _repeated_OurAffixIds_codec);
		EnemyAffixIds_.WriteTo(_1, _repeated_EnemyAffixIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += OurAffixIds_.CalculateSize(_repeated_OurAffixIds_codec);
		num += EnemyAffixIds_.CalculateSize(_repeated_EnemyAffixIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuddhaBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			OurAffixIds_.Add(_1.OurAffixIds_);
			EnemyAffixIds_.Add(_1.EnemyAffixIds_);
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				OurAffixIds_.AddEntriesFrom(_1, _repeated_OurAffixIds_codec);
				break;
			case 24u:
			case 26u:
				EnemyAffixIds_.AddEntriesFrom(_1, _repeated_EnemyAffixIds_codec);
				break;
			}
		}
	}
}

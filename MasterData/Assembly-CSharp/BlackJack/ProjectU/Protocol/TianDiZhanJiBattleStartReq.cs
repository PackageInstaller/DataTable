using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TianDiZhanJiBattleStartReq : IMessage<TianDiZhanJiBattleStartReq>, IMessage, IEquatable<TianDiZhanJiBattleStartReq>, IDeepCloneable<TianDiZhanJiBattleStartReq>
{
	private static readonly MessageParser<TianDiZhanJiBattleStartReq> _parser = new MessageParser<TianDiZhanJiBattleStartReq>(() => new TianDiZhanJiBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int BattleSceneLevelFieldNumber = 2;

	private int BattleSceneLevel_;

	public const int PickAffixIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PickAffixIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PickAffixIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<TianDiZhanJiBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiZhanJiReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TianDiZhanJiBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleStartReq(TianDiZhanJiBattleStartReq p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		BattleSceneLevel_ = p1.BattleSceneLevel_;
		PickAffixIds_ = p1.PickAffixIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TianDiZhanJiBattleStartReq Clone()
	{
		return new TianDiZhanJiBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TianDiZhanJiBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TianDiZhanJiBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (BattleSceneLevel != 0)
		{
			num ^= BattleSceneLevel.GetHashCode();
		}
		num ^= PickAffixIds_.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (BattleSceneLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleSceneLevel);
		}
		PickAffixIds_.WriteTo(p1, _repeated_PickAffixIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (BattleSceneLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneLevel);
		}
		num += PickAffixIds_.CalculateSize(_repeated_PickAffixIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TianDiZhanJiBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.BattleSceneLevel != 0)
			{
				BattleSceneLevel = p1.BattleSceneLevel;
			}
			PickAffixIds_.Add(p1.PickAffixIds_);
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				BattleSceneLevel = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				PickAffixIds_.AddEntriesFrom(p1, _repeated_PickAffixIds_codec);
				break;
			}
		}
	}
}

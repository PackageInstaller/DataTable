using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerStartTowerGameReq : IMessage<ClimbTowerStartTowerGameReq>, IMessage, IEquatable<ClimbTowerStartTowerGameReq>, IDeepCloneable<ClimbTowerStartTowerGameReq>
{
	private static readonly MessageParser<ClimbTowerStartTowerGameReq> _parser = new MessageParser<ClimbTowerStartTowerGameReq>(() => new ClimbTowerStartTowerGameReq());

	private UnknownFieldSet _unknownFields;

	public const int TowerIdFieldNumber = 1;

	private int TowerId_;

	public const int FormationCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FormationCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FormationCharIds_ = new RepeatedField<int>();

	public const int DifficultyFieldNumber = 3;

	private int Difficulty_;

	public const int UsedLimitatorsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_UsedLimitators_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> UsedLimitators_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerStartTowerGameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationCharIds => FormationCharIds_;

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
	public RepeatedField<int> UsedLimitators => UsedLimitators_;

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameReq()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameReq(ClimbTowerStartTowerGameReq p1)
		: this()
	{
		TowerId_ = p1.TowerId_;
		FormationCharIds_ = p1.FormationCharIds_.Clone();
		Difficulty_ = p1.Difficulty_;
		UsedLimitators_ = p1.UsedLimitators_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameReq Clone()
	{
		return new ClimbTowerStartTowerGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerStartTowerGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerStartTowerGameReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (!FormationCharIds_.Equals(p1.FormationCharIds_))
		{
			return false;
		}
		if (Difficulty != p1.Difficulty)
		{
			return false;
		}
		if (!UsedLimitators_.Equals(p1.UsedLimitators_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		num ^= FormationCharIds_.GetHashCode();
		if (Difficulty != 0)
		{
			num ^= Difficulty.GetHashCode();
		}
		num ^= UsedLimitators_.GetHashCode();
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
		if (TowerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TowerId);
		}
		FormationCharIds_.WriteTo(p1, _repeated_FormationCharIds_codec);
		if (Difficulty != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Difficulty);
		}
		UsedLimitators_.WriteTo(p1, _repeated_UsedLimitators_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		num += FormationCharIds_.CalculateSize(_repeated_FormationCharIds_codec);
		if (Difficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Difficulty);
		}
		num += UsedLimitators_.CalculateSize(_repeated_UsedLimitators_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerStartTowerGameReq p1)
	{
		if (p1 != null)
		{
			if (p1.TowerId != 0)
			{
				TowerId = p1.TowerId;
			}
			FormationCharIds_.Add(p1.FormationCharIds_);
			if (p1.Difficulty != 0)
			{
				Difficulty = p1.Difficulty;
			}
			UsedLimitators_.Add(p1.UsedLimitators_);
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
				TowerId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FormationCharIds_.AddEntriesFrom(p1, _repeated_FormationCharIds_codec);
				break;
			case 24u:
				Difficulty = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				UsedLimitators_.AddEntriesFrom(p1, _repeated_UsedLimitators_codec);
				break;
			}
		}
	}
}

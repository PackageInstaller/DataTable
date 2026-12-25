using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateBattleStartAck : IMessage<TearlessGateBattleStartAck>, IMessage, IEquatable<TearlessGateBattleStartAck>, IDeepCloneable<TearlessGateBattleStartAck>
{
	private static readonly MessageParser<TearlessGateBattleStartAck> _parser = new MessageParser<TearlessGateBattleStartAck>(() => new TearlessGateBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PosFieldNumber = 2;

	private ProGrid2D Pos_;

	public const int UsedBattleActiveItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_UsedBattleActiveItems_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> UsedBattleActiveItems_ = new RepeatedField<int>();

	public const int ChooseIndexFieldNumber = 4;

	private int ChooseIndex_;

	public const int BattleBeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BattleBeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(41);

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
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UsedBattleActiveItems => UsedBattleActiveItems_;

	[DebuggerNonUserCode]
	public int ChooseIndex
	{
		get
		{
			return ChooseIndex_;
		}
		set
		{
			ChooseIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartAck(TearlessGateBattleStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		UsedBattleActiveItems_ = p1.UsedBattleActiveItems_.Clone();
		ChooseIndex_ = p1.ChooseIndex_;
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartAck Clone()
	{
		return new TearlessGateBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateBattleStartAck p1)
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
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		if (!UsedBattleActiveItems_.Equals(p1.UsedBattleActiveItems_))
		{
			return false;
		}
		if (ChooseIndex != p1.ChooseIndex)
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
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
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		num ^= UsedBattleActiveItems_.GetHashCode();
		if (ChooseIndex != 0)
		{
			num ^= ChooseIndex.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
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
		if (Pos_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Pos);
		}
		UsedBattleActiveItems_.WriteTo(p1, _repeated_UsedBattleActiveItems_codec);
		if (ChooseIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ChooseIndex);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BattleBeginInfo);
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
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		num += UsedBattleActiveItems_.CalculateSize(_repeated_UsedBattleActiveItems_codec);
		if (ChooseIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChooseIndex);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateBattleStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		UsedBattleActiveItems_.Add(p1.UsedBattleActiveItems_);
		if (p1.ChooseIndex != 0)
		{
			ChooseIndex = p1.ChooseIndex;
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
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
			case 18u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 24u:
			case 26u:
				UsedBattleActiveItems_.AddEntriesFrom(p1, _repeated_UsedBattleActiveItems_codec);
				break;
			case 32u:
				ChooseIndex = p1.ReadInt32();
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			}
		}
	}
}

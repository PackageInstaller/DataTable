using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateBattleStartReq : IMessage<TearlessGateBattleStartReq>, IMessage, IEquatable<TearlessGateBattleStartReq>, IDeepCloneable<TearlessGateBattleStartReq>
{
	private static readonly MessageParser<TearlessGateBattleStartReq> _parser = new MessageParser<TearlessGateBattleStartReq>(() => new TearlessGateBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int PosFieldNumber = 1;

	private ProGrid2D Pos_;

	public const int UsedBattleActiveItemsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UsedBattleActiveItems_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UsedBattleActiveItems_ = new RepeatedField<int>();

	public const int ChooseIndexFieldNumber = 3;

	private int ChooseIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public TearlessGateBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartReq(TearlessGateBattleStartReq _1)
		: this()
	{
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		UsedBattleActiveItems_ = _1.UsedBattleActiveItems_.Clone();
		ChooseIndex_ = _1.ChooseIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartReq Clone()
	{
		return new TearlessGateBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		if (!UsedBattleActiveItems_.Equals(_1.UsedBattleActiveItems_))
		{
			return false;
		}
		if (ChooseIndex != _1.ChooseIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		num ^= UsedBattleActiveItems_.GetHashCode();
		if (ChooseIndex != 0)
		{
			num ^= ChooseIndex.GetHashCode();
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
		if (Pos_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Pos);
		}
		UsedBattleActiveItems_.WriteTo(_1, _repeated_UsedBattleActiveItems_codec);
		if (ChooseIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChooseIndex);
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
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		num += UsedBattleActiveItems_.CalculateSize(_repeated_UsedBattleActiveItems_codec);
		if (ChooseIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChooseIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateBattleStartReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		UsedBattleActiveItems_.Add(_1.UsedBattleActiveItems_);
		if (_1.ChooseIndex != 0)
		{
			ChooseIndex = _1.ChooseIndex;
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 16u:
			case 18u:
				UsedBattleActiveItems_.AddEntriesFrom(_1, _repeated_UsedBattleActiveItems_codec);
				break;
			case 24u:
				ChooseIndex = _1.ReadInt32();
				break;
			}
		}
	}
}

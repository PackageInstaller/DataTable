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
	public TearlessGateBattleStartReq(TearlessGateBattleStartReq p1)
		: this()
	{
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		UsedBattleActiveItems_ = p1.UsedBattleActiveItems_.Clone();
		ChooseIndex_ = p1.ChooseIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleStartReq Clone()
	{
		return new TearlessGateBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Pos_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Pos);
		}
		UsedBattleActiveItems_.WriteTo(p1, _repeated_UsedBattleActiveItems_codec);
		if (ChooseIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ChooseIndex);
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
	public void MergeFrom(TearlessGateBattleStartReq p1)
	{
		if (p1 == null)
		{
			return;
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
			case 10u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 16u:
			case 18u:
				UsedBattleActiveItems_.AddEntriesFrom(p1, _repeated_UsedBattleActiveItems_codec);
				break;
			case 24u:
				ChooseIndex = p1.ReadInt32();
				break;
			}
		}
	}
}

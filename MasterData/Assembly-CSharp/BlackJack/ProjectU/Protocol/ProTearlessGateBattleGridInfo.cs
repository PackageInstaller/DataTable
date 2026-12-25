using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateBattleGridInfo : IMessage<ProTearlessGateBattleGridInfo>, IMessage, IEquatable<ProTearlessGateBattleGridInfo>, IDeepCloneable<ProTearlessGateBattleGridInfo>
{
	private static readonly MessageParser<ProTearlessGateBattleGridInfo> _parser = new MessageParser<ProTearlessGateBattleGridInfo>(() => new ProTearlessGateBattleGridInfo());

	private UnknownFieldSet _unknownFields;

	public const int MonsterIdFieldNumber = 1;

	private int MonsterId_;

	public const int MaxHpFieldNumber = 2;

	private int MaxHp_;

	public const int HpFieldNumber = 3;

	private int Hp_;

	public const int BufIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> BufIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateBattleGridInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MonsterId
	{
		get
		{
			return MonsterId_;
		}
		set
		{
			MonsterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxHp
	{
		get
		{
			return MaxHp_;
		}
		set
		{
			MaxHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Hp
	{
		get
		{
			return Hp_;
		}
		set
		{
			Hp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public ProTearlessGateBattleGridInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleGridInfo(ProTearlessGateBattleGridInfo p1)
		: this()
	{
		MonsterId_ = p1.MonsterId_;
		MaxHp_ = p1.MaxHp_;
		Hp_ = p1.Hp_;
		BufIds_ = p1.BufIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleGridInfo Clone()
	{
		return new ProTearlessGateBattleGridInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateBattleGridInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateBattleGridInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MonsterId != p1.MonsterId)
		{
			return false;
		}
		if (MaxHp != p1.MaxHp)
		{
			return false;
		}
		if (Hp != p1.Hp)
		{
			return false;
		}
		if (!BufIds_.Equals(p1.BufIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MonsterId != 0)
		{
			num ^= MonsterId.GetHashCode();
		}
		if (MaxHp != 0)
		{
			num ^= MaxHp.GetHashCode();
		}
		if (Hp != 0)
		{
			num ^= Hp.GetHashCode();
		}
		num ^= BufIds_.GetHashCode();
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
		if (MonsterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MonsterId);
		}
		if (MaxHp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MaxHp);
		}
		if (Hp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Hp);
		}
		BufIds_.WriteTo(p1, _repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MonsterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterId);
		}
		if (MaxHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHp);
		}
		if (Hp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Hp);
		}
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateBattleGridInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MonsterId != 0)
			{
				MonsterId = p1.MonsterId;
			}
			if (p1.MaxHp != 0)
			{
				MaxHp = p1.MaxHp;
			}
			if (p1.Hp != 0)
			{
				Hp = p1.Hp;
			}
			BufIds_.Add(p1.BufIds_);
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
				MonsterId = p1.ReadInt32();
				break;
			case 16u:
				MaxHp = p1.ReadInt32();
				break;
			case 24u:
				Hp = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				BufIds_.AddEntriesFrom(p1, _repeated_BufIds_codec);
				break;
			}
		}
	}
}

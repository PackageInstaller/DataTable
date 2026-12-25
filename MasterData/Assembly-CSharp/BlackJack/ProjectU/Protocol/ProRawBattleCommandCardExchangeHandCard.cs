using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandCardExchangeHandCard : IMessage<ProRawBattleCommandCardExchangeHandCard>, IMessage, IEquatable<ProRawBattleCommandCardExchangeHandCard>, IDeepCloneable<ProRawBattleCommandCardExchangeHandCard>
{
	private static readonly MessageParser<ProRawBattleCommandCardExchangeHandCard> _parser = new MessageParser<ProRawBattleCommandCardExchangeHandCard>(() => new ProRawBattleCommandCardExchangeHandCard());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int InstanceCardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_InstanceCardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> InstanceCardIds_ = new RepeatedField<int>();

	public const int ExecuteTimeFieldNumber = 3;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandCardExchangeHandCard> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InstanceCardIds => InstanceCardIds_;

	[DebuggerNonUserCode]
	public long ExecuteTime
	{
		get
		{
			return ExecuteTime_;
		}
		set
		{
			ExecuteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardExchangeHandCard()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardExchangeHandCard(ProRawBattleCommandCardExchangeHandCard p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		InstanceCardIds_ = p1.InstanceCardIds_.Clone();
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardExchangeHandCard Clone()
	{
		return new ProRawBattleCommandCardExchangeHandCard(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandCardExchangeHandCard);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCardExchangeHandCard p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (!InstanceCardIds_.Equals(p1.InstanceCardIds_))
		{
			return false;
		}
		if (ExecuteTime != p1.ExecuteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		num ^= InstanceCardIds_.GetHashCode();
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		InstanceCardIds_.WriteTo(p1, _repeated_InstanceCardIds_codec);
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(ExecuteTime);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		num += InstanceCardIds_.CalculateSize(_repeated_InstanceCardIds_codec);
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandCardExchangeHandCard p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			InstanceCardIds_.Add(p1.InstanceCardIds_);
			if (p1.ExecuteTime != 0L)
			{
				ExecuteTime = p1.ExecuteTime;
			}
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				InstanceCardIds_.AddEntriesFrom(p1, _repeated_InstanceCardIds_codec);
				break;
			case 24u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}

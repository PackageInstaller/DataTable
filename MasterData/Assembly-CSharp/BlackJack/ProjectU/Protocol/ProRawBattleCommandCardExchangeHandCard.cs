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
	public ProRawBattleCommandCardExchangeHandCard(ProRawBattleCommandCardExchangeHandCard _1)
		: this()
	{
		ControllerId_ = _1.ControllerId_;
		InstanceCardIds_ = _1.InstanceCardIds_.Clone();
		ExecuteTime_ = _1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandCardExchangeHandCard Clone()
	{
		return new ProRawBattleCommandCardExchangeHandCard(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRawBattleCommandCardExchangeHandCard);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandCardExchangeHandCard _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ControllerId != _1.ControllerId)
		{
			return false;
		}
		if (!InstanceCardIds_.Equals(_1.InstanceCardIds_))
		{
			return false;
		}
		if (ExecuteTime != _1.ExecuteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ControllerId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ControllerId);
		}
		InstanceCardIds_.WriteTo(_1, _repeated_InstanceCardIds_codec);
		if (ExecuteTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(ExecuteTime);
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
	public void MergeFrom(ProRawBattleCommandCardExchangeHandCard _1)
	{
		if (_1 != null)
		{
			if (_1.ControllerId != 0)
			{
				ControllerId = _1.ControllerId;
			}
			InstanceCardIds_.Add(_1.InstanceCardIds_);
			if (_1.ExecuteTime != 0L)
			{
				ExecuteTime = _1.ExecuteTime;
			}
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
				ControllerId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				InstanceCardIds_.AddEntriesFrom(_1, _repeated_InstanceCardIds_codec);
				break;
			case 24u:
				ExecuteTime = _1.ReadInt64();
				break;
			}
		}
	}
}

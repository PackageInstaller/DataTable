using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMountainEventInfo : IMessage<ProMountainEventInfo>, IMessage, IEquatable<ProMountainEventInfo>, IDeepCloneable<ProMountainEventInfo>
{
	private static readonly MessageParser<ProMountainEventInfo> _parser = new MessageParser<ProMountainEventInfo>(() => new ProMountainEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventTypeFieldNumber = 1;

	private int EventType_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int PrayBuffIdFieldNumber = 3;

	private int PrayBuffId_;

	public const int ShopItemIndexesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ShopItemIndexes_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ShopItemIndexes_ = new RepeatedField<int>();

	public const int DialogRewardIndexesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DialogRewardIndexes_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> DialogRewardIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMountainEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(144);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PrayBuffId
	{
		get
		{
			return PrayBuffId_;
		}
		set
		{
			PrayBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ShopItemIndexes => ShopItemIndexes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DialogRewardIndexes => DialogRewardIndexes_;

	[DebuggerNonUserCode]
	public ProMountainEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMountainEventInfo(ProMountainEventInfo _1)
		: this()
	{
		EventType_ = _1.EventType_;
		EventId_ = _1.EventId_;
		PrayBuffId_ = _1.PrayBuffId_;
		ShopItemIndexes_ = _1.ShopItemIndexes_.Clone();
		DialogRewardIndexes_ = _1.DialogRewardIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMountainEventInfo Clone()
	{
		return new ProMountainEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProMountainEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMountainEventInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (PrayBuffId != _1.PrayBuffId)
		{
			return false;
		}
		if (!ShopItemIndexes_.Equals(_1.ShopItemIndexes_))
		{
			return false;
		}
		if (!DialogRewardIndexes_.Equals(_1.DialogRewardIndexes_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (PrayBuffId != 0)
		{
			num ^= PrayBuffId.GetHashCode();
		}
		num ^= ShopItemIndexes_.GetHashCode();
		num ^= DialogRewardIndexes_.GetHashCode();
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
		if (EventType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventType);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (PrayBuffId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PrayBuffId);
		}
		ShopItemIndexes_.WriteTo(_1, _repeated_ShopItemIndexes_codec);
		DialogRewardIndexes_.WriteTo(_1, _repeated_DialogRewardIndexes_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (PrayBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrayBuffId);
		}
		num += ShopItemIndexes_.CalculateSize(_repeated_ShopItemIndexes_codec);
		num += DialogRewardIndexes_.CalculateSize(_repeated_DialogRewardIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMountainEventInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EventType != 0)
			{
				EventType = _1.EventType;
			}
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.PrayBuffId != 0)
			{
				PrayBuffId = _1.PrayBuffId;
			}
			ShopItemIndexes_.Add(_1.ShopItemIndexes_);
			DialogRewardIndexes_.Add(_1.DialogRewardIndexes_);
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
				EventType = _1.ReadInt32();
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				PrayBuffId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ShopItemIndexes_.AddEntriesFrom(_1, _repeated_ShopItemIndexes_codec);
				break;
			case 40u:
			case 42u:
				DialogRewardIndexes_.AddEntriesFrom(_1, _repeated_DialogRewardIndexes_codec);
				break;
			}
		}
	}
}

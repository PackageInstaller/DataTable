using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRandomStore : IMessage<ProRandomStore>, IMessage, IEquatable<ProRandomStore>, IDeepCloneable<ProRandomStore>
{
	private static readonly MessageParser<ProRandomStore> _parser = new MessageParser<ProRandomStore>(() => new ProRandomStore());

	private UnknownFieldSet _unknownFields;

	public const int StoreIdFieldNumber = 1;

	private int StoreId_;

	public const int NextRefreshTimeFieldNumber = 2;

	private long NextRefreshTime_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<ProRandomStoreItem> _repeated_Items_codec = FieldCodec.ForMessage(26u, ProRandomStoreItem.Parser);

	private readonly RepeatedField<ProRandomStoreItem> Items_ = new RepeatedField<ProRandomStoreItem>();

	public const int ManualRefreshNumsFieldNumber = 4;

	private int ManualRefreshNums_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRandomStore> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(112);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StoreId
	{
		get
		{
			return StoreId_;
		}
		set
		{
			StoreId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long NextRefreshTime
	{
		get
		{
			return NextRefreshTime_;
		}
		set
		{
			NextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRandomStoreItem> Items => Items_;

	[DebuggerNonUserCode]
	public int ManualRefreshNums
	{
		get
		{
			return ManualRefreshNums_;
		}
		set
		{
			ManualRefreshNums_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRandomStore()
	{
	}

	[DebuggerNonUserCode]
	public ProRandomStore(ProRandomStore _1)
		: this()
	{
		StoreId_ = _1.StoreId_;
		NextRefreshTime_ = _1.NextRefreshTime_;
		Items_ = _1.Items_.Clone();
		ManualRefreshNums_ = _1.ManualRefreshNums_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRandomStore Clone()
	{
		return new ProRandomStore(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRandomStore);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRandomStore _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (StoreId != _1.StoreId)
		{
			return false;
		}
		if (NextRefreshTime != _1.NextRefreshTime)
		{
			return false;
		}
		if (!Items_.Equals(_1.Items_))
		{
			return false;
		}
		if (ManualRefreshNums != _1.ManualRefreshNums)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StoreId != 0)
		{
			num ^= StoreId.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		num ^= Items_.GetHashCode();
		if (ManualRefreshNums != 0)
		{
			num ^= ManualRefreshNums.GetHashCode();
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
		if (StoreId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(StoreId);
		}
		if (NextRefreshTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(NextRefreshTime);
		}
		Items_.WriteTo(_1, _repeated_Items_codec);
		if (ManualRefreshNums != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ManualRefreshNums);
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
		if (StoreId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StoreId);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (ManualRefreshNums != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualRefreshNums);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRandomStore _1)
	{
		if (_1 != null)
		{
			if (_1.StoreId != 0)
			{
				StoreId = _1.StoreId;
			}
			if (_1.NextRefreshTime != 0L)
			{
				NextRefreshTime = _1.NextRefreshTime;
			}
			Items_.Add(_1.Items_);
			if (_1.ManualRefreshNums != 0)
			{
				ManualRefreshNums = _1.ManualRefreshNums;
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
				StoreId = _1.ReadInt32();
				break;
			case 16u:
				NextRefreshTime = _1.ReadInt64();
				break;
			case 26u:
				Items_.AddEntriesFrom(_1, _repeated_Items_codec);
				break;
			case 32u:
				ManualRefreshNums = _1.ReadInt32();
				break;
			}
		}
	}
}

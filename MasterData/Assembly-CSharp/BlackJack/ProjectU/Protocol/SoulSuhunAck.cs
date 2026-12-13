using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulSuhunAck : IMessage<SoulSuhunAck>, IMessage, IEquatable<SoulSuhunAck>, IDeepCloneable<SoulSuhunAck>
{
	private static readonly MessageParser<SoulSuhunAck> _parser = new MessageParser<SoulSuhunAck>(() => new SoulSuhunAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SelectedSoulInstanceIdsFieldNumber = 2;

	private static readonly FieldCodec<long> _repeated_SelectedSoulInstanceIds_codec = FieldCodec.ForInt64(18u);

	private readonly RepeatedField<long> SelectedSoulInstanceIds_ = new RepeatedField<long>();

	public const int IsSlimModeFieldNumber = 3;

	private bool IsSlimMode_;

	public const int UsedMaterialsFieldNumber = 4;

	private static readonly FieldCodec<ProItemInfo> _repeated_UsedMaterials_codec = FieldCodec.ForMessage(34u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> UsedMaterials_ = new RepeatedField<ProItemInfo>();

	public const int NewSoulItemFieldNumber = 5;

	private ProBagItemInfo NewSoulItem_;

	public const int lockedPropertyCountFieldNumber = 6;

	private int lockedPropertyCount_;

	public const int OtherProductFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_OtherProduct_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> OtherProduct_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SoulSuhunAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(29);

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
	public RepeatedField<long> SelectedSoulInstanceIds => SelectedSoulInstanceIds_;

	[DebuggerNonUserCode]
	public bool IsSlimMode
	{
		get
		{
			return IsSlimMode_;
		}
		set
		{
			IsSlimMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> UsedMaterials => UsedMaterials_;

	[DebuggerNonUserCode]
	public ProBagItemInfo NewSoulItem
	{
		get
		{
			return NewSoulItem_;
		}
		set
		{
			NewSoulItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int lockedPropertyCount
	{
		get
		{
			return lockedPropertyCount_;
		}
		set
		{
			lockedPropertyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> OtherProduct => OtherProduct_;

	[DebuggerNonUserCode]
	public SoulSuhunAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulSuhunAck(SoulSuhunAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SelectedSoulInstanceIds_ = _1.SelectedSoulInstanceIds_.Clone();
		IsSlimMode_ = _1.IsSlimMode_;
		UsedMaterials_ = _1.UsedMaterials_.Clone();
		NewSoulItem_ = ((_1.NewSoulItem_ != null) ? _1.NewSoulItem_.Clone() : null);
		lockedPropertyCount_ = _1.lockedPropertyCount_;
		OtherProduct_ = _1.OtherProduct_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulSuhunAck Clone()
	{
		return new SoulSuhunAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulSuhunAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulSuhunAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (!SelectedSoulInstanceIds_.Equals(_1.SelectedSoulInstanceIds_))
		{
			return false;
		}
		if (IsSlimMode != _1.IsSlimMode)
		{
			return false;
		}
		if (!UsedMaterials_.Equals(_1.UsedMaterials_))
		{
			return false;
		}
		if (!object.Equals(NewSoulItem, _1.NewSoulItem))
		{
			return false;
		}
		if (lockedPropertyCount != _1.lockedPropertyCount)
		{
			return false;
		}
		if (!OtherProduct_.Equals(_1.OtherProduct_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		num ^= SelectedSoulInstanceIds_.GetHashCode();
		if (IsSlimMode)
		{
			num ^= IsSlimMode.GetHashCode();
		}
		num ^= UsedMaterials_.GetHashCode();
		if (NewSoulItem_ != null)
		{
			num ^= NewSoulItem.GetHashCode();
		}
		if (lockedPropertyCount != 0)
		{
			num ^= lockedPropertyCount.GetHashCode();
		}
		num ^= OtherProduct_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		SelectedSoulInstanceIds_.WriteTo(_1, _repeated_SelectedSoulInstanceIds_codec);
		if (IsSlimMode)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsSlimMode);
		}
		UsedMaterials_.WriteTo(_1, _repeated_UsedMaterials_codec);
		if (NewSoulItem_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(NewSoulItem);
		}
		if (lockedPropertyCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(lockedPropertyCount);
		}
		OtherProduct_.WriteTo(_1, _repeated_OtherProduct_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		num += SelectedSoulInstanceIds_.CalculateSize(_repeated_SelectedSoulInstanceIds_codec);
		if (IsSlimMode)
		{
			num += 2;
		}
		num += UsedMaterials_.CalculateSize(_repeated_UsedMaterials_codec);
		if (NewSoulItem_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NewSoulItem);
		}
		if (lockedPropertyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(lockedPropertyCount);
		}
		num += OtherProduct_.CalculateSize(_repeated_OtherProduct_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulSuhunAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		SelectedSoulInstanceIds_.Add(_1.SelectedSoulInstanceIds_);
		if (_1.IsSlimMode)
		{
			IsSlimMode = _1.IsSlimMode;
		}
		UsedMaterials_.Add(_1.UsedMaterials_);
		if (_1.NewSoulItem_ != null)
		{
			if (NewSoulItem_ == null)
			{
				NewSoulItem_ = new ProBagItemInfo();
			}
			NewSoulItem.MergeFrom(_1.NewSoulItem);
		}
		if (_1.lockedPropertyCount != 0)
		{
			lockedPropertyCount = _1.lockedPropertyCount;
		}
		OtherProduct_.Add(_1.OtherProduct_);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				SelectedSoulInstanceIds_.AddEntriesFrom(_1, _repeated_SelectedSoulInstanceIds_codec);
				break;
			case 24u:
				IsSlimMode = _1.ReadBool();
				break;
			case 34u:
				UsedMaterials_.AddEntriesFrom(_1, _repeated_UsedMaterials_codec);
				break;
			case 42u:
				if (NewSoulItem_ == null)
				{
					NewSoulItem_ = new ProBagItemInfo();
				}
				_1.ReadMessage(NewSoulItem_);
				break;
			case 48u:
				lockedPropertyCount = _1.ReadInt32();
				break;
			case 58u:
				OtherProduct_.AddEntriesFrom(_1, _repeated_OtherProduct_codec);
				break;
			}
		}
	}
}

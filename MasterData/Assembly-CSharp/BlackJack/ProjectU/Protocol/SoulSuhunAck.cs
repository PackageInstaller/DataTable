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
	public SoulSuhunAck(SoulSuhunAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SelectedSoulInstanceIds_ = p1.SelectedSoulInstanceIds_.Clone();
		IsSlimMode_ = p1.IsSlimMode_;
		UsedMaterials_ = p1.UsedMaterials_.Clone();
		NewSoulItem_ = ((p1.NewSoulItem_ != null) ? p1.NewSoulItem_.Clone() : null);
		lockedPropertyCount_ = p1.lockedPropertyCount_;
		OtherProduct_ = p1.OtherProduct_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulSuhunAck Clone()
	{
		return new SoulSuhunAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulSuhunAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulSuhunAck p1)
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
		if (!SelectedSoulInstanceIds_.Equals(p1.SelectedSoulInstanceIds_))
		{
			return false;
		}
		if (IsSlimMode != p1.IsSlimMode)
		{
			return false;
		}
		if (!UsedMaterials_.Equals(p1.UsedMaterials_))
		{
			return false;
		}
		if (!object.Equals(NewSoulItem, p1.NewSoulItem))
		{
			return false;
		}
		if (lockedPropertyCount != p1.lockedPropertyCount)
		{
			return false;
		}
		if (!OtherProduct_.Equals(p1.OtherProduct_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		SelectedSoulInstanceIds_.WriteTo(p1, _repeated_SelectedSoulInstanceIds_codec);
		if (IsSlimMode)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsSlimMode);
		}
		UsedMaterials_.WriteTo(p1, _repeated_UsedMaterials_codec);
		if (NewSoulItem_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(NewSoulItem);
		}
		if (lockedPropertyCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(lockedPropertyCount);
		}
		OtherProduct_.WriteTo(p1, _repeated_OtherProduct_codec);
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
	public void MergeFrom(SoulSuhunAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		SelectedSoulInstanceIds_.Add(p1.SelectedSoulInstanceIds_);
		if (p1.IsSlimMode)
		{
			IsSlimMode = p1.IsSlimMode;
		}
		UsedMaterials_.Add(p1.UsedMaterials_);
		if (p1.NewSoulItem_ != null)
		{
			if (NewSoulItem_ == null)
			{
				NewSoulItem_ = new ProBagItemInfo();
			}
			NewSoulItem.MergeFrom(p1.NewSoulItem);
		}
		if (p1.lockedPropertyCount != 0)
		{
			lockedPropertyCount = p1.lockedPropertyCount;
		}
		OtherProduct_.Add(p1.OtherProduct_);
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
			case 16u:
			case 18u:
				SelectedSoulInstanceIds_.AddEntriesFrom(p1, _repeated_SelectedSoulInstanceIds_codec);
				break;
			case 24u:
				IsSlimMode = p1.ReadBool();
				break;
			case 34u:
				UsedMaterials_.AddEntriesFrom(p1, _repeated_UsedMaterials_codec);
				break;
			case 42u:
				if (NewSoulItem_ == null)
				{
					NewSoulItem_ = new ProBagItemInfo();
				}
				p1.ReadMessage(NewSoulItem_);
				break;
			case 48u:
				lockedPropertyCount = p1.ReadInt32();
				break;
			case 58u:
				OtherProduct_.AddEntriesFrom(p1, _repeated_OtherProduct_codec);
				break;
			}
		}
	}
}

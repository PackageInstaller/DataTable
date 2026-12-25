using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulSuhunReq : IMessage<SoulSuhunReq>, IMessage, IEquatable<SoulSuhunReq>, IDeepCloneable<SoulSuhunReq>
{
	private static readonly MessageParser<SoulSuhunReq> _parser = new MessageParser<SoulSuhunReq>(() => new SoulSuhunReq());

	private UnknownFieldSet _unknownFields;

	public const int SelectedSoulInstanceIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_SelectedSoulInstanceIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> SelectedSoulInstanceIds_ = new RepeatedField<long>();

	public const int LockedPropertysFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_LockedPropertys_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> LockedPropertys_ = new RepeatedField<int>();

	public const int IsSlimModeFieldNumber = 3;

	private bool IsSlimMode_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulSuhunReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<long> SelectedSoulInstanceIds => SelectedSoulInstanceIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LockedPropertys => LockedPropertys_;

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
	public SoulSuhunReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulSuhunReq(SoulSuhunReq p1)
		: this()
	{
		SelectedSoulInstanceIds_ = p1.SelectedSoulInstanceIds_.Clone();
		LockedPropertys_ = p1.LockedPropertys_.Clone();
		IsSlimMode_ = p1.IsSlimMode_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulSuhunReq Clone()
	{
		return new SoulSuhunReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulSuhunReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulSuhunReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SelectedSoulInstanceIds_.Equals(p1.SelectedSoulInstanceIds_))
		{
			return false;
		}
		if (!LockedPropertys_.Equals(p1.LockedPropertys_))
		{
			return false;
		}
		if (IsSlimMode != p1.IsSlimMode)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SelectedSoulInstanceIds_.GetHashCode();
		num ^= LockedPropertys_.GetHashCode();
		if (IsSlimMode)
		{
			num ^= IsSlimMode.GetHashCode();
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
		SelectedSoulInstanceIds_.WriteTo(p1, _repeated_SelectedSoulInstanceIds_codec);
		LockedPropertys_.WriteTo(p1, _repeated_LockedPropertys_codec);
		if (IsSlimMode)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsSlimMode);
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
		num += SelectedSoulInstanceIds_.CalculateSize(_repeated_SelectedSoulInstanceIds_codec);
		num += LockedPropertys_.CalculateSize(_repeated_LockedPropertys_codec);
		if (IsSlimMode)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulSuhunReq p1)
	{
		if (p1 != null)
		{
			SelectedSoulInstanceIds_.Add(p1.SelectedSoulInstanceIds_);
			LockedPropertys_.Add(p1.LockedPropertys_);
			if (p1.IsSlimMode)
			{
				IsSlimMode = p1.IsSlimMode;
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
			case 10u:
				SelectedSoulInstanceIds_.AddEntriesFrom(p1, _repeated_SelectedSoulInstanceIds_codec);
				break;
			case 16u:
			case 18u:
				LockedPropertys_.AddEntriesFrom(p1, _repeated_LockedPropertys_codec);
				break;
			case 24u:
				IsSlimMode = p1.ReadBool();
				break;
			}
		}
	}
}

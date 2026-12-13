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
	public SoulSuhunReq(SoulSuhunReq _1)
		: this()
	{
		SelectedSoulInstanceIds_ = _1.SelectedSoulInstanceIds_.Clone();
		LockedPropertys_ = _1.LockedPropertys_.Clone();
		IsSlimMode_ = _1.IsSlimMode_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulSuhunReq Clone()
	{
		return new SoulSuhunReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulSuhunReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulSuhunReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!SelectedSoulInstanceIds_.Equals(_1.SelectedSoulInstanceIds_))
		{
			return false;
		}
		if (!LockedPropertys_.Equals(_1.LockedPropertys_))
		{
			return false;
		}
		if (IsSlimMode != _1.IsSlimMode)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		SelectedSoulInstanceIds_.WriteTo(_1, _repeated_SelectedSoulInstanceIds_codec);
		LockedPropertys_.WriteTo(_1, _repeated_LockedPropertys_codec);
		if (IsSlimMode)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsSlimMode);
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
	public void MergeFrom(SoulSuhunReq _1)
	{
		if (_1 != null)
		{
			SelectedSoulInstanceIds_.Add(_1.SelectedSoulInstanceIds_);
			LockedPropertys_.Add(_1.LockedPropertys_);
			if (_1.IsSlimMode)
			{
				IsSlimMode = _1.IsSlimMode;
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
			case 10u:
				SelectedSoulInstanceIds_.AddEntriesFrom(_1, _repeated_SelectedSoulInstanceIds_codec);
				break;
			case 16u:
			case 18u:
				LockedPropertys_.AddEntriesFrom(_1, _repeated_LockedPropertys_codec);
				break;
			case 24u:
				IsSlimMode = _1.ReadBool();
				break;
			}
		}
	}
}

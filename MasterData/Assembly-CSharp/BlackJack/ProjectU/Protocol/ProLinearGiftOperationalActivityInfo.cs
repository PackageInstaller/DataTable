using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProLinearGiftOperationalActivityInfo : IMessage<ProLinearGiftOperationalActivityInfo>, IMessage, IEquatable<ProLinearGiftOperationalActivityInfo>, IDeepCloneable<ProLinearGiftOperationalActivityInfo>
{
	private static readonly MessageParser<ProLinearGiftOperationalActivityInfo> _parser = new MessageParser<ProLinearGiftOperationalActivityInfo>(() => new ProLinearGiftOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int BoughtItemsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_BoughtItems_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> BoughtItems_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProLinearGiftOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(166);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> BoughtItems => BoughtItems_;

	[DebuggerNonUserCode]
	public ProLinearGiftOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProLinearGiftOperationalActivityInfo(ProLinearGiftOperationalActivityInfo p1)
		: this()
	{
		BoughtItems_ = p1.BoughtItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLinearGiftOperationalActivityInfo Clone()
	{
		return new ProLinearGiftOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProLinearGiftOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLinearGiftOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!BoughtItems_.Equals(p1.BoughtItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BoughtItems_.GetHashCode();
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
		BoughtItems_.WriteTo(p1, _repeated_BoughtItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BoughtItems_.CalculateSize(_repeated_BoughtItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProLinearGiftOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			BoughtItems_.Add(p1.BoughtItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				BoughtItems_.AddEntriesFrom(p1, _repeated_BoughtItems_codec);
			}
		}
	}
}

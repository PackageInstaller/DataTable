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
	public ProLinearGiftOperationalActivityInfo(ProLinearGiftOperationalActivityInfo _1)
		: this()
	{
		BoughtItems_ = _1.BoughtItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProLinearGiftOperationalActivityInfo Clone()
	{
		return new ProLinearGiftOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProLinearGiftOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProLinearGiftOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!BoughtItems_.Equals(_1.BoughtItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		BoughtItems_.WriteTo(_1, _repeated_BoughtItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProLinearGiftOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			BoughtItems_.Add(_1.BoughtItems_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				BoughtItems_.AddEntriesFrom(_1, _repeated_BoughtItems_codec);
			}
		}
	}
}

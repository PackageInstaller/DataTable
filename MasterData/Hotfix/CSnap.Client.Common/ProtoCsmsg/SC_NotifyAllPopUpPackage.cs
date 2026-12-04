using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyAllPopUpPackage : IMessage<SC_NotifyAllPopUpPackage>, IMessage, IEquatable<SC_NotifyAllPopUpPackage>, IDeepCloneable<SC_NotifyAllPopUpPackage>
{
	private static readonly MessageParser<SC_NotifyAllPopUpPackage> _parser = new MessageParser<SC_NotifyAllPopUpPackage>(() => new SC_NotifyAllPopUpPackage());

	private UnknownFieldSet _unknownFields;

	public const int PopUpPackageMapFieldNumber = 1;

	private static readonly MapField<int, PopUpPackage>.Codec _map_popUpPackageMap_codec = new MapField<int, PopUpPackage>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, PopUpPackage.Parser), 10u);

	private readonly MapField<int, PopUpPackage> popUpPackageMap_ = new MapField<int, PopUpPackage>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyAllPopUpPackage> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PopUpPackageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, PopUpPackage> PopUpPackageMap => popUpPackageMap_;

	[DebuggerNonUserCode]
	public SC_NotifyAllPopUpPackage()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllPopUpPackage(SC_NotifyAllPopUpPackage other)
		: this()
	{
		popUpPackageMap_ = other.popUpPackageMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyAllPopUpPackage Clone()
	{
		return new SC_NotifyAllPopUpPackage(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyAllPopUpPackage);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyAllPopUpPackage other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!PopUpPackageMap.Equals(other.PopUpPackageMap))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PopUpPackageMap.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		popUpPackageMap_.WriteTo(output, _map_popUpPackageMap_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += popUpPackageMap_.CalculateSize(_map_popUpPackageMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyAllPopUpPackage other)
	{
		if (other != null)
		{
			popUpPackageMap_.Add(other.popUpPackageMap_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				popUpPackageMap_.AddEntriesFrom(input, _map_popUpPackageMap_codec);
			}
		}
	}
}

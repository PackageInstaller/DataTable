using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HomeAddInitResourcesNtf : IMessage<HomeAddInitResourcesNtf>, IMessage, IEquatable<HomeAddInitResourcesNtf>, IDeepCloneable<HomeAddInitResourcesNtf>
{
	private static readonly MessageParser<HomeAddInitResourcesNtf> _parser = new MessageParser<HomeAddInitResourcesNtf>(() => new HomeAddInitResourcesNtf());

	private UnknownFieldSet _unknownFields;

	public const int ResourcesFieldNumber = 1;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Resources_codec = FieldCodec.ForMessage(10u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Resources_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<HomeAddInitResourcesNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(69);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Resources => Resources_;

	[DebuggerNonUserCode]
	public HomeAddInitResourcesNtf()
	{
	}

	[DebuggerNonUserCode]
	public HomeAddInitResourcesNtf(HomeAddInitResourcesNtf _1)
		: this()
	{
		Resources_ = _1.Resources_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeAddInitResourcesNtf Clone()
	{
		return new HomeAddInitResourcesNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as HomeAddInitResourcesNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeAddInitResourcesNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Resources_.Equals(_1.Resources_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Resources_.GetHashCode();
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
		Resources_.WriteTo(_1, _repeated_Resources_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Resources_.CalculateSize(_repeated_Resources_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeAddInitResourcesNtf _1)
	{
		if (_1 != null)
		{
			Resources_.Add(_1.Resources_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Resources_.AddEntriesFrom(_1, _repeated_Resources_codec);
			}
		}
	}
}

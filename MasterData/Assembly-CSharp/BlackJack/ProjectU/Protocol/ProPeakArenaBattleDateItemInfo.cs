using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPeakArenaBattleDateItemInfo : IMessage<ProPeakArenaBattleDateItemInfo>, IMessage, IEquatable<ProPeakArenaBattleDateItemInfo>, IDeepCloneable<ProPeakArenaBattleDateItemInfo>
{
	private static readonly MessageParser<ProPeakArenaBattleDateItemInfo> _parser = new MessageParser<ProPeakArenaBattleDateItemInfo>(() => new ProPeakArenaBattleDateItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int DatasFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_Datas_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> Datas_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPeakArenaBattleDateItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(83);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Datas => Datas_;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDateItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDateItemInfo(ProPeakArenaBattleDateItemInfo _1)
		: this()
	{
		Datas_ = _1.Datas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDateItemInfo Clone()
	{
		return new ProPeakArenaBattleDateItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPeakArenaBattleDateItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleDateItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Datas.Equals(_1.Datas))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Datas.GetHashCode();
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
		Datas_.WriteTo(_1, _map_Datas_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Datas_.CalculateSize(_map_Datas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPeakArenaBattleDateItemInfo _1)
	{
		if (_1 != null)
		{
			Datas_.Add(_1.Datas_);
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
				Datas_.AddEntriesFrom(_1, _map_Datas_codec);
			}
		}
	}
}

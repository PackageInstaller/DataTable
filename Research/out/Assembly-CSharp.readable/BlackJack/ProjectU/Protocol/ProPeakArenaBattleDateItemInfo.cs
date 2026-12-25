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
	public ProPeakArenaBattleDateItemInfo(ProPeakArenaBattleDateItemInfo p1)
		: this()
	{
		Datas_ = p1.Datas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDateItemInfo Clone()
	{
		return new ProPeakArenaBattleDateItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPeakArenaBattleDateItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPeakArenaBattleDateItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Datas.Equals(p1.Datas))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		Datas_.WriteTo(p1, _map_Datas_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProPeakArenaBattleDateItemInfo p1)
	{
		if (p1 != null)
		{
			Datas_.Add(p1.Datas_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Datas_.AddEntriesFrom(p1, _map_Datas_codec);
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProMajorBattleFieldPlayerInfo : IMessage<ProMajorBattleFieldPlayerInfo>, IMessage, IEquatable<ProMajorBattleFieldPlayerInfo>, IDeepCloneable<ProMajorBattleFieldPlayerInfo>
{
	private static readonly MessageParser<ProMajorBattleFieldPlayerInfo> _parser = new MessageParser<ProMajorBattleFieldPlayerInfo>(() => new ProMajorBattleFieldPlayerInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntriesFieldNumber = 1;

	private static readonly MapField<int, ProMajorBattleFieldEntryInfo>.Codec _map_Entries_codec = new MapField<int, ProMajorBattleFieldEntryInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProMajorBattleFieldEntryInfo.Parser), 10u);

	private readonly MapField<int, ProMajorBattleFieldEntryInfo> Entries_ = new MapField<int, ProMajorBattleFieldEntryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProMajorBattleFieldPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, ProMajorBattleFieldEntryInfo> Entries => Entries_;

	[DebuggerNonUserCode]
	public ProMajorBattleFieldPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldPlayerInfo(ProMajorBattleFieldPlayerInfo p1)
		: this()
	{
		Entries_ = p1.Entries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProMajorBattleFieldPlayerInfo Clone()
	{
		return new ProMajorBattleFieldPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProMajorBattleFieldPlayerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProMajorBattleFieldPlayerInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Entries.Equals(p1.Entries))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Entries.GetHashCode();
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
		Entries_.WriteTo(p1, _map_Entries_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Entries_.CalculateSize(_map_Entries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProMajorBattleFieldPlayerInfo p1)
	{
		if (p1 != null)
		{
			Entries_.Add(p1.Entries_);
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
				Entries_.AddEntriesFrom(p1, _map_Entries_codec);
			}
		}
	}
}

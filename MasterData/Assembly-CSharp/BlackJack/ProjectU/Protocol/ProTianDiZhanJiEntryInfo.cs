using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiZhanJiEntryInfo : IMessage<ProTianDiZhanJiEntryInfo>, IMessage, IEquatable<ProTianDiZhanJiEntryInfo>, IDeepCloneable<ProTianDiZhanJiEntryInfo>
{
	private static readonly MessageParser<ProTianDiZhanJiEntryInfo> _parser = new MessageParser<ProTianDiZhanJiEntryInfo>(() => new ProTianDiZhanJiEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int HistoryMaxScoreFieldNumber = 2;

	private int HistoryMaxScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiZhanJiEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(322);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HistoryMaxScore
	{
		get
		{
			return HistoryMaxScore_;
		}
		set
		{
			HistoryMaxScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiEntryInfo(ProTianDiZhanJiEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		HistoryMaxScore_ = p1.HistoryMaxScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiEntryInfo Clone()
	{
		return new ProTianDiZhanJiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiZhanJiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (HistoryMaxScore != p1.HistoryMaxScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (HistoryMaxScore != 0)
		{
			num ^= HistoryMaxScore.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (HistoryMaxScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HistoryMaxScore);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (HistoryMaxScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryMaxScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiZhanJiEntryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.HistoryMaxScore != 0)
			{
				HistoryMaxScore = p1.HistoryMaxScore;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				HistoryMaxScore = p1.ReadInt32();
				break;
			}
		}
	}
}

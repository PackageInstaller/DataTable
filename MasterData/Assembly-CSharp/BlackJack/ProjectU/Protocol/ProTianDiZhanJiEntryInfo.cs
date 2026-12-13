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
	public ProTianDiZhanJiEntryInfo(ProTianDiZhanJiEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		HistoryMaxScore_ = _1.HistoryMaxScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiZhanJiEntryInfo Clone()
	{
		return new ProTianDiZhanJiEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiZhanJiEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiZhanJiEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (HistoryMaxScore != _1.HistoryMaxScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (HistoryMaxScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HistoryMaxScore);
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
	public void MergeFrom(ProTianDiZhanJiEntryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.HistoryMaxScore != 0)
			{
				HistoryMaxScore = _1.HistoryMaxScore;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				HistoryMaxScore = _1.ReadInt32();
				break;
			}
		}
	}
}

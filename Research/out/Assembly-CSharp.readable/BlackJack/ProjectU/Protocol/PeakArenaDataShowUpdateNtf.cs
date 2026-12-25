using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaDataShowUpdateNtf : IMessage<PeakArenaDataShowUpdateNtf>, IMessage, IEquatable<PeakArenaDataShowUpdateNtf>, IDeepCloneable<PeakArenaDataShowUpdateNtf>
{
	private static readonly MessageParser<PeakArenaDataShowUpdateNtf> _parser = new MessageParser<PeakArenaDataShowUpdateNtf>(() => new PeakArenaDataShowUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int DataInfoFieldNumber = 1;

	private ProPeakArenaBattleDataInfo DataInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaDataShowUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPeakArenaBattleDataInfo DataInfo
	{
		get
		{
			return DataInfo_;
		}
		set
		{
			DataInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaDataShowUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaDataShowUpdateNtf(PeakArenaDataShowUpdateNtf p1)
		: this()
	{
		DataInfo_ = ((p1.DataInfo_ != null) ? p1.DataInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaDataShowUpdateNtf Clone()
	{
		return new PeakArenaDataShowUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaDataShowUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaDataShowUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(DataInfo, p1.DataInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DataInfo_ != null)
		{
			num ^= DataInfo.GetHashCode();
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
		if (DataInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(DataInfo);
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
		if (DataInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DataInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaDataShowUpdateNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.DataInfo_ != null)
		{
			if (DataInfo_ == null)
			{
				DataInfo_ = new ProPeakArenaBattleDataInfo();
			}
			DataInfo.MergeFrom(p1.DataInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				continue;
			}
			if (DataInfo_ == null)
			{
				DataInfo_ = new ProPeakArenaBattleDataInfo();
			}
			p1.ReadMessage(DataInfo_);
		}
	}
}

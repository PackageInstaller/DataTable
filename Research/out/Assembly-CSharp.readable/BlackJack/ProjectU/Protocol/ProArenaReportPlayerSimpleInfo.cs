using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProArenaReportPlayerSimpleInfo : IMessage<ProArenaReportPlayerSimpleInfo>, IMessage, IEquatable<ProArenaReportPlayerSimpleInfo>, IDeepCloneable<ProArenaReportPlayerSimpleInfo>
{
	private static readonly MessageParser<ProArenaReportPlayerSimpleInfo> _parser = new MessageParser<ProArenaReportPlayerSimpleInfo>(() => new ProArenaReportPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpleInfo_;

	public const int GotArenaPointsFieldNumber = 2;

	private int GotArenaPoints_;

	[DebuggerNonUserCode]
	public static MessageParser<ProArenaReportPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(175);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPlayerSimplestInfo SimpleInfo
	{
		get
		{
			return SimpleInfo_;
		}
		set
		{
			SimpleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotArenaPoints
	{
		get
		{
			return GotArenaPoints_;
		}
		set
		{
			GotArenaPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaReportPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProArenaReportPlayerSimpleInfo(ProArenaReportPlayerSimpleInfo p1)
		: this()
	{
		SimpleInfo_ = ((p1.SimpleInfo_ != null) ? p1.SimpleInfo_.Clone() : null);
		GotArenaPoints_ = p1.GotArenaPoints_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaReportPlayerSimpleInfo Clone()
	{
		return new ProArenaReportPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProArenaReportPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaReportPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, p1.SimpleInfo))
		{
			return false;
		}
		if (GotArenaPoints != p1.GotArenaPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SimpleInfo_ != null)
		{
			num ^= SimpleInfo.GetHashCode();
		}
		if (GotArenaPoints != 0)
		{
			num ^= GotArenaPoints.GetHashCode();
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
		if (SimpleInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(SimpleInfo);
		}
		if (GotArenaPoints != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GotArenaPoints);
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
		if (SimpleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SimpleInfo);
		}
		if (GotArenaPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotArenaPoints);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProArenaReportPlayerSimpleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			SimpleInfo.MergeFrom(p1.SimpleInfo);
		}
		if (p1.GotArenaPoints != 0)
		{
			GotArenaPoints = p1.GotArenaPoints;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 10u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProPlayerSimplestInfo();
				}
				p1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				GotArenaPoints = p1.ReadInt32();
				break;
			}
		}
	}
}

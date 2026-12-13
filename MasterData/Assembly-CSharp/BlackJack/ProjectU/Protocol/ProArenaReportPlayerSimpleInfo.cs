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
	public ProArenaReportPlayerSimpleInfo(ProArenaReportPlayerSimpleInfo _1)
		: this()
	{
		SimpleInfo_ = ((_1.SimpleInfo_ != null) ? _1.SimpleInfo_.Clone() : null);
		GotArenaPoints_ = _1.GotArenaPoints_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProArenaReportPlayerSimpleInfo Clone()
	{
		return new ProArenaReportPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProArenaReportPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProArenaReportPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(SimpleInfo, _1.SimpleInfo))
		{
			return false;
		}
		if (GotArenaPoints != _1.GotArenaPoints)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SimpleInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(SimpleInfo);
		}
		if (GotArenaPoints != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GotArenaPoints);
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
	public void MergeFrom(ProArenaReportPlayerSimpleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SimpleInfo_ != null)
		{
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			SimpleInfo.MergeFrom(_1.SimpleInfo);
		}
		if (_1.GotArenaPoints != 0)
		{
			GotArenaPoints = _1.GotArenaPoints;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 10u:
				if (SimpleInfo_ == null)
				{
					SimpleInfo_ = new ProPlayerSimplestInfo();
				}
				_1.ReadMessage(SimpleInfo_);
				break;
			case 16u:
				GotArenaPoints = _1.ReadInt32();
				break;
			}
		}
	}
}

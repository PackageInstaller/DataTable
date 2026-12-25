using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenPVPPlayerSimpleInfo : IMessage<ProSouShenPVPPlayerSimpleInfo>, IMessage, IEquatable<ProSouShenPVPPlayerSimpleInfo>, IDeepCloneable<ProSouShenPVPPlayerSimpleInfo>
{
	private static readonly MessageParser<ProSouShenPVPPlayerSimpleInfo> _parser = new MessageParser<ProSouShenPVPPlayerSimpleInfo>(() => new ProSouShenPVPPlayerSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SimpleInfoFieldNumber = 1;

	private ProPlayerSimplestInfo SimpleInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenPVPPlayerSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(356);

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
	public ProSouShenPVPPlayerSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPPlayerSimpleInfo(ProSouShenPVPPlayerSimpleInfo p1)
		: this()
	{
		SimpleInfo_ = ((p1.SimpleInfo_ != null) ? p1.SimpleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenPVPPlayerSimpleInfo Clone()
	{
		return new ProSouShenPVPPlayerSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSouShenPVPPlayerSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenPVPPlayerSimpleInfo p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenPVPPlayerSimpleInfo p1)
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
			if (SimpleInfo_ == null)
			{
				SimpleInfo_ = new ProPlayerSimplestInfo();
			}
			p1.ReadMessage(SimpleInfo_);
		}
	}
}

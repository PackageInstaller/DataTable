using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JewelryPlanUpdateReq : IMessage<JewelryPlanUpdateReq>, IMessage, IEquatable<JewelryPlanUpdateReq>, IDeepCloneable<JewelryPlanUpdateReq>
{
	private static readonly MessageParser<JewelryPlanUpdateReq> _parser = new MessageParser<JewelryPlanUpdateReq>(() => new JewelryPlanUpdateReq());

	private UnknownFieldSet _unknownFields;

	public const int JewelryPlanInfoFieldNumber = 1;

	private ProJewelryPlanInfo JewelryPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<JewelryPlanUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JewelryPlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProJewelryPlanInfo JewelryPlanInfo
	{
		get
		{
			return JewelryPlanInfo_;
		}
		set
		{
			JewelryPlanInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateReq(JewelryPlanUpdateReq p1)
		: this()
	{
		JewelryPlanInfo_ = ((p1.JewelryPlanInfo_ != null) ? p1.JewelryPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateReq Clone()
	{
		return new JewelryPlanUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JewelryPlanUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JewelryPlanUpdateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(JewelryPlanInfo, p1.JewelryPlanInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JewelryPlanInfo_ != null)
		{
			num ^= JewelryPlanInfo.GetHashCode();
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
		if (JewelryPlanInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(JewelryPlanInfo);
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
		if (JewelryPlanInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JewelryPlanInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JewelryPlanUpdateReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.JewelryPlanInfo_ != null)
		{
			if (JewelryPlanInfo_ == null)
			{
				JewelryPlanInfo_ = new ProJewelryPlanInfo();
			}
			JewelryPlanInfo.MergeFrom(p1.JewelryPlanInfo);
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
			if (JewelryPlanInfo_ == null)
			{
				JewelryPlanInfo_ = new ProJewelryPlanInfo();
			}
			p1.ReadMessage(JewelryPlanInfo_);
		}
	}
}

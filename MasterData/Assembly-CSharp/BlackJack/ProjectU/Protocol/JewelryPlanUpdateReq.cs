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
	public JewelryPlanUpdateReq(JewelryPlanUpdateReq _1)
		: this()
	{
		JewelryPlanInfo_ = ((_1.JewelryPlanInfo_ != null) ? _1.JewelryPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateReq Clone()
	{
		return new JewelryPlanUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JewelryPlanUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JewelryPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(JewelryPlanInfo, _1.JewelryPlanInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (JewelryPlanInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(JewelryPlanInfo);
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
	public void MergeFrom(JewelryPlanUpdateReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.JewelryPlanInfo_ != null)
		{
			if (JewelryPlanInfo_ == null)
			{
				JewelryPlanInfo_ = new ProJewelryPlanInfo();
			}
			JewelryPlanInfo.MergeFrom(_1.JewelryPlanInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				continue;
			}
			if (JewelryPlanInfo_ == null)
			{
				JewelryPlanInfo_ = new ProJewelryPlanInfo();
			}
			_1.ReadMessage(JewelryPlanInfo_);
		}
	}
}

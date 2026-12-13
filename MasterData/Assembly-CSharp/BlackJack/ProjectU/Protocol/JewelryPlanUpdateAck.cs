using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JewelryPlanUpdateAck : IMessage<JewelryPlanUpdateAck>, IMessage, IEquatable<JewelryPlanUpdateAck>, IDeepCloneable<JewelryPlanUpdateAck>
{
	private static readonly MessageParser<JewelryPlanUpdateAck> _parser = new MessageParser<JewelryPlanUpdateAck>(() => new JewelryPlanUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int JewelryPlanInfoFieldNumber = 2;

	private ProJewelryPlanInfo JewelryPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<JewelryPlanUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JewelryPlanReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public JewelryPlanUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateAck(JewelryPlanUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		JewelryPlanInfo_ = ((_1.JewelryPlanInfo_ != null) ? _1.JewelryPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JewelryPlanUpdateAck Clone()
	{
		return new JewelryPlanUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as JewelryPlanUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JewelryPlanUpdateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (JewelryPlanInfo_ != null)
		{
			_1.WriteRawTag(18);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(JewelryPlanUpdateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 18u:
				if (JewelryPlanInfo_ == null)
				{
					JewelryPlanInfo_ = new ProJewelryPlanInfo();
				}
				_1.ReadMessage(JewelryPlanInfo_);
				break;
			}
		}
	}
}

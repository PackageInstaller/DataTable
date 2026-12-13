using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulPlanUpdateAck : IMessage<SoulPlanUpdateAck>, IMessage, IEquatable<SoulPlanUpdateAck>, IDeepCloneable<SoulPlanUpdateAck>
{
	private static readonly MessageParser<SoulPlanUpdateAck> _parser = new MessageParser<SoulPlanUpdateAck>(() => new SoulPlanUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SoulPlanInfoFieldNumber = 2;

	private ProSoulPlanInfo SoulPlanInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulPlanUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SoulPlanReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProSoulPlanInfo SoulPlanInfo
	{
		get
		{
			return SoulPlanInfo_;
		}
		set
		{
			SoulPlanInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateAck(SoulPlanUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SoulPlanInfo_ = ((_1.SoulPlanInfo_ != null) ? _1.SoulPlanInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulPlanUpdateAck Clone()
	{
		return new SoulPlanUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulPlanUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulPlanUpdateAck _1)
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
		if (!object.Equals(SoulPlanInfo, _1.SoulPlanInfo))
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
		if (SoulPlanInfo_ != null)
		{
			num ^= SoulPlanInfo.GetHashCode();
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
		if (SoulPlanInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(SoulPlanInfo);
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
		if (SoulPlanInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SoulPlanInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulPlanUpdateAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.SoulPlanInfo_ != null)
		{
			if (SoulPlanInfo_ == null)
			{
				SoulPlanInfo_ = new ProSoulPlanInfo();
			}
			SoulPlanInfo.MergeFrom(_1.SoulPlanInfo);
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
				if (SoulPlanInfo_ == null)
				{
					SoulPlanInfo_ = new ProSoulPlanInfo();
				}
				_1.ReadMessage(SoulPlanInfo_);
				break;
			}
		}
	}
}

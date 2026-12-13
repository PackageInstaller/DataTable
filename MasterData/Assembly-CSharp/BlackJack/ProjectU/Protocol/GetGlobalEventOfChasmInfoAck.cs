using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetGlobalEventOfChasmInfoAck : IMessage<GetGlobalEventOfChasmInfoAck>, IMessage, IEquatable<GetGlobalEventOfChasmInfoAck>, IDeepCloneable<GetGlobalEventOfChasmInfoAck>
{
	private static readonly MessageParser<GetGlobalEventOfChasmInfoAck> _parser = new MessageParser<GetGlobalEventOfChasmInfoAck>(() => new GetGlobalEventOfChasmInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChasmInfoFieldNumber = 2;

	private ProChasmInfo ChasmInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<GetGlobalEventOfChasmInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GlobalEventReflection.Descriptor.MessageTypes.get_Item(3);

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
	public ProChasmInfo ChasmInfo
	{
		get
		{
			return ChasmInfo_;
		}
		set
		{
			ChasmInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetGlobalEventOfChasmInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public GetGlobalEventOfChasmInfoAck(GetGlobalEventOfChasmInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChasmInfo_ = ((_1.ChasmInfo_ != null) ? _1.ChasmInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetGlobalEventOfChasmInfoAck Clone()
	{
		return new GetGlobalEventOfChasmInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetGlobalEventOfChasmInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetGlobalEventOfChasmInfoAck _1)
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
		if (!object.Equals(ChasmInfo, _1.ChasmInfo))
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
		if (ChasmInfo_ != null)
		{
			num ^= ChasmInfo.GetHashCode();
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
		if (ChasmInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(ChasmInfo);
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
		if (ChasmInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ChasmInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetGlobalEventOfChasmInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.ChasmInfo_ != null)
		{
			if (ChasmInfo_ == null)
			{
				ChasmInfo_ = new ProChasmInfo();
			}
			ChasmInfo.MergeFrom(_1.ChasmInfo);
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
				if (ChasmInfo_ == null)
				{
					ChasmInfo_ = new ProChasmInfo();
				}
				_1.ReadMessage(ChasmInfo_);
				break;
			}
		}
	}
}

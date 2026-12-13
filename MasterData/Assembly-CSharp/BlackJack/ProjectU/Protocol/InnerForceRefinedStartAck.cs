using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class InnerForceRefinedStartAck : IMessage<InnerForceRefinedStartAck>, IMessage, IEquatable<InnerForceRefinedStartAck>, IDeepCloneable<InnerForceRefinedStartAck>
{
	private static readonly MessageParser<InnerForceRefinedStartAck> _parser = new MessageParser<InnerForceRefinedStartAck>(() => new InnerForceRefinedStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterIdFieldNumber = 2;

	private int CharacterId_;

	public const int RefinedInfoFieldNumber = 3;

	private ProInnerForceRefinedInfo RefinedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<InnerForceRefinedStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(75);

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
	public int CharacterId
	{
		get
		{
			return CharacterId_;
		}
		set
		{
			CharacterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProInnerForceRefinedInfo RefinedInfo
	{
		get
		{
			return RefinedInfo_;
		}
		set
		{
			RefinedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartAck()
	{
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartAck(InnerForceRefinedStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CharacterId_ = _1.CharacterId_;
		RefinedInfo_ = ((_1.RefinedInfo_ != null) ? _1.RefinedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartAck Clone()
	{
		return new InnerForceRefinedStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as InnerForceRefinedStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceRefinedStartAck _1)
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
		if (CharacterId != _1.CharacterId)
		{
			return false;
		}
		if (!object.Equals(RefinedInfo, _1.RefinedInfo))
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
		if (CharacterId != 0)
		{
			num ^= CharacterId.GetHashCode();
		}
		if (RefinedInfo_ != null)
		{
			num ^= RefinedInfo.GetHashCode();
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
		if (CharacterId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CharacterId);
		}
		if (RefinedInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(RefinedInfo);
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
		if (CharacterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterId);
		}
		if (RefinedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RefinedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(InnerForceRefinedStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CharacterId != 0)
		{
			CharacterId = _1.CharacterId;
		}
		if (_1.RefinedInfo_ != null)
		{
			if (RefinedInfo_ == null)
			{
				RefinedInfo_ = new ProInnerForceRefinedInfo();
			}
			RefinedInfo.MergeFrom(_1.RefinedInfo);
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
			case 16u:
				CharacterId = _1.ReadInt32();
				break;
			case 26u:
				if (RefinedInfo_ == null)
				{
					RefinedInfo_ = new ProInnerForceRefinedInfo();
				}
				_1.ReadMessage(RefinedInfo_);
				break;
			}
		}
	}
}

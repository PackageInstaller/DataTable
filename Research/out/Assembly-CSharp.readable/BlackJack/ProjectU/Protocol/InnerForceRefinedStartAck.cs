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
	public InnerForceRefinedStartAck(InnerForceRefinedStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CharacterId_ = p1.CharacterId_;
		RefinedInfo_ = ((p1.RefinedInfo_ != null) ? p1.RefinedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public InnerForceRefinedStartAck Clone()
	{
		return new InnerForceRefinedStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as InnerForceRefinedStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(InnerForceRefinedStartAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (CharacterId != p1.CharacterId)
		{
			return false;
		}
		if (!object.Equals(RefinedInfo, p1.RefinedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CharacterId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CharacterId);
		}
		if (RefinedInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(RefinedInfo);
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
	public void MergeFrom(InnerForceRefinedStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CharacterId != 0)
		{
			CharacterId = p1.CharacterId;
		}
		if (p1.RefinedInfo_ != null)
		{
			if (RefinedInfo_ == null)
			{
				RefinedInfo_ = new ProInnerForceRefinedInfo();
			}
			RefinedInfo.MergeFrom(p1.RefinedInfo);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				CharacterId = p1.ReadInt32();
				break;
			case 26u:
				if (RefinedInfo_ == null)
				{
					RefinedInfo_ = new ProInnerForceRefinedInfo();
				}
				p1.ReadMessage(RefinedInfo_);
				break;
			}
		}
	}
}

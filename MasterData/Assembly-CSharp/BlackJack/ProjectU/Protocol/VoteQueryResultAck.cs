using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class VoteQueryResultAck : IMessage<VoteQueryResultAck>, IMessage, IEquatable<VoteQueryResultAck>, IDeepCloneable<VoteQueryResultAck>
{
	private static readonly MessageParser<VoteQueryResultAck> _parser = new MessageParser<VoteQueryResultAck>(() => new VoteQueryResultAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int ResultInfoFieldNumber = 3;

	private ProVoteResultInfo ResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<VoteQueryResultAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => VoteReflection.Descriptor.MessageTypes.get_Item(6);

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
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProVoteResultInfo ResultInfo
	{
		get
		{
			return ResultInfo_;
		}
		set
		{
			ResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public VoteQueryResultAck()
	{
	}

	[DebuggerNonUserCode]
	public VoteQueryResultAck(VoteQueryResultAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Id_ = p1.Id_;
		ResultInfo_ = ((p1.ResultInfo_ != null) ? p1.ResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public VoteQueryResultAck Clone()
	{
		return new VoteQueryResultAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as VoteQueryResultAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(VoteQueryResultAck p1)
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
		if (Id != p1.Id)
		{
			return false;
		}
		if (!object.Equals(ResultInfo, p1.ResultInfo))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ResultInfo_ != null)
		{
			num ^= ResultInfo.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (ResultInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(ResultInfo);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(VoteQueryResultAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.ResultInfo_ != null)
		{
			if (ResultInfo_ == null)
			{
				ResultInfo_ = new ProVoteResultInfo();
			}
			ResultInfo.MergeFrom(p1.ResultInfo);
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
				Id = p1.ReadInt32();
				break;
			case 26u:
				if (ResultInfo_ == null)
				{
					ResultInfo_ = new ProVoteResultInfo();
				}
				p1.ReadMessage(ResultInfo_);
				break;
			}
		}
	}
}

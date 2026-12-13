using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenNewCardGroupAck : IMessage<SouShenNewCardGroupAck>, IMessage, IEquatable<SouShenNewCardGroupAck>, IDeepCloneable<SouShenNewCardGroupAck>
{
	private static readonly MessageParser<SouShenNewCardGroupAck> _parser = new MessageParser<SouShenNewCardGroupAck>(() => new SouShenNewCardGroupAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GroupInfoFieldNumber = 2;

	private ProSouShenCardGroupInfo GroupInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenNewCardGroupAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(7);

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
	public ProSouShenCardGroupInfo GroupInfo
	{
		get
		{
			return GroupInfo_;
		}
		set
		{
			GroupInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenNewCardGroupAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenNewCardGroupAck(SouShenNewCardGroupAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GroupInfo_ = ((_1.GroupInfo_ != null) ? _1.GroupInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenNewCardGroupAck Clone()
	{
		return new SouShenNewCardGroupAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenNewCardGroupAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenNewCardGroupAck _1)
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
		if (!object.Equals(GroupInfo, _1.GroupInfo))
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
		if (GroupInfo_ != null)
		{
			num ^= GroupInfo.GetHashCode();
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
		if (GroupInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GroupInfo);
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
		if (GroupInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GroupInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenNewCardGroupAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GroupInfo_ != null)
		{
			if (GroupInfo_ == null)
			{
				GroupInfo_ = new ProSouShenCardGroupInfo();
			}
			GroupInfo.MergeFrom(_1.GroupInfo);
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
				if (GroupInfo_ == null)
				{
					GroupInfo_ = new ProSouShenCardGroupInfo();
				}
				_1.ReadMessage(GroupInfo_);
				break;
			}
		}
	}
}

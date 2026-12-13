using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouStartGameAck : IMessage<XiyouStartGameAck>, IMessage, IEquatable<XiyouStartGameAck>, IDeepCloneable<XiyouStartGameAck>
{
	private static readonly MessageParser<XiyouStartGameAck> _parser = new MessageParser<XiyouStartGameAck>(() => new XiyouStartGameAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameInfoFieldNumber = 2;

	private ProXiyouGameInfo GameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouStartGameAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProXiyouGameInfo GameInfo
	{
		get
		{
			return GameInfo_;
		}
		set
		{
			GameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouStartGameAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouStartGameAck(XiyouStartGameAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GameInfo_ = ((_1.GameInfo_ != null) ? _1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouStartGameAck Clone()
	{
		return new XiyouStartGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouStartGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouStartGameAck _1)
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
		if (!object.Equals(GameInfo, _1.GameInfo))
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
		if (GameInfo_ != null)
		{
			num ^= GameInfo.GetHashCode();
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
		if (GameInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GameInfo);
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
		if (GameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouStartGameAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProXiyouGameInfo();
			}
			GameInfo.MergeFrom(_1.GameInfo);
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
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProXiyouGameInfo();
				}
				_1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}

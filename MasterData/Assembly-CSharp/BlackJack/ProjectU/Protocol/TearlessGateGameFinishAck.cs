using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateGameFinishAck : IMessage<TearlessGateGameFinishAck>, IMessage, IEquatable<TearlessGateGameFinishAck>, IDeepCloneable<TearlessGateGameFinishAck>
{
	private static readonly MessageParser<TearlessGateGameFinishAck> _parser = new MessageParser<TearlessGateGameFinishAck>(() => new TearlessGateGameFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StatInfoFieldNumber = 2;

	private ProTearlessGateFinishStatInfo StatInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateGameFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(13);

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
	public ProTearlessGateFinishStatInfo StatInfo
	{
		get
		{
			return StatInfo_;
		}
		set
		{
			StatInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateGameFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateGameFinishAck(TearlessGateGameFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		StatInfo_ = ((_1.StatInfo_ != null) ? _1.StatInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateGameFinishAck Clone()
	{
		return new TearlessGateGameFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateGameFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateGameFinishAck _1)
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
		if (!object.Equals(StatInfo, _1.StatInfo))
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
		if (StatInfo_ != null)
		{
			num ^= StatInfo.GetHashCode();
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
		if (StatInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(StatInfo);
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
		if (StatInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateGameFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.StatInfo_ != null)
		{
			if (StatInfo_ == null)
			{
				StatInfo_ = new ProTearlessGateFinishStatInfo();
			}
			StatInfo.MergeFrom(_1.StatInfo);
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
				if (StatInfo_ == null)
				{
					StatInfo_ = new ProTearlessGateFinishStatInfo();
				}
				_1.ReadMessage(StatInfo_);
				break;
			}
		}
	}
}

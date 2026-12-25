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
	public TearlessGateGameFinishAck(TearlessGateGameFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		StatInfo_ = ((p1.StatInfo_ != null) ? p1.StatInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateGameFinishAck Clone()
	{
		return new TearlessGateGameFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateGameFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateGameFinishAck p1)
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
		if (!object.Equals(StatInfo, p1.StatInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (StatInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(StatInfo);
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
	public void MergeFrom(TearlessGateGameFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.StatInfo_ != null)
		{
			if (StatInfo_ == null)
			{
				StatInfo_ = new ProTearlessGateFinishStatInfo();
			}
			StatInfo.MergeFrom(p1.StatInfo);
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
			case 18u:
				if (StatInfo_ == null)
				{
					StatInfo_ = new ProTearlessGateFinishStatInfo();
				}
				p1.ReadMessage(StatInfo_);
				break;
			}
		}
	}
}

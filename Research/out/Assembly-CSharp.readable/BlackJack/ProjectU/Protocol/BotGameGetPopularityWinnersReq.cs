using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetPopularityWinnersReq : IMessage<BotGameGetPopularityWinnersReq>, IMessage, IEquatable<BotGameGetPopularityWinnersReq>, IDeepCloneable<BotGameGetPopularityWinnersReq>
{
	private static readonly MessageParser<BotGameGetPopularityWinnersReq> _parser = new MessageParser<BotGameGetPopularityWinnersReq>(() => new BotGameGetPopularityWinnersReq());

	private UnknownFieldSet _unknownFields;

	public const int GameModeTypeFieldNumber = 1;

	private int GameModeType_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetPopularityWinnersReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameModeType
	{
		get
		{
			return GameModeType_;
		}
		set
		{
			GameModeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersReq(BotGameGetPopularityWinnersReq p1)
		: this()
	{
		GameModeType_ = p1.GameModeType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetPopularityWinnersReq Clone()
	{
		return new BotGameGetPopularityWinnersReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetPopularityWinnersReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetPopularityWinnersReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameModeType != p1.GameModeType)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameModeType != 0)
		{
			num ^= GameModeType.GetHashCode();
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
		if (GameModeType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameModeType);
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
		if (GameModeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameModeType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGameGetPopularityWinnersReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameModeType != 0)
			{
				GameModeType = p1.GameModeType;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GameModeType = p1.ReadInt32();
			}
		}
	}
}

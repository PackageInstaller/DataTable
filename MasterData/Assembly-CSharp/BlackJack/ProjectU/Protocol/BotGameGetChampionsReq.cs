using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGameGetChampionsReq : IMessage<BotGameGetChampionsReq>, IMessage, IEquatable<BotGameGetChampionsReq>, IDeepCloneable<BotGameGetChampionsReq>
{
	private static readonly MessageParser<BotGameGetChampionsReq> _parser = new MessageParser<BotGameGetChampionsReq>(() => new BotGameGetChampionsReq());

	private UnknownFieldSet _unknownFields;

	public const int GameModeTypeFieldNumber = 2;

	private int GameModeType_;

	[DebuggerNonUserCode]
	public static MessageParser<BotGameGetChampionsReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(30);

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
	public BotGameGetChampionsReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsReq(BotGameGetChampionsReq _1)
		: this()
	{
		GameModeType_ = _1.GameModeType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsReq Clone()
	{
		return new BotGameGetChampionsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGameGetChampionsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetChampionsReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameModeType != _1.GameModeType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (GameModeType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(GameModeType);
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
	public void MergeFrom(BotGameGetChampionsReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameModeType != 0)
			{
				GameModeType = _1.GameModeType;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				GameModeType = _1.ReadInt32();
			}
		}
	}
}

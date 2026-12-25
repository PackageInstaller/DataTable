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
	public BotGameGetChampionsReq(BotGameGetChampionsReq p1)
		: this()
	{
		GameModeType_ = p1.GameModeType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGameGetChampionsReq Clone()
	{
		return new BotGameGetChampionsReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGameGetChampionsReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGameGetChampionsReq p1)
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
			p1.WriteRawTag(16);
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
	public void MergeFrom(BotGameGetChampionsReq p1)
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
			if (num != 16)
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

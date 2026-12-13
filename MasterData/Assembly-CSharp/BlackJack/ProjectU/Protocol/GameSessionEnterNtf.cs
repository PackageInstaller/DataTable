using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GameSessionEnterNtf : IMessage<GameSessionEnterNtf>, IMessage, IEquatable<GameSessionEnterNtf>, IDeepCloneable<GameSessionEnterNtf>
{
	private static readonly MessageParser<GameSessionEnterNtf> _parser = new MessageParser<GameSessionEnterNtf>(() => new GameSessionEnterNtf());

	private UnknownFieldSet _unknownFields;

	public const int GameSessionIdFieldNumber = 1;

	private ulong GameSessionId_;

	public const int BattleTypeFieldNumber = 2;

	private int BattleType_;

	[DebuggerNonUserCode]
	public static MessageParser<GameSessionEnterNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong GameSessionId
	{
		get
		{
			return GameSessionId_;
		}
		set
		{
			GameSessionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GameSessionEnterNtf()
	{
	}

	[DebuggerNonUserCode]
	public GameSessionEnterNtf(GameSessionEnterNtf _1)
		: this()
	{
		GameSessionId_ = _1.GameSessionId_;
		BattleType_ = _1.BattleType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GameSessionEnterNtf Clone()
	{
		return new GameSessionEnterNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GameSessionEnterNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GameSessionEnterNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameSessionId != _1.GameSessionId)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameSessionId != 0L)
		{
			num ^= GameSessionId.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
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
		if (GameSessionId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GameSessionId);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleType);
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
		if (GameSessionId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GameSessionId);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GameSessionEnterNtf _1)
	{
		if (_1 != null)
		{
			if (_1.GameSessionId != 0L)
			{
				GameSessionId = _1.GameSessionId;
			}
			if (_1.BattleType != 0)
			{
				BattleType = _1.BattleType;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				GameSessionId = _1.ReadUInt64();
				break;
			case 16u:
				BattleType = _1.ReadInt32();
				break;
			}
		}
	}
}

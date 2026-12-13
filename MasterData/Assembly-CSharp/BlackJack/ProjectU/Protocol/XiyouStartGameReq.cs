using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouStartGameReq : IMessage<XiyouStartGameReq>, IMessage, IEquatable<XiyouStartGameReq>, IDeepCloneable<XiyouStartGameReq>
{
	private static readonly MessageParser<XiyouStartGameReq> _parser = new MessageParser<XiyouStartGameReq>(() => new XiyouStartGameReq());

	private UnknownFieldSet _unknownFields;

	public const int GameIdFieldNumber = 1;

	private int GameId_;

	public const int MonsterRefinerIdFieldNumber = 2;

	private int MonsterRefinerId_;

	public const int InitRelidIdFieldNumber = 3;

	private int InitRelidId_;

	public const int DifficultyIdFieldNumber = 4;

	private int DifficultyId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouStartGameReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameId
	{
		get
		{
			return GameId_;
		}
		set
		{
			GameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterRefinerId
	{
		get
		{
			return MonsterRefinerId_;
		}
		set
		{
			MonsterRefinerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitRelidId
	{
		get
		{
			return InitRelidId_;
		}
		set
		{
			InitRelidId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouStartGameReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouStartGameReq(XiyouStartGameReq _1)
		: this()
	{
		GameId_ = _1.GameId_;
		MonsterRefinerId_ = _1.MonsterRefinerId_;
		InitRelidId_ = _1.InitRelidId_;
		DifficultyId_ = _1.DifficultyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouStartGameReq Clone()
	{
		return new XiyouStartGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouStartGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouStartGameReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GameId != _1.GameId)
		{
			return false;
		}
		if (MonsterRefinerId != _1.MonsterRefinerId)
		{
			return false;
		}
		if (InitRelidId != _1.InitRelidId)
		{
			return false;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameId != 0)
		{
			num ^= GameId.GetHashCode();
		}
		if (MonsterRefinerId != 0)
		{
			num ^= MonsterRefinerId.GetHashCode();
		}
		if (InitRelidId != 0)
		{
			num ^= InitRelidId.GetHashCode();
		}
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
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
		if (GameId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GameId);
		}
		if (MonsterRefinerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MonsterRefinerId);
		}
		if (InitRelidId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(InitRelidId);
		}
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DifficultyId);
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
		if (GameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameId);
		}
		if (MonsterRefinerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterRefinerId);
		}
		if (InitRelidId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitRelidId);
		}
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouStartGameReq _1)
	{
		if (_1 != null)
		{
			if (_1.GameId != 0)
			{
				GameId = _1.GameId;
			}
			if (_1.MonsterRefinerId != 0)
			{
				MonsterRefinerId = _1.MonsterRefinerId;
			}
			if (_1.InitRelidId != 0)
			{
				InitRelidId = _1.InitRelidId;
			}
			if (_1.DifficultyId != 0)
			{
				DifficultyId = _1.DifficultyId;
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
				GameId = _1.ReadInt32();
				break;
			case 16u:
				MonsterRefinerId = _1.ReadInt32();
				break;
			case 24u:
				InitRelidId = _1.ReadInt32();
				break;
			case 32u:
				DifficultyId = _1.ReadInt32();
				break;
			}
		}
	}
}

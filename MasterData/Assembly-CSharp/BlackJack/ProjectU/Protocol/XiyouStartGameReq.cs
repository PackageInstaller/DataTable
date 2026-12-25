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
	public XiyouStartGameReq(XiyouStartGameReq p1)
		: this()
	{
		GameId_ = p1.GameId_;
		MonsterRefinerId_ = p1.MonsterRefinerId_;
		InitRelidId_ = p1.InitRelidId_;
		DifficultyId_ = p1.DifficultyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouStartGameReq Clone()
	{
		return new XiyouStartGameReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouStartGameReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouStartGameReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameId != p1.GameId)
		{
			return false;
		}
		if (MonsterRefinerId != p1.MonsterRefinerId)
		{
			return false;
		}
		if (InitRelidId != p1.InitRelidId)
		{
			return false;
		}
		if (DifficultyId != p1.DifficultyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (GameId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameId);
		}
		if (MonsterRefinerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MonsterRefinerId);
		}
		if (InitRelidId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InitRelidId);
		}
		if (DifficultyId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DifficultyId);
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
	public void MergeFrom(XiyouStartGameReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameId != 0)
			{
				GameId = p1.GameId;
			}
			if (p1.MonsterRefinerId != 0)
			{
				MonsterRefinerId = p1.MonsterRefinerId;
			}
			if (p1.InitRelidId != 0)
			{
				InitRelidId = p1.InitRelidId;
			}
			if (p1.DifficultyId != 0)
			{
				DifficultyId = p1.DifficultyId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				GameId = p1.ReadInt32();
				break;
			case 16u:
				MonsterRefinerId = p1.ReadInt32();
				break;
			case 24u:
				InitRelidId = p1.ReadInt32();
				break;
			case 32u:
				DifficultyId = p1.ReadInt32();
				break;
			}
		}
	}
}

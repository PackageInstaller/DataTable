using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PreviewLevelBattleStartReq : IMessage<PreviewLevelBattleStartReq>, IMessage, IEquatable<PreviewLevelBattleStartReq>, IDeepCloneable<PreviewLevelBattleStartReq>
{
	private static readonly MessageParser<PreviewLevelBattleStartReq> _parser = new MessageParser<PreviewLevelBattleStartReq>(() => new PreviewLevelBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int CardPoolIdFieldNumber = 1;

	private int CardPoolId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<PreviewLevelBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PreviewLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CardPoolId
	{
		get
		{
			return CardPoolId_;
		}
		set
		{
			CardPoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleStartReq(PreviewLevelBattleStartReq _1)
		: this()
	{
		CardPoolId_ = _1.CardPoolId_;
		LevelId_ = _1.LevelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PreviewLevelBattleStartReq Clone()
	{
		return new PreviewLevelBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PreviewLevelBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PreviewLevelBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CardPoolId != _1.CardPoolId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CardPoolId != 0)
		{
			num ^= CardPoolId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (CardPoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CardPoolId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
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
		if (CardPoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardPoolId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PreviewLevelBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.CardPoolId != 0)
			{
				CardPoolId = _1.CardPoolId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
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
				CardPoolId = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			}
		}
	}
}

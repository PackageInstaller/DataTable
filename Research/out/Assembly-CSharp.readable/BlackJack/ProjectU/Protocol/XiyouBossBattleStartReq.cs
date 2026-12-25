using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouBossBattleStartReq : IMessage<XiyouBossBattleStartReq>, IMessage, IEquatable<XiyouBossBattleStartReq>, IDeepCloneable<XiyouBossBattleStartReq>
{
	private static readonly MessageParser<XiyouBossBattleStartReq> _parser = new MessageParser<XiyouBossBattleStartReq>(() => new XiyouBossBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int GameRecordIdFieldNumber = 1;

	private int GameRecordId_;

	public const int BossIdFieldNumber = 2;

	private int BossId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouBossBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GameRecordId
	{
		get
		{
			return GameRecordId_;
		}
		set
		{
			GameRecordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleStartReq(XiyouBossBattleStartReq p1)
		: this()
	{
		GameRecordId_ = p1.GameRecordId_;
		BossId_ = p1.BossId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleStartReq Clone()
	{
		return new XiyouBossBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouBossBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouBossBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (GameRecordId != p1.GameRecordId)
		{
			return false;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameRecordId != 0)
		{
			num ^= GameRecordId.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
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
		if (GameRecordId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(GameRecordId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossId);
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
		if (GameRecordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameRecordId);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouBossBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.GameRecordId != 0)
			{
				GameRecordId = p1.GameRecordId;
			}
			if (p1.BossId != 0)
			{
				BossId = p1.BossId;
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
				GameRecordId = p1.ReadInt32();
				break;
			case 16u:
				BossId = p1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouBossBattleStartAck : IMessage<XiyouBossBattleStartAck>, IMessage, IEquatable<XiyouBossBattleStartAck>, IDeepCloneable<XiyouBossBattleStartAck>
{
	private static readonly MessageParser<XiyouBossBattleStartAck> _parser = new MessageParser<XiyouBossBattleStartAck>(() => new XiyouBossBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BeginInfoFieldNumber = 2;

	private ProBattleBeginInfo BeginInfo_;

	public const int GameRecordIdFieldNumber = 3;

	private int GameRecordId_;

	public const int BossIdFieldNumber = 4;

	private int BossId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouBossBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(31);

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
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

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
	public XiyouBossBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleStartAck(XiyouBossBattleStartAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BeginInfo_ = ((p1.BeginInfo_ != null) ? p1.BeginInfo_.Clone() : null);
		GameRecordId_ = p1.GameRecordId_;
		BossId_ = p1.BossId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouBossBattleStartAck Clone()
	{
		return new XiyouBossBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouBossBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouBossBattleStartAck p1)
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
		if (!object.Equals(BeginInfo, p1.BeginInfo))
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BeginInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BeginInfo);
		}
		if (GameRecordId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GameRecordId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(32);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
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
	public void MergeFrom(XiyouBossBattleStartAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(p1.BeginInfo);
		}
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
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BeginInfo_);
				break;
			case 24u:
				GameRecordId = p1.ReadInt32();
				break;
			case 32u:
				BossId = p1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRelicBattleLevelInfo : IMessage<ProRelicBattleLevelInfo>, IMessage, IEquatable<ProRelicBattleLevelInfo>, IDeepCloneable<ProRelicBattleLevelInfo>
{
	private static readonly MessageParser<ProRelicBattleLevelInfo> _parser = new MessageParser<ProRelicBattleLevelInfo>(() => new ProRelicBattleLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int FirstPassFieldNumber = 2;

	private bool FirstPass_;

	public const int BattleRecordInfoFieldNumber = 3;

	private ProRelicBattleLevelRecordInfo BattleRecordInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRelicBattleLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool FirstPass
	{
		get
		{
			return FirstPass_;
		}
		set
		{
			FirstPass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelRecordInfo BattleRecordInfo
	{
		get
		{
			return BattleRecordInfo_;
		}
		set
		{
			BattleRecordInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelInfo(ProRelicBattleLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		FirstPass_ = p1.FirstPass_;
		BattleRecordInfo_ = ((p1.BattleRecordInfo_ != null) ? p1.BattleRecordInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelInfo Clone()
	{
		return new ProRelicBattleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRelicBattleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (FirstPass != p1.FirstPass)
		{
			return false;
		}
		if (!object.Equals(BattleRecordInfo, p1.BattleRecordInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (FirstPass)
		{
			num ^= FirstPass.GetHashCode();
		}
		if (BattleRecordInfo_ != null)
		{
			num ^= BattleRecordInfo.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (FirstPass)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(FirstPass);
		}
		if (BattleRecordInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleRecordInfo);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (FirstPass)
		{
			num += 2;
		}
		if (BattleRecordInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecordInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRelicBattleLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.FirstPass)
		{
			FirstPass = p1.FirstPass;
		}
		if (p1.BattleRecordInfo_ != null)
		{
			if (BattleRecordInfo_ == null)
			{
				BattleRecordInfo_ = new ProRelicBattleLevelRecordInfo();
			}
			BattleRecordInfo.MergeFrom(p1.BattleRecordInfo);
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				FirstPass = p1.ReadBool();
				break;
			case 26u:
				if (BattleRecordInfo_ == null)
				{
					BattleRecordInfo_ = new ProRelicBattleLevelRecordInfo();
				}
				p1.ReadMessage(BattleRecordInfo_);
				break;
			}
		}
	}
}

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
	public ProRelicBattleLevelInfo(ProRelicBattleLevelInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		FirstPass_ = _1.FirstPass_;
		BattleRecordInfo_ = ((_1.BattleRecordInfo_ != null) ? _1.BattleRecordInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleLevelInfo Clone()
	{
		return new ProRelicBattleLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRelicBattleLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (FirstPass != _1.FirstPass)
		{
			return false;
		}
		if (!object.Equals(BattleRecordInfo, _1.BattleRecordInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (FirstPass)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(FirstPass);
		}
		if (BattleRecordInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleRecordInfo);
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
	public void MergeFrom(ProRelicBattleLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.FirstPass)
		{
			FirstPass = _1.FirstPass;
		}
		if (_1.BattleRecordInfo_ != null)
		{
			if (BattleRecordInfo_ == null)
			{
				BattleRecordInfo_ = new ProRelicBattleLevelRecordInfo();
			}
			BattleRecordInfo.MergeFrom(_1.BattleRecordInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				FirstPass = _1.ReadBool();
				break;
			case 26u:
				if (BattleRecordInfo_ == null)
				{
					BattleRecordInfo_ = new ProRelicBattleLevelRecordInfo();
				}
				_1.ReadMessage(BattleRecordInfo_);
				break;
			}
		}
	}
}

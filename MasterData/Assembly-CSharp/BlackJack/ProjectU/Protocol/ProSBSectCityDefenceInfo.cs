using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectCityDefenceInfo : IMessage<ProSBSectCityDefenceInfo>, IMessage, IEquatable<ProSBSectCityDefenceInfo>, IDeepCloneable<ProSBSectCityDefenceInfo>
{
	private static readonly MessageParser<ProSBSectCityDefenceInfo> _parser = new MessageParser<ProSBSectCityDefenceInfo>(() => new ProSBSectCityDefenceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int StrategyFieldNumber = 3;

	private int Strategy_;

	public const int BattleAssistIdFieldNumber = 4;

	private int BattleAssistId_;

	public const int CharInfosFieldNumber = 5;

	private static readonly FieldCodec<ProSBSectDefenceCharInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(42u, ProSBSectDefenceCharInfo.Parser);

	private readonly RepeatedField<ProSBSectDefenceCharInfo> CharInfos_ = new RepeatedField<ProSBSectDefenceCharInfo>();

	public const int OrganInfosFieldNumber = 6;

	private static readonly FieldCodec<ProSBSectDefenceOrganInfo> _repeated_OrganInfos_codec = FieldCodec.ForMessage(50u, ProSBSectDefenceOrganInfo.Parser);

	private readonly RepeatedField<ProSBSectDefenceOrganInfo> OrganInfos_ = new RepeatedField<ProSBSectDefenceOrganInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectCityDefenceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(341);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Strategy
	{
		get
		{
			return Strategy_;
		}
		set
		{
			Strategy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDefenceCharInfo> CharInfos => CharInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDefenceOrganInfo> OrganInfos => OrganInfos_;

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceInfo(ProSBSectCityDefenceInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Level_ = _1.Level_;
		Strategy_ = _1.Strategy_;
		BattleAssistId_ = _1.BattleAssistId_;
		CharInfos_ = _1.CharInfos_.Clone();
		OrganInfos_ = _1.OrganInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceInfo Clone()
	{
		return new ProSBSectCityDefenceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectCityDefenceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCityDefenceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Strategy != _1.Strategy)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		if (!OrganInfos_.Equals(_1.OrganInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Strategy != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= CharInfos_.GetHashCode();
		num ^= OrganInfos_.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Strategy != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Strategy);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleAssistId);
		}
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		OrganInfos_.WriteTo(_1, _repeated_OrganInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Strategy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Strategy);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		num += OrganInfos_.CalculateSize(_repeated_OrganInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectCityDefenceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Strategy != 0)
			{
				Strategy = _1.Strategy;
			}
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
			}
			CharInfos_.Add(_1.CharInfos_);
			OrganInfos_.Add(_1.OrganInfos_);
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
				Id = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Strategy = _1.ReadInt32();
				break;
			case 32u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 42u:
				CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				break;
			case 50u:
				OrganInfos_.AddEntriesFrom(_1, _repeated_OrganInfos_codec);
				break;
			}
		}
	}
}

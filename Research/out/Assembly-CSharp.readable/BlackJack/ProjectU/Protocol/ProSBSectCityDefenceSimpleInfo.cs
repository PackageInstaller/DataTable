using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectCityDefenceSimpleInfo : IMessage<ProSBSectCityDefenceSimpleInfo>, IMessage, IEquatable<ProSBSectCityDefenceSimpleInfo>, IDeepCloneable<ProSBSectCityDefenceSimpleInfo>
{
	private static readonly MessageParser<ProSBSectCityDefenceSimpleInfo> _parser = new MessageParser<ProSBSectCityDefenceSimpleInfo>(() => new ProSBSectCityDefenceSimpleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int StrategyFieldNumber = 2;

	private int Strategy_;

	public const int BattleAssistIdFieldNumber = 3;

	private int BattleAssistId_;

	public const int CharSimpleInfosFieldNumber = 4;

	private static readonly FieldCodec<ProSBSectDefenceCharSimpleInfo> _repeated_CharSimpleInfos_codec = FieldCodec.ForMessage(34u, ProSBSectDefenceCharSimpleInfo.Parser);

	private readonly RepeatedField<ProSBSectDefenceCharSimpleInfo> CharSimpleInfos_ = new RepeatedField<ProSBSectDefenceCharSimpleInfo>();

	public const int OrganSimpleInfosFieldNumber = 5;

	private static readonly FieldCodec<ProSBSectDefenceOrganSimpleInfo> _repeated_OrganSimpleInfos_codec = FieldCodec.ForMessage(42u, ProSBSectDefenceOrganSimpleInfo.Parser);

	private readonly RepeatedField<ProSBSectDefenceOrganSimpleInfo> OrganSimpleInfos_ = new RepeatedField<ProSBSectDefenceOrganSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectCityDefenceSimpleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(57);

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
	public RepeatedField<ProSBSectDefenceCharSimpleInfo> CharSimpleInfos => CharSimpleInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDefenceOrganSimpleInfo> OrganSimpleInfos => OrganSimpleInfos_;

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceSimpleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceSimpleInfo(ProSBSectCityDefenceSimpleInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Strategy_ = p1.Strategy_;
		BattleAssistId_ = p1.BattleAssistId_;
		CharSimpleInfos_ = p1.CharSimpleInfos_.Clone();
		OrganSimpleInfos_ = p1.OrganSimpleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectCityDefenceSimpleInfo Clone()
	{
		return new ProSBSectCityDefenceSimpleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectCityDefenceSimpleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectCityDefenceSimpleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Strategy != p1.Strategy)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!CharSimpleInfos_.Equals(p1.CharSimpleInfos_))
		{
			return false;
		}
		if (!OrganSimpleInfos_.Equals(p1.OrganSimpleInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Strategy != 0)
		{
			num ^= Strategy.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= CharSimpleInfos_.GetHashCode();
		num ^= OrganSimpleInfos_.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Strategy != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Strategy);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleAssistId);
		}
		CharSimpleInfos_.WriteTo(p1, _repeated_CharSimpleInfos_codec);
		OrganSimpleInfos_.WriteTo(p1, _repeated_OrganSimpleInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		if (Strategy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Strategy);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += CharSimpleInfos_.CalculateSize(_repeated_CharSimpleInfos_codec);
		num += OrganSimpleInfos_.CalculateSize(_repeated_OrganSimpleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectCityDefenceSimpleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Strategy != 0)
			{
				Strategy = p1.Strategy;
			}
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			CharSimpleInfos_.Add(p1.CharSimpleInfos_);
			OrganSimpleInfos_.Add(p1.OrganSimpleInfos_);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				Strategy = p1.ReadInt32();
				break;
			case 24u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 34u:
				CharSimpleInfos_.AddEntriesFrom(p1, _repeated_CharSimpleInfos_codec);
				break;
			case 42u:
				OrganSimpleInfos_.AddEntriesFrom(p1, _repeated_OrganSimpleInfos_codec);
				break;
			}
		}
	}
}

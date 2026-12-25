using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectDefenceInfo4Export : IMessage<ProSBSectDefenceInfo4Export>, IMessage, IEquatable<ProSBSectDefenceInfo4Export>, IDeepCloneable<ProSBSectDefenceInfo4Export>
{
	private static readonly MessageParser<ProSBSectDefenceInfo4Export> _parser = new MessageParser<ProSBSectDefenceInfo4Export>(() => new ProSBSectDefenceInfo4Export());

	private UnknownFieldSet _unknownFields;

	public const int CityIdFieldNumber = 1;

	private int CityId_;

	public const int BattleAssistIdFieldNumber = 2;

	private int BattleAssistId_;

	public const int StrategyIdFieldNumber = 3;

	private int StrategyId_;

	public const int CharExportInfosFieldNumber = 4;

	private static readonly FieldCodec<ProSBSectDenfenseCharInfo4Export> _repeated_CharExportInfos_codec = FieldCodec.ForMessage(34u, ProSBSectDenfenseCharInfo4Export.Parser);

	private readonly RepeatedField<ProSBSectDenfenseCharInfo4Export> CharExportInfos_ = new RepeatedField<ProSBSectDenfenseCharInfo4Export>();

	public const int OrganExportInfosFieldNumber = 5;

	private static readonly FieldCodec<ProSBSectDenfenseOrganInfo4Export> _repeated_OrganExportInfos_codec = FieldCodec.ForMessage(42u, ProSBSectDenfenseOrganInfo4Export.Parser);

	private readonly RepeatedField<ProSBSectDenfenseOrganInfo4Export> OrganExportInfos_ = new RepeatedField<ProSBSectDenfenseOrganInfo4Export>();

	public const int SeasonIdFieldNumber = 6;

	private int SeasonId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectDefenceInfo4Export> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(70);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CityId
	{
		get
		{
			return CityId_;
		}
		set
		{
			CityId_ = value;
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
	public int StrategyId
	{
		get
		{
			return StrategyId_;
		}
		set
		{
			StrategyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDenfenseCharInfo4Export> CharExportInfos => CharExportInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectDenfenseOrganInfo4Export> OrganExportInfos => OrganExportInfos_;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return SeasonId_;
		}
		set
		{
			SeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo4Export()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo4Export(ProSBSectDefenceInfo4Export p1)
		: this()
	{
		CityId_ = p1.CityId_;
		BattleAssistId_ = p1.BattleAssistId_;
		StrategyId_ = p1.StrategyId_;
		CharExportInfos_ = p1.CharExportInfos_.Clone();
		OrganExportInfos_ = p1.OrganExportInfos_.Clone();
		SeasonId_ = p1.SeasonId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectDefenceInfo4Export Clone()
	{
		return new ProSBSectDefenceInfo4Export(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectDefenceInfo4Export);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectDefenceInfo4Export p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CityId != p1.CityId)
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (StrategyId != p1.StrategyId)
		{
			return false;
		}
		if (!CharExportInfos_.Equals(p1.CharExportInfos_))
		{
			return false;
		}
		if (!OrganExportInfos_.Equals(p1.OrganExportInfos_))
		{
			return false;
		}
		if (SeasonId != p1.SeasonId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CityId != 0)
		{
			num ^= CityId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (StrategyId != 0)
		{
			num ^= StrategyId.GetHashCode();
		}
		num ^= CharExportInfos_.GetHashCode();
		num ^= OrganExportInfos_.GetHashCode();
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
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
		if (CityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CityId);
		}
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleAssistId);
		}
		if (StrategyId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StrategyId);
		}
		CharExportInfos_.WriteTo(p1, _repeated_CharExportInfos_codec);
		OrganExportInfos_.WriteTo(p1, _repeated_OrganExportInfos_codec);
		if (SeasonId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(SeasonId);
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
		if (CityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CityId);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (StrategyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StrategyId);
		}
		num += CharExportInfos_.CalculateSize(_repeated_CharExportInfos_codec);
		num += OrganExportInfos_.CalculateSize(_repeated_OrganExportInfos_codec);
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectDefenceInfo4Export p1)
	{
		if (p1 != null)
		{
			if (p1.CityId != 0)
			{
				CityId = p1.CityId;
			}
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			if (p1.StrategyId != 0)
			{
				StrategyId = p1.StrategyId;
			}
			CharExportInfos_.Add(p1.CharExportInfos_);
			OrganExportInfos_.Add(p1.OrganExportInfos_);
			if (p1.SeasonId != 0)
			{
				SeasonId = p1.SeasonId;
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
				CityId = p1.ReadInt32();
				break;
			case 16u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 24u:
				StrategyId = p1.ReadInt32();
				break;
			case 34u:
				CharExportInfos_.AddEntriesFrom(p1, _repeated_CharExportInfos_codec);
				break;
			case 42u:
				OrganExportInfos_.AddEntriesFrom(p1, _repeated_OrganExportInfos_codec);
				break;
			case 48u:
				SeasonId = p1.ReadInt32();
				break;
			}
		}
	}
}

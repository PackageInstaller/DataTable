using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalPlanInfo : IMessage<ProSBSectHuanShouCrystalPlanInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalPlanInfo>, IDeepCloneable<ProSBSectHuanShouCrystalPlanInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalPlanInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalPlanInfo>(() => new ProSBSectHuanShouCrystalPlanInfo());

	private UnknownFieldSet _unknownFields;

	public const int PlanIdxFieldNumber = 1;

	private int PlanIdx_;

	public const int NameFieldNumber = 2;

	private string Name_ = "";

	public const int CrystalPlateIdFieldNumber = 3;

	private int CrystalPlateId_;

	public const int SlotCrystalIdsFieldNumber = 4;

	private static readonly FieldCodec<long> _repeated_SlotCrystalIds_codec = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> SlotCrystalIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalPlanInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(68);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PlanIdx
	{
		get
		{
			return PlanIdx_;
		}
		set
		{
			PlanIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CrystalPlateId
	{
		get
		{
			return CrystalPlateId_;
		}
		set
		{
			CrystalPlateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<long> SlotCrystalIds => SlotCrystalIds_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo(ProSBSectHuanShouCrystalPlanInfo _1)
		: this()
	{
		PlanIdx_ = _1.PlanIdx_;
		Name_ = _1.Name_;
		CrystalPlateId_ = _1.CrystalPlateId_;
		SlotCrystalIds_ = _1.SlotCrystalIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalPlanInfo Clone()
	{
		return new ProSBSectHuanShouCrystalPlanInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouCrystalPlanInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalPlanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PlanIdx != _1.PlanIdx)
		{
			return false;
		}
		if (Name != _1.Name)
		{
			return false;
		}
		if (CrystalPlateId != _1.CrystalPlateId)
		{
			return false;
		}
		if (!SlotCrystalIds_.Equals(_1.SlotCrystalIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlanIdx != 0)
		{
			num ^= PlanIdx.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (CrystalPlateId != 0)
		{
			num ^= CrystalPlateId.GetHashCode();
		}
		num ^= SlotCrystalIds_.GetHashCode();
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
		if (PlanIdx != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PlanIdx);
		}
		if (Name.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Name);
		}
		if (CrystalPlateId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CrystalPlateId);
		}
		SlotCrystalIds_.WriteTo(_1, _repeated_SlotCrystalIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PlanIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlanIdx);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (CrystalPlateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlateId);
		}
		num += SlotCrystalIds_.CalculateSize(_repeated_SlotCrystalIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalPlanInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PlanIdx != 0)
			{
				PlanIdx = _1.PlanIdx;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.CrystalPlateId != 0)
			{
				CrystalPlateId = _1.CrystalPlateId;
			}
			SlotCrystalIds_.Add(_1.SlotCrystalIds_);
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
				PlanIdx = _1.ReadInt32();
				break;
			case 18u:
				Name = _1.ReadString();
				break;
			case 24u:
				CrystalPlateId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				SlotCrystalIds_.AddEntriesFrom(_1, _repeated_SlotCrystalIds_codec);
				break;
			}
		}
	}
}

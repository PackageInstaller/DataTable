using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCrystalInfo : IMessage<ProSBSectHuanShouCrystalInfo>, IMessage, IEquatable<ProSBSectHuanShouCrystalInfo>, IDeepCloneable<ProSBSectHuanShouCrystalInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCrystalInfo> _parser = new MessageParser<ProSBSectHuanShouCrystalInfo>(() => new ProSBSectHuanShouCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int CrystalIdFieldNumber = 1;

	private int CrystalId_;

	public const int TotalExpFieldNumber = 2;

	private int TotalExp_;

	public const int IsResetFieldNumber = 3;

	private bool IsReset_;

	public const int EvolveTimesFieldNumber = 4;

	private int EvolveTimes_;

	public const int TermsFieldNumber = 5;

	private static readonly FieldCodec<ProSBSectHuanShouCrystalTermInfo> _repeated_Terms_codec = FieldCodec.ForMessage(42u, ProSBSectHuanShouCrystalTermInfo.Parser);

	private readonly RepeatedField<ProSBSectHuanShouCrystalTermInfo> Terms_ = new RepeatedField<ProSBSectHuanShouCrystalTermInfo>();

	public const int ReforgeTermFieldNumber = 6;

	private ProSBSectHuanShouCrystalTermInfo ReforgeTerm_;

	public const int RemovedTermTypesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_RemovedTermTypes_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> RemovedTermTypes_ = new RepeatedField<int>();

	public const int OriginElemFieldNumber = 8;

	private int OriginElem_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(67);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CrystalId
	{
		get
		{
			return CrystalId_;
		}
		set
		{
			CrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalExp
	{
		get
		{
			return TotalExp_;
		}
		set
		{
			TotalExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsReset
	{
		get
		{
			return IsReset_;
		}
		set
		{
			IsReset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EvolveTimes
	{
		get
		{
			return EvolveTimes_;
		}
		set
		{
			EvolveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectHuanShouCrystalTermInfo> Terms => Terms_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalTermInfo ReforgeTerm
	{
		get
		{
			return ReforgeTerm_;
		}
		set
		{
			ReforgeTerm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RemovedTermTypes => RemovedTermTypes_;

	[DebuggerNonUserCode]
	public int OriginElem
	{
		get
		{
			return OriginElem_;
		}
		set
		{
			OriginElem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalInfo(ProSBSectHuanShouCrystalInfo p1)
		: this()
	{
		CrystalId_ = p1.CrystalId_;
		TotalExp_ = p1.TotalExp_;
		IsReset_ = p1.IsReset_;
		EvolveTimes_ = p1.EvolveTimes_;
		Terms_ = p1.Terms_.Clone();
		ReforgeTerm_ = ((p1.ReforgeTerm_ != null) ? p1.ReforgeTerm_.Clone() : null);
		RemovedTermTypes_ = p1.RemovedTermTypes_.Clone();
		OriginElem_ = p1.OriginElem_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCrystalInfo Clone()
	{
		return new ProSBSectHuanShouCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CrystalId != p1.CrystalId)
		{
			return false;
		}
		if (TotalExp != p1.TotalExp)
		{
			return false;
		}
		if (IsReset != p1.IsReset)
		{
			return false;
		}
		if (EvolveTimes != p1.EvolveTimes)
		{
			return false;
		}
		if (!Terms_.Equals(p1.Terms_))
		{
			return false;
		}
		if (!object.Equals(ReforgeTerm, p1.ReforgeTerm))
		{
			return false;
		}
		if (!RemovedTermTypes_.Equals(p1.RemovedTermTypes_))
		{
			return false;
		}
		if (OriginElem != p1.OriginElem)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CrystalId != 0)
		{
			num ^= CrystalId.GetHashCode();
		}
		if (TotalExp != 0)
		{
			num ^= TotalExp.GetHashCode();
		}
		if (IsReset)
		{
			num ^= IsReset.GetHashCode();
		}
		if (EvolveTimes != 0)
		{
			num ^= EvolveTimes.GetHashCode();
		}
		num ^= Terms_.GetHashCode();
		if (ReforgeTerm_ != null)
		{
			num ^= ReforgeTerm.GetHashCode();
		}
		num ^= RemovedTermTypes_.GetHashCode();
		if (OriginElem != 0)
		{
			num ^= OriginElem.GetHashCode();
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
		if (CrystalId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CrystalId);
		}
		if (TotalExp != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TotalExp);
		}
		if (IsReset)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsReset);
		}
		if (EvolveTimes != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EvolveTimes);
		}
		Terms_.WriteTo(p1, _repeated_Terms_codec);
		if (ReforgeTerm_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(ReforgeTerm);
		}
		RemovedTermTypes_.WriteTo(p1, _repeated_RemovedTermTypes_codec);
		if (OriginElem != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(OriginElem);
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
		if (CrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalId);
		}
		if (TotalExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalExp);
		}
		if (IsReset)
		{
			num += 2;
		}
		if (EvolveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EvolveTimes);
		}
		num += Terms_.CalculateSize(_repeated_Terms_codec);
		if (ReforgeTerm_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ReforgeTerm);
		}
		num += RemovedTermTypes_.CalculateSize(_repeated_RemovedTermTypes_codec);
		if (OriginElem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginElem);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.CrystalId != 0)
		{
			CrystalId = p1.CrystalId;
		}
		if (p1.TotalExp != 0)
		{
			TotalExp = p1.TotalExp;
		}
		if (p1.IsReset)
		{
			IsReset = p1.IsReset;
		}
		if (p1.EvolveTimes != 0)
		{
			EvolveTimes = p1.EvolveTimes;
		}
		Terms_.Add(p1.Terms_);
		if (p1.ReforgeTerm_ != null)
		{
			if (ReforgeTerm_ == null)
			{
				ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
			}
			ReforgeTerm.MergeFrom(p1.ReforgeTerm);
		}
		RemovedTermTypes_.Add(p1.RemovedTermTypes_);
		if (p1.OriginElem != 0)
		{
			OriginElem = p1.OriginElem;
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
				CrystalId = p1.ReadInt32();
				break;
			case 16u:
				TotalExp = p1.ReadInt32();
				break;
			case 24u:
				IsReset = p1.ReadBool();
				break;
			case 32u:
				EvolveTimes = p1.ReadInt32();
				break;
			case 42u:
				Terms_.AddEntriesFrom(p1, _repeated_Terms_codec);
				break;
			case 50u:
				if (ReforgeTerm_ == null)
				{
					ReforgeTerm_ = new ProSBSectHuanShouCrystalTermInfo();
				}
				p1.ReadMessage(ReforgeTerm_);
				break;
			case 56u:
			case 58u:
				RemovedTermTypes_.AddEntriesFrom(p1, _repeated_RemovedTermTypes_codec);
				break;
			case 64u:
				OriginElem = p1.ReadInt32();
				break;
			}
		}
	}
}

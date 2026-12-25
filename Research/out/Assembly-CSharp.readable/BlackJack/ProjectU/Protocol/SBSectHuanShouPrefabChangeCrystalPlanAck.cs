using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeCrystalPlanAck : IMessage<SBSectHuanShouPrefabChangeCrystalPlanAck>, IMessage, IEquatable<SBSectHuanShouPrefabChangeCrystalPlanAck>, IDeepCloneable<SBSectHuanShouPrefabChangeCrystalPlanAck>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeCrystalPlanAck> _parser = new MessageParser<SBSectHuanShouPrefabChangeCrystalPlanAck>(() => new SBSectHuanShouPrefabChangeCrystalPlanAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PrefabIdxFieldNumber = 2;

	private int PrefabIdx_;

	public const int CrystalPlanIdFieldNumber = 3;

	private int CrystalPlanId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeCrystalPlanAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(15);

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
	public int PrefabIdx
	{
		get
		{
			return PrefabIdx_;
		}
		set
		{
			PrefabIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CrystalPlanId
	{
		get
		{
			return CrystalPlanId_;
		}
		set
		{
			CrystalPlanId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanAck(SBSectHuanShouPrefabChangeCrystalPlanAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PrefabIdx_ = p1.PrefabIdx_;
		CrystalPlanId_ = p1.CrystalPlanId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeCrystalPlanAck Clone()
	{
		return new SBSectHuanShouPrefabChangeCrystalPlanAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouPrefabChangeCrystalPlanAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeCrystalPlanAck p1)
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
		if (PrefabIdx != p1.PrefabIdx)
		{
			return false;
		}
		if (CrystalPlanId != p1.CrystalPlanId)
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
		if (PrefabIdx != 0)
		{
			num ^= PrefabIdx.GetHashCode();
		}
		if (CrystalPlanId != 0)
		{
			num ^= CrystalPlanId.GetHashCode();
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
		if (PrefabIdx != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PrefabIdx);
		}
		if (CrystalPlanId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CrystalPlanId);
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
		if (PrefabIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PrefabIdx);
		}
		if (CrystalPlanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalPlanId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrefabChangeCrystalPlanAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PrefabIdx != 0)
			{
				PrefabIdx = p1.PrefabIdx;
			}
			if (p1.CrystalPlanId != 0)
			{
				CrystalPlanId = p1.CrystalPlanId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				PrefabIdx = p1.ReadInt32();
				break;
			case 24u:
				CrystalPlanId = p1.ReadInt32();
				break;
			}
		}
	}
}

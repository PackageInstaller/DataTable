using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SBSectHuanShouPrefabChangeBaseAck : IMessage<SBSectHuanShouPrefabChangeBaseAck>, IMessage, IEquatable<SBSectHuanShouPrefabChangeBaseAck>, IDeepCloneable<SBSectHuanShouPrefabChangeBaseAck>
{
	private static readonly MessageParser<SBSectHuanShouPrefabChangeBaseAck> _parser = new MessageParser<SBSectHuanShouPrefabChangeBaseAck>(() => new SBSectHuanShouPrefabChangeBaseAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PrefabIdxFieldNumber = 2;

	private int PrefabIdx_;

	public const int HuanShouIdFieldNumber = 3;

	private int HuanShouId_;

	[DebuggerNonUserCode]
	public static MessageParser<SBSectHuanShouPrefabChangeBaseAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SBSectHuanShouReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int HuanShouId
	{
		get
		{
			return HuanShouId_;
		}
		set
		{
			HuanShouId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseAck()
	{
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseAck(SBSectHuanShouPrefabChangeBaseAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PrefabIdx_ = p1.PrefabIdx_;
		HuanShouId_ = p1.HuanShouId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SBSectHuanShouPrefabChangeBaseAck Clone()
	{
		return new SBSectHuanShouPrefabChangeBaseAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SBSectHuanShouPrefabChangeBaseAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SBSectHuanShouPrefabChangeBaseAck p1)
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
		if (HuanShouId != p1.HuanShouId)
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
		if (HuanShouId != 0)
		{
			num ^= HuanShouId.GetHashCode();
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
		if (HuanShouId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HuanShouId);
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
		if (HuanShouId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HuanShouId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SBSectHuanShouPrefabChangeBaseAck p1)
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
			if (p1.HuanShouId != 0)
			{
				HuanShouId = p1.HuanShouId;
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
				HuanShouId = p1.ReadInt32();
				break;
			}
		}
	}
}

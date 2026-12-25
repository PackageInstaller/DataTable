using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouCommonInfo : IMessage<ProSBSectHuanShouCommonInfo>, IMessage, IEquatable<ProSBSectHuanShouCommonInfo>, IDeepCloneable<ProSBSectHuanShouCommonInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouCommonInfo> _parser = new MessageParser<ProSBSectHuanShouCommonInfo>(() => new ProSBSectHuanShouCommonInfo());

	private UnknownFieldSet _unknownFields;

	public const int HuanShouSnapshotListFieldNumber = 1;

	private static readonly FieldCodec<ProSBSectHuanShouSnapshotInfo> _repeated_HuanShouSnapshotList_codec = FieldCodec.ForMessage(10u, ProSBSectHuanShouSnapshotInfo.Parser);

	private readonly RepeatedField<ProSBSectHuanShouSnapshotInfo> HuanShouSnapshotList_ = new RepeatedField<ProSBSectHuanShouSnapshotInfo>();

	public const int GainedFragRewardListFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_GainedFragRewardList_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> GainedFragRewardList_ = new RepeatedField<int>();

	public const int InitFlagFieldNumber = 3;

	private int InitFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouCommonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(71);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProSBSectHuanShouSnapshotInfo> HuanShouSnapshotList => HuanShouSnapshotList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GainedFragRewardList => GainedFragRewardList_;

	[DebuggerNonUserCode]
	public int InitFlag
	{
		get
		{
			return InitFlag_;
		}
		set
		{
			InitFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCommonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCommonInfo(ProSBSectHuanShouCommonInfo p1)
		: this()
	{
		HuanShouSnapshotList_ = p1.HuanShouSnapshotList_.Clone();
		GainedFragRewardList_ = p1.GainedFragRewardList_.Clone();
		InitFlag_ = p1.InitFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouCommonInfo Clone()
	{
		return new ProSBSectHuanShouCommonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouCommonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouCommonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!HuanShouSnapshotList_.Equals(p1.HuanShouSnapshotList_))
		{
			return false;
		}
		if (!GainedFragRewardList_.Equals(p1.GainedFragRewardList_))
		{
			return false;
		}
		if (InitFlag != p1.InitFlag)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HuanShouSnapshotList_.GetHashCode();
		num ^= GainedFragRewardList_.GetHashCode();
		if (InitFlag != 0)
		{
			num ^= InitFlag.GetHashCode();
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
		HuanShouSnapshotList_.WriteTo(p1, _repeated_HuanShouSnapshotList_codec);
		GainedFragRewardList_.WriteTo(p1, _repeated_GainedFragRewardList_codec);
		if (InitFlag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(InitFlag);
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
		num += HuanShouSnapshotList_.CalculateSize(_repeated_HuanShouSnapshotList_codec);
		num += GainedFragRewardList_.CalculateSize(_repeated_GainedFragRewardList_codec);
		if (InitFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitFlag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouCommonInfo p1)
	{
		if (p1 != null)
		{
			HuanShouSnapshotList_.Add(p1.HuanShouSnapshotList_);
			GainedFragRewardList_.Add(p1.GainedFragRewardList_);
			if (p1.InitFlag != 0)
			{
				InitFlag = p1.InitFlag;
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
			case 10u:
				HuanShouSnapshotList_.AddEntriesFrom(p1, _repeated_HuanShouSnapshotList_codec);
				break;
			case 16u:
			case 18u:
				GainedFragRewardList_.AddEntriesFrom(p1, _repeated_GainedFragRewardList_codec);
				break;
			case 24u:
				InitFlag = p1.ReadInt32();
				break;
			}
		}
	}
}

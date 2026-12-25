using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRawBattleCommandBanPick : IMessage<ProRawBattleCommandBanPick>, IMessage, IEquatable<ProRawBattleCommandBanPick>, IDeepCloneable<ProRawBattleCommandBanPick>
{
	private static readonly MessageParser<ProRawBattleCommandBanPick> _parser = new MessageParser<ProRawBattleCommandBanPick>(() => new ProRawBattleCommandBanPick());

	private UnknownFieldSet _unknownFields;

	public const int ControllerIdFieldNumber = 1;

	private int ControllerId_;

	public const int BanPickTypeFieldNumber = 2;

	private int BanPickType_;

	public const int TargetCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_TargetCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> TargetCharIds_ = new RepeatedField<int>();

	public const int PickedCharInfosFieldNumber = 4;

	private static readonly FieldCodec<ProCharInstanceInfo> _repeated_PickedCharInfos_codec = FieldCodec.ForMessage(34u, ProCharInstanceInfo.Parser);

	private readonly RepeatedField<ProCharInstanceInfo> PickedCharInfos_ = new RepeatedField<ProCharInstanceInfo>();

	public const int UsedPublicBanPickTimeOutFieldNumber = 5;

	private uint UsedPublicBanPickTimeOut_;

	public const int ExecuteTimeFieldNumber = 6;

	private long ExecuteTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRawBattleCommandBanPick> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameSessionReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ControllerId
	{
		get
		{
			return ControllerId_;
		}
		set
		{
			ControllerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BanPickType
	{
		get
		{
			return BanPickType_;
		}
		set
		{
			BanPickType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TargetCharIds => TargetCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharInstanceInfo> PickedCharInfos => PickedCharInfos_;

	[DebuggerNonUserCode]
	public uint UsedPublicBanPickTimeOut
	{
		get
		{
			return UsedPublicBanPickTimeOut_;
		}
		set
		{
			UsedPublicBanPickTimeOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ExecuteTime
	{
		get
		{
			return ExecuteTime_;
		}
		set
		{
			ExecuteTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBanPick()
	{
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBanPick(ProRawBattleCommandBanPick p1)
		: this()
	{
		ControllerId_ = p1.ControllerId_;
		BanPickType_ = p1.BanPickType_;
		TargetCharIds_ = p1.TargetCharIds_.Clone();
		PickedCharInfos_ = p1.PickedCharInfos_.Clone();
		UsedPublicBanPickTimeOut_ = p1.UsedPublicBanPickTimeOut_;
		ExecuteTime_ = p1.ExecuteTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRawBattleCommandBanPick Clone()
	{
		return new ProRawBattleCommandBanPick(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRawBattleCommandBanPick);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRawBattleCommandBanPick p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ControllerId != p1.ControllerId)
		{
			return false;
		}
		if (BanPickType != p1.BanPickType)
		{
			return false;
		}
		if (!TargetCharIds_.Equals(p1.TargetCharIds_))
		{
			return false;
		}
		if (!PickedCharInfos_.Equals(p1.PickedCharInfos_))
		{
			return false;
		}
		if (UsedPublicBanPickTimeOut != p1.UsedPublicBanPickTimeOut)
		{
			return false;
		}
		if (ExecuteTime != p1.ExecuteTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ControllerId != 0)
		{
			num ^= ControllerId.GetHashCode();
		}
		if (BanPickType != 0)
		{
			num ^= BanPickType.GetHashCode();
		}
		num ^= TargetCharIds_.GetHashCode();
		num ^= PickedCharInfos_.GetHashCode();
		if (UsedPublicBanPickTimeOut != 0)
		{
			num ^= UsedPublicBanPickTimeOut.GetHashCode();
		}
		if (ExecuteTime != 0L)
		{
			num ^= ExecuteTime.GetHashCode();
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
		if (ControllerId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ControllerId);
		}
		if (BanPickType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BanPickType);
		}
		TargetCharIds_.WriteTo(p1, _repeated_TargetCharIds_codec);
		PickedCharInfos_.WriteTo(p1, _repeated_PickedCharInfos_codec);
		if (UsedPublicBanPickTimeOut != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteUInt32(UsedPublicBanPickTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(ExecuteTime);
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
		if (ControllerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ControllerId);
		}
		if (BanPickType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BanPickType);
		}
		num += TargetCharIds_.CalculateSize(_repeated_TargetCharIds_codec);
		num += PickedCharInfos_.CalculateSize(_repeated_PickedCharInfos_codec);
		if (UsedPublicBanPickTimeOut != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UsedPublicBanPickTimeOut);
		}
		if (ExecuteTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExecuteTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRawBattleCommandBanPick p1)
	{
		if (p1 != null)
		{
			if (p1.ControllerId != 0)
			{
				ControllerId = p1.ControllerId;
			}
			if (p1.BanPickType != 0)
			{
				BanPickType = p1.BanPickType;
			}
			TargetCharIds_.Add(p1.TargetCharIds_);
			PickedCharInfos_.Add(p1.PickedCharInfos_);
			if (p1.UsedPublicBanPickTimeOut != 0)
			{
				UsedPublicBanPickTimeOut = p1.UsedPublicBanPickTimeOut;
			}
			if (p1.ExecuteTime != 0L)
			{
				ExecuteTime = p1.ExecuteTime;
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
				ControllerId = p1.ReadInt32();
				break;
			case 16u:
				BanPickType = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				TargetCharIds_.AddEntriesFrom(p1, _repeated_TargetCharIds_codec);
				break;
			case 34u:
				PickedCharInfos_.AddEntriesFrom(p1, _repeated_PickedCharInfos_codec);
				break;
			case 40u:
				UsedPublicBanPickTimeOut = p1.ReadUInt32();
				break;
			case 48u:
				ExecuteTime = p1.ReadInt64();
				break;
			}
		}
	}
}

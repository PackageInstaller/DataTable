using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBossChallengeExLevelInfo : IMessage<ProBossChallengeExLevelInfo>, IMessage, IEquatable<ProBossChallengeExLevelInfo>, IDeepCloneable<ProBossChallengeExLevelInfo>
{
	private static readonly MessageParser<ProBossChallengeExLevelInfo> _parser = new MessageParser<ProBossChallengeExLevelInfo>(() => new ProBossChallengeExLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int StateFieldNumber = 2;

	private int State_;

	public const int RoundNumFieldNumber = 3;

	private int RoundNum_;

	public const int UsedCharSimpleInfosFieldNumber = 4;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_UsedCharSimpleInfos_codec = FieldCodec.ForMessage(34u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> UsedCharSimpleInfos_ = new RepeatedField<ProCharSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBossChallengeExLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(211);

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
	public int State
	{
		get
		{
			return State_;
		}
		set
		{
			State_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundNum
	{
		get
		{
			return RoundNum_;
		}
		set
		{
			RoundNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> UsedCharSimpleInfos => UsedCharSimpleInfos_;

	[DebuggerNonUserCode]
	public ProBossChallengeExLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExLevelInfo(ProBossChallengeExLevelInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		State_ = p1.State_;
		RoundNum_ = p1.RoundNum_;
		UsedCharSimpleInfos_ = p1.UsedCharSimpleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExLevelInfo Clone()
	{
		return new ProBossChallengeExLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBossChallengeExLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExLevelInfo p1)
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
		if (State != p1.State)
		{
			return false;
		}
		if (RoundNum != p1.RoundNum)
		{
			return false;
		}
		if (!UsedCharSimpleInfos_.Equals(p1.UsedCharSimpleInfos_))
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
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (RoundNum != 0)
		{
			num ^= RoundNum.GetHashCode();
		}
		num ^= UsedCharSimpleInfos_.GetHashCode();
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
		if (State != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(State);
		}
		if (RoundNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RoundNum);
		}
		UsedCharSimpleInfos_.WriteTo(p1, _repeated_UsedCharSimpleInfos_codec);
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
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (RoundNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundNum);
		}
		num += UsedCharSimpleInfos_.CalculateSize(_repeated_UsedCharSimpleInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBossChallengeExLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.State != 0)
			{
				State = p1.State;
			}
			if (p1.RoundNum != 0)
			{
				RoundNum = p1.RoundNum;
			}
			UsedCharSimpleInfos_.Add(p1.UsedCharSimpleInfos_);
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
				State = p1.ReadInt32();
				break;
			case 24u:
				RoundNum = p1.ReadInt32();
				break;
			case 34u:
				UsedCharSimpleInfos_.AddEntriesFrom(p1, _repeated_UsedCharSimpleInfos_codec);
				break;
			}
		}
	}
}

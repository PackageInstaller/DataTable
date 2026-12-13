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
	public ProBossChallengeExLevelInfo(ProBossChallengeExLevelInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		State_ = _1.State_;
		RoundNum_ = _1.RoundNum_;
		UsedCharSimpleInfos_ = _1.UsedCharSimpleInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBossChallengeExLevelInfo Clone()
	{
		return new ProBossChallengeExLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBossChallengeExLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBossChallengeExLevelInfo _1)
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
		if (State != _1.State)
		{
			return false;
		}
		if (RoundNum != _1.RoundNum)
		{
			return false;
		}
		if (!UsedCharSimpleInfos_.Equals(_1.UsedCharSimpleInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (State != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(State);
		}
		if (RoundNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RoundNum);
		}
		UsedCharSimpleInfos_.WriteTo(_1, _repeated_UsedCharSimpleInfos_codec);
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
	public void MergeFrom(ProBossChallengeExLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.State != 0)
			{
				State = _1.State;
			}
			if (_1.RoundNum != 0)
			{
				RoundNum = _1.RoundNum;
			}
			UsedCharSimpleInfos_.Add(_1.UsedCharSimpleInfos_);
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
				State = _1.ReadInt32();
				break;
			case 24u:
				RoundNum = _1.ReadInt32();
				break;
			case 34u:
				UsedCharSimpleInfos_.AddEntriesFrom(_1, _repeated_UsedCharSimpleInfos_codec);
				break;
			}
		}
	}
}

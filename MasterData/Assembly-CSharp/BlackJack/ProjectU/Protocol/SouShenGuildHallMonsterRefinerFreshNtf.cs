using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenGuildHallMonsterRefinerFreshNtf : IMessage<SouShenGuildHallMonsterRefinerFreshNtf>, IMessage, IEquatable<SouShenGuildHallMonsterRefinerFreshNtf>, IDeepCloneable<SouShenGuildHallMonsterRefinerFreshNtf>
{
	private static readonly MessageParser<SouShenGuildHallMonsterRefinerFreshNtf> _parser = new MessageParser<SouShenGuildHallMonsterRefinerFreshNtf>(() => new SouShenGuildHallMonsterRefinerFreshNtf());

	private UnknownFieldSet _unknownFields;

	public const int OnlinesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_Onlines_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> Onlines_ = new RepeatedField<int>();

	public const int RefreshTimeFieldNumber = 2;

	private long RefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenGuildHallMonsterRefinerFreshNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Onlines => Onlines_;

	[DebuggerNonUserCode]
	public long RefreshTime
	{
		get
		{
			return RefreshTime_;
		}
		set
		{
			RefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallMonsterRefinerFreshNtf()
	{
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallMonsterRefinerFreshNtf(SouShenGuildHallMonsterRefinerFreshNtf _1)
		: this()
	{
		Onlines_ = _1.Onlines_.Clone();
		RefreshTime_ = _1.RefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallMonsterRefinerFreshNtf Clone()
	{
		return new SouShenGuildHallMonsterRefinerFreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenGuildHallMonsterRefinerFreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallMonsterRefinerFreshNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Onlines_.Equals(_1.Onlines_))
		{
			return false;
		}
		if (RefreshTime != _1.RefreshTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Onlines_.GetHashCode();
		if (RefreshTime != 0L)
		{
			num ^= RefreshTime.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		Onlines_.WriteTo(_1, _repeated_Onlines_codec);
		if (RefreshTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(RefreshTime);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += Onlines_.CalculateSize(_repeated_Onlines_codec);
		if (RefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenGuildHallMonsterRefinerFreshNtf _1)
	{
		if (_1 != null)
		{
			Onlines_.Add(_1.Onlines_);
			if (_1.RefreshTime != 0L)
			{
				RefreshTime = _1.RefreshTime;
			}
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
			case 10u:
				Onlines_.AddEntriesFrom(_1, _repeated_Onlines_codec);
				break;
			case 16u:
				RefreshTime = _1.ReadInt64();
				break;
			}
		}
	}
}

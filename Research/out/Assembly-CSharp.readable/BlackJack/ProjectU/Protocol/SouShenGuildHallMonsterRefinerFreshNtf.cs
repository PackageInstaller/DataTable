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
	public SouShenGuildHallMonsterRefinerFreshNtf(SouShenGuildHallMonsterRefinerFreshNtf p1)
		: this()
	{
		Onlines_ = p1.Onlines_.Clone();
		RefreshTime_ = p1.RefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenGuildHallMonsterRefinerFreshNtf Clone()
	{
		return new SouShenGuildHallMonsterRefinerFreshNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenGuildHallMonsterRefinerFreshNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenGuildHallMonsterRefinerFreshNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Onlines_.Equals(p1.Onlines_))
		{
			return false;
		}
		if (RefreshTime != p1.RefreshTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		Onlines_.WriteTo(p1, _repeated_Onlines_codec);
		if (RefreshTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(RefreshTime);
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
	public void MergeFrom(SouShenGuildHallMonsterRefinerFreshNtf p1)
	{
		if (p1 != null)
		{
			Onlines_.Add(p1.Onlines_);
			if (p1.RefreshTime != 0L)
			{
				RefreshTime = p1.RefreshTime;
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
			case 10u:
				Onlines_.AddEntriesFrom(p1, _repeated_Onlines_codec);
				break;
			case 16u:
				RefreshTime = p1.ReadInt64();
				break;
			}
		}
	}
}

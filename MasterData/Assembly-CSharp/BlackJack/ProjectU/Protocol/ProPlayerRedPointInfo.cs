using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerRedPointInfo : IMessage<ProPlayerRedPointInfo>, IMessage, IEquatable<ProPlayerRedPointInfo>, IDeepCloneable<ProPlayerRedPointInfo>
{
	private static readonly MessageParser<ProPlayerRedPointInfo> _parser = new MessageParser<ProPlayerRedPointInfo>(() => new ProPlayerRedPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int InitedFieldNumber = 1;

	private bool Inited_;

	public const int RedPointsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RedPoints_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RedPoints_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerRedPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Inited
	{
		get
		{
			return Inited_;
		}
		set
		{
			Inited_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RedPoints => RedPoints_;

	[DebuggerNonUserCode]
	public ProPlayerRedPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerRedPointInfo(ProPlayerRedPointInfo p1)
		: this()
	{
		Inited_ = p1.Inited_;
		RedPoints_ = p1.RedPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerRedPointInfo Clone()
	{
		return new ProPlayerRedPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerRedPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerRedPointInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Inited != p1.Inited)
		{
			return false;
		}
		if (!RedPoints_.Equals(p1.RedPoints_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Inited)
		{
			num ^= Inited.GetHashCode();
		}
		num ^= RedPoints_.GetHashCode();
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
		if (Inited)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(Inited);
		}
		RedPoints_.WriteTo(p1, _repeated_RedPoints_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Inited)
		{
			num += 2;
		}
		num += RedPoints_.CalculateSize(_repeated_RedPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerRedPointInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Inited)
			{
				Inited = p1.Inited;
			}
			RedPoints_.Add(p1.RedPoints_);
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
				Inited = p1.ReadBool();
				break;
			case 16u:
			case 18u:
				RedPoints_.AddEntriesFrom(p1, _repeated_RedPoints_codec);
				break;
			}
		}
	}
}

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
	public ProPlayerRedPointInfo(ProPlayerRedPointInfo _1)
		: this()
	{
		Inited_ = _1.Inited_;
		RedPoints_ = _1.RedPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerRedPointInfo Clone()
	{
		return new ProPlayerRedPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerRedPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerRedPointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Inited != _1.Inited)
		{
			return false;
		}
		if (!RedPoints_.Equals(_1.RedPoints_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Inited)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(Inited);
		}
		RedPoints_.WriteTo(_1, _repeated_RedPoints_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProPlayerRedPointInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Inited)
			{
				Inited = _1.Inited;
			}
			RedPoints_.Add(_1.RedPoints_);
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
				Inited = _1.ReadBool();
				break;
			case 16u:
			case 18u:
				RedPoints_.AddEntriesFrom(_1, _repeated_RedPoints_codec);
				break;
			}
		}
	}
}

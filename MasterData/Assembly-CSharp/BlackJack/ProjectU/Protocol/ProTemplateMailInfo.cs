using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTemplateMailInfo : IMessage<ProTemplateMailInfo>, IMessage, IEquatable<ProTemplateMailInfo>, IDeepCloneable<ProTemplateMailInfo>
{
	private static readonly MessageParser<ProTemplateMailInfo> _parser = new MessageParser<ProTemplateMailInfo>(() => new ProTemplateMailInfo());

	private UnknownFieldSet _unknownFields;

	public const int TemplateIdFieldNumber = 1;

	private int TemplateId_;

	public const int ContentParamsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_ContentParams_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> ContentParams_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTemplateMailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(83);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TemplateId
	{
		get
		{
			return TemplateId_;
		}
		set
		{
			TemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> ContentParams => ContentParams_;

	[DebuggerNonUserCode]
	public ProTemplateMailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTemplateMailInfo(ProTemplateMailInfo _1)
		: this()
	{
		TemplateId_ = _1.TemplateId_;
		ContentParams_ = _1.ContentParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTemplateMailInfo Clone()
	{
		return new ProTemplateMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTemplateMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTemplateMailInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TemplateId != _1.TemplateId)
		{
			return false;
		}
		if (!ContentParams_.Equals(_1.ContentParams_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TemplateId != 0)
		{
			num ^= TemplateId.GetHashCode();
		}
		num ^= ContentParams_.GetHashCode();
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
		if (TemplateId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TemplateId);
		}
		ContentParams_.WriteTo(_1, _repeated_ContentParams_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (TemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TemplateId);
		}
		num += ContentParams_.CalculateSize(_repeated_ContentParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTemplateMailInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TemplateId != 0)
			{
				TemplateId = _1.TemplateId;
			}
			ContentParams_.Add(_1.ContentParams_);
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
				TemplateId = _1.ReadInt32();
				break;
			case 18u:
				ContentParams_.AddEntriesFrom(_1, _repeated_ContentParams_codec);
				break;
			}
		}
	}
}

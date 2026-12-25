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
	public ProTemplateMailInfo(ProTemplateMailInfo p1)
		: this()
	{
		TemplateId_ = p1.TemplateId_;
		ContentParams_ = p1.ContentParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTemplateMailInfo Clone()
	{
		return new ProTemplateMailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTemplateMailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTemplateMailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TemplateId != p1.TemplateId)
		{
			return false;
		}
		if (!ContentParams_.Equals(p1.ContentParams_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TemplateId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TemplateId);
		}
		ContentParams_.WriteTo(p1, _repeated_ContentParams_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProTemplateMailInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TemplateId != 0)
			{
				TemplateId = p1.TemplateId;
			}
			ContentParams_.Add(p1.ContentParams_);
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
				TemplateId = p1.ReadInt32();
				break;
			case 18u:
				ContentParams_.AddEntriesFrom(p1, _repeated_ContentParams_codec);
				break;
			}
		}
	}
}

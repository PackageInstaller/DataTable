using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ParamGet : IMessage<SC_ParamGet>, IMessage, IEquatable<SC_ParamGet>, IDeepCloneable<SC_ParamGet>
{
	private static readonly MessageParser<SC_ParamGet> _parser = new MessageParser<SC_ParamGet>(() => new SC_ParamGet());

	private UnknownFieldSet _unknownFields;

	public const int ParamWithOriginFieldNumber = 1;

	private static readonly MapField<int, UserParamOrigin>.Codec _map_paramWithOrigin_codec = new MapField<int, UserParamOrigin>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, UserParamOrigin.Parser), 10u);

	private readonly MapField<int, UserParamOrigin> paramWithOrigin_ = new MapField<int, UserParamOrigin>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ParamGet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, UserParamOrigin> ParamWithOrigin => paramWithOrigin_;

	[DebuggerNonUserCode]
	public SC_ParamGet()
	{
	}

	[DebuggerNonUserCode]
	public SC_ParamGet(SC_ParamGet other)
		: this()
	{
		paramWithOrigin_ = other.paramWithOrigin_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ParamGet Clone()
	{
		return new SC_ParamGet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ParamGet);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ParamGet other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ParamWithOrigin.Equals(other.ParamWithOrigin))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ParamWithOrigin.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		paramWithOrigin_.WriteTo(output, _map_paramWithOrigin_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += paramWithOrigin_.CalculateSize(_map_paramWithOrigin_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ParamGet other)
	{
		if (other != null)
		{
			paramWithOrigin_.Add(other.paramWithOrigin_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				paramWithOrigin_.AddEntriesFrom(input, _map_paramWithOrigin_codec);
			}
		}
	}
}

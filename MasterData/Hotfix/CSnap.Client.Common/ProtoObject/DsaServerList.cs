using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class DsaServerList : IMessage<DsaServerList>, IMessage, IEquatable<DsaServerList>, IDeepCloneable<DsaServerList>
{
	private static readonly MessageParser<DsaServerList> _parser = new MessageParser<DsaServerList>(() => new DsaServerList());

	private UnknownFieldSet _unknownFields;

	public const int DsaAreaIdFieldNumber = 1;

	private int dsaAreaId_;

	public const int DsaFieldNumber = 2;

	private static readonly FieldCodec<DsaServerInfo> _repeated_dsa_codec = FieldCodec.ForMessage(18u, DsaServerInfo.Parser);

	private readonly RepeatedField<DsaServerInfo> dsa_ = new RepeatedField<DsaServerInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<DsaServerList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DsaAreaId
	{
		get
		{
			return dsaAreaId_;
		}
		set
		{
			dsaAreaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<DsaServerInfo> Dsa => dsa_;

	[DebuggerNonUserCode]
	public DsaServerList()
	{
	}

	[DebuggerNonUserCode]
	public DsaServerList(DsaServerList other)
		: this()
	{
		dsaAreaId_ = other.dsaAreaId_;
		dsa_ = other.dsa_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public DsaServerList Clone()
	{
		return new DsaServerList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as DsaServerList);
	}

	[DebuggerNonUserCode]
	public bool Equals(DsaServerList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DsaAreaId != other.DsaAreaId)
		{
			return false;
		}
		if (!dsa_.Equals(other.dsa_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DsaAreaId != 0)
		{
			num ^= DsaAreaId.GetHashCode();
		}
		num ^= dsa_.GetHashCode();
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
		if (DsaAreaId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(DsaAreaId);
		}
		dsa_.WriteTo(output, _repeated_dsa_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DsaAreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsaAreaId);
		}
		num += dsa_.CalculateSize(_repeated_dsa_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DsaServerList other)
	{
		if (other != null)
		{
			if (other.DsaAreaId != 0)
			{
				DsaAreaId = other.DsaAreaId;
			}
			dsa_.Add(other.dsa_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				DsaAreaId = input.ReadInt32();
				break;
			case 18u:
				dsa_.AddEntriesFrom(input, _repeated_dsa_codec);
				break;
			}
		}
	}
}

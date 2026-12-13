using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildInfoGetReq : IMessage<GuildInfoGetReq>, IMessage, IEquatable<GuildInfoGetReq>, IDeepCloneable<GuildInfoGetReq>
{
	private static readonly MessageParser<GuildInfoGetReq> _parser = new MessageParser<GuildInfoGetReq>(() => new GuildInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int DataSectionIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_DataSectionIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> DataSectionIds_ = new RepeatedField<int>();

	public const int DSClientVersionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_DSClientVersions_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> DSClientVersions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> DataSectionIds => DataSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DSClientVersions => DSClientVersions_;

	[DebuggerNonUserCode]
	public GuildInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildInfoGetReq(GuildInfoGetReq _1)
		: this()
	{
		DataSectionIds_ = _1.DataSectionIds_.Clone();
		DSClientVersions_ = _1.DSClientVersions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildInfoGetReq Clone()
	{
		return new GuildInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!DataSectionIds_.Equals(_1.DataSectionIds_))
		{
			return false;
		}
		if (!DSClientVersions_.Equals(_1.DSClientVersions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DataSectionIds_.GetHashCode();
		num ^= DSClientVersions_.GetHashCode();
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
		DataSectionIds_.WriteTo(_1, _repeated_DataSectionIds_codec);
		DSClientVersions_.WriteTo(_1, _repeated_DSClientVersions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += DataSectionIds_.CalculateSize(_repeated_DataSectionIds_codec);
		num += DSClientVersions_.CalculateSize(_repeated_DSClientVersions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildInfoGetReq _1)
	{
		if (_1 != null)
		{
			DataSectionIds_.Add(_1.DataSectionIds_);
			DSClientVersions_.Add(_1.DSClientVersions_);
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
				DataSectionIds_.AddEntriesFrom(_1, _repeated_DataSectionIds_codec);
				break;
			case 16u:
			case 18u:
				DSClientVersions_.AddEntriesFrom(_1, _repeated_DSClientVersions_codec);
				break;
			}
		}
	}
}

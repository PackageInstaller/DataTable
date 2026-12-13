using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PlayerInfoInitReq : IMessage<PlayerInfoInitReq>, IMessage, IEquatable<PlayerInfoInitReq>, IDeepCloneable<PlayerInfoInitReq>
{
	private static readonly MessageParser<PlayerInfoInitReq> _parser = new MessageParser<PlayerInfoInitReq>(() => new PlayerInfoInitReq());

	private UnknownFieldSet _unknownFields;

	public const int DataSectionIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_DataSectionIds_codec = FieldCodec.ForSInt32(10u);

	private readonly RepeatedField<int> DataSectionIds_ = new RepeatedField<int>();

	public const int DataSectionVersionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_DataSectionVersions_codec = FieldCodec.ForSInt32(18u);

	private readonly RepeatedField<int> DataSectionVersions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<PlayerInfoInitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> DataSectionIds => DataSectionIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DataSectionVersions => DataSectionVersions_;

	[DebuggerNonUserCode]
	public PlayerInfoInitReq()
	{
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitReq(PlayerInfoInitReq _1)
		: this()
	{
		DataSectionIds_ = _1.DataSectionIds_.Clone();
		DataSectionVersions_ = _1.DataSectionVersions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PlayerInfoInitReq Clone()
	{
		return new PlayerInfoInitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PlayerInfoInitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PlayerInfoInitReq _1)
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
		if (!DataSectionVersions_.Equals(_1.DataSectionVersions_))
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
		num ^= DataSectionVersions_.GetHashCode();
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
		DataSectionVersions_.WriteTo(_1, _repeated_DataSectionVersions_codec);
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
		num += DataSectionVersions_.CalculateSize(_repeated_DataSectionVersions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PlayerInfoInitReq _1)
	{
		if (_1 != null)
		{
			DataSectionIds_.Add(_1.DataSectionIds_);
			DataSectionVersions_.Add(_1.DataSectionVersions_);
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
				DataSectionVersions_.AddEntriesFrom(_1, _repeated_DataSectionVersions_codec);
				break;
			}
		}
	}
}

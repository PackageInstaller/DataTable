using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RandomStoreDataSectionNtf : IMessage<RandomStoreDataSectionNtf>, IMessage, IEquatable<RandomStoreDataSectionNtf>, IDeepCloneable<RandomStoreDataSectionNtf>
{
	private static readonly MessageParser<RandomStoreDataSectionNtf> _parser = new MessageParser<RandomStoreDataSectionNtf>(() => new RandomStoreDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int StoresFieldNumber = 2;

	private static readonly FieldCodec<ProRandomStore> _repeated_Stores_codec = FieldCodec.ForMessage(18u, ProRandomStore.Parser);

	private readonly RepeatedField<ProRandomStore> Stores_ = new RepeatedField<ProRandomStore>();

	[DebuggerNonUserCode]
	public static MessageParser<RandomStoreDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProRandomStore> Stores => Stores_;

	[DebuggerNonUserCode]
	public RandomStoreDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RandomStoreDataSectionNtf(RandomStoreDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Stores_ = _1.Stores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RandomStoreDataSectionNtf Clone()
	{
		return new RandomStoreDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RandomStoreDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RandomStoreDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!Stores_.Equals(_1.Stores_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= Stores_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		Stores_.WriteTo(_1, _repeated_Stores_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += Stores_.CalculateSize(_repeated_Stores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RandomStoreDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Stores_.Add(_1.Stores_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				Stores_.AddEntriesFrom(_1, _repeated_Stores_codec);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RechargeStoreDataSectionNtf : IMessage<RechargeStoreDataSectionNtf>, IMessage, IEquatable<RechargeStoreDataSectionNtf>, IDeepCloneable<RechargeStoreDataSectionNtf>
{
	private static readonly MessageParser<RechargeStoreDataSectionNtf> _parser = new MessageParser<RechargeStoreDataSectionNtf>(() => new RechargeStoreDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int BoughtIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_BoughtIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> BoughtIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<RechargeStoreDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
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
	public RepeatedField<int> BoughtIds => BoughtIds_;

	[DebuggerNonUserCode]
	public RechargeStoreDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RechargeStoreDataSectionNtf(RechargeStoreDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		BoughtIds_ = p1.BoughtIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RechargeStoreDataSectionNtf Clone()
	{
		return new RechargeStoreDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RechargeStoreDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RechargeStoreDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!BoughtIds_.Equals(p1.BoughtIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= BoughtIds_.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		BoughtIds_.WriteTo(p1, _repeated_BoughtIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += BoughtIds_.CalculateSize(_repeated_BoughtIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RechargeStoreDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			BoughtIds_.Add(p1.BoughtIds_);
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
				Version = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				BoughtIds_.AddEntriesFrom(p1, _repeated_BoughtIds_codec);
				break;
			}
		}
	}
}

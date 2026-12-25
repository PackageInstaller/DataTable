using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftStoreDataSectionNtf : IMessage<GiftStoreDataSectionNtf>, IMessage, IEquatable<GiftStoreDataSectionNtf>, IDeepCloneable<GiftStoreDataSectionNtf>
{
	private static readonly MessageParser<GiftStoreDataSectionNtf> _parser = new MessageParser<GiftStoreDataSectionNtf>(() => new GiftStoreDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int BoughtItemsFieldNumber = 2;

	private static readonly FieldCodec<ProGiftStoreItem> _repeated_BoughtItems_codec = FieldCodec.ForMessage(18u, ProGiftStoreItem.Parser);

	private readonly RepeatedField<ProGiftStoreItem> BoughtItems_ = new RepeatedField<ProGiftStoreItem>();

	public const int PendingPullOrderIdsFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_PendingPullOrderIds_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> PendingPullOrderIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<GiftStoreDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(32);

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
	public RepeatedField<ProGiftStoreItem> BoughtItems => BoughtItems_;

	[DebuggerNonUserCode]
	public RepeatedField<string> PendingPullOrderIds => PendingPullOrderIds_;

	[DebuggerNonUserCode]
	public GiftStoreDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public GiftStoreDataSectionNtf(GiftStoreDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		BoughtItems_ = p1.BoughtItems_.Clone();
		PendingPullOrderIds_ = p1.PendingPullOrderIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftStoreDataSectionNtf Clone()
	{
		return new GiftStoreDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GiftStoreDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftStoreDataSectionNtf p1)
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
		if (!BoughtItems_.Equals(p1.BoughtItems_))
		{
			return false;
		}
		if (!PendingPullOrderIds_.Equals(p1.PendingPullOrderIds_))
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
		num ^= BoughtItems_.GetHashCode();
		num ^= PendingPullOrderIds_.GetHashCode();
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
		BoughtItems_.WriteTo(p1, _repeated_BoughtItems_codec);
		PendingPullOrderIds_.WriteTo(p1, _repeated_PendingPullOrderIds_codec);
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
		num += BoughtItems_.CalculateSize(_repeated_BoughtItems_codec);
		num += PendingPullOrderIds_.CalculateSize(_repeated_PendingPullOrderIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftStoreDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			BoughtItems_.Add(p1.BoughtItems_);
			PendingPullOrderIds_.Add(p1.PendingPullOrderIds_);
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
			case 18u:
				BoughtItems_.AddEntriesFrom(p1, _repeated_BoughtItems_codec);
				break;
			case 26u:
				PendingPullOrderIds_.AddEntriesFrom(p1, _repeated_PendingPullOrderIds_codec);
				break;
			}
		}
	}
}

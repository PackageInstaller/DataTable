using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class HalloweenDataSectionNtf : IMessage<HalloweenDataSectionNtf>, IMessage, IEquatable<HalloweenDataSectionNtf>, IDeepCloneable<HalloweenDataSectionNtf>
{
	private static readonly MessageParser<HalloweenDataSectionNtf> _parser = new MessageParser<HalloweenDataSectionNtf>(() => new HalloweenDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int RewardReceivedCampGroupIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RewardReceivedCampGroupIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RewardReceivedCampGroupIds_ = new RepeatedField<int>();

	public const int CompletedLevelIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CompletedLevelIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> CompletedLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<HalloweenDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(27);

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
	public RepeatedField<int> RewardReceivedCampGroupIds => RewardReceivedCampGroupIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedLevelIds => CompletedLevelIds_;

	[DebuggerNonUserCode]
	public HalloweenDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public HalloweenDataSectionNtf(HalloweenDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		RewardReceivedCampGroupIds_ = p1.RewardReceivedCampGroupIds_.Clone();
		CompletedLevelIds_ = p1.CompletedLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HalloweenDataSectionNtf Clone()
	{
		return new HalloweenDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HalloweenDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(HalloweenDataSectionNtf p1)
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
		if (!RewardReceivedCampGroupIds_.Equals(p1.RewardReceivedCampGroupIds_))
		{
			return false;
		}
		if (!CompletedLevelIds_.Equals(p1.CompletedLevelIds_))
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
		num ^= RewardReceivedCampGroupIds_.GetHashCode();
		num ^= CompletedLevelIds_.GetHashCode();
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
		RewardReceivedCampGroupIds_.WriteTo(p1, _repeated_RewardReceivedCampGroupIds_codec);
		CompletedLevelIds_.WriteTo(p1, _repeated_CompletedLevelIds_codec);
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
		num += RewardReceivedCampGroupIds_.CalculateSize(_repeated_RewardReceivedCampGroupIds_codec);
		num += CompletedLevelIds_.CalculateSize(_repeated_CompletedLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HalloweenDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			RewardReceivedCampGroupIds_.Add(p1.RewardReceivedCampGroupIds_);
			CompletedLevelIds_.Add(p1.CompletedLevelIds_);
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
				RewardReceivedCampGroupIds_.AddEntriesFrom(p1, _repeated_RewardReceivedCampGroupIds_codec);
				break;
			case 24u:
			case 26u:
				CompletedLevelIds_.AddEntriesFrom(p1, _repeated_CompletedLevelIds_codec);
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PushInfoDataSectionNtf : IMessage<PushInfoDataSectionNtf>, IMessage, IEquatable<PushInfoDataSectionNtf>, IDeepCloneable<PushInfoDataSectionNtf>
{
	private static readonly MessageParser<PushInfoDataSectionNtf> _parser = new MessageParser<PushInfoDataSectionNtf>(() => new PushInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int PushTypesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_PushTypes_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> PushTypes_ = new RepeatedField<int>();

	public const int IsAlreadyGotRewardFieldNumber = 3;

	private bool IsAlreadyGotReward_;

	[DebuggerNonUserCode]
	public static MessageParser<PushInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(30);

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
	public RepeatedField<int> PushTypes => PushTypes_;

	[DebuggerNonUserCode]
	public bool IsAlreadyGotReward
	{
		get
		{
			return IsAlreadyGotReward_;
		}
		set
		{
			IsAlreadyGotReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PushInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PushInfoDataSectionNtf(PushInfoDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PushTypes_ = p1.PushTypes_.Clone();
		IsAlreadyGotReward_ = p1.IsAlreadyGotReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PushInfoDataSectionNtf Clone()
	{
		return new PushInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PushInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PushInfoDataSectionNtf p1)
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
		if (!PushTypes_.Equals(p1.PushTypes_))
		{
			return false;
		}
		if (IsAlreadyGotReward != p1.IsAlreadyGotReward)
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
		num ^= PushTypes_.GetHashCode();
		if (IsAlreadyGotReward)
		{
			num ^= IsAlreadyGotReward.GetHashCode();
		}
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
		PushTypes_.WriteTo(p1, _repeated_PushTypes_codec);
		if (IsAlreadyGotReward)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsAlreadyGotReward);
		}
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
		num += PushTypes_.CalculateSize(_repeated_PushTypes_codec);
		if (IsAlreadyGotReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PushInfoDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			PushTypes_.Add(p1.PushTypes_);
			if (p1.IsAlreadyGotReward)
			{
				IsAlreadyGotReward = p1.IsAlreadyGotReward;
			}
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
				PushTypes_.AddEntriesFrom(p1, _repeated_PushTypes_codec);
				break;
			case 24u:
				IsAlreadyGotReward = p1.ReadBool();
				break;
			}
		}
	}
}

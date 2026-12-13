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
	public PushInfoDataSectionNtf(PushInfoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PushTypes_ = _1.PushTypes_.Clone();
		IsAlreadyGotReward_ = _1.IsAlreadyGotReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PushInfoDataSectionNtf Clone()
	{
		return new PushInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PushInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PushInfoDataSectionNtf _1)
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
		if (!PushTypes_.Equals(_1.PushTypes_))
		{
			return false;
		}
		if (IsAlreadyGotReward != _1.IsAlreadyGotReward)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		PushTypes_.WriteTo(_1, _repeated_PushTypes_codec);
		if (IsAlreadyGotReward)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsAlreadyGotReward);
		}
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
	public void MergeFrom(PushInfoDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			PushTypes_.Add(_1.PushTypes_);
			if (_1.IsAlreadyGotReward)
			{
				IsAlreadyGotReward = _1.IsAlreadyGotReward;
			}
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
				Version = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				PushTypes_.AddEntriesFrom(_1, _repeated_PushTypes_codec);
				break;
			case 24u:
				IsAlreadyGotReward = _1.ReadBool();
				break;
			}
		}
	}
}

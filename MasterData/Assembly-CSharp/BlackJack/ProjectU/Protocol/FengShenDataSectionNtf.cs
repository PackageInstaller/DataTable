using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenDataSectionNtf : IMessage<FengShenDataSectionNtf>, IMessage, IEquatable<FengShenDataSectionNtf>, IDeepCloneable<FengShenDataSectionNtf>
{
	private static readonly MessageParser<FengShenDataSectionNtf> _parser = new MessageParser<FengShenDataSectionNtf>(() => new FengShenDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int RoundInfoFieldNumber = 2;

	private ProFengShenRoundInfo RoundInfo_;

	public const int ChiefFinishedRoundFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_ChiefFinishedRound_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> ChiefFinishedRound_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<FengShenDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(88);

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
	public ProFengShenRoundInfo RoundInfo
	{
		get
		{
			return RoundInfo_;
		}
		set
		{
			RoundInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> ChiefFinishedRound => ChiefFinishedRound_;

	[DebuggerNonUserCode]
	public FengShenDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FengShenDataSectionNtf(FengShenDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		RoundInfo_ = ((_1.RoundInfo_ != null) ? _1.RoundInfo_.Clone() : null);
		ChiefFinishedRound_ = _1.ChiefFinishedRound_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenDataSectionNtf Clone()
	{
		return new FengShenDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenDataSectionNtf _1)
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
		if (!object.Equals(RoundInfo, _1.RoundInfo))
		{
			return false;
		}
		if (!ChiefFinishedRound.Equals(_1.ChiefFinishedRound))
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
		if (RoundInfo_ != null)
		{
			num ^= RoundInfo.GetHashCode();
		}
		num ^= ChiefFinishedRound.GetHashCode();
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
		if (RoundInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(RoundInfo);
		}
		ChiefFinishedRound_.WriteTo(_1, _map_ChiefFinishedRound_codec);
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
		if (RoundInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RoundInfo);
		}
		num += ChiefFinishedRound_.CalculateSize(_map_ChiefFinishedRound_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.RoundInfo_ != null)
		{
			if (RoundInfo_ == null)
			{
				RoundInfo_ = new ProFengShenRoundInfo();
			}
			RoundInfo.MergeFrom(_1.RoundInfo);
		}
		ChiefFinishedRound_.Add(_1.ChiefFinishedRound_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				if (RoundInfo_ == null)
				{
					RoundInfo_ = new ProFengShenRoundInfo();
				}
				_1.ReadMessage(RoundInfo_);
				break;
			case 26u:
				ChiefFinishedRound_.AddEntriesFrom(_1, _map_ChiefFinishedRound_codec);
				break;
			}
		}
	}
}

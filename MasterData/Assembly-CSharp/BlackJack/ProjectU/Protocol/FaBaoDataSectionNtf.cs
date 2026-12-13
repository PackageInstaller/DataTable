using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoDataSectionNtf : IMessage<FaBaoDataSectionNtf>, IMessage, IEquatable<FaBaoDataSectionNtf>, IDeepCloneable<FaBaoDataSectionNtf>
{
	private static readonly MessageParser<FaBaoDataSectionNtf> _parser = new MessageParser<FaBaoDataSectionNtf>(() => new FaBaoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int FaBaoInfosFieldNumber = 2;

	private static readonly FieldCodec<ProFaBaoInfo> _repeated_FaBaoInfos_codec = FieldCodec.ForMessage(18u, ProFaBaoInfo.Parser);

	private readonly RepeatedField<ProFaBaoInfo> FaBaoInfos_ = new RepeatedField<ProFaBaoInfo>();

	public const int LinbaoHandBooksFieldNumber = 3;

	private static readonly FieldCodec<ProFaBaoLinbaoHandbookInfo> _repeated_LinbaoHandBooks_codec = FieldCodec.ForMessage(26u, ProFaBaoLinbaoHandbookInfo.Parser);

	private readonly RepeatedField<ProFaBaoLinbaoHandbookInfo> LinbaoHandBooks_ = new RepeatedField<ProFaBaoLinbaoHandbookInfo>();

	public const int CarryInfoFieldNumber = 4;

	private ProFaBaoCarryInfo CarryInfo_;

	public const int LimitOpenInfosFieldNumber = 5;

	private static readonly FieldCodec<ProFaBaoModeLimitOpenInfo> _repeated_LimitOpenInfos_codec = FieldCodec.ForMessage(42u, ProFaBaoModeLimitOpenInfo.Parser);

	private readonly RepeatedField<ProFaBaoModeLimitOpenInfo> LimitOpenInfos_ = new RepeatedField<ProFaBaoModeLimitOpenInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(64);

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
	public RepeatedField<ProFaBaoInfo> FaBaoInfos => FaBaoInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProFaBaoLinbaoHandbookInfo> LinbaoHandBooks => LinbaoHandBooks_;

	[DebuggerNonUserCode]
	public ProFaBaoCarryInfo CarryInfo
	{
		get
		{
			return CarryInfo_;
		}
		set
		{
			CarryInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProFaBaoModeLimitOpenInfo> LimitOpenInfos => LimitOpenInfos_;

	[DebuggerNonUserCode]
	public FaBaoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoDataSectionNtf(FaBaoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		FaBaoInfos_ = _1.FaBaoInfos_.Clone();
		LinbaoHandBooks_ = _1.LinbaoHandBooks_.Clone();
		CarryInfo_ = ((_1.CarryInfo_ != null) ? _1.CarryInfo_.Clone() : null);
		LimitOpenInfos_ = _1.LimitOpenInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoDataSectionNtf Clone()
	{
		return new FaBaoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FaBaoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoDataSectionNtf _1)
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
		if (!FaBaoInfos_.Equals(_1.FaBaoInfos_))
		{
			return false;
		}
		if (!LinbaoHandBooks_.Equals(_1.LinbaoHandBooks_))
		{
			return false;
		}
		if (!object.Equals(CarryInfo, _1.CarryInfo))
		{
			return false;
		}
		if (!LimitOpenInfos_.Equals(_1.LimitOpenInfos_))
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
		num ^= FaBaoInfos_.GetHashCode();
		num ^= LinbaoHandBooks_.GetHashCode();
		if (CarryInfo_ != null)
		{
			num ^= CarryInfo.GetHashCode();
		}
		num ^= LimitOpenInfos_.GetHashCode();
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
		FaBaoInfos_.WriteTo(_1, _repeated_FaBaoInfos_codec);
		LinbaoHandBooks_.WriteTo(_1, _repeated_LinbaoHandBooks_codec);
		if (CarryInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(CarryInfo);
		}
		LimitOpenInfos_.WriteTo(_1, _repeated_LimitOpenInfos_codec);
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
		num += FaBaoInfos_.CalculateSize(_repeated_FaBaoInfos_codec);
		num += LinbaoHandBooks_.CalculateSize(_repeated_LinbaoHandBooks_codec);
		if (CarryInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CarryInfo);
		}
		num += LimitOpenInfos_.CalculateSize(_repeated_LimitOpenInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		FaBaoInfos_.Add(_1.FaBaoInfos_);
		LinbaoHandBooks_.Add(_1.LinbaoHandBooks_);
		if (_1.CarryInfo_ != null)
		{
			if (CarryInfo_ == null)
			{
				CarryInfo_ = new ProFaBaoCarryInfo();
			}
			CarryInfo.MergeFrom(_1.CarryInfo);
		}
		LimitOpenInfos_.Add(_1.LimitOpenInfos_);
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
				FaBaoInfos_.AddEntriesFrom(_1, _repeated_FaBaoInfos_codec);
				break;
			case 26u:
				LinbaoHandBooks_.AddEntriesFrom(_1, _repeated_LinbaoHandBooks_codec);
				break;
			case 34u:
				if (CarryInfo_ == null)
				{
					CarryInfo_ = new ProFaBaoCarryInfo();
				}
				_1.ReadMessage(CarryInfo_);
				break;
			case 42u:
				LimitOpenInfos_.AddEntriesFrom(_1, _repeated_LimitOpenInfos_codec);
				break;
			}
		}
	}
}

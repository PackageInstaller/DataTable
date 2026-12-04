using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailInfo : IMessage<MailInfo>, IMessage, IEquatable<MailInfo>, IDeepCloneable<MailInfo>
{
	private static readonly MessageParser<MailInfo> _parser = new MessageParser<MailInfo>(() => new MailInfo());

	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private uint code_;

	public const int SenderUidFieldNumber = 2;

	private ulong senderUid_;

	public const int SenderNameFieldNumber = 3;

	private string senderName_ = "";

	public const int TitleFieldNumber = 4;

	private string title_ = "";

	public const int ContentFieldNumber = 5;

	private string content_ = "";

	public const int CreatedFieldNumber = 6;

	private long created_;

	public const int EffectiveTmFieldNumber = 7;

	private long effectiveTm_;

	public const int TitleParamsFieldNumber = 8;

	private static readonly FieldCodec<string> _repeated_titleParams_codec = FieldCodec.ForString(66u);

	private readonly RepeatedField<string> titleParams_ = new RepeatedField<string>();

	public const int ContentParamsFieldNumber = 9;

	private static readonly FieldCodec<string> _repeated_contentParams_codec = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> contentParams_ = new RepeatedField<string>();

	public const int ShowLevelFieldNumber = 10;

	private int showLevel_;

	public const int MultilingualTitleFieldNumber = 11;

	private static readonly MapField<string, string>.Codec _map_multilingualTitle_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 90u);

	private readonly MapField<string, string> multilingualTitle_ = new MapField<string, string>();

	public const int MultilingualContentFieldNumber = 12;

	private static readonly MapField<string, string>.Codec _map_multilingualContent_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 98u);

	private readonly MapField<string, string> multilingualContent_ = new MapField<string, string>();

	public const int MultilingualSignFieldNumber = 13;

	private static readonly MapField<string, string>.Codec _map_multilingualSign_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 106u);

	private readonly MapField<string, string> multilingualSign_ = new MapField<string, string>();

	public const int CarouselIdFieldNumber = 14;

	private int carouselId_;

	[DebuggerNonUserCode]
	public static MessageParser<MailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong SenderUid
	{
		get
		{
			return senderUid_;
		}
		set
		{
			senderUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SenderName
	{
		get
		{
			return senderName_;
		}
		set
		{
			senderName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Title
	{
		get
		{
			return title_;
		}
		set
		{
			title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Content
	{
		get
		{
			return content_;
		}
		set
		{
			content_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long Created
	{
		get
		{
			return created_;
		}
		set
		{
			created_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long EffectiveTm
	{
		get
		{
			return effectiveTm_;
		}
		set
		{
			effectiveTm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> TitleParams => titleParams_;

	[DebuggerNonUserCode]
	public RepeatedField<string> ContentParams => contentParams_;

	[DebuggerNonUserCode]
	public int ShowLevel
	{
		get
		{
			return showLevel_;
		}
		set
		{
			showLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<string, string> MultilingualTitle => multilingualTitle_;

	[DebuggerNonUserCode]
	public MapField<string, string> MultilingualContent => multilingualContent_;

	[DebuggerNonUserCode]
	public MapField<string, string> MultilingualSign => multilingualSign_;

	[DebuggerNonUserCode]
	public int CarouselId
	{
		get
		{
			return carouselId_;
		}
		set
		{
			carouselId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailInfo()
	{
	}

	[DebuggerNonUserCode]
	public MailInfo(MailInfo other)
		: this()
	{
		code_ = other.code_;
		senderUid_ = other.senderUid_;
		senderName_ = other.senderName_;
		title_ = other.title_;
		content_ = other.content_;
		created_ = other.created_;
		effectiveTm_ = other.effectiveTm_;
		titleParams_ = other.titleParams_.Clone();
		contentParams_ = other.contentParams_.Clone();
		showLevel_ = other.showLevel_;
		multilingualTitle_ = other.multilingualTitle_.Clone();
		multilingualContent_ = other.multilingualContent_.Clone();
		multilingualSign_ = other.multilingualSign_.Clone();
		carouselId_ = other.carouselId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailInfo Clone()
	{
		return new MailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (SenderUid != other.SenderUid)
		{
			return false;
		}
		if (SenderName != other.SenderName)
		{
			return false;
		}
		if (Title != other.Title)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (Created != other.Created)
		{
			return false;
		}
		if (EffectiveTm != other.EffectiveTm)
		{
			return false;
		}
		if (!titleParams_.Equals(other.titleParams_))
		{
			return false;
		}
		if (!contentParams_.Equals(other.contentParams_))
		{
			return false;
		}
		if (ShowLevel != other.ShowLevel)
		{
			return false;
		}
		if (!MultilingualTitle.Equals(other.MultilingualTitle))
		{
			return false;
		}
		if (!MultilingualContent.Equals(other.MultilingualContent))
		{
			return false;
		}
		if (!MultilingualSign.Equals(other.MultilingualSign))
		{
			return false;
		}
		if (CarouselId != other.CarouselId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Code != 0)
		{
			num ^= Code.GetHashCode();
		}
		if (SenderUid != 0L)
		{
			num ^= SenderUid.GetHashCode();
		}
		if (SenderName.Length != 0)
		{
			num ^= SenderName.GetHashCode();
		}
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		if (Created != 0L)
		{
			num ^= Created.GetHashCode();
		}
		if (EffectiveTm != 0L)
		{
			num ^= EffectiveTm.GetHashCode();
		}
		num ^= titleParams_.GetHashCode();
		num ^= contentParams_.GetHashCode();
		if (ShowLevel != 0)
		{
			num ^= ShowLevel.GetHashCode();
		}
		num ^= MultilingualTitle.GetHashCode();
		num ^= MultilingualContent.GetHashCode();
		num ^= MultilingualSign.GetHashCode();
		if (CarouselId != 0)
		{
			num ^= CarouselId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Code != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Code);
		}
		if (SenderUid != 0L)
		{
			output.WriteRawTag(16);
			output.WriteUInt64(SenderUid);
		}
		if (SenderName.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(SenderName);
		}
		if (Title.Length != 0)
		{
			output.WriteRawTag(34);
			output.WriteString(Title);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Content);
		}
		if (Created != 0L)
		{
			output.WriteRawTag(48);
			output.WriteInt64(Created);
		}
		if (EffectiveTm != 0L)
		{
			output.WriteRawTag(56);
			output.WriteInt64(EffectiveTm);
		}
		titleParams_.WriteTo(output, _repeated_titleParams_codec);
		contentParams_.WriteTo(output, _repeated_contentParams_codec);
		if (ShowLevel != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(ShowLevel);
		}
		multilingualTitle_.WriteTo(output, _map_multilingualTitle_codec);
		multilingualContent_.WriteTo(output, _map_multilingualContent_codec);
		multilingualSign_.WriteTo(output, _map_multilingualSign_codec);
		if (CarouselId != 0)
		{
			output.WriteRawTag(112);
			output.WriteInt32(CarouselId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Code != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Code);
		}
		if (SenderUid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SenderUid);
		}
		if (SenderName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SenderName);
		}
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (Created != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Created);
		}
		if (EffectiveTm != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EffectiveTm);
		}
		num += titleParams_.CalculateSize(_repeated_titleParams_codec);
		num += contentParams_.CalculateSize(_repeated_contentParams_codec);
		if (ShowLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowLevel);
		}
		num += multilingualTitle_.CalculateSize(_map_multilingualTitle_codec);
		num += multilingualContent_.CalculateSize(_map_multilingualContent_codec);
		num += multilingualSign_.CalculateSize(_map_multilingualSign_codec);
		if (CarouselId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CarouselId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailInfo other)
	{
		if (other != null)
		{
			if (other.Code != 0)
			{
				Code = other.Code;
			}
			if (other.SenderUid != 0L)
			{
				SenderUid = other.SenderUid;
			}
			if (other.SenderName.Length != 0)
			{
				SenderName = other.SenderName;
			}
			if (other.Title.Length != 0)
			{
				Title = other.Title;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			if (other.Created != 0L)
			{
				Created = other.Created;
			}
			if (other.EffectiveTm != 0L)
			{
				EffectiveTm = other.EffectiveTm;
			}
			titleParams_.Add(other.titleParams_);
			contentParams_.Add(other.contentParams_);
			if (other.ShowLevel != 0)
			{
				ShowLevel = other.ShowLevel;
			}
			multilingualTitle_.Add(other.multilingualTitle_);
			multilingualContent_.Add(other.multilingualContent_);
			multilingualSign_.Add(other.multilingualSign_);
			if (other.CarouselId != 0)
			{
				CarouselId = other.CarouselId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Code = input.ReadUInt32();
				break;
			case 16u:
				SenderUid = input.ReadUInt64();
				break;
			case 26u:
				SenderName = input.ReadString();
				break;
			case 34u:
				Title = input.ReadString();
				break;
			case 42u:
				Content = input.ReadString();
				break;
			case 48u:
				Created = input.ReadInt64();
				break;
			case 56u:
				EffectiveTm = input.ReadInt64();
				break;
			case 66u:
				titleParams_.AddEntriesFrom(input, _repeated_titleParams_codec);
				break;
			case 74u:
				contentParams_.AddEntriesFrom(input, _repeated_contentParams_codec);
				break;
			case 80u:
				ShowLevel = input.ReadInt32();
				break;
			case 90u:
				multilingualTitle_.AddEntriesFrom(input, _map_multilingualTitle_codec);
				break;
			case 98u:
				multilingualContent_.AddEntriesFrom(input, _map_multilingualContent_codec);
				break;
			case 106u:
				multilingualSign_.AddEntriesFrom(input, _map_multilingualSign_codec);
				break;
			case 112u:
				CarouselId = input.ReadInt32();
				break;
			}
		}
	}
}

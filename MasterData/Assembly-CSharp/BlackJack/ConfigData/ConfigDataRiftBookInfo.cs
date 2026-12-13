using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftBookInfo : IMessage<ConfigDataRiftBookInfo>, IMessage, IEquatable<ConfigDataRiftBookInfo>, IDeepCloneable<ConfigDataRiftBookInfo>
{
	private static readonly MessageParser<ConfigDataRiftBookInfo> _parser = new MessageParser<ConfigDataRiftBookInfo>(() => new ConfigDataRiftBookInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChaptersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Chapters_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Chapters_ = CommonFields.DefaultInts;

	public const int HardChaptersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_HardChapters_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> HardChapters_ = CommonFields.DefaultInts;

	public const int RealChaptersFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RealChapters_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RealChapters_ = CommonFields.DefaultInts;

	public const int LogoImageFieldNumber = 6;

	private string LogoImage_ = "";

	public const int LogoDarkImageFieldNumber = 7;

	private string LogoDarkImage_ = "";

	public const int CutInVideoIDFieldNumber = 8;

	private int CutInVideoID_;

	public const int MaskImageFieldNumber = 9;

	private string MaskImage_ = "";

	public const int JourneyIconPathFieldNumber = 10;

	private string JourneyIconPath_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftBookInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftBookInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Chapters => Chapters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HardChapters => HardChapters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RealChapters => RealChapters_;

	[DebuggerNonUserCode]
	public string LogoImage
	{
		get
		{
			return LogoImage_;
		}
		set
		{
			LogoImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LogoDarkImage
	{
		get
		{
			return LogoDarkImage_;
		}
		set
		{
			LogoDarkImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CutInVideoID
	{
		get
		{
			return CutInVideoID_;
		}
		set
		{
			CutInVideoID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MaskImage
	{
		get
		{
			return MaskImage_;
		}
		set
		{
			MaskImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JourneyIconPath
	{
		get
		{
			return JourneyIconPath_;
		}
		set
		{
			JourneyIconPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo(ConfigDataRiftBookInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Chapters_ = _1.Chapters_.Clone();
		HardChapters_ = _1.HardChapters_.Clone();
		RealChapters_ = _1.RealChapters_.Clone();
		LogoImage_ = _1.LogoImage_;
		LogoDarkImage_ = _1.LogoDarkImage_;
		CutInVideoID_ = _1.CutInVideoID_;
		MaskImage_ = _1.MaskImage_;
		JourneyIconPath_ = _1.JourneyIconPath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo Clone()
	{
		return new ConfigDataRiftBookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftBookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftBookInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (!Chapters_.Equals(_1.Chapters_))
		{
			return false;
		}
		if (!HardChapters_.Equals(_1.HardChapters_))
		{
			return false;
		}
		if (!RealChapters_.Equals(_1.RealChapters_))
		{
			return false;
		}
		if (LogoImage != _1.LogoImage)
		{
			return false;
		}
		if (LogoDarkImage != _1.LogoDarkImage)
		{
			return false;
		}
		if (CutInVideoID != _1.CutInVideoID)
		{
			return false;
		}
		if (MaskImage != _1.MaskImage)
		{
			return false;
		}
		if (JourneyIconPath != _1.JourneyIconPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		num ^= Chapters_.GetHashCode();
		num ^= HardChapters_.GetHashCode();
		num ^= RealChapters_.GetHashCode();
		if (LogoImage.Length != 0)
		{
			num ^= LogoImage.GetHashCode();
		}
		if (LogoDarkImage.Length != 0)
		{
			num ^= LogoDarkImage.GetHashCode();
		}
		if (CutInVideoID != 0)
		{
			num ^= CutInVideoID.GetHashCode();
		}
		if (MaskImage.Length != 0)
		{
			num ^= MaskImage.GetHashCode();
		}
		if (JourneyIconPath.Length != 0)
		{
			num ^= JourneyIconPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Chapters_.WriteTo(_1, _repeated_Chapters_codec);
		HardChapters_.WriteTo(_1, _repeated_HardChapters_codec);
		RealChapters_.WriteTo(_1, _repeated_RealChapters_codec);
		if (LogoImage.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(LogoImage);
		}
		if (LogoDarkImage.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(LogoDarkImage);
		}
		if (CutInVideoID != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CutInVideoID);
		}
		if (MaskImage.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(MaskImage);
		}
		if (JourneyIconPath.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(JourneyIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		num += Chapters_.CalculateSize(_repeated_Chapters_codec);
		num += HardChapters_.CalculateSize(_repeated_HardChapters_codec);
		num += RealChapters_.CalculateSize(_repeated_RealChapters_codec);
		if (LogoImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LogoImage);
		}
		if (LogoDarkImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LogoDarkImage);
		}
		if (CutInVideoID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CutInVideoID);
		}
		if (MaskImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MaskImage);
		}
		if (JourneyIconPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JourneyIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftBookInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Chapters_ == CommonFields.DefaultInts)
		{
			Chapters_ = CommonFields.TempInts;
			Chapters_.Add(_1.Chapters_);
			if (Chapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Chapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Chapters_.Add(_1.Chapters_);
		}
		if (HardChapters_ == CommonFields.DefaultInts)
		{
			HardChapters_ = CommonFields.TempInts;
			HardChapters_.Add(_1.HardChapters_);
			if (HardChapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HardChapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HardChapters_.Add(_1.HardChapters_);
		}
		if (RealChapters_ == CommonFields.DefaultInts)
		{
			RealChapters_ = CommonFields.TempInts;
			RealChapters_.Add(_1.RealChapters_);
			if (RealChapters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RealChapters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RealChapters_.Add(_1.RealChapters_);
		}
		if (_1.LogoImage.Length != 0)
		{
			LogoImage = _1.LogoImage;
		}
		if (_1.LogoDarkImage.Length != 0)
		{
			LogoDarkImage = _1.LogoDarkImage;
		}
		if (_1.CutInVideoID != 0)
		{
			CutInVideoID = _1.CutInVideoID;
		}
		if (_1.MaskImage.Length != 0)
		{
			MaskImage = _1.MaskImage;
		}
		if (_1.JourneyIconPath.Length != 0)
		{
			JourneyIconPath = _1.JourneyIconPath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (Chapters_ == CommonFields.DefaultInts)
				{
					Chapters_ = CommonFields.TempInts;
					Chapters_.AddEntriesFrom(_1, _repeated_Chapters_codec);
					if (Chapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Chapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Chapters_.AddEntriesFrom(_1, _repeated_Chapters_codec);
				}
				break;
			case 32u:
			case 34u:
				if (HardChapters_ == CommonFields.DefaultInts)
				{
					HardChapters_ = CommonFields.TempInts;
					HardChapters_.AddEntriesFrom(_1, _repeated_HardChapters_codec);
					if (HardChapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HardChapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HardChapters_.AddEntriesFrom(_1, _repeated_HardChapters_codec);
				}
				break;
			case 40u:
			case 42u:
				if (RealChapters_ == CommonFields.DefaultInts)
				{
					RealChapters_ = CommonFields.TempInts;
					RealChapters_.AddEntriesFrom(_1, _repeated_RealChapters_codec);
					if (RealChapters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RealChapters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RealChapters_.AddEntriesFrom(_1, _repeated_RealChapters_codec);
				}
				break;
			case 50u:
				LogoImage = string.Intern(_1.ReadString());
				break;
			case 58u:
				LogoDarkImage = string.Intern(_1.ReadString());
				break;
			case 64u:
				CutInVideoID = _1.ReadInt32();
				break;
			case 74u:
				MaskImage = string.Intern(_1.ReadString());
				break;
			case 82u:
				JourneyIconPath = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

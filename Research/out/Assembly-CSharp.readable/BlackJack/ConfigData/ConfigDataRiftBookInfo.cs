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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo(ConfigDataRiftBookInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Chapters_ = p1.Chapters_.Clone();
		HardChapters_ = p1.HardChapters_.Clone();
		RealChapters_ = p1.RealChapters_.Clone();
		LogoImage_ = p1.LogoImage_;
		LogoDarkImage_ = p1.LogoDarkImage_;
		CutInVideoID_ = p1.CutInVideoID_;
		MaskImage_ = p1.MaskImage_;
		JourneyIconPath_ = p1.JourneyIconPath_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftBookInfo Clone()
	{
		return new ConfigDataRiftBookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftBookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftBookInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (!Chapters_.Equals(p1.Chapters_))
		{
			return false;
		}
		if (!HardChapters_.Equals(p1.HardChapters_))
		{
			return false;
		}
		if (!RealChapters_.Equals(p1.RealChapters_))
		{
			return false;
		}
		if (LogoImage != p1.LogoImage)
		{
			return false;
		}
		if (LogoDarkImage != p1.LogoDarkImage)
		{
			return false;
		}
		if (CutInVideoID != p1.CutInVideoID)
		{
			return false;
		}
		if (MaskImage != p1.MaskImage)
		{
			return false;
		}
		if (JourneyIconPath != p1.JourneyIconPath)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Chapters_.WriteTo(p1, _repeated_Chapters_codec);
		HardChapters_.WriteTo(p1, _repeated_HardChapters_codec);
		RealChapters_.WriteTo(p1, _repeated_RealChapters_codec);
		if (LogoImage.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(LogoImage);
		}
		if (LogoDarkImage.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(LogoDarkImage);
		}
		if (CutInVideoID != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CutInVideoID);
		}
		if (MaskImage.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(MaskImage);
		}
		if (JourneyIconPath.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(JourneyIconPath);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataRiftBookInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Chapters_ == CommonFields.DefaultInts)
		{
			Chapters_ = CommonFields.TempInts;
			Chapters_.Add(p1.Chapters_);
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
			Chapters_.Add(p1.Chapters_);
		}
		if (HardChapters_ == CommonFields.DefaultInts)
		{
			HardChapters_ = CommonFields.TempInts;
			HardChapters_.Add(p1.HardChapters_);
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
			HardChapters_.Add(p1.HardChapters_);
		}
		if (RealChapters_ == CommonFields.DefaultInts)
		{
			RealChapters_ = CommonFields.TempInts;
			RealChapters_.Add(p1.RealChapters_);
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
			RealChapters_.Add(p1.RealChapters_);
		}
		if (p1.LogoImage.Length != 0)
		{
			LogoImage = p1.LogoImage;
		}
		if (p1.LogoDarkImage.Length != 0)
		{
			LogoDarkImage = p1.LogoDarkImage;
		}
		if (p1.CutInVideoID != 0)
		{
			CutInVideoID = p1.CutInVideoID;
		}
		if (p1.MaskImage.Length != 0)
		{
			MaskImage = p1.MaskImage;
		}
		if (p1.JourneyIconPath.Length != 0)
		{
			JourneyIconPath = p1.JourneyIconPath;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				if (Chapters_ == CommonFields.DefaultInts)
				{
					Chapters_ = CommonFields.TempInts;
					Chapters_.AddEntriesFrom(p1, _repeated_Chapters_codec);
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
					Chapters_.AddEntriesFrom(p1, _repeated_Chapters_codec);
				}
				break;
			case 32u:
			case 34u:
				if (HardChapters_ == CommonFields.DefaultInts)
				{
					HardChapters_ = CommonFields.TempInts;
					HardChapters_.AddEntriesFrom(p1, _repeated_HardChapters_codec);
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
					HardChapters_.AddEntriesFrom(p1, _repeated_HardChapters_codec);
				}
				break;
			case 40u:
			case 42u:
				if (RealChapters_ == CommonFields.DefaultInts)
				{
					RealChapters_ = CommonFields.TempInts;
					RealChapters_.AddEntriesFrom(p1, _repeated_RealChapters_codec);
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
					RealChapters_.AddEntriesFrom(p1, _repeated_RealChapters_codec);
				}
				break;
			case 50u:
				LogoImage = string.Intern(p1.ReadString());
				break;
			case 58u:
				LogoDarkImage = string.Intern(p1.ReadString());
				break;
			case 64u:
				CutInVideoID = p1.ReadInt32();
				break;
			case 74u:
				MaskImage = string.Intern(p1.ReadString());
				break;
			case 82u:
				JourneyIconPath = string.Intern(p1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

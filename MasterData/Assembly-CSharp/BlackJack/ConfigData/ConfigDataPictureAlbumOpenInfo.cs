using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPictureAlbumOpenInfo : IMessage<ConfigDataPictureAlbumOpenInfo>, IMessage, IEquatable<ConfigDataPictureAlbumOpenInfo>, IDeepCloneable<ConfigDataPictureAlbumOpenInfo>
{
	private static readonly MessageParser<ConfigDataPictureAlbumOpenInfo> _parser = new MessageParser<ConfigDataPictureAlbumOpenInfo>(() => new ConfigDataPictureAlbumOpenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ImageFieldNumber = 3;

	private string Image_ = "";

	public const int ResourcePathFieldNumber = 4;

	private string ResourcePath_ = "";

	public const int OperationalActivityFieldNumber = 5;

	private static readonly FieldCodec<OperationalActivityInfo> _repeated_OperationalActivity_codec = FieldCodec.ForMessage(42u, OperationalActivityInfo.Parser);

	private RepeatedField<OperationalActivityInfo> OperationalActivity_ = CommonFields.DefaultOperationalActivityInfos;

	public const int OpenConditionFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int ShareMailFieldNumber = 7;

	private int ShareMail_;

	public const int SortIDFieldNumber = 8;

	private int SortID_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int DesStrKeyFieldNumber = 10;

	private string DesStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPictureAlbumOpenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPictureAlbumOpenInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ResourcePath
	{
		get
		{
			return ResourcePath_;
		}
		set
		{
			ResourcePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<OperationalActivityInfo> OperationalActivity => OperationalActivity_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public int ShareMail
	{
		get
		{
			return ShareMail_;
		}
		set
		{
			ShareMail_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortID
	{
		get
		{
			return SortID_;
		}
		set
		{
			SortID_ = value;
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DesStrKey
	{
		get
		{
			return DesStrKey_;
		}
		set
		{
			DesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Des => ConfigDataUtils._0024MGb(DesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataPictureAlbumOpenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPictureAlbumOpenInfo(ConfigDataPictureAlbumOpenInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Image_ = _1.Image_;
		ResourcePath_ = _1.ResourcePath_;
		OperationalActivity_ = _1.OperationalActivity_.Clone();
		OpenCondition_ = _1.OpenCondition_.Clone();
		ShareMail_ = _1.ShareMail_;
		SortID_ = _1.SortID_;
		NameStrKey_ = _1.NameStrKey_;
		DesStrKey_ = _1.DesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPictureAlbumOpenInfo Clone()
	{
		return new ConfigDataPictureAlbumOpenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPictureAlbumOpenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPictureAlbumOpenInfo _1)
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
		if (Image != _1.Image)
		{
			return false;
		}
		if (ResourcePath != _1.ResourcePath)
		{
			return false;
		}
		if (!OperationalActivity_.Equals(_1.OperationalActivity_))
		{
			return false;
		}
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (ShareMail != _1.ShareMail)
		{
			return false;
		}
		if (SortID != _1.SortID)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DesStrKey != _1.DesStrKey)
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
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (ResourcePath.Length != 0)
		{
			num ^= ResourcePath.GetHashCode();
		}
		num ^= OperationalActivity_.GetHashCode();
		num ^= OpenCondition_.GetHashCode();
		if (ShareMail != 0)
		{
			num ^= ShareMail.GetHashCode();
		}
		if (SortID != 0)
		{
			num ^= SortID.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DesStrKey.Length != 0)
		{
			num ^= DesStrKey.GetHashCode();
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
		if (Image.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Image);
		}
		if (ResourcePath.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(ResourcePath);
		}
		OperationalActivity_.WriteTo(_1, _repeated_OperationalActivity_codec);
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		if (ShareMail != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(ShareMail);
		}
		if (SortID != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(SortID);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (DesStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DesStrKey);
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
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (ResourcePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourcePath);
		}
		num += OperationalActivity_.CalculateSize(_repeated_OperationalActivity_codec);
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		if (ShareMail != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShareMail);
		}
		if (SortID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortID);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DesStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPictureAlbumOpenInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.ResourcePath.Length != 0)
		{
			ResourcePath = _1.ResourcePath;
		}
		if (OperationalActivity_ == CommonFields.DefaultOperationalActivityInfos)
		{
			OperationalActivity_ = CommonFields.TempOperationalActivityInfos;
			OperationalActivity_.Add(_1.OperationalActivity_);
			if (OperationalActivity_.Count != 0)
			{
				CommonFields.TempOperationalActivityInfos = new RepeatedField<OperationalActivityInfo>();
			}
			else
			{
				OperationalActivity_ = CommonFields.DefaultOperationalActivityInfos;
			}
		}
		else
		{
			OperationalActivity_.Add(_1.OperationalActivity_);
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (_1.ShareMail != 0)
		{
			ShareMail = _1.ShareMail;
		}
		if (_1.SortID != 0)
		{
			SortID = _1.SortID;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DesStrKey.Length != 0)
		{
			DesStrKey = _1.DesStrKey;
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
			case 26u:
				Image = string.Intern(_1.ReadString());
				break;
			case 34u:
				ResourcePath = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (OperationalActivity_ == CommonFields.DefaultOperationalActivityInfos)
				{
					OperationalActivity_ = CommonFields.TempOperationalActivityInfos;
					OperationalActivity_.AddEntriesFrom(_1, _repeated_OperationalActivity_codec);
					if (OperationalActivity_.Count != 0)
					{
						CommonFields.TempOperationalActivityInfos = new RepeatedField<OperationalActivityInfo>();
					}
					else
					{
						OperationalActivity_ = CommonFields.DefaultOperationalActivityInfos;
					}
				}
				else
				{
					OperationalActivity_.AddEntriesFrom(_1, _repeated_OperationalActivity_codec);
				}
				break;
			case 50u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 56u:
				ShareMail = _1.ReadInt32();
				break;
			case 64u:
				SortID = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				DesStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

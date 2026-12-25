using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelEventPoolWeightFixInfo : IMessage<ConfigDataHomeTravelEventPoolWeightFixInfo>, IMessage, IEquatable<ConfigDataHomeTravelEventPoolWeightFixInfo>, IDeepCloneable<ConfigDataHomeTravelEventPoolWeightFixInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelEventPoolWeightFixInfo> _parser = new MessageParser<ConfigDataHomeTravelEventPoolWeightFixInfo>(() => new ConfigDataHomeTravelEventPoolWeightFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFixRatioFieldNumber = 3;

	private int LevelFixRatio_;

	public const int TagFixInfosFieldNumber = 4;

	private static readonly FieldCodec<HomeTravelCharacterTagFixInfo> _repeated_TagFixInfos_codec = FieldCodec.ForMessage(34u, HomeTravelCharacterTagFixInfo.Parser);

	private RepeatedField<HomeTravelCharacterTagFixInfo> TagFixInfos_ = CommonFields.DefaultHomeTravelCharacterTagFixInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelEventPoolWeightFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelEventPoolWeightFixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LevelFixRatio
	{
		get
		{
			return LevelFixRatio_;
		}
		set
		{
			LevelFixRatio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<HomeTravelCharacterTagFixInfo> TagFixInfos => TagFixInfos_;

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolWeightFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolWeightFixInfo(ConfigDataHomeTravelEventPoolWeightFixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LevelFixRatio_ = p1.LevelFixRatio_;
		TagFixInfos_ = p1.TagFixInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolWeightFixInfo Clone()
	{
		return new ConfigDataHomeTravelEventPoolWeightFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelEventPoolWeightFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventPoolWeightFixInfo p1)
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
		if (LevelFixRatio != p1.LevelFixRatio)
		{
			return false;
		}
		if (!TagFixInfos_.Equals(p1.TagFixInfos_))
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
		if (LevelFixRatio != 0)
		{
			num ^= LevelFixRatio.GetHashCode();
		}
		num ^= TagFixInfos_.GetHashCode();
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
		if (LevelFixRatio != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelFixRatio);
		}
		TagFixInfos_.WriteTo(p1, _repeated_TagFixInfos_codec);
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
		if (LevelFixRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelFixRatio);
		}
		num += TagFixInfos_.CalculateSize(_repeated_TagFixInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelEventPoolWeightFixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LevelFixRatio != 0)
		{
			LevelFixRatio = p1.LevelFixRatio;
		}
		if (TagFixInfos_ == CommonFields.DefaultHomeTravelCharacterTagFixInfos)
		{
			TagFixInfos_ = CommonFields.TempHomeTravelCharacterTagFixInfos;
			TagFixInfos_.Add(p1.TagFixInfos_);
			if (TagFixInfos_.Count != 0)
			{
				CommonFields.TempHomeTravelCharacterTagFixInfos = new RepeatedField<HomeTravelCharacterTagFixInfo>();
			}
			else
			{
				TagFixInfos_ = CommonFields.DefaultHomeTravelCharacterTagFixInfos;
			}
		}
		else
		{
			TagFixInfos_.Add(p1.TagFixInfos_);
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
				LevelFixRatio = p1.ReadInt32();
				break;
			case 34u:
				if (TagFixInfos_ == CommonFields.DefaultHomeTravelCharacterTagFixInfos)
				{
					TagFixInfos_ = CommonFields.TempHomeTravelCharacterTagFixInfos;
					TagFixInfos_.AddEntriesFrom(p1, _repeated_TagFixInfos_codec);
					if (TagFixInfos_.Count != 0)
					{
						CommonFields.TempHomeTravelCharacterTagFixInfos = new RepeatedField<HomeTravelCharacterTagFixInfo>();
					}
					else
					{
						TagFixInfos_ = CommonFields.DefaultHomeTravelCharacterTagFixInfos;
					}
				}
				else
				{
					TagFixInfos_.AddEntriesFrom(p1, _repeated_TagFixInfos_codec);
				}
				break;
			}
		}
	}
}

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
	public ConfigDataHomeTravelEventPoolWeightFixInfo(ConfigDataHomeTravelEventPoolWeightFixInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LevelFixRatio_ = _1.LevelFixRatio_;
		TagFixInfos_ = _1.TagFixInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolWeightFixInfo Clone()
	{
		return new ConfigDataHomeTravelEventPoolWeightFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelEventPoolWeightFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventPoolWeightFixInfo _1)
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
		if (LevelFixRatio != _1.LevelFixRatio)
		{
			return false;
		}
		if (!TagFixInfos_.Equals(_1.TagFixInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (LevelFixRatio != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelFixRatio);
		}
		TagFixInfos_.WriteTo(_1, _repeated_TagFixInfos_codec);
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
	public void MergeFrom(ConfigDataHomeTravelEventPoolWeightFixInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LevelFixRatio != 0)
		{
			LevelFixRatio = _1.LevelFixRatio;
		}
		if (TagFixInfos_ == CommonFields.DefaultHomeTravelCharacterTagFixInfos)
		{
			TagFixInfos_ = CommonFields.TempHomeTravelCharacterTagFixInfos;
			TagFixInfos_.Add(_1.TagFixInfos_);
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
			TagFixInfos_.Add(_1.TagFixInfos_);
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
				LevelFixRatio = _1.ReadInt32();
				break;
			case 34u:
				if (TagFixInfos_ == CommonFields.DefaultHomeTravelCharacterTagFixInfos)
				{
					TagFixInfos_ = CommonFields.TempHomeTravelCharacterTagFixInfos;
					TagFixInfos_.AddEntriesFrom(_1, _repeated_TagFixInfos_codec);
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
					TagFixInfos_.AddEntriesFrom(_1, _repeated_TagFixInfos_codec);
				}
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivitySceneEntryInfo : IMessage<ConfigDataActivitySceneEntryInfo>, IMessage, IEquatable<ConfigDataActivitySceneEntryInfo>, IDeepCloneable<ConfigDataActivitySceneEntryInfo>
{
	private static readonly MessageParser<ConfigDataActivitySceneEntryInfo> _parser = new MessageParser<ConfigDataActivitySceneEntryInfo>(() => new ConfigDataActivitySceneEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PosInfosFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PosInfos_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PosInfos_ = CommonFields.DefaultInts;

	public const int FunTypeListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FunTypeList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FunTypeList_ = CommonFields.DefaultInts;

	public const int BGMusicFieldNumber = 5;

	private string BGMusic_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivitySceneEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivitySceneEntryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PosInfos => PosInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FunTypeList => FunTypeList_;

	[DebuggerNonUserCode]
	public string BGMusic
	{
		get
		{
			return BGMusic_;
		}
		set
		{
			BGMusic_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryInfo(ConfigDataActivitySceneEntryInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PosInfos_ = _1.PosInfos_.Clone();
		FunTypeList_ = _1.FunTypeList_.Clone();
		BGMusic_ = _1.BGMusic_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivitySceneEntryInfo Clone()
	{
		return new ConfigDataActivitySceneEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivitySceneEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivitySceneEntryInfo _1)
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
		if (!PosInfos_.Equals(_1.PosInfos_))
		{
			return false;
		}
		if (!FunTypeList_.Equals(_1.FunTypeList_))
		{
			return false;
		}
		if (BGMusic != _1.BGMusic)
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
		num ^= PosInfos_.GetHashCode();
		num ^= FunTypeList_.GetHashCode();
		if (BGMusic.Length != 0)
		{
			num ^= BGMusic.GetHashCode();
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
		PosInfos_.WriteTo(_1, _repeated_PosInfos_codec);
		FunTypeList_.WriteTo(_1, _repeated_FunTypeList_codec);
		if (BGMusic.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BGMusic);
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
		num += PosInfos_.CalculateSize(_repeated_PosInfos_codec);
		num += FunTypeList_.CalculateSize(_repeated_FunTypeList_codec);
		if (BGMusic.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BGMusic);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivitySceneEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (PosInfos_ == CommonFields.DefaultInts)
		{
			PosInfos_ = CommonFields.TempInts;
			PosInfos_.Add(_1.PosInfos_);
			if (PosInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PosInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PosInfos_.Add(_1.PosInfos_);
		}
		if (FunTypeList_ == CommonFields.DefaultInts)
		{
			FunTypeList_ = CommonFields.TempInts;
			FunTypeList_.Add(_1.FunTypeList_);
			if (FunTypeList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FunTypeList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FunTypeList_.Add(_1.FunTypeList_);
		}
		if (_1.BGMusic.Length != 0)
		{
			BGMusic = _1.BGMusic;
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
				if (PosInfos_ == CommonFields.DefaultInts)
				{
					PosInfos_ = CommonFields.TempInts;
					PosInfos_.AddEntriesFrom(_1, _repeated_PosInfos_codec);
					if (PosInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PosInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PosInfos_.AddEntriesFrom(_1, _repeated_PosInfos_codec);
				}
				break;
			case 32u:
			case 34u:
				if (FunTypeList_ == CommonFields.DefaultInts)
				{
					FunTypeList_ = CommonFields.TempInts;
					FunTypeList_.AddEntriesFrom(_1, _repeated_FunTypeList_codec);
					if (FunTypeList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FunTypeList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FunTypeList_.AddEntriesFrom(_1, _repeated_FunTypeList_codec);
				}
				break;
			case 42u:
				BGMusic = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

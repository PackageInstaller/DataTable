using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAchievementActivityExtInfo : IMessage<ConfigDataAchievementActivityExtInfo>, IMessage, IEquatable<ConfigDataAchievementActivityExtInfo>, IDeepCloneable<ConfigDataAchievementActivityExtInfo>
{
	private static readonly MessageParser<ConfigDataAchievementActivityExtInfo> _parser = new MessageParser<ConfigDataAchievementActivityExtInfo>(() => new ConfigDataAchievementActivityExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AchievementIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AchievementIds_ = CommonFields.DefaultInts;

	public const int ParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Params_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Params_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAchievementActivityExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAchievementActivityExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => Params_;

	[DebuggerNonUserCode]
	public ConfigDataAchievementActivityExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAchievementActivityExtInfo(ConfigDataAchievementActivityExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		Params_ = _1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAchievementActivityExtInfo Clone()
	{
		return new ConfigDataAchievementActivityExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAchievementActivityExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAchievementActivityExtInfo _1)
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
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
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
		num ^= AchievementIds_.GetHashCode();
		num ^= Params_.GetHashCode();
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
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		Params_.WriteTo(_1, _repeated_Params_codec);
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
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAchievementActivityExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (AchievementIds_ == CommonFields.DefaultInts)
		{
			AchievementIds_ = CommonFields.TempInts;
			AchievementIds_.Add(_1.AchievementIds_);
			if (AchievementIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AchievementIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AchievementIds_.Add(_1.AchievementIds_);
		}
		if (Params_ == CommonFields.DefaultInts)
		{
			Params_ = CommonFields.TempInts;
			Params_.Add(_1.Params_);
			if (Params_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Params_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Params_.Add(_1.Params_);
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
				if (AchievementIds_ == CommonFields.DefaultInts)
				{
					AchievementIds_ = CommonFields.TempInts;
					AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
					if (AchievementIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AchievementIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (Params_ == CommonFields.DefaultInts)
				{
					Params_ = CommonFields.TempInts;
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
					if (Params_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Params_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				}
				break;
			}
		}
	}
}

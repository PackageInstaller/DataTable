using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillExtInfo : IMessage<ConfigDataSkillExtInfo>, IMessage, IEquatable<ConfigDataSkillExtInfo>, IDeepCloneable<ConfigDataSkillExtInfo>
{
	private static readonly MessageParser<ConfigDataSkillExtInfo> _parser = new MessageParser<ConfigDataSkillExtInfo>(() => new ConfigDataSkillExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GridSelectParamFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_GridSelectParam_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> GridSelectParam_ = CommonFields.DefaultInts;

	public const int CastTargetFilterParamFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CastTargetFilterParam_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> CastTargetFilterParam_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> GridSelectParam => GridSelectParam_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CastTargetFilterParam => CastTargetFilterParam_;

	[DebuggerNonUserCode]
	public ConfigDataSkillExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillExtInfo(ConfigDataSkillExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GridSelectParam_ = _1.GridSelectParam_.Clone();
		CastTargetFilterParam_ = _1.CastTargetFilterParam_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillExtInfo Clone()
	{
		return new ConfigDataSkillExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillExtInfo _1)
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
		if (!GridSelectParam_.Equals(_1.GridSelectParam_))
		{
			return false;
		}
		if (!CastTargetFilterParam_.Equals(_1.CastTargetFilterParam_))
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
		num ^= GridSelectParam_.GetHashCode();
		num ^= CastTargetFilterParam_.GetHashCode();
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
		GridSelectParam_.WriteTo(_1, _repeated_GridSelectParam_codec);
		CastTargetFilterParam_.WriteTo(_1, _repeated_CastTargetFilterParam_codec);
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
		num += GridSelectParam_.CalculateSize(_repeated_GridSelectParam_codec);
		num += CastTargetFilterParam_.CalculateSize(_repeated_CastTargetFilterParam_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (GridSelectParam_ == CommonFields.DefaultInts)
		{
			GridSelectParam_ = CommonFields.TempInts;
			GridSelectParam_.Add(_1.GridSelectParam_);
			if (GridSelectParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GridSelectParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GridSelectParam_.Add(_1.GridSelectParam_);
		}
		if (CastTargetFilterParam_ == CommonFields.DefaultInts)
		{
			CastTargetFilterParam_ = CommonFields.TempInts;
			CastTargetFilterParam_.Add(_1.CastTargetFilterParam_);
			if (CastTargetFilterParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CastTargetFilterParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CastTargetFilterParam_.Add(_1.CastTargetFilterParam_);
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
				if (GridSelectParam_ == CommonFields.DefaultInts)
				{
					GridSelectParam_ = CommonFields.TempInts;
					GridSelectParam_.AddEntriesFrom(_1, _repeated_GridSelectParam_codec);
					if (GridSelectParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GridSelectParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GridSelectParam_.AddEntriesFrom(_1, _repeated_GridSelectParam_codec);
				}
				break;
			case 32u:
			case 34u:
				if (CastTargetFilterParam_ == CommonFields.DefaultInts)
				{
					CastTargetFilterParam_ = CommonFields.TempInts;
					CastTargetFilterParam_.AddEntriesFrom(_1, _repeated_CastTargetFilterParam_codec);
					if (CastTargetFilterParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CastTargetFilterParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CastTargetFilterParam_.AddEntriesFrom(_1, _repeated_CastTargetFilterParam_codec);
				}
				break;
			}
		}
	}
}

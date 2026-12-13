using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeCollectActivityExtInfo : IMessage<ConfigDataCliqueChallengeCollectActivityExtInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeCollectActivityExtInfo>, IDeepCloneable<ConfigDataCliqueChallengeCollectActivityExtInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeCollectActivityExtInfo> _parser = new MessageParser<ConfigDataCliqueChallengeCollectActivityExtInfo>(() => new ConfigDataCliqueChallengeCollectActivityExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChallengeIdsFieldNumber = 3;

	private static readonly FieldCodec<CliqueChallengeCliqueType> _repeated_ChallengeIds_codec = FieldCodec.ForEnum(26u, (CliqueChallengeCliqueType result) => (int)result, (int result) => (CliqueChallengeCliqueType)result);

	private RepeatedField<CliqueChallengeCliqueType> ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;

	public const int IncCollectNumFieldNumber = 4;

	private int IncCollectNum_;

	public const int ShowCollectNumFieldNumber = 5;

	private int ShowCollectNum_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeCollectActivityExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeCollectActivityExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CliqueChallengeCliqueType> ChallengeIds => ChallengeIds_;

	[DebuggerNonUserCode]
	public int IncCollectNum
	{
		get
		{
			return IncCollectNum_;
		}
		set
		{
			IncCollectNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShowCollectNum
	{
		get
		{
			return ShowCollectNum_;
		}
		set
		{
			ShowCollectNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectActivityExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectActivityExtInfo(ConfigDataCliqueChallengeCollectActivityExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChallengeIds_ = _1.ChallengeIds_.Clone();
		IncCollectNum_ = _1.IncCollectNum_;
		ShowCollectNum_ = _1.ShowCollectNum_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectActivityExtInfo Clone()
	{
		return new ConfigDataCliqueChallengeCollectActivityExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeCollectActivityExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeCollectActivityExtInfo _1)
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
		if (!ChallengeIds_.Equals(_1.ChallengeIds_))
		{
			return false;
		}
		if (IncCollectNum != _1.IncCollectNum)
		{
			return false;
		}
		if (ShowCollectNum != _1.ShowCollectNum)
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
		num ^= ChallengeIds_.GetHashCode();
		if (IncCollectNum != 0)
		{
			num ^= IncCollectNum.GetHashCode();
		}
		if (ShowCollectNum != 0)
		{
			num ^= ShowCollectNum.GetHashCode();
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
		ChallengeIds_.WriteTo(_1, _repeated_ChallengeIds_codec);
		if (IncCollectNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(IncCollectNum);
		}
		if (ShowCollectNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ShowCollectNum);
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
		num += ChallengeIds_.CalculateSize(_repeated_ChallengeIds_codec);
		if (IncCollectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncCollectNum);
		}
		if (ShowCollectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowCollectNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeCollectActivityExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
		{
			ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
			ChallengeIds_.Add(_1.ChallengeIds_);
			if (ChallengeIds_.Count != 0)
			{
				CommonFields.TempCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();
			}
			else
			{
				ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;
			}
		}
		else
		{
			ChallengeIds_.Add(_1.ChallengeIds_);
		}
		if (_1.IncCollectNum != 0)
		{
			IncCollectNum = _1.IncCollectNum;
		}
		if (_1.ShowCollectNum != 0)
		{
			ShowCollectNum = _1.ShowCollectNum;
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
				if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
				{
					ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
					ChallengeIds_.AddEntriesFrom(_1, _repeated_ChallengeIds_codec);
					if (ChallengeIds_.Count != 0)
					{
						CommonFields.TempCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();
					}
					else
					{
						ChallengeIds_ = CommonFields.DefaultCliqueChallengeCliqueTypes;
					}
				}
				else
				{
					ChallengeIds_.AddEntriesFrom(_1, _repeated_ChallengeIds_codec);
				}
				break;
			case 32u:
				IncCollectNum = _1.ReadInt32();
				break;
			case 40u:
				ShowCollectNum = _1.ReadInt32();
				break;
			}
		}
	}
}

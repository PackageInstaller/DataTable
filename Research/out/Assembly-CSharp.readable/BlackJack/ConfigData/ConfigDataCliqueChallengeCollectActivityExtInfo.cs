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

	private static readonly FieldCodec<CliqueChallengeCliqueType> _repeated_ChallengeIds_codec = FieldCodec.ForEnum(26u, (CliqueChallengeCliqueType p1) => (int)p1, (int p1) => (CliqueChallengeCliqueType)p1);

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
	public ConfigDataCliqueChallengeCollectActivityExtInfo(ConfigDataCliqueChallengeCollectActivityExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChallengeIds_ = p1.ChallengeIds_.Clone();
		IncCollectNum_ = p1.IncCollectNum_;
		ShowCollectNum_ = p1.ShowCollectNum_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeCollectActivityExtInfo Clone()
	{
		return new ConfigDataCliqueChallengeCollectActivityExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueChallengeCollectActivityExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeCollectActivityExtInfo p1)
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
		if (!ChallengeIds_.Equals(p1.ChallengeIds_))
		{
			return false;
		}
		if (IncCollectNum != p1.IncCollectNum)
		{
			return false;
		}
		if (ShowCollectNum != p1.ShowCollectNum)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		ChallengeIds_.WriteTo(p1, _repeated_ChallengeIds_codec);
		if (IncCollectNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(IncCollectNum);
		}
		if (ShowCollectNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(ShowCollectNum);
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
	public void MergeFrom(ConfigDataCliqueChallengeCollectActivityExtInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
		{
			ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
			ChallengeIds_.Add(p1.ChallengeIds_);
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
			ChallengeIds_.Add(p1.ChallengeIds_);
		}
		if (p1.IncCollectNum != 0)
		{
			IncCollectNum = p1.IncCollectNum;
		}
		if (p1.ShowCollectNum != 0)
		{
			ShowCollectNum = p1.ShowCollectNum;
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
				if (ChallengeIds_ == CommonFields.DefaultCliqueChallengeCliqueTypes)
				{
					ChallengeIds_ = CommonFields.TempCliqueChallengeCliqueTypes;
					ChallengeIds_.AddEntriesFrom(p1, _repeated_ChallengeIds_codec);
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
					ChallengeIds_.AddEntriesFrom(p1, _repeated_ChallengeIds_codec);
				}
				break;
			case 32u:
				IncCollectNum = p1.ReadInt32();
				break;
			case 40u:
				ShowCollectNum = p1.ReadInt32();
				break;
			}
		}
	}
}

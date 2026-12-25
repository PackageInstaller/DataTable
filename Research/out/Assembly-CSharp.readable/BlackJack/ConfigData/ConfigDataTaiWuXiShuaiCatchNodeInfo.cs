using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiCatchNodeInfo : IMessage<ConfigDataTaiWuXiShuaiCatchNodeInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiCatchNodeInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiCatchNodeInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiCatchNodeInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiCatchNodeInfo>(() => new ConfigDataTaiWuXiShuaiCatchNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CatchPointIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CatchPointIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CatchPointIds_ = CommonFields.DefaultInts;

	public const int MaxCatchCountFieldNumber = 4;

	private int MaxCatchCount_;

	public const int InitialCatchCountFieldNumber = 5;

	private int InitialCatchCount_;

	public const int RecoverIntervalOverrideSecFieldNumber = 6;

	private int RecoverIntervalOverrideSec_;

	public const int GridTotalFieldNumber = 7;

	private int GridTotal_;

	public const int PlayGridCountFieldNumber = 8;

	private int PlayGridCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiCatchNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiCatchNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CatchPointIds => CatchPointIds_;

	[DebuggerNonUserCode]
	public int MaxCatchCount
	{
		get
		{
			return MaxCatchCount_;
		}
		set
		{
			MaxCatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitialCatchCount
	{
		get
		{
			return InitialCatchCount_;
		}
		set
		{
			InitialCatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RecoverIntervalOverrideSec
	{
		get
		{
			return RecoverIntervalOverrideSec_;
		}
		set
		{
			RecoverIntervalOverrideSec_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridTotal
	{
		get
		{
			return GridTotal_;
		}
		set
		{
			GridTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayGridCount
	{
		get
		{
			return PlayGridCount_;
		}
		set
		{
			PlayGridCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchNodeInfo(ConfigDataTaiWuXiShuaiCatchNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CatchPointIds_ = p1.CatchPointIds_.Clone();
		MaxCatchCount_ = p1.MaxCatchCount_;
		InitialCatchCount_ = p1.InitialCatchCount_;
		RecoverIntervalOverrideSec_ = p1.RecoverIntervalOverrideSec_;
		GridTotal_ = p1.GridTotal_;
		PlayGridCount_ = p1.PlayGridCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchNodeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCatchNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiCatchNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCatchNodeInfo p1)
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
		if (!CatchPointIds_.Equals(p1.CatchPointIds_))
		{
			return false;
		}
		if (MaxCatchCount != p1.MaxCatchCount)
		{
			return false;
		}
		if (InitialCatchCount != p1.InitialCatchCount)
		{
			return false;
		}
		if (RecoverIntervalOverrideSec != p1.RecoverIntervalOverrideSec)
		{
			return false;
		}
		if (GridTotal != p1.GridTotal)
		{
			return false;
		}
		if (PlayGridCount != p1.PlayGridCount)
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
		num ^= CatchPointIds_.GetHashCode();
		if (MaxCatchCount != 0)
		{
			num ^= MaxCatchCount.GetHashCode();
		}
		if (InitialCatchCount != 0)
		{
			num ^= InitialCatchCount.GetHashCode();
		}
		if (RecoverIntervalOverrideSec != 0)
		{
			num ^= RecoverIntervalOverrideSec.GetHashCode();
		}
		if (GridTotal != 0)
		{
			num ^= GridTotal.GetHashCode();
		}
		if (PlayGridCount != 0)
		{
			num ^= PlayGridCount.GetHashCode();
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
		CatchPointIds_.WriteTo(p1, _repeated_CatchPointIds_codec);
		if (MaxCatchCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxCatchCount);
		}
		if (InitialCatchCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(InitialCatchCount);
		}
		if (RecoverIntervalOverrideSec != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RecoverIntervalOverrideSec);
		}
		if (GridTotal != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(GridTotal);
		}
		if (PlayGridCount != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(PlayGridCount);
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
		num += CatchPointIds_.CalculateSize(_repeated_CatchPointIds_codec);
		if (MaxCatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCatchCount);
		}
		if (InitialCatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitialCatchCount);
		}
		if (RecoverIntervalOverrideSec != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecoverIntervalOverrideSec);
		}
		if (GridTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridTotal);
		}
		if (PlayGridCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayGridCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiCatchNodeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CatchPointIds_ == CommonFields.DefaultInts)
		{
			CatchPointIds_ = CommonFields.TempInts;
			CatchPointIds_.Add(p1.CatchPointIds_);
			if (CatchPointIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CatchPointIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CatchPointIds_.Add(p1.CatchPointIds_);
		}
		if (p1.MaxCatchCount != 0)
		{
			MaxCatchCount = p1.MaxCatchCount;
		}
		if (p1.InitialCatchCount != 0)
		{
			InitialCatchCount = p1.InitialCatchCount;
		}
		if (p1.RecoverIntervalOverrideSec != 0)
		{
			RecoverIntervalOverrideSec = p1.RecoverIntervalOverrideSec;
		}
		if (p1.GridTotal != 0)
		{
			GridTotal = p1.GridTotal;
		}
		if (p1.PlayGridCount != 0)
		{
			PlayGridCount = p1.PlayGridCount;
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
				if (CatchPointIds_ == CommonFields.DefaultInts)
				{
					CatchPointIds_ = CommonFields.TempInts;
					CatchPointIds_.AddEntriesFrom(p1, _repeated_CatchPointIds_codec);
					if (CatchPointIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CatchPointIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CatchPointIds_.AddEntriesFrom(p1, _repeated_CatchPointIds_codec);
				}
				break;
			case 32u:
				MaxCatchCount = p1.ReadInt32();
				break;
			case 40u:
				InitialCatchCount = p1.ReadInt32();
				break;
			case 48u:
				RecoverIntervalOverrideSec = p1.ReadInt32();
				break;
			case 56u:
				GridTotal = p1.ReadInt32();
				break;
			case 64u:
				PlayGridCount = p1.ReadInt32();
				break;
			}
		}
	}
}

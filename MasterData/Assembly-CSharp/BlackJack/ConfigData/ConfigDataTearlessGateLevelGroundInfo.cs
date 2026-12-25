using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateLevelGroundInfo : IMessage<ConfigDataTearlessGateLevelGroundInfo>, IMessage, IEquatable<ConfigDataTearlessGateLevelGroundInfo>, IDeepCloneable<ConfigDataTearlessGateLevelGroundInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateLevelGroundInfo> _parser = new MessageParser<ConfigDataTearlessGateLevelGroundInfo>(() => new ConfigDataTearlessGateLevelGroundInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RowCountFieldNumber = 3;

	private int RowCount_;

	public const int ColumnCountFieldNumber = 4;

	private int ColumnCount_;

	public const int LockedGridsFieldNumber = 5;

	private static readonly FieldCodec<LockedGridInfo> _repeated_LockedGrids_codec = FieldCodec.ForMessage(42u, LockedGridInfo.Parser);

	private RepeatedField<LockedGridInfo> LockedGrids_ = CommonFields.DefaultLockedGridInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateLevelGroundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateLevelGroundInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RowCount
	{
		get
		{
			return RowCount_;
		}
		set
		{
			RowCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ColumnCount
	{
		get
		{
			return ColumnCount_;
		}
		set
		{
			ColumnCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<LockedGridInfo> LockedGrids => LockedGrids_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGroundInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGroundInfo(ConfigDataTearlessGateLevelGroundInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RowCount_ = p1.RowCount_;
		ColumnCount_ = p1.ColumnCount_;
		LockedGrids_ = p1.LockedGrids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGroundInfo Clone()
	{
		return new ConfigDataTearlessGateLevelGroundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateLevelGroundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateLevelGroundInfo p1)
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
		if (RowCount != p1.RowCount)
		{
			return false;
		}
		if (ColumnCount != p1.ColumnCount)
		{
			return false;
		}
		if (!LockedGrids_.Equals(p1.LockedGrids_))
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
		if (RowCount != 0)
		{
			num ^= RowCount.GetHashCode();
		}
		if (ColumnCount != 0)
		{
			num ^= ColumnCount.GetHashCode();
		}
		num ^= LockedGrids_.GetHashCode();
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
		if (RowCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RowCount);
		}
		if (ColumnCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ColumnCount);
		}
		LockedGrids_.WriteTo(p1, _repeated_LockedGrids_codec);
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
		if (RowCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RowCount);
		}
		if (ColumnCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ColumnCount);
		}
		num += LockedGrids_.CalculateSize(_repeated_LockedGrids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateLevelGroundInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.RowCount != 0)
		{
			RowCount = p1.RowCount;
		}
		if (p1.ColumnCount != 0)
		{
			ColumnCount = p1.ColumnCount;
		}
		if (LockedGrids_ == CommonFields.DefaultLockedGridInfos)
		{
			LockedGrids_ = CommonFields.TempLockedGridInfos;
			LockedGrids_.Add(p1.LockedGrids_);
			if (LockedGrids_.Count != 0)
			{
				CommonFields.TempLockedGridInfos = new RepeatedField<LockedGridInfo>();
			}
			else
			{
				LockedGrids_ = CommonFields.DefaultLockedGridInfos;
			}
		}
		else
		{
			LockedGrids_.Add(p1.LockedGrids_);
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
				RowCount = p1.ReadInt32();
				break;
			case 32u:
				ColumnCount = p1.ReadInt32();
				break;
			case 42u:
				if (LockedGrids_ == CommonFields.DefaultLockedGridInfos)
				{
					LockedGrids_ = CommonFields.TempLockedGridInfos;
					LockedGrids_.AddEntriesFrom(p1, _repeated_LockedGrids_codec);
					if (LockedGrids_.Count != 0)
					{
						CommonFields.TempLockedGridInfos = new RepeatedField<LockedGridInfo>();
					}
					else
					{
						LockedGrids_ = CommonFields.DefaultLockedGridInfos;
					}
				}
				else
				{
					LockedGrids_.AddEntriesFrom(p1, _repeated_LockedGrids_codec);
				}
				break;
			}
		}
	}
}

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
	public ConfigDataTearlessGateLevelGroundInfo(ConfigDataTearlessGateLevelGroundInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RowCount_ = _1.RowCount_;
		ColumnCount_ = _1.ColumnCount_;
		LockedGrids_ = _1.LockedGrids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateLevelGroundInfo Clone()
	{
		return new ConfigDataTearlessGateLevelGroundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateLevelGroundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateLevelGroundInfo _1)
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
		if (RowCount != _1.RowCount)
		{
			return false;
		}
		if (ColumnCount != _1.ColumnCount)
		{
			return false;
		}
		if (!LockedGrids_.Equals(_1.LockedGrids_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (RowCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RowCount);
		}
		if (ColumnCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ColumnCount);
		}
		LockedGrids_.WriteTo(_1, _repeated_LockedGrids_codec);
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
	public void MergeFrom(ConfigDataTearlessGateLevelGroundInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RowCount != 0)
		{
			RowCount = _1.RowCount;
		}
		if (_1.ColumnCount != 0)
		{
			ColumnCount = _1.ColumnCount;
		}
		if (LockedGrids_ == CommonFields.DefaultLockedGridInfos)
		{
			LockedGrids_ = CommonFields.TempLockedGridInfos;
			LockedGrids_.Add(_1.LockedGrids_);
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
			LockedGrids_.Add(_1.LockedGrids_);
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
				RowCount = _1.ReadInt32();
				break;
			case 32u:
				ColumnCount = _1.ReadInt32();
				break;
			case 42u:
				if (LockedGrids_ == CommonFields.DefaultLockedGridInfos)
				{
					LockedGrids_ = CommonFields.TempLockedGridInfos;
					LockedGrids_.AddEntriesFrom(_1, _repeated_LockedGrids_codec);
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
					LockedGrids_.AddEntriesFrom(_1, _repeated_LockedGrids_codec);
				}
				break;
			}
		}
	}
}

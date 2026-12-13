using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleMapZoneInfo : IMessage<ConfigDataBattleMapZoneInfo>, IMessage, IEquatable<ConfigDataBattleMapZoneInfo>, IDeepCloneable<ConfigDataBattleMapZoneInfo>
{
	private static readonly MessageParser<ConfigDataBattleMapZoneInfo> _parser = new MessageParser<ConfigDataBattleMapZoneInfo>(() => new ConfigDataBattleMapZoneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LocationsFieldNumber = 3;

	private static readonly FieldCodec<GridPosition> _repeated_Locations_codec = FieldCodec.ForMessage(26u, GridPosition.Parser);

	private RepeatedField<GridPosition> Locations_ = CommonFields.DefaultGridPositions;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleMapZoneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleMapZoneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<GridPosition> Locations => Locations_;

	[DebuggerNonUserCode]
	public ConfigDataBattleMapZoneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapZoneInfo(ConfigDataBattleMapZoneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Locations_ = _1.Locations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapZoneInfo Clone()
	{
		return new ConfigDataBattleMapZoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleMapZoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapZoneInfo _1)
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
		if (!Locations_.Equals(_1.Locations_))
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
		num ^= Locations_.GetHashCode();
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
		Locations_.WriteTo(_1, _repeated_Locations_codec);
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
		num += Locations_.CalculateSize(_repeated_Locations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleMapZoneInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Locations_ == CommonFields.DefaultGridPositions)
		{
			Locations_ = CommonFields.TempGridPositions;
			Locations_.Add(_1.Locations_);
			if (Locations_.Count != 0)
			{
				CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
			}
			else
			{
				Locations_ = CommonFields.DefaultGridPositions;
			}
		}
		else
		{
			Locations_.Add(_1.Locations_);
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
			case 26u:
				if (Locations_ == CommonFields.DefaultGridPositions)
				{
					Locations_ = CommonFields.TempGridPositions;
					Locations_.AddEntriesFrom(_1, _repeated_Locations_codec);
					if (Locations_.Count != 0)
					{
						CommonFields.TempGridPositions = new RepeatedField<GridPosition>();
					}
					else
					{
						Locations_ = CommonFields.DefaultGridPositions;
					}
				}
				else
				{
					Locations_.AddEntriesFrom(_1, _repeated_Locations_codec);
				}
				break;
			}
		}
	}
}

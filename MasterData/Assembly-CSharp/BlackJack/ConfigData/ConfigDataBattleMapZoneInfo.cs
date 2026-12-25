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
	public ConfigDataBattleMapZoneInfo(ConfigDataBattleMapZoneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Locations_ = p1.Locations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapZoneInfo Clone()
	{
		return new ConfigDataBattleMapZoneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleMapZoneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapZoneInfo p1)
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
		if (!Locations_.Equals(p1.Locations_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Locations_.WriteTo(p1, _repeated_Locations_codec);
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
		num += Locations_.CalculateSize(_repeated_Locations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleMapZoneInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Locations_ == CommonFields.DefaultGridPositions)
		{
			Locations_ = CommonFields.TempGridPositions;
			Locations_.Add(p1.Locations_);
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
			Locations_.Add(p1.Locations_);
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
			case 26u:
				if (Locations_ == CommonFields.DefaultGridPositions)
				{
					Locations_ = CommonFields.TempGridPositions;
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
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
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
				}
				break;
			}
		}
	}
}

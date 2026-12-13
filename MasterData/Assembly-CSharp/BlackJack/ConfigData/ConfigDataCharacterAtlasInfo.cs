using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterAtlasInfo : IMessage<ConfigDataCharacterAtlasInfo>, IMessage, IEquatable<ConfigDataCharacterAtlasInfo>, IDeepCloneable<ConfigDataCharacterAtlasInfo>
{
	private static readonly MessageParser<ConfigDataCharacterAtlasInfo> _parser = new MessageParser<ConfigDataCharacterAtlasInfo>(() => new ConfigDataCharacterAtlasInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AtlasPriorityFieldNumber = 3;

	private int AtlasPriority_;

	public const int LocationsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Locations_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> Locations_ = CommonFields.DefaultInts;

	public const int OriginFieldNumber = 5;

	private int Origin_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterAtlasInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterAtlasInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int AtlasPriority
	{
		get
		{
			return AtlasPriority_;
		}
		set
		{
			AtlasPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Locations => Locations_;

	[DebuggerNonUserCode]
	public int Origin
	{
		get
		{
			return Origin_;
		}
		set
		{
			Origin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAtlasInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAtlasInfo(ConfigDataCharacterAtlasInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		AtlasPriority_ = _1.AtlasPriority_;
		Locations_ = _1.Locations_.Clone();
		Origin_ = _1.Origin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAtlasInfo Clone()
	{
		return new ConfigDataCharacterAtlasInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharacterAtlasInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterAtlasInfo _1)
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
		if (AtlasPriority != _1.AtlasPriority)
		{
			return false;
		}
		if (!Locations_.Equals(_1.Locations_))
		{
			return false;
		}
		if (Origin != _1.Origin)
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
		if (AtlasPriority != 0)
		{
			num ^= AtlasPriority.GetHashCode();
		}
		num ^= Locations_.GetHashCode();
		if (Origin != 0)
		{
			num ^= Origin.GetHashCode();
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
		if (AtlasPriority != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AtlasPriority);
		}
		Locations_.WriteTo(_1, _repeated_Locations_codec);
		if (Origin != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Origin);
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
		if (AtlasPriority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AtlasPriority);
		}
		num += Locations_.CalculateSize(_repeated_Locations_codec);
		if (Origin != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Origin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterAtlasInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.AtlasPriority != 0)
		{
			AtlasPriority = _1.AtlasPriority;
		}
		if (Locations_ == CommonFields.DefaultInts)
		{
			Locations_ = CommonFields.TempInts;
			Locations_.Add(_1.Locations_);
			if (Locations_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Locations_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Locations_.Add(_1.Locations_);
		}
		if (_1.Origin != 0)
		{
			Origin = _1.Origin;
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
				AtlasPriority = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Locations_ == CommonFields.DefaultInts)
				{
					Locations_ = CommonFields.TempInts;
					Locations_.AddEntriesFrom(_1, _repeated_Locations_codec);
					if (Locations_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Locations_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Locations_.AddEntriesFrom(_1, _repeated_Locations_codec);
				}
				break;
			case 40u:
				Origin = _1.ReadInt32();
				break;
			}
		}
	}
}

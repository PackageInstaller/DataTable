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
	public ConfigDataCharacterAtlasInfo(ConfigDataCharacterAtlasInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AtlasPriority_ = p1.AtlasPriority_;
		Locations_ = p1.Locations_.Clone();
		Origin_ = p1.Origin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterAtlasInfo Clone()
	{
		return new ConfigDataCharacterAtlasInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterAtlasInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterAtlasInfo p1)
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
		if (AtlasPriority != p1.AtlasPriority)
		{
			return false;
		}
		if (!Locations_.Equals(p1.Locations_))
		{
			return false;
		}
		if (Origin != p1.Origin)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (AtlasPriority != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AtlasPriority);
		}
		Locations_.WriteTo(p1, _repeated_Locations_codec);
		if (Origin != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Origin);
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
	public void MergeFrom(ConfigDataCharacterAtlasInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.AtlasPriority != 0)
		{
			AtlasPriority = p1.AtlasPriority;
		}
		if (Locations_ == CommonFields.DefaultInts)
		{
			Locations_ = CommonFields.TempInts;
			Locations_.Add(p1.Locations_);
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
			Locations_.Add(p1.Locations_);
		}
		if (p1.Origin != 0)
		{
			Origin = p1.Origin;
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
				AtlasPriority = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (Locations_ == CommonFields.DefaultInts)
				{
					Locations_ = CommonFields.TempInts;
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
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
					Locations_.AddEntriesFrom(p1, _repeated_Locations_codec);
				}
				break;
			case 40u:
				Origin = p1.ReadInt32();
				break;
			}
		}
	}
}

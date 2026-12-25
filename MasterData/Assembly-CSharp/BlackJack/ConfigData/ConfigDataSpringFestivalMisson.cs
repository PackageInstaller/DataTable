using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSpringFestivalMisson : IMessage<ConfigDataSpringFestivalMisson>, IMessage, IEquatable<ConfigDataSpringFestivalMisson>, IDeepCloneable<ConfigDataSpringFestivalMisson>
{
	private static readonly MessageParser<ConfigDataSpringFestivalMisson> _parser = new MessageParser<ConfigDataSpringFestivalMisson>(() => new ConfigDataSpringFestivalMisson());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ShowCharIdFieldNumber = 3;

	private int ShowCharId_;

	public const int MissionNoteStrKeyFieldNumber = 4;

	private string MissionNoteStrKey_ = "";

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	public const int TripodDesStrKeyFieldNumber = 6;

	private string TripodDesStrKey_ = "";

	public const int BatchDesStrKeyFieldNumber = 7;

	private string BatchDesStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSpringFestivalMisson> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSpringFestivalMissonReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ShowCharId
	{
		get
		{
			return ShowCharId_;
		}
		set
		{
			ShowCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string MissionNoteStrKey
	{
		get
		{
			return MissionNoteStrKey_;
		}
		set
		{
			MissionNoteStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string MissionNote => ConfigDataUtils._0024Shb(MissionNoteStrKey);

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string TripodDesStrKey
	{
		get
		{
			return TripodDesStrKey_;
		}
		set
		{
			TripodDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TripodDes => ConfigDataUtils._0024Shb(TripodDesStrKey);

	[DebuggerNonUserCode]
	public string BatchDesStrKey
	{
		get
		{
			return BatchDesStrKey_;
		}
		set
		{
			BatchDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BatchDes => ConfigDataUtils._0024Shb(BatchDesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMisson()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMisson(ConfigDataSpringFestivalMisson p1)
		: this()
	{
		ID_ = p1.ID_;
		ShowCharId_ = p1.ShowCharId_;
		MissionNoteStrKey_ = p1.MissionNoteStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		TripodDesStrKey_ = p1.TripodDesStrKey_;
		BatchDesStrKey_ = p1.BatchDesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSpringFestivalMisson Clone()
	{
		return new ConfigDataSpringFestivalMisson(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSpringFestivalMisson);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSpringFestivalMisson p1)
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
		if (ShowCharId != p1.ShowCharId)
		{
			return false;
		}
		if (MissionNoteStrKey != p1.MissionNoteStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (TripodDesStrKey != p1.TripodDesStrKey)
		{
			return false;
		}
		if (BatchDesStrKey != p1.BatchDesStrKey)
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
		if (ShowCharId != 0)
		{
			num ^= ShowCharId.GetHashCode();
		}
		if (MissionNoteStrKey.Length != 0)
		{
			num ^= MissionNoteStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (TripodDesStrKey.Length != 0)
		{
			num ^= TripodDesStrKey.GetHashCode();
		}
		if (BatchDesStrKey.Length != 0)
		{
			num ^= BatchDesStrKey.GetHashCode();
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
		if (ShowCharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ShowCharId);
		}
		if (MissionNoteStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(MissionNoteStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(DescStrKey);
		}
		if (TripodDesStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(TripodDesStrKey);
		}
		if (BatchDesStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(BatchDesStrKey);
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
		if (ShowCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowCharId);
		}
		if (MissionNoteStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MissionNoteStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (TripodDesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TripodDesStrKey);
		}
		if (BatchDesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BatchDesStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSpringFestivalMisson p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ShowCharId != 0)
			{
				ShowCharId = p1.ShowCharId;
			}
			if (p1.MissionNoteStrKey.Length != 0)
			{
				MissionNoteStrKey = p1.MissionNoteStrKey;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
			}
			if (p1.TripodDesStrKey.Length != 0)
			{
				TripodDesStrKey = p1.TripodDesStrKey;
			}
			if (p1.BatchDesStrKey.Length != 0)
			{
				BatchDesStrKey = p1.BatchDesStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				ShowCharId = p1.ReadInt32();
				break;
			case 34u:
				MissionNoteStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				TripodDesStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				BatchDesStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

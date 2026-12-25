using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFestiveHotSpringCharId : IMessage<ConfigDataFestiveHotSpringCharId>, IMessage, IEquatable<ConfigDataFestiveHotSpringCharId>, IDeepCloneable<ConfigDataFestiveHotSpringCharId>
{
	private static readonly MessageParser<ConfigDataFestiveHotSpringCharId> _parser = new MessageParser<ConfigDataFestiveHotSpringCharId>(() => new ConfigDataFestiveHotSpringCharId());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int DialgoueFieldNumber = 4;

	private int Dialgoue_;

	public const int SpAniFieldNumber = 5;

	private int SpAni_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFestiveHotSpringCharId> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFestiveHotSpringCharIdReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Dialgoue
	{
		get
		{
			return Dialgoue_;
		}
		set
		{
			Dialgoue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpAni
	{
		get
		{
			return SpAni_;
		}
		set
		{
			SpAni_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharId()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharId(ConfigDataFestiveHotSpringCharId p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		Dialgoue_ = p1.Dialgoue_;
		SpAni_ = p1.SpAni_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharId Clone()
	{
		return new ConfigDataFestiveHotSpringCharId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFestiveHotSpringCharId);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringCharId p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Dialgoue != p1.Dialgoue)
		{
			return false;
		}
		if (SpAni != p1.SpAni)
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Dialgoue != 0)
		{
			num ^= Dialgoue.GetHashCode();
		}
		if (SpAni != 0)
		{
			num ^= SpAni.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (Dialgoue != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Dialgoue);
		}
		if (SpAni != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SpAni);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Dialgoue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dialgoue);
		}
		if (SpAni != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpAni);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFestiveHotSpringCharId p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Dialgoue != 0)
			{
				Dialgoue = p1.Dialgoue;
			}
			if (p1.SpAni != 0)
			{
				SpAni = p1.SpAni;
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				Dialgoue = p1.ReadInt32();
				break;
			case 40u:
				SpAni = p1.ReadInt32();
				break;
			}
		}
	}
}

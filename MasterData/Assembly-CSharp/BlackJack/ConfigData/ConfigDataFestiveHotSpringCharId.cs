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
	public ConfigDataFestiveHotSpringCharId(ConfigDataFestiveHotSpringCharId _1)
		: this()
	{
		ID_ = _1.ID_;
		CharId_ = _1.CharId_;
		Dialgoue_ = _1.Dialgoue_;
		SpAni_ = _1.SpAni_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFestiveHotSpringCharId Clone()
	{
		return new ConfigDataFestiveHotSpringCharId(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFestiveHotSpringCharId);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFestiveHotSpringCharId _1)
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
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (Dialgoue != _1.Dialgoue)
		{
			return false;
		}
		if (SpAni != _1.SpAni)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharId);
		}
		if (Dialgoue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Dialgoue);
		}
		if (SpAni != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SpAni);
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
	public void MergeFrom(ConfigDataFestiveHotSpringCharId _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Dialgoue != 0)
			{
				Dialgoue = _1.Dialgoue;
			}
			if (_1.SpAni != 0)
			{
				SpAni = _1.SpAni;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
				CharId = _1.ReadInt32();
				break;
			case 32u:
				Dialgoue = _1.ReadInt32();
				break;
			case 40u:
				SpAni = _1.ReadInt32();
				break;
			}
		}
	}
}

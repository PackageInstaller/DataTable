using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCrosswordMapNodeInfo : IMessage<ConfigDataCrosswordMapNodeInfo>, IMessage, IEquatable<ConfigDataCrosswordMapNodeInfo>, IDeepCloneable<ConfigDataCrosswordMapNodeInfo>
{
	private static readonly MessageParser<ConfigDataCrosswordMapNodeInfo> _parser = new MessageParser<ConfigDataCrosswordMapNodeInfo>(() => new ConfigDataCrosswordMapNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapIdFieldNumber = 3;

	private int MapId_;

	public const int PosXFieldNumber = 4;

	private int PosX_;

	public const int PosYFieldNumber = 5;

	private int PosY_;

	public const int WordIdFieldNumber = 6;

	private int WordId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCrosswordMapNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCrosswordMapNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapId
	{
		get
		{
			return MapId_;
		}
		set
		{
			MapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PosX
	{
		get
		{
			return PosX_;
		}
		set
		{
			PosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PosY
	{
		get
		{
			return PosY_;
		}
		set
		{
			PosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WordId
	{
		get
		{
			return WordId_;
		}
		set
		{
			WordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapNodeInfo(ConfigDataCrosswordMapNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapId_ = _1.MapId_;
		PosX_ = _1.PosX_;
		PosY_ = _1.PosY_;
		WordId_ = _1.WordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCrosswordMapNodeInfo Clone()
	{
		return new ConfigDataCrosswordMapNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCrosswordMapNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCrosswordMapNodeInfo _1)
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
		if (MapId != _1.MapId)
		{
			return false;
		}
		if (PosX != _1.PosX)
		{
			return false;
		}
		if (PosY != _1.PosY)
		{
			return false;
		}
		if (WordId != _1.WordId)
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
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (PosX != 0)
		{
			num ^= PosX.GetHashCode();
		}
		if (PosY != 0)
		{
			num ^= PosY.GetHashCode();
		}
		if (WordId != 0)
		{
			num ^= WordId.GetHashCode();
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
		if (MapId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapId);
		}
		if (PosX != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PosX);
		}
		if (PosY != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PosY);
		}
		if (WordId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(WordId);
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
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (PosX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosX);
		}
		if (PosY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosY);
		}
		if (WordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCrosswordMapNodeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.MapId != 0)
			{
				MapId = _1.MapId;
			}
			if (_1.PosX != 0)
			{
				PosX = _1.PosX;
			}
			if (_1.PosY != 0)
			{
				PosY = _1.PosY;
			}
			if (_1.WordId != 0)
			{
				WordId = _1.WordId;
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
				MapId = _1.ReadInt32();
				break;
			case 32u:
				PosX = _1.ReadInt32();
				break;
			case 40u:
				PosY = _1.ReadInt32();
				break;
			case 48u:
				WordId = _1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleMapValidRange : IMessage<ConfigDataBattleMapValidRange>, IMessage, IEquatable<ConfigDataBattleMapValidRange>, IDeepCloneable<ConfigDataBattleMapValidRange>
{
	private static readonly MessageParser<ConfigDataBattleMapValidRange> _parser = new MessageParser<ConfigDataBattleMapValidRange>(() => new ConfigDataBattleMapValidRange());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BeginPosXFieldNumber = 3;

	private int BeginPosX_;

	public const int BeginPosYFieldNumber = 4;

	private int BeginPosY_;

	public const int EndPosXFieldNumber = 5;

	private int EndPosX_;

	public const int EndPosYFieldNumber = 6;

	private int EndPosY_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleMapValidRange> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleMapValidRangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BeginPosX
	{
		get
		{
			return BeginPosX_;
		}
		set
		{
			BeginPosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BeginPosY
	{
		get
		{
			return BeginPosY_;
		}
		set
		{
			BeginPosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndPosX
	{
		get
		{
			return EndPosX_;
		}
		set
		{
			EndPosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndPosY
	{
		get
		{
			return EndPosY_;
		}
		set
		{
			EndPosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapValidRange()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapValidRange(ConfigDataBattleMapValidRange _1)
		: this()
	{
		ID_ = _1.ID_;
		BeginPosX_ = _1.BeginPosX_;
		BeginPosY_ = _1.BeginPosY_;
		EndPosX_ = _1.EndPosX_;
		EndPosY_ = _1.EndPosY_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapValidRange Clone()
	{
		return new ConfigDataBattleMapValidRange(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleMapValidRange);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapValidRange _1)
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
		if (BeginPosX != _1.BeginPosX)
		{
			return false;
		}
		if (BeginPosY != _1.BeginPosY)
		{
			return false;
		}
		if (EndPosX != _1.EndPosX)
		{
			return false;
		}
		if (EndPosY != _1.EndPosY)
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
		if (BeginPosX != 0)
		{
			num ^= BeginPosX.GetHashCode();
		}
		if (BeginPosY != 0)
		{
			num ^= BeginPosY.GetHashCode();
		}
		if (EndPosX != 0)
		{
			num ^= EndPosX.GetHashCode();
		}
		if (EndPosY != 0)
		{
			num ^= EndPosY.GetHashCode();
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
		if (BeginPosX != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BeginPosX);
		}
		if (BeginPosY != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BeginPosY);
		}
		if (EndPosX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EndPosX);
		}
		if (EndPosY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EndPosY);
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
		if (BeginPosX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeginPosX);
		}
		if (BeginPosY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeginPosY);
		}
		if (EndPosX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndPosX);
		}
		if (EndPosY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndPosY);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleMapValidRange _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BeginPosX != 0)
			{
				BeginPosX = _1.BeginPosX;
			}
			if (_1.BeginPosY != 0)
			{
				BeginPosY = _1.BeginPosY;
			}
			if (_1.EndPosX != 0)
			{
				EndPosX = _1.EndPosX;
			}
			if (_1.EndPosY != 0)
			{
				EndPosY = _1.EndPosY;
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
				BeginPosX = _1.ReadInt32();
				break;
			case 32u:
				BeginPosY = _1.ReadInt32();
				break;
			case 40u:
				EndPosX = _1.ReadInt32();
				break;
			case 48u:
				EndPosY = _1.ReadInt32();
				break;
			}
		}
	}
}

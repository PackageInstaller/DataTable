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
	public ConfigDataBattleMapValidRange(ConfigDataBattleMapValidRange p1)
		: this()
	{
		ID_ = p1.ID_;
		BeginPosX_ = p1.BeginPosX_;
		BeginPosY_ = p1.BeginPosY_;
		EndPosX_ = p1.EndPosX_;
		EndPosY_ = p1.EndPosY_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapValidRange Clone()
	{
		return new ConfigDataBattleMapValidRange(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleMapValidRange);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapValidRange p1)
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
		if (BeginPosX != p1.BeginPosX)
		{
			return false;
		}
		if (BeginPosY != p1.BeginPosY)
		{
			return false;
		}
		if (EndPosX != p1.EndPosX)
		{
			return false;
		}
		if (EndPosY != p1.EndPosY)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BeginPosX != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BeginPosX);
		}
		if (BeginPosY != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BeginPosY);
		}
		if (EndPosX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EndPosX);
		}
		if (EndPosY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EndPosY);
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
	public void MergeFrom(ConfigDataBattleMapValidRange p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BeginPosX != 0)
			{
				BeginPosX = p1.BeginPosX;
			}
			if (p1.BeginPosY != 0)
			{
				BeginPosY = p1.BeginPosY;
			}
			if (p1.EndPosX != 0)
			{
				EndPosX = p1.EndPosX;
			}
			if (p1.EndPosY != 0)
			{
				EndPosY = p1.EndPosY;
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
				BeginPosX = p1.ReadInt32();
				break;
			case 32u:
				BeginPosY = p1.ReadInt32();
				break;
			case 40u:
				EndPosX = p1.ReadInt32();
				break;
			case 48u:
				EndPosY = p1.ReadInt32();
				break;
			}
		}
	}
}

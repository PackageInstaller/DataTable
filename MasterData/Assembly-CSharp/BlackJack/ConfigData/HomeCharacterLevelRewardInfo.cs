using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class HomeCharacterLevelRewardInfo : IMessage<HomeCharacterLevelRewardInfo>, IMessage, IEquatable<HomeCharacterLevelRewardInfo>, IDeepCloneable<HomeCharacterLevelRewardInfo>
{
	private static readonly MessageParser<HomeCharacterLevelRewardInfo> _parser = new MessageParser<HomeCharacterLevelRewardInfo>(() => new HomeCharacterLevelRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<HomeCharacterLevelRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(118);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public HomeCharacterLevelRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public HomeCharacterLevelRewardInfo(HomeCharacterLevelRewardInfo p1)
		: this()
	{
		Level_ = p1.Level_;
		DropId_ = p1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public HomeCharacterLevelRewardInfo Clone()
	{
		return new HomeCharacterLevelRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as HomeCharacterLevelRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(HomeCharacterLevelRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(DropId);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HomeCharacterLevelRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.DropId != 0)
			{
				DropId = p1.DropId;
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
			case 8u:
				Level = p1.ReadInt32();
				break;
			case 16u:
				DropId = p1.ReadInt32();
				break;
			}
		}
	}
}

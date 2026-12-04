using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserMatchModeInfo : IMessage<UserMatchModeInfo>, IMessage, IEquatable<UserMatchModeInfo>, IDeepCloneable<UserMatchModeInfo>
{
	private static readonly MessageParser<UserMatchModeInfo> _parser = new MessageParser<UserMatchModeInfo>(() => new UserMatchModeInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int level_;

	public const int TowerInfoFieldNumber = 2;

	private UserTowerMatchInfo towerInfo_;

	public const int InfinitePoiMatchInfoFieldNumber = 3;

	private UserInfinitePoiMatchInfo infinitePoiMatchInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<UserMatchModeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTowerMatchInfo TowerInfo
	{
		get
		{
			return towerInfo_;
		}
		set
		{
			towerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiMatchInfo InfinitePoiMatchInfo
	{
		get
		{
			return infinitePoiMatchInfo_;
		}
		set
		{
			infinitePoiMatchInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserMatchModeInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserMatchModeInfo(UserMatchModeInfo other)
		: this()
	{
		level_ = other.level_;
		towerInfo_ = ((other.towerInfo_ != null) ? other.towerInfo_.Clone() : null);
		infinitePoiMatchInfo_ = ((other.infinitePoiMatchInfo_ != null) ? other.infinitePoiMatchInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserMatchModeInfo Clone()
	{
		return new UserMatchModeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserMatchModeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserMatchModeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!object.Equals(TowerInfo, other.TowerInfo))
		{
			return false;
		}
		if (!object.Equals(InfinitePoiMatchInfo, other.InfinitePoiMatchInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (towerInfo_ != null)
		{
			num ^= TowerInfo.GetHashCode();
		}
		if (infinitePoiMatchInfo_ != null)
		{
			num ^= InfinitePoiMatchInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Level != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Level);
		}
		if (towerInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(TowerInfo);
		}
		if (infinitePoiMatchInfo_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(InfinitePoiMatchInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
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
		if (towerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TowerInfo);
		}
		if (infinitePoiMatchInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(InfinitePoiMatchInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserMatchModeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		if (other.towerInfo_ != null)
		{
			if (towerInfo_ == null)
			{
				TowerInfo = new UserTowerMatchInfo();
			}
			TowerInfo.MergeFrom(other.TowerInfo);
		}
		if (other.infinitePoiMatchInfo_ != null)
		{
			if (infinitePoiMatchInfo_ == null)
			{
				InfinitePoiMatchInfo = new UserInfinitePoiMatchInfo();
			}
			InfinitePoiMatchInfo.MergeFrom(other.InfinitePoiMatchInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Level = input.ReadInt32();
				break;
			case 18u:
				if (towerInfo_ == null)
				{
					TowerInfo = new UserTowerMatchInfo();
				}
				input.ReadMessage(TowerInfo);
				break;
			case 26u:
				if (infinitePoiMatchInfo_ == null)
				{
					InfinitePoiMatchInfo = new UserInfinitePoiMatchInfo();
				}
				input.ReadMessage(InfinitePoiMatchInfo);
				break;
			}
		}
	}
}

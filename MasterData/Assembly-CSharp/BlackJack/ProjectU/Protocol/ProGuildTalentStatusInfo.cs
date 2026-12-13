using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildTalentStatusInfo : IMessage<ProGuildTalentStatusInfo>, IMessage, IEquatable<ProGuildTalentStatusInfo>, IDeepCloneable<ProGuildTalentStatusInfo>
{
	private static readonly MessageParser<ProGuildTalentStatusInfo> _parser = new MessageParser<ProGuildTalentStatusInfo>(() => new ProGuildTalentStatusInfo());

	private UnknownFieldSet _unknownFields;

	public const int TalentIDFieldNumber = 1;

	private int TalentID_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExperienceFieldNumber = 3;

	private int Experience_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildTalentStatusInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TalentID
	{
		get
		{
			return TalentID_;
		}
		set
		{
			TalentID_ = value;
		}
	}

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
	public int Experience
	{
		get
		{
			return Experience_;
		}
		set
		{
			Experience_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildTalentStatusInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildTalentStatusInfo(ProGuildTalentStatusInfo _1)
		: this()
	{
		TalentID_ = _1.TalentID_;
		Level_ = _1.Level_;
		Experience_ = _1.Experience_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildTalentStatusInfo Clone()
	{
		return new ProGuildTalentStatusInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildTalentStatusInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildTalentStatusInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TalentID != _1.TalentID)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Experience != _1.Experience)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TalentID != 0)
		{
			num ^= TalentID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Experience != 0)
		{
			num ^= Experience.GetHashCode();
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
		if (TalentID != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TalentID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Experience != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Experience);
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
		if (TalentID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Experience != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Experience);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildTalentStatusInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TalentID != 0)
			{
				TalentID = _1.TalentID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.Experience != 0)
			{
				Experience = _1.Experience;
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
			case 8u:
				TalentID = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Experience = _1.ReadInt32();
				break;
			}
		}
	}
}

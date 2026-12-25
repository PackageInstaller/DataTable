using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntitySeasonInfo : IMessage<ProGuildBattleEntitySeasonInfo>, IMessage, IEquatable<ProGuildBattleEntitySeasonInfo>, IDeepCloneable<ProGuildBattleEntitySeasonInfo>
{
	private static readonly MessageParser<ProGuildBattleEntitySeasonInfo> _parser = new MessageParser<ProGuildBattleEntitySeasonInfo>(() => new ProGuildBattleEntitySeasonInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int ConfigIdFieldNumber = 2;

	private int ConfigId_;

	public const int StageFieldNumber = 3;

	private int Stage_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntitySeasonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(247);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ConfigId
	{
		get
		{
			return ConfigId_;
		}
		set
		{
			ConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Stage
	{
		get
		{
			return Stage_;
		}
		set
		{
			Stage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySeasonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySeasonInfo(ProGuildBattleEntitySeasonInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		ConfigId_ = p1.ConfigId_;
		Stage_ = p1.Stage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySeasonInfo Clone()
	{
		return new ProGuildBattleEntitySeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntitySeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntitySeasonInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (ConfigId != p1.ConfigId)
		{
			return false;
		}
		if (Stage != p1.Stage)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (Stage != 0)
		{
			num ^= Stage.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (ConfigId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ConfigId);
		}
		if (Stage != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Stage);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (Stage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stage);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntitySeasonInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.ConfigId != 0)
			{
				ConfigId = p1.ConfigId;
			}
			if (p1.Stage != 0)
			{
				Stage = p1.Stage;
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				ConfigId = p1.ReadInt32();
				break;
			case 24u:
				Stage = p1.ReadInt32();
				break;
			}
		}
	}
}

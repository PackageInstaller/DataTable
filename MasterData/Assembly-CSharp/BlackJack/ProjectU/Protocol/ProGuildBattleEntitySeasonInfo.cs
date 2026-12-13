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
	public ProGuildBattleEntitySeasonInfo(ProGuildBattleEntitySeasonInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		ConfigId_ = _1.ConfigId_;
		Stage_ = _1.Stage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntitySeasonInfo Clone()
	{
		return new ProGuildBattleEntitySeasonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntitySeasonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntitySeasonInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (ConfigId != _1.ConfigId)
		{
			return false;
		}
		if (Stage != _1.Stage)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (ConfigId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ConfigId);
		}
		if (Stage != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Stage);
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
	public void MergeFrom(ProGuildBattleEntitySeasonInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
			}
			if (_1.Stage != 0)
			{
				Stage = _1.Stage;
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
				Version = _1.ReadInt32();
				break;
			case 16u:
				ConfigId = _1.ReadInt32();
				break;
			case 24u:
				Stage = _1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleLevelGroupInfo : IMessage<ProGuildBattleLevelGroupInfo>, IMessage, IEquatable<ProGuildBattleLevelGroupInfo>, IDeepCloneable<ProGuildBattleLevelGroupInfo>
{
	private static readonly MessageParser<ProGuildBattleLevelGroupInfo> _parser = new MessageParser<ProGuildBattleLevelGroupInfo>(() => new ProGuildBattleLevelGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelGroupIdFieldNumber = 1;

	private int LevelGroupId_;

	public const int PveHeroCfgIdFieldNumber = 2;

	private int PveHeroCfgId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleLevelGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(267);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelGroupId
	{
		get
		{
			return LevelGroupId_;
		}
		set
		{
			LevelGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PveHeroCfgId
	{
		get
		{
			return PveHeroCfgId_;
		}
		set
		{
			PveHeroCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleLevelGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleLevelGroupInfo(ProGuildBattleLevelGroupInfo _1)
		: this()
	{
		LevelGroupId_ = _1.LevelGroupId_;
		PveHeroCfgId_ = _1.PveHeroCfgId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleLevelGroupInfo Clone()
	{
		return new ProGuildBattleLevelGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleLevelGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleLevelGroupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelGroupId != _1.LevelGroupId)
		{
			return false;
		}
		if (PveHeroCfgId != _1.PveHeroCfgId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelGroupId != 0)
		{
			num ^= LevelGroupId.GetHashCode();
		}
		if (PveHeroCfgId != 0)
		{
			num ^= PveHeroCfgId.GetHashCode();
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
		if (LevelGroupId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelGroupId);
		}
		if (PveHeroCfgId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PveHeroCfgId);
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
		if (LevelGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroupId);
		}
		if (PveHeroCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PveHeroCfgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleLevelGroupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelGroupId != 0)
			{
				LevelGroupId = _1.LevelGroupId;
			}
			if (_1.PveHeroCfgId != 0)
			{
				PveHeroCfgId = _1.PveHeroCfgId;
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
				LevelGroupId = _1.ReadInt32();
				break;
			case 16u:
				PveHeroCfgId = _1.ReadInt32();
				break;
			}
		}
	}
}

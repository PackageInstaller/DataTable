using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleSetAutoApplyReq : IMessage<GuildBattleSetAutoApplyReq>, IMessage, IEquatable<GuildBattleSetAutoApplyReq>, IDeepCloneable<GuildBattleSetAutoApplyReq>
{
	private static readonly MessageParser<GuildBattleSetAutoApplyReq> _parser = new MessageParser<GuildBattleSetAutoApplyReq>(() => new GuildBattleSetAutoApplyReq());

	private UnknownFieldSet _unknownFields;

	public const int AutoFieldNumber = 1;

	private bool Auto_;

	public const int ConfigIdFieldNumber = 2;

	private int ConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleSetAutoApplyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Auto
	{
		get
		{
			return Auto_;
		}
		set
		{
			Auto_ = value;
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
	public GuildBattleSetAutoApplyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyReq(GuildBattleSetAutoApplyReq _1)
		: this()
	{
		Auto_ = _1.Auto_;
		ConfigId_ = _1.ConfigId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyReq Clone()
	{
		return new GuildBattleSetAutoApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleSetAutoApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAutoApplyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Auto != _1.Auto)
		{
			return false;
		}
		if (ConfigId != _1.ConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Auto)
		{
			num ^= Auto.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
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
		if (Auto)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(Auto);
		}
		if (ConfigId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ConfigId);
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
		if (Auto)
		{
			num += 2;
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleSetAutoApplyReq _1)
	{
		if (_1 != null)
		{
			if (_1.Auto)
			{
				Auto = _1.Auto;
			}
			if (_1.ConfigId != 0)
			{
				ConfigId = _1.ConfigId;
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
				Auto = _1.ReadBool();
				break;
			case 16u:
				ConfigId = _1.ReadInt32();
				break;
			}
		}
	}
}

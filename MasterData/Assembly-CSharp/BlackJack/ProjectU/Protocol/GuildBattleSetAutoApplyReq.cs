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
	public GuildBattleSetAutoApplyReq(GuildBattleSetAutoApplyReq p1)
		: this()
	{
		Auto_ = p1.Auto_;
		ConfigId_ = p1.ConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleSetAutoApplyReq Clone()
	{
		return new GuildBattleSetAutoApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleSetAutoApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleSetAutoApplyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Auto != p1.Auto)
		{
			return false;
		}
		if (ConfigId != p1.ConfigId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Auto)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(Auto);
		}
		if (ConfigId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ConfigId);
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
	public void MergeFrom(GuildBattleSetAutoApplyReq p1)
	{
		if (p1 != null)
		{
			if (p1.Auto)
			{
				Auto = p1.Auto;
			}
			if (p1.ConfigId != 0)
			{
				ConfigId = p1.ConfigId;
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
				Auto = p1.ReadBool();
				break;
			case 16u:
				ConfigId = p1.ReadInt32();
				break;
			}
		}
	}
}

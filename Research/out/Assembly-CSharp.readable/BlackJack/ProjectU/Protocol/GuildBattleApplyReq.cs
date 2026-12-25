using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleApplyReq : IMessage<GuildBattleApplyReq>, IMessage, IEquatable<GuildBattleApplyReq>, IDeepCloneable<GuildBattleApplyReq>
{
	private static readonly MessageParser<GuildBattleApplyReq> _parser = new MessageParser<GuildBattleApplyReq>(() => new GuildBattleApplyReq());

	private UnknownFieldSet _unknownFields;

	public const int ApplyOrCancelFieldNumber = 1;

	private bool ApplyOrCancel_;

	public const int ConfigIdFieldNumber = 2;

	private int ConfigId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleApplyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool ApplyOrCancel
	{
		get
		{
			return ApplyOrCancel_;
		}
		set
		{
			ApplyOrCancel_ = value;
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
	public GuildBattleApplyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyReq(GuildBattleApplyReq p1)
		: this()
	{
		ApplyOrCancel_ = p1.ApplyOrCancel_;
		ConfigId_ = p1.ConfigId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyReq Clone()
	{
		return new GuildBattleApplyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleApplyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleApplyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ApplyOrCancel != p1.ApplyOrCancel)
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
		if (ApplyOrCancel)
		{
			num ^= ApplyOrCancel.GetHashCode();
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
		if (ApplyOrCancel)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(ApplyOrCancel);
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
		if (ApplyOrCancel)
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
	public void MergeFrom(GuildBattleApplyReq p1)
	{
		if (p1 != null)
		{
			if (p1.ApplyOrCancel)
			{
				ApplyOrCancel = p1.ApplyOrCancel;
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
				ApplyOrCancel = p1.ReadBool();
				break;
			case 16u:
				ConfigId = p1.ReadInt32();
				break;
			}
		}
	}
}

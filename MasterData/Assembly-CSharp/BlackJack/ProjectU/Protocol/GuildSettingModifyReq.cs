using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildSettingModifyReq : IMessage<GuildSettingModifyReq>, IMessage, IEquatable<GuildSettingModifyReq>, IDeepCloneable<GuildSettingModifyReq>
{
	private static readonly MessageParser<GuildSettingModifyReq> _parser = new MessageParser<GuildSettingModifyReq>(() => new GuildSettingModifyReq());

	private UnknownFieldSet _unknownFields;

	public const int AutoJoinFieldNumber = 1;

	private bool AutoJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildSettingModifyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool AutoJoin
	{
		get
		{
			return AutoJoin_;
		}
		set
		{
			AutoJoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildSettingModifyReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildSettingModifyReq(GuildSettingModifyReq _1)
		: this()
	{
		AutoJoin_ = _1.AutoJoin_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildSettingModifyReq Clone()
	{
		return new GuildSettingModifyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildSettingModifyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildSettingModifyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AutoJoin != _1.AutoJoin)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AutoJoin)
		{
			num ^= AutoJoin.GetHashCode();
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
		if (AutoJoin)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(AutoJoin);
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
		if (AutoJoin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildSettingModifyReq _1)
	{
		if (_1 != null)
		{
			if (_1.AutoJoin)
			{
				AutoJoin = _1.AutoJoin;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AutoJoin = _1.ReadBool();
			}
		}
	}
}

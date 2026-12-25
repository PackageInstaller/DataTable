using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildSettingModifyAck : IMessage<GuildSettingModifyAck>, IMessage, IEquatable<GuildSettingModifyAck>, IDeepCloneable<GuildSettingModifyAck>
{
	private static readonly MessageParser<GuildSettingModifyAck> _parser = new MessageParser<GuildSettingModifyAck>(() => new GuildSettingModifyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AutoJoinFieldNumber = 2;

	private bool AutoJoin_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildSettingModifyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public GuildSettingModifyAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildSettingModifyAck(GuildSettingModifyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AutoJoin_ = p1.AutoJoin_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildSettingModifyAck Clone()
	{
		return new GuildSettingModifyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildSettingModifyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildSettingModifyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (AutoJoin != p1.AutoJoin)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (AutoJoin)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(AutoJoin);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(GuildSettingModifyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.AutoJoin)
			{
				AutoJoin = p1.AutoJoin;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				AutoJoin = p1.ReadBool();
				break;
			}
		}
	}
}

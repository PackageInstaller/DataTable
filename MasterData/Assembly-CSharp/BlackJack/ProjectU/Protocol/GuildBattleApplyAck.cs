using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleApplyAck : IMessage<GuildBattleApplyAck>, IMessage, IEquatable<GuildBattleApplyAck>, IDeepCloneable<GuildBattleApplyAck>
{
	private static readonly MessageParser<GuildBattleApplyAck> _parser = new MessageParser<GuildBattleApplyAck>(() => new GuildBattleApplyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ApplyOrCancelFieldNumber = 2;

	private bool ApplyOrCancel_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleApplyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(3);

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
	public GuildBattleApplyAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyAck(GuildBattleApplyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ApplyOrCancel_ = _1.ApplyOrCancel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleApplyAck Clone()
	{
		return new GuildBattleApplyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleApplyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleApplyAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (ApplyOrCancel != _1.ApplyOrCancel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ApplyOrCancel)
		{
			num ^= ApplyOrCancel.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ApplyOrCancel)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(ApplyOrCancel);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ApplyOrCancel)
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
	public void MergeFrom(GuildBattleApplyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ApplyOrCancel)
			{
				ApplyOrCancel = _1.ApplyOrCancel;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				ApplyOrCancel = _1.ReadBool();
				break;
			}
		}
	}
}

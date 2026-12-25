using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleOrderDefFormationAck : IMessage<GuildBattleOrderDefFormationAck>, IMessage, IEquatable<GuildBattleOrderDefFormationAck>, IDeepCloneable<GuildBattleOrderDefFormationAck>
{
	private static readonly MessageParser<GuildBattleOrderDefFormationAck> _parser = new MessageParser<GuildBattleOrderDefFormationAck>(() => new GuildBattleOrderDefFormationAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InfoListFieldNumber = 2;

	private static readonly FieldCodec<ProGuildBattleDefFormationSimpleInfo> _repeated_InfoList_codec = FieldCodec.ForMessage(18u, ProGuildBattleDefFormationSimpleInfo.Parser);

	private readonly RepeatedField<ProGuildBattleDefFormationSimpleInfo> InfoList_ = new RepeatedField<ProGuildBattleDefFormationSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleOrderDefFormationAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(15);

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
	public RepeatedField<ProGuildBattleDefFormationSimpleInfo> InfoList => InfoList_;

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationAck(GuildBattleOrderDefFormationAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InfoList_ = p1.InfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleOrderDefFormationAck Clone()
	{
		return new GuildBattleOrderDefFormationAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildBattleOrderDefFormationAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleOrderDefFormationAck p1)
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
		if (!InfoList_.Equals(p1.InfoList_))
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
		num ^= InfoList_.GetHashCode();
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
		InfoList_.WriteTo(p1, _repeated_InfoList_codec);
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
		num += InfoList_.CalculateSize(_repeated_InfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleOrderDefFormationAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			InfoList_.Add(p1.InfoList_);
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
			case 18u:
				InfoList_.AddEntriesFrom(p1, _repeated_InfoList_codec);
				break;
			}
		}
	}
}

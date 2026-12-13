using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildBattleInfoGetAck : IMessage<GuildBattleInfoGetAck>, IMessage, IEquatable<GuildBattleInfoGetAck>, IDeepCloneable<GuildBattleInfoGetAck>
{
	private static readonly MessageParser<GuildBattleInfoGetAck> _parser = new MessageParser<GuildBattleInfoGetAck>(() => new GuildBattleInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GuildBattleEntityInfoFieldNumber = 2;

	private ProGuildBattleEntityInfo GuildBattleEntityInfo_;

	public const int InfoTypesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InfoTypes_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> InfoTypes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildBattleInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildBattleReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProGuildBattleEntityInfo GuildBattleEntityInfo
	{
		get
		{
			return GuildBattleEntityInfo_;
		}
		set
		{
			GuildBattleEntityInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> InfoTypes => InfoTypes_;

	[DebuggerNonUserCode]
	public GuildBattleInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildBattleInfoGetAck(GuildBattleInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GuildBattleEntityInfo_ = ((_1.GuildBattleEntityInfo_ != null) ? _1.GuildBattleEntityInfo_.Clone() : null);
		InfoTypes_ = _1.InfoTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildBattleInfoGetAck Clone()
	{
		return new GuildBattleInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildBattleInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildBattleInfoGetAck _1)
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
		if (!object.Equals(GuildBattleEntityInfo, _1.GuildBattleEntityInfo))
		{
			return false;
		}
		if (!InfoTypes_.Equals(_1.InfoTypes_))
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
		if (GuildBattleEntityInfo_ != null)
		{
			num ^= GuildBattleEntityInfo.GetHashCode();
		}
		num ^= InfoTypes_.GetHashCode();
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
		if (GuildBattleEntityInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GuildBattleEntityInfo);
		}
		InfoTypes_.WriteTo(_1, _repeated_InfoTypes_codec);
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
		if (GuildBattleEntityInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildBattleEntityInfo);
		}
		num += InfoTypes_.CalculateSize(_repeated_InfoTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildBattleInfoGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GuildBattleEntityInfo_ != null)
		{
			if (GuildBattleEntityInfo_ == null)
			{
				GuildBattleEntityInfo_ = new ProGuildBattleEntityInfo();
			}
			GuildBattleEntityInfo.MergeFrom(_1.GuildBattleEntityInfo);
		}
		InfoTypes_.Add(_1.InfoTypes_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (GuildBattleEntityInfo_ == null)
				{
					GuildBattleEntityInfo_ = new ProGuildBattleEntityInfo();
				}
				_1.ReadMessage(GuildBattleEntityInfo_);
				break;
			case 24u:
			case 26u:
				InfoTypes_.AddEntriesFrom(_1, _repeated_InfoTypes_codec);
				break;
			}
		}
	}
}

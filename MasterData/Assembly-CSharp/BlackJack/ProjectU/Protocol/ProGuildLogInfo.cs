using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildLogInfo : IMessage<ProGuildLogInfo>, IMessage, IEquatable<ProGuildLogInfo>, IDeepCloneable<ProGuildLogInfo>
{
	private static readonly MessageParser<ProGuildLogInfo> _parser = new MessageParser<ProGuildLogInfo>(() => new ProGuildLogInfo());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int ModeId_;

	public const int TimeFieldNumber = 2;

	private long Time_;

	public const int ParamsFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_Params_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> Params_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildLogInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return ModeId_;
		}
		set
		{
			ModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> Params => Params_;

	[DebuggerNonUserCode]
	public ProGuildLogInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildLogInfo(ProGuildLogInfo _1)
		: this()
	{
		ModeId_ = _1.ModeId_;
		Time_ = _1.Time_;
		Params_ = _1.Params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildLogInfo Clone()
	{
		return new ProGuildLogInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildLogInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildLogInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ModeId != _1.ModeId)
		{
			return false;
		}
		if (Time != _1.Time)
		{
			return false;
		}
		if (!Params_.Equals(_1.Params_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (Time != 0L)
		{
			num ^= Time.GetHashCode();
		}
		num ^= Params_.GetHashCode();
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
		if (ModeId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ModeId);
		}
		if (Time != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(Time);
		}
		Params_.WriteTo(_1, _repeated_Params_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (Time != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Time);
		}
		num += Params_.CalculateSize(_repeated_Params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildLogInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ModeId != 0)
			{
				ModeId = _1.ModeId;
			}
			if (_1.Time != 0L)
			{
				Time = _1.Time;
			}
			Params_.Add(_1.Params_);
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
				ModeId = _1.ReadInt32();
				break;
			case 16u:
				Time = _1.ReadInt64();
				break;
			case 26u:
				Params_.AddEntriesFrom(_1, _repeated_Params_codec);
				break;
			}
		}
	}
}

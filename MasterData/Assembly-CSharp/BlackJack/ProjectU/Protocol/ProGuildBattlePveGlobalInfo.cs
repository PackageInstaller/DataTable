using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattlePveGlobalInfo : IMessage<ProGuildBattlePveGlobalInfo>, IMessage, IEquatable<ProGuildBattlePveGlobalInfo>, IDeepCloneable<ProGuildBattlePveGlobalInfo>
{
	private static readonly MessageParser<ProGuildBattlePveGlobalInfo> _parser = new MessageParser<ProGuildBattlePveGlobalInfo>(() => new ProGuildBattlePveGlobalInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelGroupInfoFieldNumber = 1;

	private static readonly FieldCodec<ProGuildBattleLevelGroupInfo> _repeated_LevelGroupInfo_codec = FieldCodec.ForMessage(10u, ProGuildBattleLevelGroupInfo.Parser);

	private readonly RepeatedField<ProGuildBattleLevelGroupInfo> LevelGroupInfo_ = new RepeatedField<ProGuildBattleLevelGroupInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattlePveGlobalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(255);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildBattleLevelGroupInfo> LevelGroupInfo => LevelGroupInfo_;

	[DebuggerNonUserCode]
	public ProGuildBattlePveGlobalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveGlobalInfo(ProGuildBattlePveGlobalInfo _1)
		: this()
	{
		LevelGroupInfo_ = _1.LevelGroupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveGlobalInfo Clone()
	{
		return new ProGuildBattlePveGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattlePveGlobalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePveGlobalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!LevelGroupInfo_.Equals(_1.LevelGroupInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LevelGroupInfo_.GetHashCode();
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
		LevelGroupInfo_.WriteTo(_1, _repeated_LevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LevelGroupInfo_.CalculateSize(_repeated_LevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattlePveGlobalInfo _1)
	{
		if (_1 != null)
		{
			LevelGroupInfo_.Add(_1.LevelGroupInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				LevelGroupInfo_.AddEntriesFrom(_1, _repeated_LevelGroupInfo_codec);
			}
		}
	}
}

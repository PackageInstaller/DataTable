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
	public ProGuildBattlePveGlobalInfo(ProGuildBattlePveGlobalInfo p1)
		: this()
	{
		LevelGroupInfo_ = p1.LevelGroupInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattlePveGlobalInfo Clone()
	{
		return new ProGuildBattlePveGlobalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattlePveGlobalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattlePveGlobalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!LevelGroupInfo_.Equals(p1.LevelGroupInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		LevelGroupInfo_.WriteTo(p1, _repeated_LevelGroupInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildBattlePveGlobalInfo p1)
	{
		if (p1 != null)
		{
			LevelGroupInfo_.Add(p1.LevelGroupInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				LevelGroupInfo_.AddEntriesFrom(p1, _repeated_LevelGroupInfo_codec);
			}
		}
	}
}

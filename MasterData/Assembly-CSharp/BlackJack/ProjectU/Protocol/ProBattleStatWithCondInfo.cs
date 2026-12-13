using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleStatWithCondInfo : IMessage<ProBattleStatWithCondInfo>, IMessage, IEquatable<ProBattleStatWithCondInfo>, IDeepCloneable<ProBattleStatWithCondInfo>
{
	private static readonly MessageParser<ProBattleStatWithCondInfo> _parser = new MessageParser<ProBattleStatWithCondInfo>(() => new ProBattleStatWithCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActorInfosFieldNumber = 1;

	private static readonly FieldCodec<ProBattleStatWithCondForActorInfo> _repeated_ActorInfos_codec = FieldCodec.ForMessage(10u, ProBattleStatWithCondForActorInfo.Parser);

	private readonly RepeatedField<ProBattleStatWithCondForActorInfo> ActorInfos_ = new RepeatedField<ProBattleStatWithCondForActorInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleStatWithCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(192);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBattleStatWithCondForActorInfo> ActorInfos => ActorInfos_;

	[DebuggerNonUserCode]
	public ProBattleStatWithCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleStatWithCondInfo(ProBattleStatWithCondInfo _1)
		: this()
	{
		ActorInfos_ = _1.ActorInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleStatWithCondInfo Clone()
	{
		return new ProBattleStatWithCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleStatWithCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleStatWithCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ActorInfos_.Equals(_1.ActorInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ActorInfos_.GetHashCode();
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
		ActorInfos_.WriteTo(_1, _repeated_ActorInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ActorInfos_.CalculateSize(_repeated_ActorInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleStatWithCondInfo _1)
	{
		if (_1 != null)
		{
			ActorInfos_.Add(_1.ActorInfos_);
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
				ActorInfos_.AddEntriesFrom(_1, _repeated_ActorInfos_codec);
			}
		}
	}
}

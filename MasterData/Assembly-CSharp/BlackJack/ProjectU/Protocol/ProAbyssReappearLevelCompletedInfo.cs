using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbyssReappearLevelCompletedInfo : IMessage<ProAbyssReappearLevelCompletedInfo>, IMessage, IEquatable<ProAbyssReappearLevelCompletedInfo>, IDeepCloneable<ProAbyssReappearLevelCompletedInfo>
{
	private static readonly MessageParser<ProAbyssReappearLevelCompletedInfo> _parser = new MessageParser<ProAbyssReappearLevelCompletedInfo>(() => new ProAbyssReappearLevelCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CompletedTopDamageCharInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CompletedTopDamageCharInfos_codec = FieldCodec.ForMessage(10u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CompletedTopDamageCharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProAbyssReappearLevelCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(385);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CompletedTopDamageCharInfos => CompletedTopDamageCharInfos_;

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelCompletedInfo(ProAbyssReappearLevelCompletedInfo _1)
		: this()
	{
		CompletedTopDamageCharInfos_ = _1.CompletedTopDamageCharInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssReappearLevelCompletedInfo Clone()
	{
		return new ProAbyssReappearLevelCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbyssReappearLevelCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssReappearLevelCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CompletedTopDamageCharInfos_.Equals(_1.CompletedTopDamageCharInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CompletedTopDamageCharInfos_.GetHashCode();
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
		CompletedTopDamageCharInfos_.WriteTo(_1, _repeated_CompletedTopDamageCharInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CompletedTopDamageCharInfos_.CalculateSize(_repeated_CompletedTopDamageCharInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbyssReappearLevelCompletedInfo _1)
	{
		if (_1 != null)
		{
			CompletedTopDamageCharInfos_.Add(_1.CompletedTopDamageCharInfos_);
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
				CompletedTopDamageCharInfos_.AddEntriesFrom(_1, _repeated_CompletedTopDamageCharInfos_codec);
			}
		}
	}
}

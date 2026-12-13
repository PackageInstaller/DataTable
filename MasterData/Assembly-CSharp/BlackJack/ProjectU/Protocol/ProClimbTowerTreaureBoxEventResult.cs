using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProClimbTowerTreaureBoxEventResult : IMessage<ProClimbTowerTreaureBoxEventResult>, IMessage, IEquatable<ProClimbTowerTreaureBoxEventResult>, IDeepCloneable<ProClimbTowerTreaureBoxEventResult>
{
	private static readonly MessageParser<ProClimbTowerTreaureBoxEventResult> _parser = new MessageParser<ProClimbTowerTreaureBoxEventResult>(() => new ProClimbTowerTreaureBoxEventResult());

	private UnknownFieldSet _unknownFields;

	public const int CompletedRewardsFieldNumber = 1;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(10u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProClimbTowerTreaureBoxEventResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public ProClimbTowerTreaureBoxEventResult()
	{
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreaureBoxEventResult(ProClimbTowerTreaureBoxEventResult _1)
		: this()
	{
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreaureBoxEventResult Clone()
	{
		return new ProClimbTowerTreaureBoxEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProClimbTowerTreaureBoxEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTreaureBoxEventResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CompletedRewards_.GetHashCode();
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
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProClimbTowerTreaureBoxEventResult _1)
	{
		if (_1 != null)
		{
			CompletedRewards_.Add(_1.CompletedRewards_);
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
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
			}
		}
	}
}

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
	public ProClimbTowerTreaureBoxEventResult(ProClimbTowerTreaureBoxEventResult p1)
		: this()
	{
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProClimbTowerTreaureBoxEventResult Clone()
	{
		return new ProClimbTowerTreaureBoxEventResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProClimbTowerTreaureBoxEventResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProClimbTowerTreaureBoxEventResult p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProClimbTowerTreaureBoxEventResult p1)
	{
		if (p1 != null)
		{
			CompletedRewards_.Add(p1.CompletedRewards_);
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
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
			}
		}
	}
}

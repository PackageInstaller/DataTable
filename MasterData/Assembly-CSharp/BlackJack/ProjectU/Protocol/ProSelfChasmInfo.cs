using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSelfChasmInfo : IMessage<ProSelfChasmInfo>, IMessage, IEquatable<ProSelfChasmInfo>, IDeepCloneable<ProSelfChasmInfo>
{
	private static readonly MessageParser<ProSelfChasmInfo> _parser = new MessageParser<ProSelfChasmInfo>(() => new ProSelfChasmInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeGetRewardsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_NodeGetRewards_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> NodeGetRewards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSelfChasmInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(199);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> NodeGetRewards => NodeGetRewards_;

	[DebuggerNonUserCode]
	public ProSelfChasmInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSelfChasmInfo(ProSelfChasmInfo p1)
		: this()
	{
		NodeGetRewards_ = p1.NodeGetRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelfChasmInfo Clone()
	{
		return new ProSelfChasmInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSelfChasmInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelfChasmInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!NodeGetRewards_.Equals(p1.NodeGetRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NodeGetRewards_.GetHashCode();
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
		NodeGetRewards_.WriteTo(p1, _repeated_NodeGetRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NodeGetRewards_.CalculateSize(_repeated_NodeGetRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSelfChasmInfo p1)
	{
		if (p1 != null)
		{
			NodeGetRewards_.Add(p1.NodeGetRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				NodeGetRewards_.AddEntriesFrom(p1, _repeated_NodeGetRewards_codec);
			}
		}
	}
}

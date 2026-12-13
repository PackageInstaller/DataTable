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
	public ProSelfChasmInfo(ProSelfChasmInfo _1)
		: this()
	{
		NodeGetRewards_ = _1.NodeGetRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSelfChasmInfo Clone()
	{
		return new ProSelfChasmInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSelfChasmInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSelfChasmInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!NodeGetRewards_.Equals(_1.NodeGetRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		NodeGetRewards_.WriteTo(_1, _repeated_NodeGetRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProSelfChasmInfo _1)
	{
		if (_1 != null)
		{
			NodeGetRewards_.Add(_1.NodeGetRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				NodeGetRewards_.AddEntriesFrom(_1, _repeated_NodeGetRewards_codec);
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateBattleEventResultInfo : IMessage<ProTearlessGateBattleEventResultInfo>, IMessage, IEquatable<ProTearlessGateBattleEventResultInfo>, IDeepCloneable<ProTearlessGateBattleEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateBattleEventResultInfo> _parser = new MessageParser<ProTearlessGateBattleEventResultInfo>(() => new ProTearlessGateBattleEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int RewardItemsFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> RewardItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateBattleEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTearlessGateEventResultInfo BasicEventResultInfo
	{
		get
		{
			return BasicEventResultInfo_;
		}
		set
		{
			BasicEventResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public ProTearlessGateBattleEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleEventResultInfo(ProTearlessGateBattleEventResultInfo _1)
		: this()
	{
		BasicEventResultInfo_ = ((_1.BasicEventResultInfo_ != null) ? _1.BasicEventResultInfo_.Clone() : null);
		RewardItems_ = _1.RewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateBattleEventResultInfo Clone()
	{
		return new ProTearlessGateBattleEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateBattleEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateBattleEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BasicEventResultInfo, _1.BasicEventResultInfo))
		{
			return false;
		}
		if (!RewardItems_.Equals(_1.RewardItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BasicEventResultInfo_ != null)
		{
			num ^= BasicEventResultInfo.GetHashCode();
		}
		num ^= RewardItems_.GetHashCode();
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
		if (BasicEventResultInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BasicEventResultInfo);
		}
		RewardItems_.WriteTo(_1, _repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BasicEventResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BasicEventResultInfo);
		}
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateBattleEventResultInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BasicEventResultInfo_ != null)
		{
			if (BasicEventResultInfo_ == null)
			{
				BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
			}
			BasicEventResultInfo.MergeFrom(_1.BasicEventResultInfo);
		}
		RewardItems_.Add(_1.RewardItems_);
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
			case 10u:
				if (BasicEventResultInfo_ == null)
				{
					BasicEventResultInfo_ = new ProTearlessGateEventResultInfo();
				}
				_1.ReadMessage(BasicEventResultInfo_);
				break;
			case 18u:
				RewardItems_.AddEntriesFrom(_1, _repeated_RewardItems_codec);
				break;
			}
		}
	}
}

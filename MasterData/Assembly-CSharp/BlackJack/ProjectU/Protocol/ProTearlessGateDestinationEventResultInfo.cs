using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateDestinationEventResultInfo : IMessage<ProTearlessGateDestinationEventResultInfo>, IMessage, IEquatable<ProTearlessGateDestinationEventResultInfo>, IDeepCloneable<ProTearlessGateDestinationEventResultInfo>
{
	private static readonly MessageParser<ProTearlessGateDestinationEventResultInfo> _parser = new MessageParser<ProTearlessGateDestinationEventResultInfo>(() => new ProTearlessGateDestinationEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int BasicEventResultInfoFieldNumber = 1;

	private ProTearlessGateEventResultInfo BasicEventResultInfo_;

	public const int NextLevelGroupConfIdFieldNumber = 2;

	private int NextLevelGroupConfId_;

	public const int NextLevelInfoFieldNumber = 3;

	private ProTearlessGateLevelInfo NextLevelInfo_;

	public const int ResidentShopInfoFieldNumber = 4;

	private ProTearlessGateResidentShopInfo ResidentShopInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateDestinationEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(19);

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
	public int NextLevelGroupConfId
	{
		get
		{
			return NextLevelGroupConfId_;
		}
		set
		{
			NextLevelGroupConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateLevelInfo NextLevelInfo
	{
		get
		{
			return NextLevelInfo_;
		}
		set
		{
			NextLevelInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateResidentShopInfo ResidentShopInfo
	{
		get
		{
			return ResidentShopInfo_;
		}
		set
		{
			ResidentShopInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDestinationEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDestinationEventResultInfo(ProTearlessGateDestinationEventResultInfo _1)
		: this()
	{
		BasicEventResultInfo_ = ((_1.BasicEventResultInfo_ != null) ? _1.BasicEventResultInfo_.Clone() : null);
		NextLevelGroupConfId_ = _1.NextLevelGroupConfId_;
		NextLevelInfo_ = ((_1.NextLevelInfo_ != null) ? _1.NextLevelInfo_.Clone() : null);
		ResidentShopInfo_ = ((_1.ResidentShopInfo_ != null) ? _1.ResidentShopInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateDestinationEventResultInfo Clone()
	{
		return new ProTearlessGateDestinationEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateDestinationEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateDestinationEventResultInfo _1)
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
		if (NextLevelGroupConfId != _1.NextLevelGroupConfId)
		{
			return false;
		}
		if (!object.Equals(NextLevelInfo, _1.NextLevelInfo))
		{
			return false;
		}
		if (!object.Equals(ResidentShopInfo, _1.ResidentShopInfo))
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
		if (NextLevelGroupConfId != 0)
		{
			num ^= NextLevelGroupConfId.GetHashCode();
		}
		if (NextLevelInfo_ != null)
		{
			num ^= NextLevelInfo.GetHashCode();
		}
		if (ResidentShopInfo_ != null)
		{
			num ^= ResidentShopInfo.GetHashCode();
		}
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
		if (NextLevelGroupConfId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(NextLevelGroupConfId);
		}
		if (NextLevelInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(NextLevelInfo);
		}
		if (ResidentShopInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ResidentShopInfo);
		}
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
		if (NextLevelGroupConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextLevelGroupConfId);
		}
		if (NextLevelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NextLevelInfo);
		}
		if (ResidentShopInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ResidentShopInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateDestinationEventResultInfo _1)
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
		if (_1.NextLevelGroupConfId != 0)
		{
			NextLevelGroupConfId = _1.NextLevelGroupConfId;
		}
		if (_1.NextLevelInfo_ != null)
		{
			if (NextLevelInfo_ == null)
			{
				NextLevelInfo_ = new ProTearlessGateLevelInfo();
			}
			NextLevelInfo.MergeFrom(_1.NextLevelInfo);
		}
		if (_1.ResidentShopInfo_ != null)
		{
			if (ResidentShopInfo_ == null)
			{
				ResidentShopInfo_ = new ProTearlessGateResidentShopInfo();
			}
			ResidentShopInfo.MergeFrom(_1.ResidentShopInfo);
		}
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
			case 16u:
				NextLevelGroupConfId = _1.ReadInt32();
				break;
			case 26u:
				if (NextLevelInfo_ == null)
				{
					NextLevelInfo_ = new ProTearlessGateLevelInfo();
				}
				_1.ReadMessage(NextLevelInfo_);
				break;
			case 34u:
				if (ResidentShopInfo_ == null)
				{
					ResidentShopInfo_ = new ProTearlessGateResidentShopInfo();
				}
				_1.ReadMessage(ResidentShopInfo_);
				break;
			}
		}
	}
}

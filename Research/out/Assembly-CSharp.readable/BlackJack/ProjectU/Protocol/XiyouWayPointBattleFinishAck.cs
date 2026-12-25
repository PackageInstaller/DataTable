using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouWayPointBattleFinishAck : IMessage<XiyouWayPointBattleFinishAck>, IMessage, IEquatable<XiyouWayPointBattleFinishAck>, IDeepCloneable<XiyouWayPointBattleFinishAck>
{
	private static readonly MessageParser<XiyouWayPointBattleFinishAck> _parser = new MessageParser<XiyouWayPointBattleFinishAck>(() => new XiyouWayPointBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleResultInfoFieldNumber = 2;

	private ProXiyouWayPointBattleResultInfo BattleResultInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouWayPointBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProXiyouWayPointBattleResultInfo BattleResultInfo
	{
		get
		{
			return BattleResultInfo_;
		}
		set
		{
			BattleResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouWayPointBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public XiyouWayPointBattleFinishAck(XiyouWayPointBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BattleResultInfo_ = ((p1.BattleResultInfo_ != null) ? p1.BattleResultInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouWayPointBattleFinishAck Clone()
	{
		return new XiyouWayPointBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouWayPointBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouWayPointBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!object.Equals(BattleResultInfo, p1.BattleResultInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BattleResultInfo_ != null)
		{
			num ^= BattleResultInfo.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BattleResultInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BattleResultInfo);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BattleResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleResultInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouWayPointBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.BattleResultInfo_ != null)
		{
			if (BattleResultInfo_ == null)
			{
				BattleResultInfo_ = new ProXiyouWayPointBattleResultInfo();
			}
			BattleResultInfo.MergeFrom(p1.BattleResultInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 18u:
				if (BattleResultInfo_ == null)
				{
					BattleResultInfo_ = new ProXiyouWayPointBattleResultInfo();
				}
				p1.ReadMessage(BattleResultInfo_);
				break;
			}
		}
	}
}

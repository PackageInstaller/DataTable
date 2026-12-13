using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFightCmd : IMessage<ProFightCmd>, IMessage, IEquatable<ProFightCmd>, IDeepCloneable<ProFightCmd>
{
	private static readonly MessageParser<ProFightCmd> _parser = new MessageParser<ProFightCmd>(() => new ProFightCmd());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int MoveLocationFieldNumber = 2;

	private ProGrid2D MoveLocation_;

	public const int CmdTypeFieldNumber = 3;

	private int CmdType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int Param2FieldNumber = 5;

	private int Param2_;

	public const int Param3FieldNumber = 6;

	private int Param3_;

	public const int ExtraInfoFieldNumber = 7;

	private ProFightCmdExtraInfo ExtraInfo_;

	public const int Param4FieldNumber = 8;

	private int Param4_;

	public const int StrParamFieldNumber = 9;

	private string StrParam_ = "";

	public const int ParamListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> ParamList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProFightCmd> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGrid2D MoveLocation
	{
		get
		{
			return MoveLocation_;
		}
		set
		{
			MoveLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CmdType
	{
		get
		{
			return CmdType_;
		}
		set
		{
			CmdType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param3
	{
		get
		{
			return Param3_;
		}
		set
		{
			Param3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFightCmdExtraInfo ExtraInfo
	{
		get
		{
			return ExtraInfo_;
		}
		set
		{
			ExtraInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param4
	{
		get
		{
			return Param4_;
		}
		set
		{
			Param4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StrParam
	{
		get
		{
			return StrParam_;
		}
		set
		{
			StrParam_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public ProFightCmd()
	{
	}

	[DebuggerNonUserCode]
	public ProFightCmd(ProFightCmd _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		MoveLocation_ = ((_1.MoveLocation_ != null) ? _1.MoveLocation_.Clone() : null);
		CmdType_ = _1.CmdType_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		Param3_ = _1.Param3_;
		ExtraInfo_ = ((_1.ExtraInfo_ != null) ? _1.ExtraInfo_.Clone() : null);
		Param4_ = _1.Param4_;
		StrParam_ = _1.StrParam_;
		ParamList_ = _1.ParamList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFightCmd Clone()
	{
		return new ProFightCmd(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFightCmd);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFightCmd _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (!object.Equals(MoveLocation, _1.MoveLocation))
		{
			return false;
		}
		if (CmdType != _1.CmdType)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		if (Param3 != _1.Param3)
		{
			return false;
		}
		if (!object.Equals(ExtraInfo, _1.ExtraInfo))
		{
			return false;
		}
		if (Param4 != _1.Param4)
		{
			return false;
		}
		if (StrParam != _1.StrParam)
		{
			return false;
		}
		if (!ParamList_.Equals(_1.ParamList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (MoveLocation_ != null)
		{
			num ^= MoveLocation.GetHashCode();
		}
		if (CmdType != 0)
		{
			num ^= CmdType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
		}
		if (Param3 != 0)
		{
			num ^= Param3.GetHashCode();
		}
		if (ExtraInfo_ != null)
		{
			num ^= ExtraInfo.GetHashCode();
		}
		if (Param4 != 0)
		{
			num ^= Param4.GetHashCode();
		}
		if (StrParam.Length != 0)
		{
			num ^= StrParam.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (MoveLocation_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(MoveLocation);
		}
		if (CmdType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CmdType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Param2);
		}
		if (Param3 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Param3);
		}
		if (ExtraInfo_ != null)
		{
			_1.WriteRawTag(58);
			_1.WriteMessage(ExtraInfo);
		}
		if (Param4 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(Param4);
		}
		if (StrParam.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(StrParam);
		}
		ParamList_.WriteTo(_1, _repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (MoveLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MoveLocation);
		}
		if (CmdType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CmdType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (Param3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param3);
		}
		if (ExtraInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExtraInfo);
		}
		if (Param4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param4);
		}
		if (StrParam.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StrParam);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFightCmd _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.MoveLocation_ != null)
		{
			if (MoveLocation_ == null)
			{
				MoveLocation_ = new ProGrid2D();
			}
			MoveLocation.MergeFrom(_1.MoveLocation);
		}
		if (_1.CmdType != 0)
		{
			CmdType = _1.CmdType;
		}
		if (_1.Param1 != 0)
		{
			Param1 = _1.Param1;
		}
		if (_1.Param2 != 0)
		{
			Param2 = _1.Param2;
		}
		if (_1.Param3 != 0)
		{
			Param3 = _1.Param3;
		}
		if (_1.ExtraInfo_ != null)
		{
			if (ExtraInfo_ == null)
			{
				ExtraInfo_ = new ProFightCmdExtraInfo();
			}
			ExtraInfo.MergeFrom(_1.ExtraInfo);
		}
		if (_1.Param4 != 0)
		{
			Param4 = _1.Param4;
		}
		if (_1.StrParam.Length != 0)
		{
			StrParam = _1.StrParam;
		}
		ParamList_.Add(_1.ParamList_);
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
			case 8u:
				ActorId = _1.ReadInt32();
				break;
			case 18u:
				if (MoveLocation_ == null)
				{
					MoveLocation_ = new ProGrid2D();
				}
				_1.ReadMessage(MoveLocation_);
				break;
			case 24u:
				CmdType = _1.ReadInt32();
				break;
			case 32u:
				Param1 = _1.ReadInt32();
				break;
			case 40u:
				Param2 = _1.ReadInt32();
				break;
			case 48u:
				Param3 = _1.ReadInt32();
				break;
			case 58u:
				if (ExtraInfo_ == null)
				{
					ExtraInfo_ = new ProFightCmdExtraInfo();
				}
				_1.ReadMessage(ExtraInfo_);
				break;
			case 64u:
				Param4 = _1.ReadInt32();
				break;
			case 74u:
				StrParam = _1.ReadString();
				break;
			case 80u:
			case 82u:
				ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				break;
			}
		}
	}
}

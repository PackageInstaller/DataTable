using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProYunShanEntryInfo : IMessage<ProYunShanEntryInfo>, IMessage, IEquatable<ProYunShanEntryInfo>, IDeepCloneable<ProYunShanEntryInfo>
{
	private static readonly MessageParser<ProYunShanEntryInfo> _parser = new MessageParser<ProYunShanEntryInfo>(() => new ProYunShanEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int ExpFieldNumber = 3;

	private int Exp_;

	public const int InstanceGeneratorIdFieldNumber = 4;

	private int InstanceGeneratorId_;

	public const int ReceivedRewardAreasFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ReceivedRewardAreas_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> ReceivedRewardAreas_ = new RepeatedField<int>();

	public const int ActorsFieldNumber = 6;

	private static readonly FieldCodec<ProYunShanActorInfo> _repeated_Actors_codec = FieldCodec.ForMessage(50u, ProYunShanActorInfo.Parser);

	private readonly RepeatedField<ProYunShanActorInfo> Actors_ = new RepeatedField<ProYunShanActorInfo>();

	public const int GuardsFieldNumber = 7;

	private static readonly FieldCodec<ProYunShanGuardInfo> _repeated_Guards_codec = FieldCodec.ForMessage(58u, ProYunShanGuardInfo.Parser);

	private readonly RepeatedField<ProYunShanGuardInfo> Guards_ = new RepeatedField<ProYunShanGuardInfo>();

	public const int FinishedEventsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_FinishedEvents_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> FinishedEvents_ = new RepeatedField<int>();

	public const int FinishedRepeatsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_FinishedRepeats_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> FinishedRepeats_ = new RepeatedField<int>();

	public const int RefineDemonInfoFieldNumber = 10;

	private ProYunShanRefineDemonInfo RefineDemonInfo_;

	public const int ClientDataFieldNumber = 11;

	private ProYunShanClientData ClientData_;

	[DebuggerNonUserCode]
	public static MessageParser<ProYunShanEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => YunShanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InstanceGeneratorId
	{
		get
		{
			return InstanceGeneratorId_;
		}
		set
		{
			InstanceGeneratorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceivedRewardAreas => ReceivedRewardAreas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProYunShanActorInfo> Actors => Actors_;

	[DebuggerNonUserCode]
	public RepeatedField<ProYunShanGuardInfo> Guards => Guards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedEvents => FinishedEvents_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedRepeats => FinishedRepeats_;

	[DebuggerNonUserCode]
	public ProYunShanRefineDemonInfo RefineDemonInfo
	{
		get
		{
			return RefineDemonInfo_;
		}
		set
		{
			RefineDemonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanClientData ClientData
	{
		get
		{
			return ClientData_;
		}
		set
		{
			ClientData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProYunShanEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProYunShanEntryInfo(ProYunShanEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		Level_ = _1.Level_;
		Exp_ = _1.Exp_;
		InstanceGeneratorId_ = _1.InstanceGeneratorId_;
		ReceivedRewardAreas_ = _1.ReceivedRewardAreas_.Clone();
		Actors_ = _1.Actors_.Clone();
		Guards_ = _1.Guards_.Clone();
		FinishedEvents_ = _1.FinishedEvents_.Clone();
		FinishedRepeats_ = _1.FinishedRepeats_.Clone();
		RefineDemonInfo_ = ((_1.RefineDemonInfo_ != null) ? _1.RefineDemonInfo_.Clone() : null);
		ClientData_ = ((_1.ClientData_ != null) ? _1.ClientData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanEntryInfo Clone()
	{
		return new ProYunShanEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProYunShanEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Exp != _1.Exp)
		{
			return false;
		}
		if (InstanceGeneratorId != _1.InstanceGeneratorId)
		{
			return false;
		}
		if (!ReceivedRewardAreas_.Equals(_1.ReceivedRewardAreas_))
		{
			return false;
		}
		if (!Actors_.Equals(_1.Actors_))
		{
			return false;
		}
		if (!Guards_.Equals(_1.Guards_))
		{
			return false;
		}
		if (!FinishedEvents_.Equals(_1.FinishedEvents_))
		{
			return false;
		}
		if (!FinishedRepeats_.Equals(_1.FinishedRepeats_))
		{
			return false;
		}
		if (!object.Equals(RefineDemonInfo, _1.RefineDemonInfo))
		{
			return false;
		}
		if (!object.Equals(ClientData, _1.ClientData))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (InstanceGeneratorId != 0)
		{
			num ^= InstanceGeneratorId.GetHashCode();
		}
		num ^= ReceivedRewardAreas_.GetHashCode();
		num ^= Actors_.GetHashCode();
		num ^= Guards_.GetHashCode();
		num ^= FinishedEvents_.GetHashCode();
		num ^= FinishedRepeats_.GetHashCode();
		if (RefineDemonInfo_ != null)
		{
			num ^= RefineDemonInfo.GetHashCode();
		}
		if (ClientData_ != null)
		{
			num ^= ClientData.GetHashCode();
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
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Exp);
		}
		if (InstanceGeneratorId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(InstanceGeneratorId);
		}
		ReceivedRewardAreas_.WriteTo(_1, _repeated_ReceivedRewardAreas_codec);
		Actors_.WriteTo(_1, _repeated_Actors_codec);
		Guards_.WriteTo(_1, _repeated_Guards_codec);
		FinishedEvents_.WriteTo(_1, _repeated_FinishedEvents_codec);
		FinishedRepeats_.WriteTo(_1, _repeated_FinishedRepeats_codec);
		if (RefineDemonInfo_ != null)
		{
			_1.WriteRawTag(82);
			_1.WriteMessage(RefineDemonInfo);
		}
		if (ClientData_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(ClientData);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (InstanceGeneratorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstanceGeneratorId);
		}
		num += ReceivedRewardAreas_.CalculateSize(_repeated_ReceivedRewardAreas_codec);
		num += Actors_.CalculateSize(_repeated_Actors_codec);
		num += Guards_.CalculateSize(_repeated_Guards_codec);
		num += FinishedEvents_.CalculateSize(_repeated_FinishedEvents_codec);
		num += FinishedRepeats_.CalculateSize(_repeated_FinishedRepeats_codec);
		if (RefineDemonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RefineDemonInfo);
		}
		if (ClientData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ClientData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProYunShanEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Exp != 0)
		{
			Exp = _1.Exp;
		}
		if (_1.InstanceGeneratorId != 0)
		{
			InstanceGeneratorId = _1.InstanceGeneratorId;
		}
		ReceivedRewardAreas_.Add(_1.ReceivedRewardAreas_);
		Actors_.Add(_1.Actors_);
		Guards_.Add(_1.Guards_);
		FinishedEvents_.Add(_1.FinishedEvents_);
		FinishedRepeats_.Add(_1.FinishedRepeats_);
		if (_1.RefineDemonInfo_ != null)
		{
			if (RefineDemonInfo_ == null)
			{
				RefineDemonInfo_ = new ProYunShanRefineDemonInfo();
			}
			RefineDemonInfo.MergeFrom(_1.RefineDemonInfo);
		}
		if (_1.ClientData_ != null)
		{
			if (ClientData_ == null)
			{
				ClientData_ = new ProYunShanClientData();
			}
			ClientData.MergeFrom(_1.ClientData);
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
			case 8u:
				Id = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				Exp = _1.ReadInt32();
				break;
			case 32u:
				InstanceGeneratorId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				ReceivedRewardAreas_.AddEntriesFrom(_1, _repeated_ReceivedRewardAreas_codec);
				break;
			case 50u:
				Actors_.AddEntriesFrom(_1, _repeated_Actors_codec);
				break;
			case 58u:
				Guards_.AddEntriesFrom(_1, _repeated_Guards_codec);
				break;
			case 64u:
			case 66u:
				FinishedEvents_.AddEntriesFrom(_1, _repeated_FinishedEvents_codec);
				break;
			case 72u:
			case 74u:
				FinishedRepeats_.AddEntriesFrom(_1, _repeated_FinishedRepeats_codec);
				break;
			case 82u:
				if (RefineDemonInfo_ == null)
				{
					RefineDemonInfo_ = new ProYunShanRefineDemonInfo();
				}
				_1.ReadMessage(RefineDemonInfo_);
				break;
			case 90u:
				if (ClientData_ == null)
				{
					ClientData_ = new ProYunShanClientData();
				}
				_1.ReadMessage(ClientData_);
				break;
			}
		}
	}
}

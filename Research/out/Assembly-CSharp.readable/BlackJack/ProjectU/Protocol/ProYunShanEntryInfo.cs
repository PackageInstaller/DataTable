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
	public ProYunShanEntryInfo(ProYunShanEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		Level_ = p1.Level_;
		Exp_ = p1.Exp_;
		InstanceGeneratorId_ = p1.InstanceGeneratorId_;
		ReceivedRewardAreas_ = p1.ReceivedRewardAreas_.Clone();
		Actors_ = p1.Actors_.Clone();
		Guards_ = p1.Guards_.Clone();
		FinishedEvents_ = p1.FinishedEvents_.Clone();
		FinishedRepeats_ = p1.FinishedRepeats_.Clone();
		RefineDemonInfo_ = ((p1.RefineDemonInfo_ != null) ? p1.RefineDemonInfo_.Clone() : null);
		ClientData_ = ((p1.ClientData_ != null) ? p1.ClientData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProYunShanEntryInfo Clone()
	{
		return new ProYunShanEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProYunShanEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProYunShanEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Exp != p1.Exp)
		{
			return false;
		}
		if (InstanceGeneratorId != p1.InstanceGeneratorId)
		{
			return false;
		}
		if (!ReceivedRewardAreas_.Equals(p1.ReceivedRewardAreas_))
		{
			return false;
		}
		if (!Actors_.Equals(p1.Actors_))
		{
			return false;
		}
		if (!Guards_.Equals(p1.Guards_))
		{
			return false;
		}
		if (!FinishedEvents_.Equals(p1.FinishedEvents_))
		{
			return false;
		}
		if (!FinishedRepeats_.Equals(p1.FinishedRepeats_))
		{
			return false;
		}
		if (!object.Equals(RefineDemonInfo, p1.RefineDemonInfo))
		{
			return false;
		}
		if (!object.Equals(ClientData, p1.ClientData))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Exp);
		}
		if (InstanceGeneratorId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(InstanceGeneratorId);
		}
		ReceivedRewardAreas_.WriteTo(p1, _repeated_ReceivedRewardAreas_codec);
		Actors_.WriteTo(p1, _repeated_Actors_codec);
		Guards_.WriteTo(p1, _repeated_Guards_codec);
		FinishedEvents_.WriteTo(p1, _repeated_FinishedEvents_codec);
		FinishedRepeats_.WriteTo(p1, _repeated_FinishedRepeats_codec);
		if (RefineDemonInfo_ != null)
		{
			p1.WriteRawTag(82);
			p1.WriteMessage(RefineDemonInfo);
		}
		if (ClientData_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(ClientData);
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
	public void MergeFrom(ProYunShanEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Exp != 0)
		{
			Exp = p1.Exp;
		}
		if (p1.InstanceGeneratorId != 0)
		{
			InstanceGeneratorId = p1.InstanceGeneratorId;
		}
		ReceivedRewardAreas_.Add(p1.ReceivedRewardAreas_);
		Actors_.Add(p1.Actors_);
		Guards_.Add(p1.Guards_);
		FinishedEvents_.Add(p1.FinishedEvents_);
		FinishedRepeats_.Add(p1.FinishedRepeats_);
		if (p1.RefineDemonInfo_ != null)
		{
			if (RefineDemonInfo_ == null)
			{
				RefineDemonInfo_ = new ProYunShanRefineDemonInfo();
			}
			RefineDemonInfo.MergeFrom(p1.RefineDemonInfo);
		}
		if (p1.ClientData_ != null)
		{
			if (ClientData_ == null)
			{
				ClientData_ = new ProYunShanClientData();
			}
			ClientData.MergeFrom(p1.ClientData);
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
				Id = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				Exp = p1.ReadInt32();
				break;
			case 32u:
				InstanceGeneratorId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				ReceivedRewardAreas_.AddEntriesFrom(p1, _repeated_ReceivedRewardAreas_codec);
				break;
			case 50u:
				Actors_.AddEntriesFrom(p1, _repeated_Actors_codec);
				break;
			case 58u:
				Guards_.AddEntriesFrom(p1, _repeated_Guards_codec);
				break;
			case 64u:
			case 66u:
				FinishedEvents_.AddEntriesFrom(p1, _repeated_FinishedEvents_codec);
				break;
			case 72u:
			case 74u:
				FinishedRepeats_.AddEntriesFrom(p1, _repeated_FinishedRepeats_codec);
				break;
			case 82u:
				if (RefineDemonInfo_ == null)
				{
					RefineDemonInfo_ = new ProYunShanRefineDemonInfo();
				}
				p1.ReadMessage(RefineDemonInfo_);
				break;
			case 90u:
				if (ClientData_ == null)
				{
					ClientData_ = new ProYunShanClientData();
				}
				p1.ReadMessage(ClientData_);
				break;
			}
		}
	}
}

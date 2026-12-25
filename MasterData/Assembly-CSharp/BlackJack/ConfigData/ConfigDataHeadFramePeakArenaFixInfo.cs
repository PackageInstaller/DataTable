using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHeadFramePeakArenaFixInfo : IMessage<ConfigDataHeadFramePeakArenaFixInfo>, IMessage, IEquatable<ConfigDataHeadFramePeakArenaFixInfo>, IDeepCloneable<ConfigDataHeadFramePeakArenaFixInfo>
{
	private static readonly MessageParser<ConfigDataHeadFramePeakArenaFixInfo> _parser = new MessageParser<ConfigDataHeadFramePeakArenaFixInfo>(() => new ConfigDataHeadFramePeakArenaFixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PeakArenaSeasonIdFieldNumber = 3;

	private int PeakArenaSeasonId_;

	public const int Rank2HeadFrameIdFieldNumber = 4;

	private static readonly FieldCodec<HeadFrameRank2Id> _repeated_Rank2HeadFrameId_codec = FieldCodec.ForMessage(34u, HeadFrameRank2Id.Parser);

	private RepeatedField<HeadFrameRank2Id> Rank2HeadFrameId_ = CommonFields.DefaultHeadFrameRank2Ids;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHeadFramePeakArenaFixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHeadFramePeakArenaFixInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PeakArenaSeasonId
	{
		get
		{
			return PeakArenaSeasonId_;
		}
		set
		{
			PeakArenaSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<HeadFrameRank2Id> Rank2HeadFrameId => Rank2HeadFrameId_;

	[DebuggerNonUserCode]
	public ConfigDataHeadFramePeakArenaFixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFramePeakArenaFixInfo(ConfigDataHeadFramePeakArenaFixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PeakArenaSeasonId_ = p1.PeakArenaSeasonId_;
		Rank2HeadFrameId_ = p1.Rank2HeadFrameId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFramePeakArenaFixInfo Clone()
	{
		return new ConfigDataHeadFramePeakArenaFixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHeadFramePeakArenaFixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFramePeakArenaFixInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (PeakArenaSeasonId != p1.PeakArenaSeasonId)
		{
			return false;
		}
		if (!Rank2HeadFrameId_.Equals(p1.Rank2HeadFrameId_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (PeakArenaSeasonId != 0)
		{
			num ^= PeakArenaSeasonId.GetHashCode();
		}
		num ^= Rank2HeadFrameId_.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (PeakArenaSeasonId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PeakArenaSeasonId);
		}
		Rank2HeadFrameId_.WriteTo(p1, _repeated_Rank2HeadFrameId_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (PeakArenaSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PeakArenaSeasonId);
		}
		num += Rank2HeadFrameId_.CalculateSize(_repeated_Rank2HeadFrameId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHeadFramePeakArenaFixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.PeakArenaSeasonId != 0)
		{
			PeakArenaSeasonId = p1.PeakArenaSeasonId;
		}
		if (Rank2HeadFrameId_ == CommonFields.DefaultHeadFrameRank2Ids)
		{
			Rank2HeadFrameId_ = CommonFields.TempHeadFrameRank2Ids;
			Rank2HeadFrameId_.Add(p1.Rank2HeadFrameId_);
			if (Rank2HeadFrameId_.Count != 0)
			{
				CommonFields.TempHeadFrameRank2Ids = new RepeatedField<HeadFrameRank2Id>();
			}
			else
			{
				Rank2HeadFrameId_ = CommonFields.DefaultHeadFrameRank2Ids;
			}
		}
		else
		{
			Rank2HeadFrameId_.Add(p1.Rank2HeadFrameId_);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				PeakArenaSeasonId = p1.ReadInt32();
				break;
			case 34u:
				if (Rank2HeadFrameId_ == CommonFields.DefaultHeadFrameRank2Ids)
				{
					Rank2HeadFrameId_ = CommonFields.TempHeadFrameRank2Ids;
					Rank2HeadFrameId_.AddEntriesFrom(p1, _repeated_Rank2HeadFrameId_codec);
					if (Rank2HeadFrameId_.Count != 0)
					{
						CommonFields.TempHeadFrameRank2Ids = new RepeatedField<HeadFrameRank2Id>();
					}
					else
					{
						Rank2HeadFrameId_ = CommonFields.DefaultHeadFrameRank2Ids;
					}
				}
				else
				{
					Rank2HeadFrameId_.AddEntriesFrom(p1, _repeated_Rank2HeadFrameId_codec);
				}
				break;
			}
		}
	}
}

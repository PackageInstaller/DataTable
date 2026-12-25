using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProXiyouGameRecordSaveInfo : IMessage<ProXiyouGameRecordSaveInfo>, IMessage, IEquatable<ProXiyouGameRecordSaveInfo>, IDeepCloneable<ProXiyouGameRecordSaveInfo>
{
	private static readonly MessageParser<ProXiyouGameRecordSaveInfo> _parser = new MessageParser<ProXiyouGameRecordSaveInfo>(() => new ProXiyouGameRecordSaveInfo());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyConfIdFieldNumber = 1;

	private int DifficultyConfId_;

	public const int GameConfIdFieldNumber = 2;

	private int GameConfId_;

	public const int CardGroupFieldNumber = 3;

	private ProSouShenCardGroupInfo CardGroup_;

	public const int RelicInfosFieldNumber = 4;

	private static readonly FieldCodec<ProXiyouRelicInfo> _repeated_RelicInfos_codec = FieldCodec.ForMessage(34u, ProXiyouRelicInfo.Parser);

	private readonly RepeatedField<ProXiyouRelicInfo> RelicInfos_ = new RepeatedField<ProXiyouRelicInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProXiyouGameRecordSaveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DifficultyConfId
	{
		get
		{
			return DifficultyConfId_;
		}
		set
		{
			DifficultyConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameConfId
	{
		get
		{
			return GameConfId_;
		}
		set
		{
			GameConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenCardGroupInfo CardGroup
	{
		get
		{
			return CardGroup_;
		}
		set
		{
			CardGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProXiyouRelicInfo> RelicInfos => RelicInfos_;

	[DebuggerNonUserCode]
	public ProXiyouGameRecordSaveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProXiyouGameRecordSaveInfo(ProXiyouGameRecordSaveInfo p1)
		: this()
	{
		DifficultyConfId_ = p1.DifficultyConfId_;
		GameConfId_ = p1.GameConfId_;
		CardGroup_ = ((p1.CardGroup_ != null) ? p1.CardGroup_.Clone() : null);
		RelicInfos_ = p1.RelicInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProXiyouGameRecordSaveInfo Clone()
	{
		return new ProXiyouGameRecordSaveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProXiyouGameRecordSaveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProXiyouGameRecordSaveInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (DifficultyConfId != p1.DifficultyConfId)
		{
			return false;
		}
		if (GameConfId != p1.GameConfId)
		{
			return false;
		}
		if (!object.Equals(CardGroup, p1.CardGroup))
		{
			return false;
		}
		if (!RelicInfos_.Equals(p1.RelicInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DifficultyConfId != 0)
		{
			num ^= DifficultyConfId.GetHashCode();
		}
		if (GameConfId != 0)
		{
			num ^= GameConfId.GetHashCode();
		}
		if (CardGroup_ != null)
		{
			num ^= CardGroup.GetHashCode();
		}
		num ^= RelicInfos_.GetHashCode();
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
		if (DifficultyConfId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(DifficultyConfId);
		}
		if (GameConfId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GameConfId);
		}
		if (CardGroup_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CardGroup);
		}
		RelicInfos_.WriteTo(p1, _repeated_RelicInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DifficultyConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyConfId);
		}
		if (GameConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfId);
		}
		if (CardGroup_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CardGroup);
		}
		num += RelicInfos_.CalculateSize(_repeated_RelicInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProXiyouGameRecordSaveInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.DifficultyConfId != 0)
		{
			DifficultyConfId = p1.DifficultyConfId;
		}
		if (p1.GameConfId != 0)
		{
			GameConfId = p1.GameConfId;
		}
		if (p1.CardGroup_ != null)
		{
			if (CardGroup_ == null)
			{
				CardGroup_ = new ProSouShenCardGroupInfo();
			}
			CardGroup.MergeFrom(p1.CardGroup);
		}
		RelicInfos_.Add(p1.RelicInfos_);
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
				DifficultyConfId = p1.ReadInt32();
				break;
			case 16u:
				GameConfId = p1.ReadInt32();
				break;
			case 26u:
				if (CardGroup_ == null)
				{
					CardGroup_ = new ProSouShenCardGroupInfo();
				}
				p1.ReadMessage(CardGroup_);
				break;
			case 34u:
				RelicInfos_.AddEntriesFrom(p1, _repeated_RelicInfos_codec);
				break;
			}
		}
	}
}

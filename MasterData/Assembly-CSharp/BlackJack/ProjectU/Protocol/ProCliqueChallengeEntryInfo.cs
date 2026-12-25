using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeEntryInfo : IMessage<ProCliqueChallengeEntryInfo>, IMessage, IEquatable<ProCliqueChallengeEntryInfo>, IDeepCloneable<ProCliqueChallengeEntryInfo>
{
	private static readonly MessageParser<ProCliqueChallengeEntryInfo> _parser = new MessageParser<ProCliqueChallengeEntryInfo>(() => new ProCliqueChallengeEntryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int BestResultFieldNumber = 2;

	private ProCliqueChallengeScoreInfoFacade BestResult_;

	public const int LevelInfosFieldNumber = 3;

	private static readonly FieldCodec<ProCliqueChallengeLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(26u, ProCliqueChallengeLevelInfo.Parser);

	private readonly RepeatedField<ProCliqueChallengeLevelInfo> LevelInfos_ = new RepeatedField<ProCliqueChallengeLevelInfo>();

	public const int EnergyBestResultFieldNumber = 4;

	private ProCliqueChallengeScoreInfoFacade EnergyBestResult_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeEntryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(305);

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
	public ProCliqueChallengeScoreInfoFacade BestResult
	{
		get
		{
			return BestResult_;
		}
		set
		{
			BestResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCliqueChallengeLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public ProCliqueChallengeScoreInfoFacade EnergyBestResult
	{
		get
		{
			return EnergyBestResult_;
		}
		set
		{
			EnergyBestResult_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEntryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEntryInfo(ProCliqueChallengeEntryInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		BestResult_ = ((p1.BestResult_ != null) ? p1.BestResult_.Clone() : null);
		LevelInfos_ = p1.LevelInfos_.Clone();
		EnergyBestResult_ = ((p1.EnergyBestResult_ != null) ? p1.EnergyBestResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEntryInfo Clone()
	{
		return new ProCliqueChallengeEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeEntryInfo p1)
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
		if (!object.Equals(BestResult, p1.BestResult))
		{
			return false;
		}
		if (!LevelInfos_.Equals(p1.LevelInfos_))
		{
			return false;
		}
		if (!object.Equals(EnergyBestResult, p1.EnergyBestResult))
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
		if (BestResult_ != null)
		{
			num ^= BestResult.GetHashCode();
		}
		num ^= LevelInfos_.GetHashCode();
		if (EnergyBestResult_ != null)
		{
			num ^= EnergyBestResult.GetHashCode();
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
		if (BestResult_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BestResult);
		}
		LevelInfos_.WriteTo(p1, _repeated_LevelInfos_codec);
		if (EnergyBestResult_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(EnergyBestResult);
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
		if (BestResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BestResult);
		}
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		if (EnergyBestResult_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EnergyBestResult);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeEntryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Id != 0)
		{
			Id = p1.Id;
		}
		if (p1.BestResult_ != null)
		{
			if (BestResult_ == null)
			{
				BestResult_ = new ProCliqueChallengeScoreInfoFacade();
			}
			BestResult.MergeFrom(p1.BestResult);
		}
		LevelInfos_.Add(p1.LevelInfos_);
		if (p1.EnergyBestResult_ != null)
		{
			if (EnergyBestResult_ == null)
			{
				EnergyBestResult_ = new ProCliqueChallengeScoreInfoFacade();
			}
			EnergyBestResult.MergeFrom(p1.EnergyBestResult);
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
			case 18u:
				if (BestResult_ == null)
				{
					BestResult_ = new ProCliqueChallengeScoreInfoFacade();
				}
				p1.ReadMessage(BestResult_);
				break;
			case 26u:
				LevelInfos_.AddEntriesFrom(p1, _repeated_LevelInfos_codec);
				break;
			case 34u:
				if (EnergyBestResult_ == null)
				{
					EnergyBestResult_ = new ProCliqueChallengeScoreInfoFacade();
				}
				p1.ReadMessage(EnergyBestResult_);
				break;
			}
		}
	}
}

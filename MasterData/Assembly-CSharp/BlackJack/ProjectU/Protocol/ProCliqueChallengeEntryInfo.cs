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
	public ProCliqueChallengeEntryInfo(ProCliqueChallengeEntryInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		BestResult_ = ((_1.BestResult_ != null) ? _1.BestResult_.Clone() : null);
		LevelInfos_ = _1.LevelInfos_.Clone();
		EnergyBestResult_ = ((_1.EnergyBestResult_ != null) ? _1.EnergyBestResult_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeEntryInfo Clone()
	{
		return new ProCliqueChallengeEntryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeEntryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeEntryInfo _1)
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
		if (!object.Equals(BestResult, _1.BestResult))
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (!object.Equals(EnergyBestResult, _1.EnergyBestResult))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (BestResult_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BestResult);
		}
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		if (EnergyBestResult_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(EnergyBestResult);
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
	public void MergeFrom(ProCliqueChallengeEntryInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Id != 0)
		{
			Id = _1.Id;
		}
		if (_1.BestResult_ != null)
		{
			if (BestResult_ == null)
			{
				BestResult_ = new ProCliqueChallengeScoreInfoFacade();
			}
			BestResult.MergeFrom(_1.BestResult);
		}
		LevelInfos_.Add(_1.LevelInfos_);
		if (_1.EnergyBestResult_ != null)
		{
			if (EnergyBestResult_ == null)
			{
				EnergyBestResult_ = new ProCliqueChallengeScoreInfoFacade();
			}
			EnergyBestResult.MergeFrom(_1.EnergyBestResult);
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
			case 18u:
				if (BestResult_ == null)
				{
					BestResult_ = new ProCliqueChallengeScoreInfoFacade();
				}
				_1.ReadMessage(BestResult_);
				break;
			case 26u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			case 34u:
				if (EnergyBestResult_ == null)
				{
					EnergyBestResult_ = new ProCliqueChallengeScoreInfoFacade();
				}
				_1.ReadMessage(EnergyBestResult_);
				break;
			}
		}
	}
}

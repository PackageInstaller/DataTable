using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ClimbTowerStartTowerGameAck : IMessage<ClimbTowerStartTowerGameAck>, IMessage, IEquatable<ClimbTowerStartTowerGameAck>, IDeepCloneable<ClimbTowerStartTowerGameAck>
{
	private static readonly MessageParser<ClimbTowerStartTowerGameAck> _parser = new MessageParser<ClimbTowerStartTowerGameAck>(() => new ClimbTowerStartTowerGameAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TowerIdFieldNumber = 2;

	private int TowerId_;

	public const int FormationCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FormationCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FormationCharIds_ = new RepeatedField<int>();

	public const int GameInfoFieldNumber = 4;

	private ProClimbTowerSingleGameInfo GameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ClimbTowerStartTowerGameAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ClimbTowerReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int TowerId
	{
		get
		{
			return TowerId_;
		}
		set
		{
			TowerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationCharIds => FormationCharIds_;

	[DebuggerNonUserCode]
	public ProClimbTowerSingleGameInfo GameInfo
	{
		get
		{
			return GameInfo_;
		}
		set
		{
			GameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameAck()
	{
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameAck(ClimbTowerStartTowerGameAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TowerId_ = _1.TowerId_;
		FormationCharIds_ = _1.FormationCharIds_.Clone();
		GameInfo_ = ((_1.GameInfo_ != null) ? _1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameAck Clone()
	{
		return new ClimbTowerStartTowerGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ClimbTowerStartTowerGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerStartTowerGameAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (TowerId != _1.TowerId)
		{
			return false;
		}
		if (!FormationCharIds_.Equals(_1.FormationCharIds_))
		{
			return false;
		}
		if (!object.Equals(GameInfo, _1.GameInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (TowerId != 0)
		{
			num ^= TowerId.GetHashCode();
		}
		num ^= FormationCharIds_.GetHashCode();
		if (GameInfo_ != null)
		{
			num ^= GameInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TowerId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TowerId);
		}
		FormationCharIds_.WriteTo(_1, _repeated_FormationCharIds_codec);
		if (GameInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(GameInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (TowerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerId);
		}
		num += FormationCharIds_.CalculateSize(_repeated_FormationCharIds_codec);
		if (GameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ClimbTowerStartTowerGameAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TowerId != 0)
		{
			TowerId = _1.TowerId;
		}
		FormationCharIds_.Add(_1.FormationCharIds_);
		if (_1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProClimbTowerSingleGameInfo();
			}
			GameInfo.MergeFrom(_1.GameInfo);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				TowerId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				FormationCharIds_.AddEntriesFrom(_1, _repeated_FormationCharIds_codec);
				break;
			case 34u:
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProClimbTowerSingleGameInfo();
				}
				_1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}

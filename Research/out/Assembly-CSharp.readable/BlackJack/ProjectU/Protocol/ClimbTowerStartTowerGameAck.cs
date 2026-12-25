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
	public ClimbTowerStartTowerGameAck(ClimbTowerStartTowerGameAck p1)
		: this()
	{
		Result_ = p1.Result_;
		TowerId_ = p1.TowerId_;
		FormationCharIds_ = p1.FormationCharIds_.Clone();
		GameInfo_ = ((p1.GameInfo_ != null) ? p1.GameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ClimbTowerStartTowerGameAck Clone()
	{
		return new ClimbTowerStartTowerGameAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ClimbTowerStartTowerGameAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ClimbTowerStartTowerGameAck p1)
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
		if (TowerId != p1.TowerId)
		{
			return false;
		}
		if (!FormationCharIds_.Equals(p1.FormationCharIds_))
		{
			return false;
		}
		if (!object.Equals(GameInfo, p1.GameInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (TowerId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TowerId);
		}
		FormationCharIds_.WriteTo(p1, _repeated_FormationCharIds_codec);
		if (GameInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(GameInfo);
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
	public void MergeFrom(ClimbTowerStartTowerGameAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.TowerId != 0)
		{
			TowerId = p1.TowerId;
		}
		FormationCharIds_.Add(p1.FormationCharIds_);
		if (p1.GameInfo_ != null)
		{
			if (GameInfo_ == null)
			{
				GameInfo_ = new ProClimbTowerSingleGameInfo();
			}
			GameInfo.MergeFrom(p1.GameInfo);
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
			case 16u:
				TowerId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				FormationCharIds_.AddEntriesFrom(p1, _repeated_FormationCharIds_codec);
				break;
			case 34u:
				if (GameInfo_ == null)
				{
					GameInfo_ = new ProClimbTowerSingleGameInfo();
				}
				p1.ReadMessage(GameInfo_);
				break;
			}
		}
	}
}

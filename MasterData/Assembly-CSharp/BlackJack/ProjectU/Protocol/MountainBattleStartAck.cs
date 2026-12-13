using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainBattleStartAck : IMessage<MountainBattleStartAck>, IMessage, IEquatable<MountainBattleStartAck>, IDeepCloneable<MountainBattleStartAck>
{
	private static readonly MessageParser<MountainBattleStartAck> _parser = new MessageParser<MountainBattleStartAck>(() => new MountainBattleStartAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UseArtifactIdFieldNumber = 2;

	private int UseArtifactId_;

	public const int BeginInfoFieldNumber = 3;

	private ProBattleBeginInfo BeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainBattleStartAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(13);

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
	public int UseArtifactId
	{
		get
		{
			return UseArtifactId_;
		}
		set
		{
			UseArtifactId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BeginInfo
	{
		get
		{
			return BeginInfo_;
		}
		set
		{
			BeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MountainBattleStartAck()
	{
	}

	[DebuggerNonUserCode]
	public MountainBattleStartAck(MountainBattleStartAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UseArtifactId_ = _1.UseArtifactId_;
		BeginInfo_ = ((_1.BeginInfo_ != null) ? _1.BeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainBattleStartAck Clone()
	{
		return new MountainBattleStartAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainBattleStartAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainBattleStartAck _1)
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
		if (UseArtifactId != _1.UseArtifactId)
		{
			return false;
		}
		if (!object.Equals(BeginInfo, _1.BeginInfo))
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
		if (UseArtifactId != 0)
		{
			num ^= UseArtifactId.GetHashCode();
		}
		if (BeginInfo_ != null)
		{
			num ^= BeginInfo.GetHashCode();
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
		if (UseArtifactId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UseArtifactId);
		}
		if (BeginInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BeginInfo);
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
		if (UseArtifactId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseArtifactId);
		}
		if (BeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainBattleStartAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.UseArtifactId != 0)
		{
			UseArtifactId = _1.UseArtifactId;
		}
		if (_1.BeginInfo_ != null)
		{
			if (BeginInfo_ == null)
			{
				BeginInfo_ = new ProBattleBeginInfo();
			}
			BeginInfo.MergeFrom(_1.BeginInfo);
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
				UseArtifactId = _1.ReadInt32();
				break;
			case 26u:
				if (BeginInfo_ == null)
				{
					BeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BeginInfo_);
				break;
			}
		}
	}
}

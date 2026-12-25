using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEightDiagramRewardInfo : IMessage<ProEightDiagramRewardInfo>, IMessage, IEquatable<ProEightDiagramRewardInfo>, IDeepCloneable<ProEightDiagramRewardInfo>
{
	private static readonly MessageParser<ProEightDiagramRewardInfo> _parser = new MessageParser<ProEightDiagramRewardInfo>(() => new ProEightDiagramRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int GotNormalRewardFieldNumber = 2;

	private bool GotNormalReward_;

	public const int GotHardRewardFieldNumber = 3;

	private bool GotHardReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProEightDiagramRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(84);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GotNormalReward
	{
		get
		{
			return GotNormalReward_;
		}
		set
		{
			GotNormalReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GotHardReward
	{
		get
		{
			return GotHardReward_;
		}
		set
		{
			GotHardReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProEightDiagramRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProEightDiagramRewardInfo(ProEightDiagramRewardInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		GotNormalReward_ = p1.GotNormalReward_;
		GotHardReward_ = p1.GotHardReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEightDiagramRewardInfo Clone()
	{
		return new ProEightDiagramRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProEightDiagramRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEightDiagramRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (GotNormalReward != p1.GotNormalReward)
		{
			return false;
		}
		if (GotHardReward != p1.GotHardReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (GotNormalReward)
		{
			num ^= GotNormalReward.GetHashCode();
		}
		if (GotHardReward)
		{
			num ^= GotHardReward.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (GotNormalReward)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(GotNormalReward);
		}
		if (GotHardReward)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(GotHardReward);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (GotNormalReward)
		{
			num += 2;
		}
		if (GotHardReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEightDiagramRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.GotNormalReward)
			{
				GotNormalReward = p1.GotNormalReward;
			}
			if (p1.GotHardReward)
			{
				GotHardReward = p1.GotHardReward;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				GotNormalReward = p1.ReadBool();
				break;
			case 24u:
				GotHardReward = p1.ReadBool();
				break;
			}
		}
	}
}

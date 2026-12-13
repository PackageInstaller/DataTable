using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildRedPointInfo : IMessage<ProGuildRedPointInfo>, IMessage, IEquatable<ProGuildRedPointInfo>, IDeepCloneable<ProGuildRedPointInfo>
{
	private static readonly MessageParser<ProGuildRedPointInfo> _parser = new MessageParser<ProGuildRedPointInfo>(() => new ProGuildRedPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildDataSectionIdFieldNumber = 1;

	private int GuildDataSectionId_;

	public const int RedPointTypeFieldNumber = 2;

	private int RedPointType_;

	public const int MissionInfoFieldNumber = 3;

	private ProGuildRedPointPushlishDelegateMissionInfo MissionInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildRedPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(85);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int GuildDataSectionId
	{
		get
		{
			return GuildDataSectionId_;
		}
		set
		{
			GuildDataSectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RedPointType
	{
		get
		{
			return RedPointType_;
		}
		set
		{
			RedPointType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointPushlishDelegateMissionInfo MissionInfo
	{
		get
		{
			return MissionInfo_;
		}
		set
		{
			MissionInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointInfo(ProGuildRedPointInfo _1)
		: this()
	{
		GuildDataSectionId_ = _1.GuildDataSectionId_;
		RedPointType_ = _1.RedPointType_;
		MissionInfo_ = ((_1.MissionInfo_ != null) ? _1.MissionInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildRedPointInfo Clone()
	{
		return new ProGuildRedPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildRedPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildRedPointInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildDataSectionId != _1.GuildDataSectionId)
		{
			return false;
		}
		if (RedPointType != _1.RedPointType)
		{
			return false;
		}
		if (!object.Equals(MissionInfo, _1.MissionInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildDataSectionId != 0)
		{
			num ^= GuildDataSectionId.GetHashCode();
		}
		if (RedPointType != 0)
		{
			num ^= RedPointType.GetHashCode();
		}
		if (MissionInfo_ != null)
		{
			num ^= MissionInfo.GetHashCode();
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
		if (GuildDataSectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(GuildDataSectionId);
		}
		if (RedPointType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RedPointType);
		}
		if (MissionInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(MissionInfo);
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
		if (GuildDataSectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GuildDataSectionId);
		}
		if (RedPointType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RedPointType);
		}
		if (MissionInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MissionInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildRedPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.GuildDataSectionId != 0)
		{
			GuildDataSectionId = _1.GuildDataSectionId;
		}
		if (_1.RedPointType != 0)
		{
			RedPointType = _1.RedPointType;
		}
		if (_1.MissionInfo_ != null)
		{
			if (MissionInfo_ == null)
			{
				MissionInfo_ = new ProGuildRedPointPushlishDelegateMissionInfo();
			}
			MissionInfo.MergeFrom(_1.MissionInfo);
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
				GuildDataSectionId = _1.ReadInt32();
				break;
			case 16u:
				RedPointType = _1.ReadInt32();
				break;
			case 26u:
				if (MissionInfo_ == null)
				{
					MissionInfo_ = new ProGuildRedPointPushlishDelegateMissionInfo();
				}
				_1.ReadMessage(MissionInfo_);
				break;
			}
		}
	}
}

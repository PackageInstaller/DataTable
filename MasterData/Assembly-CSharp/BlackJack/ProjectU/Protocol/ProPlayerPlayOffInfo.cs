using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerPlayOffInfo : IMessage<ProPlayerPlayOffInfo>, IMessage, IEquatable<ProPlayerPlayOffInfo>, IDeepCloneable<ProPlayerPlayOffInfo>
{
	private static readonly MessageParser<ProPlayerPlayOffInfo> _parser = new MessageParser<ProPlayerPlayOffInfo>(() => new ProPlayerPlayOffInfo());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private string UserId_ = "";

	public const int UpdatePrepareTeamTimeFieldNumber = 2;

	private int UpdatePrepareTeamTime_;

	public const int MatchupIdFieldNumber = 3;

	private int MatchupId_;

	public const int IsSelectFirstActionFieldNumber = 4;

	private bool IsSelectFirstAction_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerPlayOffInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(224);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int UpdatePrepareTeamTime
	{
		get
		{
			return UpdatePrepareTeamTime_;
		}
		set
		{
			UpdatePrepareTeamTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MatchupId
	{
		get
		{
			return MatchupId_;
		}
		set
		{
			MatchupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSelectFirstAction
	{
		get
		{
			return IsSelectFirstAction_;
		}
		set
		{
			IsSelectFirstAction_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerPlayOffInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerPlayOffInfo(ProPlayerPlayOffInfo p1)
		: this()
	{
		UserId_ = p1.UserId_;
		UpdatePrepareTeamTime_ = p1.UpdatePrepareTeamTime_;
		MatchupId_ = p1.MatchupId_;
		IsSelectFirstAction_ = p1.IsSelectFirstAction_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerPlayOffInfo Clone()
	{
		return new ProPlayerPlayOffInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerPlayOffInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerPlayOffInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (UpdatePrepareTeamTime != p1.UpdatePrepareTeamTime)
		{
			return false;
		}
		if (MatchupId != p1.MatchupId)
		{
			return false;
		}
		if (IsSelectFirstAction != p1.IsSelectFirstAction)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (UpdatePrepareTeamTime != 0)
		{
			num ^= UpdatePrepareTeamTime.GetHashCode();
		}
		if (MatchupId != 0)
		{
			num ^= MatchupId.GetHashCode();
		}
		if (IsSelectFirstAction)
		{
			num ^= IsSelectFirstAction.GetHashCode();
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
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(10);
			p1.WriteString(UserId);
		}
		if (UpdatePrepareTeamTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UpdatePrepareTeamTime);
		}
		if (MatchupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MatchupId);
		}
		if (IsSelectFirstAction)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSelectFirstAction);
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
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (UpdatePrepareTeamTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpdatePrepareTeamTime);
		}
		if (MatchupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchupId);
		}
		if (IsSelectFirstAction)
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
	public void MergeFrom(ProPlayerPlayOffInfo p1)
	{
		if (p1 != null)
		{
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.UpdatePrepareTeamTime != 0)
			{
				UpdatePrepareTeamTime = p1.UpdatePrepareTeamTime;
			}
			if (p1.MatchupId != 0)
			{
				MatchupId = p1.MatchupId;
			}
			if (p1.IsSelectFirstAction)
			{
				IsSelectFirstAction = p1.IsSelectFirstAction;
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
			case 10u:
				UserId = p1.ReadString();
				break;
			case 16u:
				UpdatePrepareTeamTime = p1.ReadInt32();
				break;
			case 24u:
				MatchupId = p1.ReadInt32();
				break;
			case 32u:
				IsSelectFirstAction = p1.ReadBool();
				break;
			}
		}
	}
}

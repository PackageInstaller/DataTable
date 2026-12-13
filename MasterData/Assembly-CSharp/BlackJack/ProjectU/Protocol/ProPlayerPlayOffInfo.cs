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
	public ProPlayerPlayOffInfo(ProPlayerPlayOffInfo _1)
		: this()
	{
		UserId_ = _1.UserId_;
		UpdatePrepareTeamTime_ = _1.UpdatePrepareTeamTime_;
		MatchupId_ = _1.MatchupId_;
		IsSelectFirstAction_ = _1.IsSelectFirstAction_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerPlayOffInfo Clone()
	{
		return new ProPlayerPlayOffInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerPlayOffInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerPlayOffInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (UpdatePrepareTeamTime != _1.UpdatePrepareTeamTime)
		{
			return false;
		}
		if (MatchupId != _1.MatchupId)
		{
			return false;
		}
		if (IsSelectFirstAction != _1.IsSelectFirstAction)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(UserId);
		}
		if (UpdatePrepareTeamTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UpdatePrepareTeamTime);
		}
		if (MatchupId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MatchupId);
		}
		if (IsSelectFirstAction)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSelectFirstAction);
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
	public void MergeFrom(ProPlayerPlayOffInfo _1)
	{
		if (_1 != null)
		{
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.UpdatePrepareTeamTime != 0)
			{
				UpdatePrepareTeamTime = _1.UpdatePrepareTeamTime;
			}
			if (_1.MatchupId != 0)
			{
				MatchupId = _1.MatchupId;
			}
			if (_1.IsSelectFirstAction)
			{
				IsSelectFirstAction = _1.IsSelectFirstAction;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 10u:
				UserId = _1.ReadString();
				break;
			case 16u:
				UpdatePrepareTeamTime = _1.ReadInt32();
				break;
			case 24u:
				MatchupId = _1.ReadInt32();
				break;
			case 32u:
				IsSelectFirstAction = _1.ReadBool();
				break;
			}
		}
	}
}

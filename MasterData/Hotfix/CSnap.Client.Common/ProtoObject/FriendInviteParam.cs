using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class FriendInviteParam : IMessage<FriendInviteParam>, IMessage, IEquatable<FriendInviteParam>, IDeepCloneable<FriendInviteParam>
{
	private static readonly MessageParser<FriendInviteParam> _parser = new MessageParser<FriendInviteParam>(() => new FriendInviteParam());

	private UnknownFieldSet _unknownFields;

	public const int LobbyModeIdFieldNumber = 1;

	private int lobbyModeId_;

	public const int ModeParamFieldNumber = 2;

	private int modeParam_;

	public const int DsVersionFieldNumber = 3;

	private int dsVersion_;

	public const int DanFieldNumber = 4;

	private int dan_;

	[DebuggerNonUserCode]
	public static MessageParser<FriendInviteParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModeParam
	{
		get
		{
			return modeParam_;
		}
		set
		{
			modeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DsVersion
	{
		get
		{
			return dsVersion_;
		}
		set
		{
			dsVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Dan
	{
		get
		{
			return dan_;
		}
		set
		{
			dan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FriendInviteParam()
	{
	}

	[DebuggerNonUserCode]
	public FriendInviteParam(FriendInviteParam other)
		: this()
	{
		lobbyModeId_ = other.lobbyModeId_;
		modeParam_ = other.modeParam_;
		dsVersion_ = other.dsVersion_;
		dan_ = other.dan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FriendInviteParam Clone()
	{
		return new FriendInviteParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FriendInviteParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(FriendInviteParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (DsVersion != other.DsVersion)
		{
			return false;
		}
		if (Dan != other.Dan)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (DsVersion != 0)
		{
			num ^= DsVersion.GetHashCode();
		}
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(LobbyModeId);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ModeParam);
		}
		if (DsVersion != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(DsVersion);
		}
		if (Dan != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(Dan);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (DsVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsVersion);
		}
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FriendInviteParam other)
	{
		if (other != null)
		{
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.DsVersion != 0)
			{
				DsVersion = other.DsVersion;
			}
			if (other.Dan != 0)
			{
				Dan = other.Dan;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				LobbyModeId = input.ReadInt32();
				break;
			case 16u:
				ModeParam = input.ReadInt32();
				break;
			case 24u:
				DsVersion = input.ReadInt32();
				break;
			case 32u:
				Dan = input.ReadInt32();
				break;
			}
		}
	}
}

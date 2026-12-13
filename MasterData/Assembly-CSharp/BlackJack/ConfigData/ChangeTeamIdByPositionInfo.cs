using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ChangeTeamIdByPositionInfo : IMessage<ChangeTeamIdByPositionInfo>, IMessage, IEquatable<ChangeTeamIdByPositionInfo>, IDeepCloneable<ChangeTeamIdByPositionInfo>
{
	private static readonly MessageParser<ChangeTeamIdByPositionInfo> _parser = new MessageParser<ChangeTeamIdByPositionInfo>(() => new ChangeTeamIdByPositionInfo());

	private UnknownFieldSet _unknownFields;

	public const int XFieldNumber = 1;

	private int X_;

	public const int YFieldNumber = 2;

	private int Y_;

	public const int TeamIdFieldNumber = 3;

	private int TeamId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeTeamIdByPositionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int X
	{
		get
		{
			return X_;
		}
		set
		{
			X_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Y
	{
		get
		{
			return Y_;
		}
		set
		{
			Y_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TeamId
	{
		get
		{
			return TeamId_;
		}
		set
		{
			TeamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeTeamIdByPositionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ChangeTeamIdByPositionInfo(ChangeTeamIdByPositionInfo _1)
		: this()
	{
		X_ = _1.X_;
		Y_ = _1.Y_;
		TeamId_ = _1.TeamId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeTeamIdByPositionInfo Clone()
	{
		return new ChangeTeamIdByPositionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeTeamIdByPositionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeTeamIdByPositionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		if (TeamId != _1.TeamId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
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
		if (X != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Y);
		}
		if (TeamId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TeamId);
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
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeTeamIdByPositionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
			}
			if (_1.TeamId != 0)
			{
				TeamId = _1.TeamId;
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
			case 8u:
				X = _1.ReadInt32();
				break;
			case 16u:
				Y = _1.ReadInt32();
				break;
			case 24u:
				TeamId = _1.ReadInt32();
				break;
			}
		}
	}
}

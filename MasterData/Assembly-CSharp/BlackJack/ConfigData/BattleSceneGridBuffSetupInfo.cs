using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class BattleSceneGridBuffSetupInfo : IMessage<BattleSceneGridBuffSetupInfo>, IMessage, IEquatable<BattleSceneGridBuffSetupInfo>, IDeepCloneable<BattleSceneGridBuffSetupInfo>
{
	private static readonly MessageParser<BattleSceneGridBuffSetupInfo> _parser = new MessageParser<BattleSceneGridBuffSetupInfo>(() => new BattleSceneGridBuffSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActorIdFieldNumber = 1;

	private int ActorId_;

	public const int XFieldNumber = 2;

	private int X_;

	public const int YFieldNumber = 3;

	private int Y_;

	public const int GridBuffIdFieldNumber = 4;

	private int GridBuffId_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleSceneGridBuffSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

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
	public int GridBuffId
	{
		get
		{
			return GridBuffId_;
		}
		set
		{
			GridBuffId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleSceneGridBuffSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public BattleSceneGridBuffSetupInfo(BattleSceneGridBuffSetupInfo _1)
		: this()
	{
		ActorId_ = _1.ActorId_;
		X_ = _1.X_;
		Y_ = _1.Y_;
		GridBuffId_ = _1.GridBuffId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleSceneGridBuffSetupInfo Clone()
	{
		return new BattleSceneGridBuffSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleSceneGridBuffSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleSceneGridBuffSetupInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (X != _1.X)
		{
			return false;
		}
		if (Y != _1.Y)
		{
			return false;
		}
		if (GridBuffId != _1.GridBuffId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (GridBuffId != 0)
		{
			num ^= GridBuffId.GetHashCode();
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
		if (ActorId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorId);
		}
		if (X != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(X);
		}
		if (Y != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Y);
		}
		if (GridBuffId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GridBuffId);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (GridBuffId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridBuffId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleSceneGridBuffSetupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActorId != 0)
			{
				ActorId = _1.ActorId;
			}
			if (_1.X != 0)
			{
				X = _1.X;
			}
			if (_1.Y != 0)
			{
				Y = _1.Y;
			}
			if (_1.GridBuffId != 0)
			{
				GridBuffId = _1.GridBuffId;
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
				ActorId = _1.ReadInt32();
				break;
			case 16u:
				X = _1.ReadInt32();
				break;
			case 24u:
				Y = _1.ReadInt32();
				break;
			case 32u:
				GridBuffId = _1.ReadInt32();
				break;
			}
		}
	}
}

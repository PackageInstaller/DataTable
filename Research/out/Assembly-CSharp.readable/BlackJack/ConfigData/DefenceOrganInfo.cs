using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class DefenceOrganInfo : IMessage<DefenceOrganInfo>, IMessage, IEquatable<DefenceOrganInfo>, IDeepCloneable<DefenceOrganInfo>
{
	private static readonly MessageParser<DefenceOrganInfo> _parser = new MessageParser<DefenceOrganInfo>(() => new DefenceOrganInfo());

	private UnknownFieldSet _unknownFields;

	public const int OrganIdFieldNumber = 1;

	private int OrganId_;

	public const int XFieldNumber = 2;

	private int X_;

	public const int YFieldNumber = 3;

	private int Y_;

	public const int LevelFieldNumber = 4;

	private int Level_;

	[DebuggerNonUserCode]
	public static MessageParser<DefenceOrganInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OrganId
	{
		get
		{
			return OrganId_;
		}
		set
		{
			OrganId_ = value;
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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public DefenceOrganInfo()
	{
	}

	[DebuggerNonUserCode]
	public DefenceOrganInfo(DefenceOrganInfo p1)
		: this()
	{
		OrganId_ = p1.OrganId_;
		X_ = p1.X_;
		Y_ = p1.Y_;
		Level_ = p1.Level_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DefenceOrganInfo Clone()
	{
		return new DefenceOrganInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DefenceOrganInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(DefenceOrganInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OrganId != p1.OrganId)
		{
			return false;
		}
		if (X != p1.X)
		{
			return false;
		}
		if (Y != p1.Y)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OrganId != 0)
		{
			num ^= OrganId.GetHashCode();
		}
		if (X != 0)
		{
			num ^= X.GetHashCode();
		}
		if (Y != 0)
		{
			num ^= Y.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
		if (OrganId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(OrganId);
		}
		if (X != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(X);
		}
		if (Y != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Y);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Level);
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
		if (OrganId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrganId);
		}
		if (X != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(X);
		}
		if (Y != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Y);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DefenceOrganInfo p1)
	{
		if (p1 != null)
		{
			if (p1.OrganId != 0)
			{
				OrganId = p1.OrganId;
			}
			if (p1.X != 0)
			{
				X = p1.X;
			}
			if (p1.Y != 0)
			{
				Y = p1.Y;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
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
				OrganId = p1.ReadInt32();
				break;
			case 16u:
				X = p1.ReadInt32();
				break;
			case 24u:
				Y = p1.ReadInt32();
				break;
			case 32u:
				Level = p1.ReadInt32();
				break;
			}
		}
	}
}

using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHeadFrameGroup : IMessage<ConfigDataHeadFrameGroup>, IMessage, IEquatable<ConfigDataHeadFrameGroup>, IDeepCloneable<ConfigDataHeadFrameGroup>
{
	private static readonly MessageParser<ConfigDataHeadFrameGroup> _parser = new MessageParser<ConfigDataHeadFrameGroup>(() => new ConfigDataHeadFrameGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnLockShowIdFieldNumber = 3;

	private int UnLockShowId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHeadFrameGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHeadFrameGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnLockShowId
	{
		get
		{
			return UnLockShowId_;
		}
		set
		{
			UnLockShowId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameGroup(ConfigDataHeadFrameGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		UnLockShowId_ = p1.UnLockShowId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameGroup Clone()
	{
		return new ConfigDataHeadFrameGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHeadFrameGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFrameGroup p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (UnLockShowId != p1.UnLockShowId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (UnLockShowId != 0)
		{
			num ^= UnLockShowId.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UnLockShowId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnLockShowId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (UnLockShowId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockShowId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHeadFrameGroup p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnLockShowId != 0)
			{
				UnLockShowId = p1.UnLockShowId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				UnLockShowId = p1.ReadInt32();
				break;
			}
		}
	}
}

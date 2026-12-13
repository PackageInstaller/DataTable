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
	public ConfigDataHeadFrameGroup(ConfigDataHeadFrameGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		UnLockShowId_ = _1.UnLockShowId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHeadFrameGroup Clone()
	{
		return new ConfigDataHeadFrameGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHeadFrameGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHeadFrameGroup _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (UnLockShowId != _1.UnLockShowId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (UnLockShowId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnLockShowId);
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
	public void MergeFrom(ConfigDataHeadFrameGroup _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnLockShowId != 0)
			{
				UnLockShowId = _1.UnLockShowId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				UnLockShowId = _1.ReadInt32();
				break;
			}
		}
	}
}

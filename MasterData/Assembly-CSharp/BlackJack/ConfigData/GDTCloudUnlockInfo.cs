using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GDTCloudUnlockInfo : IMessage<GDTCloudUnlockInfo>, IMessage, IEquatable<GDTCloudUnlockInfo>, IDeepCloneable<GDTCloudUnlockInfo>
{
	private static readonly MessageParser<GDTCloudUnlockInfo> _parser = new MessageParser<GDTCloudUnlockInfo>(() => new GDTCloudUnlockInfo());

	private UnknownFieldSet _unknownFields;

	public const int RootNameFieldNumber = 1;

	private string RootName_ = "";

	public const int BindLevelIdFieldNumber = 2;

	private int BindLevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTCloudUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(105);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string RootName
	{
		get
		{
			return RootName_;
		}
		set
		{
			RootName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BindLevelId
	{
		get
		{
			return BindLevelId_;
		}
		set
		{
			BindLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTCloudUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	public GDTCloudUnlockInfo(GDTCloudUnlockInfo _1)
		: this()
	{
		RootName_ = _1.RootName_;
		BindLevelId_ = _1.BindLevelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTCloudUnlockInfo Clone()
	{
		return new GDTCloudUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTCloudUnlockInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTCloudUnlockInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RootName != _1.RootName)
		{
			return false;
		}
		if (BindLevelId != _1.BindLevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RootName.Length != 0)
		{
			num ^= RootName.GetHashCode();
		}
		if (BindLevelId != 0)
		{
			num ^= BindLevelId.GetHashCode();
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
		if (RootName.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(RootName);
		}
		if (BindLevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BindLevelId);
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
		if (RootName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RootName);
		}
		if (BindLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BindLevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTCloudUnlockInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RootName.Length != 0)
			{
				RootName = _1.RootName;
			}
			if (_1.BindLevelId != 0)
			{
				BindLevelId = _1.BindLevelId;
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
				RootName = string.Intern(_1.ReadString());
				break;
			case 16u:
				BindLevelId = _1.ReadInt32();
				break;
			}
		}
	}
}

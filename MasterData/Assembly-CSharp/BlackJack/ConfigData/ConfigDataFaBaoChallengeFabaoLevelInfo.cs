using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoChallengeFabaoLevelInfo : IMessage<ConfigDataFaBaoChallengeFabaoLevelInfo>, IMessage, IEquatable<ConfigDataFaBaoChallengeFabaoLevelInfo>, IDeepCloneable<ConfigDataFaBaoChallengeFabaoLevelInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoChallengeFabaoLevelInfo> _parser = new MessageParser<ConfigDataFaBaoChallengeFabaoLevelInfo>(() => new ConfigDataFaBaoChallengeFabaoLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectDescStrKeyFieldNumber = 3;

	private string EffectDescStrKey_ = "";

	public const int RecoveDescStrKeyFieldNumber = 4;

	private string RecoveDescStrKey_ = "";

	public const int UnlockDescStrKeyFieldNumber = 5;

	private string UnlockDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoChallengeFabaoLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoChallengeFabaoLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public string RecoveDescStrKey
	{
		get
		{
			return RecoveDescStrKey_;
		}
		set
		{
			RecoveDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string RecoveDesc => ConfigDataUtils._0024Shb(RecoveDescStrKey);

	[DebuggerNonUserCode]
	public string UnlockDescStrKey
	{
		get
		{
			return UnlockDescStrKey_;
		}
		set
		{
			UnlockDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDesc => ConfigDataUtils._0024Shb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo(ConfigDataFaBaoChallengeFabaoLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		RecoveDescStrKey_ = p1.RecoveDescStrKey_;
		UnlockDescStrKey_ = p1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo Clone()
	{
		return new ConfigDataFaBaoChallengeFabaoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoChallengeFabaoLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoChallengeFabaoLevelInfo p1)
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
		if (EffectDescStrKey != p1.EffectDescStrKey)
		{
			return false;
		}
		if (RecoveDescStrKey != p1.RecoveDescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != p1.UnlockDescStrKey)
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
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
		}
		if (RecoveDescStrKey.Length != 0)
		{
			num ^= RecoveDescStrKey.GetHashCode();
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num ^= UnlockDescStrKey.GetHashCode();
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
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(EffectDescStrKey);
		}
		if (RecoveDescStrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(RecoveDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UnlockDescStrKey);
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
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (RecoveDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RecoveDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoChallengeFabaoLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EffectDescStrKey.Length != 0)
			{
				EffectDescStrKey = p1.EffectDescStrKey;
			}
			if (p1.RecoveDescStrKey.Length != 0)
			{
				RecoveDescStrKey = p1.RecoveDescStrKey;
			}
			if (p1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = p1.UnlockDescStrKey;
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
			case 26u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			case 34u:
				RecoveDescStrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				UnlockDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

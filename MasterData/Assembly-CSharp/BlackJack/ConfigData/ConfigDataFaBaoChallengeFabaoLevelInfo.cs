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

	public string EffectDesc => ConfigDataUtils._0024MGb(EffectDescStrKey);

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

	public string RecoveDesc => ConfigDataUtils._0024MGb(RecoveDescStrKey);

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

	public string UnlockDesc => ConfigDataUtils._0024MGb(UnlockDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo(ConfigDataFaBaoChallengeFabaoLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectDescStrKey_ = _1.EffectDescStrKey_;
		RecoveDescStrKey_ = _1.RecoveDescStrKey_;
		UnlockDescStrKey_ = _1.UnlockDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoChallengeFabaoLevelInfo Clone()
	{
		return new ConfigDataFaBaoChallengeFabaoLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoChallengeFabaoLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoChallengeFabaoLevelInfo _1)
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
		if (EffectDescStrKey != _1.EffectDescStrKey)
		{
			return false;
		}
		if (RecoveDescStrKey != _1.RecoveDescStrKey)
		{
			return false;
		}
		if (UnlockDescStrKey != _1.UnlockDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (EffectDescStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(EffectDescStrKey);
		}
		if (RecoveDescStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(RecoveDescStrKey);
		}
		if (UnlockDescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(UnlockDescStrKey);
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
	public void MergeFrom(ConfigDataFaBaoChallengeFabaoLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EffectDescStrKey.Length != 0)
			{
				EffectDescStrKey = _1.EffectDescStrKey;
			}
			if (_1.RecoveDescStrKey.Length != 0)
			{
				RecoveDescStrKey = _1.RecoveDescStrKey;
			}
			if (_1.UnlockDescStrKey.Length != 0)
			{
				UnlockDescStrKey = _1.UnlockDescStrKey;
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
			case 26u:
				EffectDescStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				RecoveDescStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				UnlockDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

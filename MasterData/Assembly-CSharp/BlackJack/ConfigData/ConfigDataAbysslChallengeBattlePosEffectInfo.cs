using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataAbysslChallengeBattlePosEffectInfo : IMessage<ConfigDataAbysslChallengeBattlePosEffectInfo>, IMessage, IEquatable<ConfigDataAbysslChallengeBattlePosEffectInfo>, IDeepCloneable<ConfigDataAbysslChallengeBattlePosEffectInfo>
{
	private static readonly MessageParser<ConfigDataAbysslChallengeBattlePosEffectInfo> _parser = new MessageParser<ConfigDataAbysslChallengeBattlePosEffectInfo>(() => new ConfigDataAbysslChallengeBattlePosEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufId1FieldNumber = 3;

	private int BufId1_;

	public const int BufId2FieldNumber = 4;

	private int BufId2_;

	public const int Buf1DescStrKeyFieldNumber = 5;

	private string Buf1DescStrKey_ = "";

	public const int Buf2DescStrKeyFieldNumber = 6;

	private string Buf2DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataAbysslChallengeBattlePosEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataAbysslChallengeBattlePosEffectInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BufId1
	{
		get
		{
			return BufId1_;
		}
		set
		{
			BufId1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BufId2
	{
		get
		{
			return BufId2_;
		}
		set
		{
			BufId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Buf1DescStrKey
	{
		get
		{
			return Buf1DescStrKey_;
		}
		set
		{
			Buf1DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Buf1Desc => ConfigDataUtils._0024kGb(Buf1DescStrKey);

	[DebuggerNonUserCode]
	public string Buf2DescStrKey
	{
		get
		{
			return Buf2DescStrKey_;
		}
		set
		{
			Buf2DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Buf2Desc => ConfigDataUtils._0024kGb(Buf2DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePosEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePosEffectInfo(ConfigDataAbysslChallengeBattlePosEffectInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BufId1_ = _1.BufId1_;
		BufId2_ = _1.BufId2_;
		Buf1DescStrKey_ = _1.Buf1DescStrKey_;
		Buf2DescStrKey_ = _1.Buf2DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataAbysslChallengeBattlePosEffectInfo Clone()
	{
		return new ConfigDataAbysslChallengeBattlePosEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataAbysslChallengeBattlePosEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataAbysslChallengeBattlePosEffectInfo _1)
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
		if (BufId1 != _1.BufId1)
		{
			return false;
		}
		if (BufId2 != _1.BufId2)
		{
			return false;
		}
		if (Buf1DescStrKey != _1.Buf1DescStrKey)
		{
			return false;
		}
		if (Buf2DescStrKey != _1.Buf2DescStrKey)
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
		if (BufId1 != 0)
		{
			num ^= BufId1.GetHashCode();
		}
		if (BufId2 != 0)
		{
			num ^= BufId2.GetHashCode();
		}
		if (Buf1DescStrKey.Length != 0)
		{
			num ^= Buf1DescStrKey.GetHashCode();
		}
		if (Buf2DescStrKey.Length != 0)
		{
			num ^= Buf2DescStrKey.GetHashCode();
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
		if (BufId1 != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BufId1);
		}
		if (BufId2 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BufId2);
		}
		if (Buf1DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Buf1DescStrKey);
		}
		if (Buf2DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(Buf2DescStrKey);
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
		if (BufId1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId1);
		}
		if (BufId2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BufId2);
		}
		if (Buf1DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Buf1DescStrKey);
		}
		if (Buf2DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Buf2DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataAbysslChallengeBattlePosEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BufId1 != 0)
			{
				BufId1 = _1.BufId1;
			}
			if (_1.BufId2 != 0)
			{
				BufId2 = _1.BufId2;
			}
			if (_1.Buf1DescStrKey.Length != 0)
			{
				Buf1DescStrKey = _1.Buf1DescStrKey;
			}
			if (_1.Buf2DescStrKey.Length != 0)
			{
				Buf2DescStrKey = _1.Buf2DescStrKey;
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
				BufId1 = _1.ReadInt32();
				break;
			case 32u:
				BufId2 = _1.ReadInt32();
				break;
			case 42u:
				Buf1DescStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				Buf2DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

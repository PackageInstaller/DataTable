using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiToolInfo : IMessage<ConfigDataTaiWuXiShuaiToolInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiToolInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiToolInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiToolInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiToolInfo>(() => new ConfigDataTaiWuXiShuaiToolInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ToolEffectsFieldNumber = 3;

	private static readonly FieldCodec<TaiWuXSToolEffectInfo> _repeated_ToolEffects_codec = FieldCodec.ForMessage(26u, TaiWuXSToolEffectInfo.Parser);

	private RepeatedField<TaiWuXSToolEffectInfo> ToolEffects_ = CommonFields.DefaultTaiWuXSToolEffectInfos;

	public const int CostItemCountFieldNumber = 4;

	private int CostItemCount_;

	public const int LimitPerSessionFieldNumber = 5;

	private int LimitPerSession_;

	public const int ToolIconFieldNumber = 6;

	private string ToolIcon_ = "";

	public const int ToolNameStrKeyFieldNumber = 7;

	private string ToolNameStrKey_ = "";

	public const int ToolDescStrKeyFieldNumber = 8;

	private string ToolDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiToolInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiToolInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<TaiWuXSToolEffectInfo> ToolEffects => ToolEffects_;

	[DebuggerNonUserCode]
	public int CostItemCount
	{
		get
		{
			return CostItemCount_;
		}
		set
		{
			CostItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LimitPerSession
	{
		get
		{
			return LimitPerSession_;
		}
		set
		{
			LimitPerSession_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ToolIcon
	{
		get
		{
			return ToolIcon_;
		}
		set
		{
			ToolIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ToolNameStrKey
	{
		get
		{
			return ToolNameStrKey_;
		}
		set
		{
			ToolNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ToolName => ConfigDataUtils._0024Shb(ToolNameStrKey);

	[DebuggerNonUserCode]
	public string ToolDescStrKey
	{
		get
		{
			return ToolDescStrKey_;
		}
		set
		{
			ToolDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ToolDesc => ConfigDataUtils._0024Shb(ToolDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiToolInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiToolInfo(ConfigDataTaiWuXiShuaiToolInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ToolEffects_ = p1.ToolEffects_.Clone();
		CostItemCount_ = p1.CostItemCount_;
		LimitPerSession_ = p1.LimitPerSession_;
		ToolIcon_ = p1.ToolIcon_;
		ToolNameStrKey_ = p1.ToolNameStrKey_;
		ToolDescStrKey_ = p1.ToolDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiToolInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiToolInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiToolInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiToolInfo p1)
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
		if (!ToolEffects_.Equals(p1.ToolEffects_))
		{
			return false;
		}
		if (CostItemCount != p1.CostItemCount)
		{
			return false;
		}
		if (LimitPerSession != p1.LimitPerSession)
		{
			return false;
		}
		if (ToolIcon != p1.ToolIcon)
		{
			return false;
		}
		if (ToolNameStrKey != p1.ToolNameStrKey)
		{
			return false;
		}
		if (ToolDescStrKey != p1.ToolDescStrKey)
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
		num ^= ToolEffects_.GetHashCode();
		if (CostItemCount != 0)
		{
			num ^= CostItemCount.GetHashCode();
		}
		if (LimitPerSession != 0)
		{
			num ^= LimitPerSession.GetHashCode();
		}
		if (ToolIcon.Length != 0)
		{
			num ^= ToolIcon.GetHashCode();
		}
		if (ToolNameStrKey.Length != 0)
		{
			num ^= ToolNameStrKey.GetHashCode();
		}
		if (ToolDescStrKey.Length != 0)
		{
			num ^= ToolDescStrKey.GetHashCode();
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
		ToolEffects_.WriteTo(p1, _repeated_ToolEffects_codec);
		if (CostItemCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CostItemCount);
		}
		if (LimitPerSession != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LimitPerSession);
		}
		if (ToolIcon.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(ToolIcon);
		}
		if (ToolNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(ToolNameStrKey);
		}
		if (ToolDescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ToolDescStrKey);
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
		num += ToolEffects_.CalculateSize(_repeated_ToolEffects_codec);
		if (CostItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostItemCount);
		}
		if (LimitPerSession != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitPerSession);
		}
		if (ToolIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ToolIcon);
		}
		if (ToolNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ToolNameStrKey);
		}
		if (ToolDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ToolDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiToolInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ToolEffects_ == CommonFields.DefaultTaiWuXSToolEffectInfos)
		{
			ToolEffects_ = CommonFields.TempTaiWuXSToolEffectInfos;
			ToolEffects_.Add(p1.ToolEffects_);
			if (ToolEffects_.Count != 0)
			{
				CommonFields.TempTaiWuXSToolEffectInfos = new RepeatedField<TaiWuXSToolEffectInfo>();
			}
			else
			{
				ToolEffects_ = CommonFields.DefaultTaiWuXSToolEffectInfos;
			}
		}
		else
		{
			ToolEffects_.Add(p1.ToolEffects_);
		}
		if (p1.CostItemCount != 0)
		{
			CostItemCount = p1.CostItemCount;
		}
		if (p1.LimitPerSession != 0)
		{
			LimitPerSession = p1.LimitPerSession;
		}
		if (p1.ToolIcon.Length != 0)
		{
			ToolIcon = p1.ToolIcon;
		}
		if (p1.ToolNameStrKey.Length != 0)
		{
			ToolNameStrKey = p1.ToolNameStrKey;
		}
		if (p1.ToolDescStrKey.Length != 0)
		{
			ToolDescStrKey = p1.ToolDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				if (ToolEffects_ == CommonFields.DefaultTaiWuXSToolEffectInfos)
				{
					ToolEffects_ = CommonFields.TempTaiWuXSToolEffectInfos;
					ToolEffects_.AddEntriesFrom(p1, _repeated_ToolEffects_codec);
					if (ToolEffects_.Count != 0)
					{
						CommonFields.TempTaiWuXSToolEffectInfos = new RepeatedField<TaiWuXSToolEffectInfo>();
					}
					else
					{
						ToolEffects_ = CommonFields.DefaultTaiWuXSToolEffectInfos;
					}
				}
				else
				{
					ToolEffects_.AddEntriesFrom(p1, _repeated_ToolEffects_codec);
				}
				break;
			case 32u:
				CostItemCount = p1.ReadInt32();
				break;
			case 40u:
				LimitPerSession = p1.ReadInt32();
				break;
			case 50u:
				ToolIcon = string.Intern(p1.ReadString());
				break;
			case 58u:
				ToolNameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				ToolDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

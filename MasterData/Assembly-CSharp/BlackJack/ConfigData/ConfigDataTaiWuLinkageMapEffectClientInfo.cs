using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuLinkageMapEffectClientInfo : IMessage<ConfigDataTaiWuLinkageMapEffectClientInfo>, IMessage, IEquatable<ConfigDataTaiWuLinkageMapEffectClientInfo>, IDeepCloneable<ConfigDataTaiWuLinkageMapEffectClientInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuLinkageMapEffectClientInfo> _parser = new MessageParser<ConfigDataTaiWuLinkageMapEffectClientInfo>(() => new ConfigDataTaiWuLinkageMapEffectClientInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectNodePathFieldNumber = 3;

	private string EffectNodePath_ = "";

	public const int ShowCondFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_ShowCond_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> ShowCond_ = CommonFields.DefaultConditionInfos;

	public const int HideCondFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_HideCond_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> HideCond_ = CommonFields.DefaultConditionInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuLinkageMapEffectClientInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuLinkageMapEffectClientInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string EffectNodePath
	{
		get
		{
			return EffectNodePath_;
		}
		set
		{
			EffectNodePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> ShowCond => ShowCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> HideCond => HideCond_;

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapEffectClientInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapEffectClientInfo(ConfigDataTaiWuLinkageMapEffectClientInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectNodePath_ = _1.EffectNodePath_;
		ShowCond_ = _1.ShowCond_.Clone();
		HideCond_ = _1.HideCond_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuLinkageMapEffectClientInfo Clone()
	{
		return new ConfigDataTaiWuLinkageMapEffectClientInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuLinkageMapEffectClientInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuLinkageMapEffectClientInfo _1)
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
		if (EffectNodePath != _1.EffectNodePath)
		{
			return false;
		}
		if (!ShowCond_.Equals(_1.ShowCond_))
		{
			return false;
		}
		if (!HideCond_.Equals(_1.HideCond_))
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
		if (EffectNodePath.Length != 0)
		{
			num ^= EffectNodePath.GetHashCode();
		}
		num ^= ShowCond_.GetHashCode();
		num ^= HideCond_.GetHashCode();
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
		if (EffectNodePath.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(EffectNodePath);
		}
		ShowCond_.WriteTo(_1, _repeated_ShowCond_codec);
		HideCond_.WriteTo(_1, _repeated_HideCond_codec);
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
		if (EffectNodePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectNodePath);
		}
		num += ShowCond_.CalculateSize(_repeated_ShowCond_codec);
		num += HideCond_.CalculateSize(_repeated_HideCond_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuLinkageMapEffectClientInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EffectNodePath.Length != 0)
		{
			EffectNodePath = _1.EffectNodePath;
		}
		if (ShowCond_ == CommonFields.DefaultConditionInfos)
		{
			ShowCond_ = CommonFields.TempConditionInfos;
			ShowCond_.Add(_1.ShowCond_);
			if (ShowCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				ShowCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			ShowCond_.Add(_1.ShowCond_);
		}
		if (HideCond_ == CommonFields.DefaultConditionInfos)
		{
			HideCond_ = CommonFields.TempConditionInfos;
			HideCond_.Add(_1.HideCond_);
			if (HideCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				HideCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			HideCond_.Add(_1.HideCond_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				EffectNodePath = string.Intern(_1.ReadString());
				break;
			case 34u:
				if (ShowCond_ == CommonFields.DefaultConditionInfos)
				{
					ShowCond_ = CommonFields.TempConditionInfos;
					ShowCond_.AddEntriesFrom(_1, _repeated_ShowCond_codec);
					if (ShowCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						ShowCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					ShowCond_.AddEntriesFrom(_1, _repeated_ShowCond_codec);
				}
				break;
			case 42u:
				if (HideCond_ == CommonFields.DefaultConditionInfos)
				{
					HideCond_ = CommonFields.TempConditionInfos;
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
					if (HideCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						HideCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					HideCond_.AddEntriesFrom(_1, _repeated_HideCond_codec);
				}
				break;
			}
		}
	}
}

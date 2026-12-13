using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForceRefinedTemplateInfo : IMessage<ConfigDataInnerForceRefinedTemplateInfo>, IMessage, IEquatable<ConfigDataInnerForceRefinedTemplateInfo>, IDeepCloneable<ConfigDataInnerForceRefinedTemplateInfo>
{
	public readonly List<ConfigDataInnerForceRefinedTemplateStageInfo> StageConfs = new List<ConfigDataInnerForceRefinedTemplateStageInfo>();

	public readonly Dictionary<int, int> PropertiesPointWeights = new Dictionary<int, int>();

	public Dictionary<PropertiesId, Dictionary<int, int>> PropertiesPointWeightsByPropertiesId = new Dictionary<PropertiesId, Dictionary<int, int>>(EqualityComparerConfigData.m_propertiesIdComparer);

	private static readonly MessageParser<ConfigDataInnerForceRefinedTemplateInfo> _parser = new MessageParser<ConfigDataInnerForceRefinedTemplateInfo>(() => new ConfigDataInnerForceRefinedTemplateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TotalPropertiesFieldNumber = 3;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_TotalProperties_codec = FieldCodec.ForMessage(26u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> TotalProperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int PropertiesPointPoolFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_PropertiesPointPool_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> PropertiesPointPool_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForceRefinedTemplateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForceRefinedTemplateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CommonPropertyInfo> TotalProperties => TotalProperties_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PropertiesPointPool => PropertiesPointPool_;

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateInfo(ConfigDataInnerForceRefinedTemplateInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TotalProperties_ = _1.TotalProperties_.Clone();
		PropertiesPointPool_ = _1.PropertiesPointPool_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedTemplateInfo Clone()
	{
		return new ConfigDataInnerForceRefinedTemplateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataInnerForceRefinedTemplateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForceRefinedTemplateInfo _1)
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
		if (!TotalProperties_.Equals(_1.TotalProperties_))
		{
			return false;
		}
		if (!PropertiesPointPool_.Equals(_1.PropertiesPointPool_))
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
		num ^= TotalProperties_.GetHashCode();
		num ^= PropertiesPointPool_.GetHashCode();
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
		TotalProperties_.WriteTo(_1, _repeated_TotalProperties_codec);
		PropertiesPointPool_.WriteTo(_1, _repeated_PropertiesPointPool_codec);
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
		num += TotalProperties_.CalculateSize(_repeated_TotalProperties_codec);
		num += PropertiesPointPool_.CalculateSize(_repeated_PropertiesPointPool_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForceRefinedTemplateInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (TotalProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			TotalProperties_ = CommonFields.TempCommonPropertyInfos;
			TotalProperties_.Add(_1.TotalProperties_);
			if (TotalProperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				TotalProperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			TotalProperties_.Add(_1.TotalProperties_);
		}
		if (PropertiesPointPool_ == CommonFields.DefaultInts)
		{
			PropertiesPointPool_ = CommonFields.TempInts;
			PropertiesPointPool_.Add(_1.PropertiesPointPool_);
			if (PropertiesPointPool_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PropertiesPointPool_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PropertiesPointPool_.Add(_1.PropertiesPointPool_);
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
				if (TotalProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					TotalProperties_ = CommonFields.TempCommonPropertyInfos;
					TotalProperties_.AddEntriesFrom(_1, _repeated_TotalProperties_codec);
					if (TotalProperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						TotalProperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					TotalProperties_.AddEntriesFrom(_1, _repeated_TotalProperties_codec);
				}
				break;
			case 32u:
			case 34u:
				if (PropertiesPointPool_ == CommonFields.DefaultInts)
				{
					PropertiesPointPool_ = CommonFields.TempInts;
					PropertiesPointPool_.AddEntriesFrom(_1, _repeated_PropertiesPointPool_codec);
					if (PropertiesPointPool_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PropertiesPointPool_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PropertiesPointPool_.AddEntriesFrom(_1, _repeated_PropertiesPointPool_codec);
				}
				break;
			}
		}
	}
}

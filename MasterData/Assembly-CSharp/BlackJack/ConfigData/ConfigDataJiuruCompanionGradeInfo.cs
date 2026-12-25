using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuruCompanionGradeInfo : IMessage<ConfigDataJiuruCompanionGradeInfo>, IMessage, IEquatable<ConfigDataJiuruCompanionGradeInfo>, IDeepCloneable<ConfigDataJiuruCompanionGradeInfo>
{
	private List<ConfigDataJiuruCompanionDifficultyInfo> m_difficultyInfos;

	private static readonly MessageParser<ConfigDataJiuruCompanionGradeInfo> _parser = new MessageParser<ConfigDataJiuruCompanionGradeInfo>(() => new ConfigDataJiuruCompanionGradeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreGradeIdFieldNumber = 3;

	private int PreGradeId_;

	public const int ActivityIdFieldNumber = 4;

	private int ActivityId_;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuruCompanionGradeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuruCompanionGradeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int PreGradeId
	{
		get
		{
			return PreGradeId_;
		}
		set
		{
			PreGradeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	public void AddDifficultyInfo(ConfigDataJiuruCompanionDifficultyInfo p1)
	{
		if (m_difficultyInfos == null)
		{
			m_difficultyInfos = new List<ConfigDataJiuruCompanionDifficultyInfo>();
		}
		m_difficultyInfos.Add(p1);
		m_difficultyInfos.Sort((ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo, ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo2) => configDataJiuruCompanionDifficultyInfo.Level - configDataJiuruCompanionDifficultyInfo2.Level);
	}

	public IEnumerable<ConfigDataJiuruCompanionDifficultyInfo> GetAllDifficultyInfos()
	{
		ConfigDataLoader.Instance.GetAllConfigDataJiuruCompanionDifficultyInfo();
		if (m_difficultyInfos == null)
		{
			yield break;
		}
		foreach (ConfigDataJiuruCompanionDifficultyInfo difficultyInfo in m_difficultyInfos)
		{
			yield return difficultyInfo;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionGradeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionGradeInfo(ConfigDataJiuruCompanionGradeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreGradeId_ = p1.PreGradeId_;
		ActivityId_ = p1.ActivityId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionGradeInfo Clone()
	{
		return new ConfigDataJiuruCompanionGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuruCompanionGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionGradeInfo p1)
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
		if (PreGradeId != p1.PreGradeId)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (PreGradeId != 0)
		{
			num ^= PreGradeId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (PreGradeId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(PreGradeId);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(ActivityId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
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
		if (PreGradeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreGradeId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuruCompanionGradeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.PreGradeId != 0)
			{
				PreGradeId = p1.PreGradeId;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				PreGradeId = p1.ReadInt32();
				break;
			case 32u:
				ActivityId = p1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

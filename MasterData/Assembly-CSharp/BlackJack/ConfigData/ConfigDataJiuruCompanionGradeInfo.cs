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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	public void AddDifficultyInfo(ConfigDataJiuruCompanionDifficultyInfo _1)
	{
		if (m_difficultyInfos == null)
		{
			m_difficultyInfos = new List<ConfigDataJiuruCompanionDifficultyInfo>();
		}
		m_difficultyInfos.Add(_1);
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
	public ConfigDataJiuruCompanionGradeInfo(ConfigDataJiuruCompanionGradeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		PreGradeId_ = _1.PreGradeId_;
		ActivityId_ = _1.ActivityId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuruCompanionGradeInfo Clone()
	{
		return new ConfigDataJiuruCompanionGradeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataJiuruCompanionGradeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuruCompanionGradeInfo _1)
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
		if (PreGradeId != _1.PreGradeId)
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (PreGradeId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PreGradeId);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivityId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataJiuruCompanionGradeInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.PreGradeId != 0)
			{
				PreGradeId = _1.PreGradeId;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
				PreGradeId = _1.ReadInt32();
				break;
			case 32u:
				ActivityId = _1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

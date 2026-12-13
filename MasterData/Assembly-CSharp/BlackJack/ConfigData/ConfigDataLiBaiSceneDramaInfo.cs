using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLiBaiSceneDramaInfo : IMessage<ConfigDataLiBaiSceneDramaInfo>, IMessage, IEquatable<ConfigDataLiBaiSceneDramaInfo>, IDeepCloneable<ConfigDataLiBaiSceneDramaInfo>
{
	private static readonly MessageParser<ConfigDataLiBaiSceneDramaInfo> _parser = new MessageParser<ConfigDataLiBaiSceneDramaInfo>(() => new ConfigDataLiBaiSceneDramaInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnrealSceneIDFieldNumber = 3;

	private int UnrealSceneID_;

	public const int TimeFieldNumber = 4;

	private int Time_;

	public const int HideAINPCFieldNumber = 5;

	private int HideAINPC_;

	public const int HideLevelNPCFieldNumber = 6;

	private int HideLevelNPC_;

	public const int HideLevelUIFieldNumber = 7;

	private int HideLevelUI_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLiBaiSceneDramaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLiBaiSceneDramaInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UnrealSceneID
	{
		get
		{
			return UnrealSceneID_;
		}
		set
		{
			UnrealSceneID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Time
	{
		get
		{
			return Time_;
		}
		set
		{
			Time_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HideAINPC
	{
		get
		{
			return HideAINPC_;
		}
		set
		{
			HideAINPC_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HideLevelNPC
	{
		get
		{
			return HideLevelNPC_;
		}
		set
		{
			HideLevelNPC_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HideLevelUI
	{
		get
		{
			return HideLevelUI_;
		}
		set
		{
			HideLevelUI_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiSceneDramaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiSceneDramaInfo(ConfigDataLiBaiSceneDramaInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnrealSceneID_ = _1.UnrealSceneID_;
		Time_ = _1.Time_;
		HideAINPC_ = _1.HideAINPC_;
		HideLevelNPC_ = _1.HideLevelNPC_;
		HideLevelUI_ = _1.HideLevelUI_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiSceneDramaInfo Clone()
	{
		return new ConfigDataLiBaiSceneDramaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLiBaiSceneDramaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLiBaiSceneDramaInfo _1)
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
		if (UnrealSceneID != _1.UnrealSceneID)
		{
			return false;
		}
		if (Time != _1.Time)
		{
			return false;
		}
		if (HideAINPC != _1.HideAINPC)
		{
			return false;
		}
		if (HideLevelNPC != _1.HideLevelNPC)
		{
			return false;
		}
		if (HideLevelUI != _1.HideLevelUI)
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
		if (UnrealSceneID != 0)
		{
			num ^= UnrealSceneID.GetHashCode();
		}
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
		}
		if (HideAINPC != 0)
		{
			num ^= HideAINPC.GetHashCode();
		}
		if (HideLevelNPC != 0)
		{
			num ^= HideLevelNPC.GetHashCode();
		}
		if (HideLevelUI != 0)
		{
			num ^= HideLevelUI.GetHashCode();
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
		if (UnrealSceneID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UnrealSceneID);
		}
		if (Time != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Time);
		}
		if (HideAINPC != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(HideAINPC);
		}
		if (HideLevelNPC != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(HideLevelNPC);
		}
		if (HideLevelUI != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(HideLevelUI);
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
		if (UnrealSceneID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnrealSceneID);
		}
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Time);
		}
		if (HideAINPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HideAINPC);
		}
		if (HideLevelNPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HideLevelNPC);
		}
		if (HideLevelUI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HideLevelUI);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLiBaiSceneDramaInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.UnrealSceneID != 0)
			{
				UnrealSceneID = _1.UnrealSceneID;
			}
			if (_1.Time != 0)
			{
				Time = _1.Time;
			}
			if (_1.HideAINPC != 0)
			{
				HideAINPC = _1.HideAINPC;
			}
			if (_1.HideLevelNPC != 0)
			{
				HideLevelNPC = _1.HideLevelNPC;
			}
			if (_1.HideLevelUI != 0)
			{
				HideLevelUI = _1.HideLevelUI;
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
				UnrealSceneID = _1.ReadInt32();
				break;
			case 32u:
				Time = _1.ReadInt32();
				break;
			case 40u:
				HideAINPC = _1.ReadInt32();
				break;
			case 48u:
				HideLevelNPC = _1.ReadInt32();
				break;
			case 56u:
				HideLevelUI = _1.ReadInt32();
				break;
			}
		}
	}
}

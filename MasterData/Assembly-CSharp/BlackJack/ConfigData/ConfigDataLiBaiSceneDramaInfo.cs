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
	public ConfigDataLiBaiSceneDramaInfo(ConfigDataLiBaiSceneDramaInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnrealSceneID_ = p1.UnrealSceneID_;
		Time_ = p1.Time_;
		HideAINPC_ = p1.HideAINPC_;
		HideLevelNPC_ = p1.HideLevelNPC_;
		HideLevelUI_ = p1.HideLevelUI_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLiBaiSceneDramaInfo Clone()
	{
		return new ConfigDataLiBaiSceneDramaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataLiBaiSceneDramaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLiBaiSceneDramaInfo p1)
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
		if (UnrealSceneID != p1.UnrealSceneID)
		{
			return false;
		}
		if (Time != p1.Time)
		{
			return false;
		}
		if (HideAINPC != p1.HideAINPC)
		{
			return false;
		}
		if (HideLevelNPC != p1.HideLevelNPC)
		{
			return false;
		}
		if (HideLevelUI != p1.HideLevelUI)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (UnrealSceneID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(UnrealSceneID);
		}
		if (Time != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Time);
		}
		if (HideAINPC != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(HideAINPC);
		}
		if (HideLevelNPC != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(HideLevelNPC);
		}
		if (HideLevelUI != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(HideLevelUI);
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
	public void MergeFrom(ConfigDataLiBaiSceneDramaInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.UnrealSceneID != 0)
			{
				UnrealSceneID = p1.UnrealSceneID;
			}
			if (p1.Time != 0)
			{
				Time = p1.Time;
			}
			if (p1.HideAINPC != 0)
			{
				HideAINPC = p1.HideAINPC;
			}
			if (p1.HideLevelNPC != 0)
			{
				HideLevelNPC = p1.HideLevelNPC;
			}
			if (p1.HideLevelUI != 0)
			{
				HideLevelUI = p1.HideLevelUI;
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
				UnrealSceneID = p1.ReadInt32();
				break;
			case 32u:
				Time = p1.ReadInt32();
				break;
			case 40u:
				HideAINPC = p1.ReadInt32();
				break;
			case 48u:
				HideLevelNPC = p1.ReadInt32();
				break;
			case 56u:
				HideLevelUI = p1.ReadInt32();
				break;
			}
		}
	}
}

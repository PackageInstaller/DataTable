using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDunHuangMuralPaintInfo : IMessage<ConfigDataDunHuangMuralPaintInfo>, IMessage, IEquatable<ConfigDataDunHuangMuralPaintInfo>, IDeepCloneable<ConfigDataDunHuangMuralPaintInfo>
{
	public List<int> RegionIds = new List<int>();

	private static readonly MessageParser<ConfigDataDunHuangMuralPaintInfo> _parser = new MessageParser<ConfigDataDunHuangMuralPaintInfo>(() => new ConfigDataDunHuangMuralPaintInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PaintUnlockFieldNumber = 3;

	private static readonly FieldCodec<DunHuangPaintUnlockInfo> _repeated_PaintUnlock_codec = FieldCodec.ForMessage(26u, DunHuangPaintUnlockInfo.Parser);

	private RepeatedField<DunHuangPaintUnlockInfo> PaintUnlock_ = CommonFields.DefaultDunHuangPaintUnlockInfos;

	public const int NeedColorInfosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NeedColorInfos_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NeedColorInfos_ = CommonFields.DefaultInts;

	public const int PrefabLabelFieldNumber = 5;

	private string PrefabLabel_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDunHuangMuralPaintInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDunHuangMuralPaintInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<DunHuangPaintUnlockInfo> PaintUnlock => PaintUnlock_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NeedColorInfos => NeedColorInfos_;

	[DebuggerNonUserCode]
	public string PrefabLabel
	{
		get
		{
			return PrefabLabel_;
		}
		set
		{
			PrefabLabel_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralPaintInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralPaintInfo(ConfigDataDunHuangMuralPaintInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PaintUnlock_ = p1.PaintUnlock_.Clone();
		NeedColorInfos_ = p1.NeedColorInfos_.Clone();
		PrefabLabel_ = p1.PrefabLabel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralPaintInfo Clone()
	{
		return new ConfigDataDunHuangMuralPaintInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDunHuangMuralPaintInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralPaintInfo p1)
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
		if (!PaintUnlock_.Equals(p1.PaintUnlock_))
		{
			return false;
		}
		if (!NeedColorInfos_.Equals(p1.NeedColorInfos_))
		{
			return false;
		}
		if (PrefabLabel != p1.PrefabLabel)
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
		num ^= PaintUnlock_.GetHashCode();
		num ^= NeedColorInfos_.GetHashCode();
		if (PrefabLabel.Length != 0)
		{
			num ^= PrefabLabel.GetHashCode();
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
		PaintUnlock_.WriteTo(p1, _repeated_PaintUnlock_codec);
		NeedColorInfos_.WriteTo(p1, _repeated_NeedColorInfos_codec);
		if (PrefabLabel.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(PrefabLabel);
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
		num += PaintUnlock_.CalculateSize(_repeated_PaintUnlock_codec);
		num += NeedColorInfos_.CalculateSize(_repeated_NeedColorInfos_codec);
		if (PrefabLabel.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PrefabLabel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDunHuangMuralPaintInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PaintUnlock_ == CommonFields.DefaultDunHuangPaintUnlockInfos)
		{
			PaintUnlock_ = CommonFields.TempDunHuangPaintUnlockInfos;
			PaintUnlock_.Add(p1.PaintUnlock_);
			if (PaintUnlock_.Count != 0)
			{
				CommonFields.TempDunHuangPaintUnlockInfos = new RepeatedField<DunHuangPaintUnlockInfo>();
			}
			else
			{
				PaintUnlock_ = CommonFields.DefaultDunHuangPaintUnlockInfos;
			}
		}
		else
		{
			PaintUnlock_.Add(p1.PaintUnlock_);
		}
		if (NeedColorInfos_ == CommonFields.DefaultInts)
		{
			NeedColorInfos_ = CommonFields.TempInts;
			NeedColorInfos_.Add(p1.NeedColorInfos_);
			if (NeedColorInfos_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NeedColorInfos_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NeedColorInfos_.Add(p1.NeedColorInfos_);
		}
		if (p1.PrefabLabel.Length != 0)
		{
			PrefabLabel = p1.PrefabLabel;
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
				if (PaintUnlock_ == CommonFields.DefaultDunHuangPaintUnlockInfos)
				{
					PaintUnlock_ = CommonFields.TempDunHuangPaintUnlockInfos;
					PaintUnlock_.AddEntriesFrom(p1, _repeated_PaintUnlock_codec);
					if (PaintUnlock_.Count != 0)
					{
						CommonFields.TempDunHuangPaintUnlockInfos = new RepeatedField<DunHuangPaintUnlockInfo>();
					}
					else
					{
						PaintUnlock_ = CommonFields.DefaultDunHuangPaintUnlockInfos;
					}
				}
				else
				{
					PaintUnlock_.AddEntriesFrom(p1, _repeated_PaintUnlock_codec);
				}
				break;
			case 32u:
			case 34u:
				if (NeedColorInfos_ == CommonFields.DefaultInts)
				{
					NeedColorInfos_ = CommonFields.TempInts;
					NeedColorInfos_.AddEntriesFrom(p1, _repeated_NeedColorInfos_codec);
					if (NeedColorInfos_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NeedColorInfos_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NeedColorInfos_.AddEntriesFrom(p1, _repeated_NeedColorInfos_codec);
				}
				break;
			case 42u:
				PrefabLabel = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

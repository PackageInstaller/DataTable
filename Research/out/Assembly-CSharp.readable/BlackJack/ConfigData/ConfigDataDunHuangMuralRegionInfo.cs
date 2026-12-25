using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDunHuangMuralRegionInfo : IMessage<ConfigDataDunHuangMuralRegionInfo>, IMessage, IEquatable<ConfigDataDunHuangMuralRegionInfo>, IDeepCloneable<ConfigDataDunHuangMuralRegionInfo>
{
	private static readonly MessageParser<ConfigDataDunHuangMuralRegionInfo> _parser = new MessageParser<ConfigDataDunHuangMuralRegionInfo>(() => new ConfigDataDunHuangMuralRegionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BelongPaintFieldNumber = 3;

	private int BelongPaint_;

	public const int DefaultRGBFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DefaultRGB_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DefaultRGB_ = CommonFields.DefaultInts;

	public const int PrefabLabelFieldNumber = 5;

	private string PrefabLabel_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDunHuangMuralRegionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDunHuangMuralRegionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BelongPaint
	{
		get
		{
			return BelongPaint_;
		}
		set
		{
			BelongPaint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DefaultRGB => DefaultRGB_;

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
	public ConfigDataDunHuangMuralRegionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralRegionInfo(ConfigDataDunHuangMuralRegionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BelongPaint_ = p1.BelongPaint_;
		DefaultRGB_ = p1.DefaultRGB_.Clone();
		PrefabLabel_ = p1.PrefabLabel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralRegionInfo Clone()
	{
		return new ConfigDataDunHuangMuralRegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDunHuangMuralRegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralRegionInfo p1)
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
		if (BelongPaint != p1.BelongPaint)
		{
			return false;
		}
		if (!DefaultRGB_.Equals(p1.DefaultRGB_))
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
		if (BelongPaint != 0)
		{
			num ^= BelongPaint.GetHashCode();
		}
		num ^= DefaultRGB_.GetHashCode();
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
		if (BelongPaint != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BelongPaint);
		}
		DefaultRGB_.WriteTo(p1, _repeated_DefaultRGB_codec);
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
		if (BelongPaint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BelongPaint);
		}
		num += DefaultRGB_.CalculateSize(_repeated_DefaultRGB_codec);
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
	public void MergeFrom(ConfigDataDunHuangMuralRegionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BelongPaint != 0)
		{
			BelongPaint = p1.BelongPaint;
		}
		if (DefaultRGB_ == CommonFields.DefaultInts)
		{
			DefaultRGB_ = CommonFields.TempInts;
			DefaultRGB_.Add(p1.DefaultRGB_);
			if (DefaultRGB_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefaultRGB_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefaultRGB_.Add(p1.DefaultRGB_);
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
			case 24u:
				BelongPaint = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DefaultRGB_ == CommonFields.DefaultInts)
				{
					DefaultRGB_ = CommonFields.TempInts;
					DefaultRGB_.AddEntriesFrom(p1, _repeated_DefaultRGB_codec);
					if (DefaultRGB_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefaultRGB_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefaultRGB_.AddEntriesFrom(p1, _repeated_DefaultRGB_codec);
				}
				break;
			case 42u:
				PrefabLabel = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}

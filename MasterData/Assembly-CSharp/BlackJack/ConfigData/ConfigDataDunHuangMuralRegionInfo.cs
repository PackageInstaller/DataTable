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
	public ConfigDataDunHuangMuralRegionInfo(ConfigDataDunHuangMuralRegionInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BelongPaint_ = _1.BelongPaint_;
		DefaultRGB_ = _1.DefaultRGB_.Clone();
		PrefabLabel_ = _1.PrefabLabel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDunHuangMuralRegionInfo Clone()
	{
		return new ConfigDataDunHuangMuralRegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDunHuangMuralRegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDunHuangMuralRegionInfo _1)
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
		if (BelongPaint != _1.BelongPaint)
		{
			return false;
		}
		if (!DefaultRGB_.Equals(_1.DefaultRGB_))
		{
			return false;
		}
		if (PrefabLabel != _1.PrefabLabel)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BelongPaint != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BelongPaint);
		}
		DefaultRGB_.WriteTo(_1, _repeated_DefaultRGB_codec);
		if (PrefabLabel.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(PrefabLabel);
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
	public void MergeFrom(ConfigDataDunHuangMuralRegionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BelongPaint != 0)
		{
			BelongPaint = _1.BelongPaint;
		}
		if (DefaultRGB_ == CommonFields.DefaultInts)
		{
			DefaultRGB_ = CommonFields.TempInts;
			DefaultRGB_.Add(_1.DefaultRGB_);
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
			DefaultRGB_.Add(_1.DefaultRGB_);
		}
		if (_1.PrefabLabel.Length != 0)
		{
			PrefabLabel = _1.PrefabLabel;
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
			case 24u:
				BelongPaint = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DefaultRGB_ == CommonFields.DefaultInts)
				{
					DefaultRGB_ = CommonFields.TempInts;
					DefaultRGB_.AddEntriesFrom(_1, _repeated_DefaultRGB_codec);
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
					DefaultRGB_.AddEntriesFrom(_1, _repeated_DefaultRGB_codec);
				}
				break;
			case 42u:
				PrefabLabel = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}

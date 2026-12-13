using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDunHuangMuralRegionInfo : IMessage<ProDunHuangMuralRegionInfo>, IMessage, IEquatable<ProDunHuangMuralRegionInfo>, IDeepCloneable<ProDunHuangMuralRegionInfo>
{
	private static readonly MessageParser<ProDunHuangMuralRegionInfo> _parser = new MessageParser<ProDunHuangMuralRegionInfo>(() => new ProDunHuangMuralRegionInfo());

	private UnknownFieldSet _unknownFields;

	public const int RegionIdFieldNumber = 1;

	private int RegionId_;

	public const int SelectedColorIdFieldNumber = 2;

	private int SelectedColorId_;

	public const int CurrentColorFieldNumber = 3;

	private ProDunHuangPaintColorRGBInfo CurrentColor_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDunHuangMuralRegionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DunHuangMuralReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RegionId
	{
		get
		{
			return RegionId_;
		}
		set
		{
			RegionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectedColorId
	{
		get
		{
			return SelectedColorId_;
		}
		set
		{
			SelectedColorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDunHuangPaintColorRGBInfo CurrentColor
	{
		get
		{
			return CurrentColor_;
		}
		set
		{
			CurrentColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralRegionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralRegionInfo(ProDunHuangMuralRegionInfo _1)
		: this()
	{
		RegionId_ = _1.RegionId_;
		SelectedColorId_ = _1.SelectedColorId_;
		CurrentColor_ = ((_1.CurrentColor_ != null) ? _1.CurrentColor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralRegionInfo Clone()
	{
		return new ProDunHuangMuralRegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDunHuangMuralRegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDunHuangMuralRegionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RegionId != _1.RegionId)
		{
			return false;
		}
		if (SelectedColorId != _1.SelectedColorId)
		{
			return false;
		}
		if (!object.Equals(CurrentColor, _1.CurrentColor))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RegionId != 0)
		{
			num ^= RegionId.GetHashCode();
		}
		if (SelectedColorId != 0)
		{
			num ^= SelectedColorId.GetHashCode();
		}
		if (CurrentColor_ != null)
		{
			num ^= CurrentColor.GetHashCode();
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
		if (RegionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RegionId);
		}
		if (SelectedColorId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SelectedColorId);
		}
		if (CurrentColor_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CurrentColor);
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
		if (RegionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RegionId);
		}
		if (SelectedColorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedColorId);
		}
		if (CurrentColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CurrentColor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDunHuangMuralRegionInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.RegionId != 0)
		{
			RegionId = _1.RegionId;
		}
		if (_1.SelectedColorId != 0)
		{
			SelectedColorId = _1.SelectedColorId;
		}
		if (_1.CurrentColor_ != null)
		{
			if (CurrentColor_ == null)
			{
				CurrentColor_ = new ProDunHuangPaintColorRGBInfo();
			}
			CurrentColor.MergeFrom(_1.CurrentColor);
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
			case 8u:
				RegionId = _1.ReadInt32();
				break;
			case 16u:
				SelectedColorId = _1.ReadInt32();
				break;
			case 26u:
				if (CurrentColor_ == null)
				{
					CurrentColor_ = new ProDunHuangPaintColorRGBInfo();
				}
				_1.ReadMessage(CurrentColor_);
				break;
			}
		}
	}
}

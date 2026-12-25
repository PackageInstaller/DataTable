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
	public ProDunHuangMuralRegionInfo(ProDunHuangMuralRegionInfo p1)
		: this()
	{
		RegionId_ = p1.RegionId_;
		SelectedColorId_ = p1.SelectedColorId_;
		CurrentColor_ = ((p1.CurrentColor_ != null) ? p1.CurrentColor_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDunHuangMuralRegionInfo Clone()
	{
		return new ProDunHuangMuralRegionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDunHuangMuralRegionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDunHuangMuralRegionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RegionId != p1.RegionId)
		{
			return false;
		}
		if (SelectedColorId != p1.SelectedColorId)
		{
			return false;
		}
		if (!object.Equals(CurrentColor, p1.CurrentColor))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RegionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RegionId);
		}
		if (SelectedColorId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelectedColorId);
		}
		if (CurrentColor_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CurrentColor);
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
	public void MergeFrom(ProDunHuangMuralRegionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.RegionId != 0)
		{
			RegionId = p1.RegionId;
		}
		if (p1.SelectedColorId != 0)
		{
			SelectedColorId = p1.SelectedColorId;
		}
		if (p1.CurrentColor_ != null)
		{
			if (CurrentColor_ == null)
			{
				CurrentColor_ = new ProDunHuangPaintColorRGBInfo();
			}
			CurrentColor.MergeFrom(p1.CurrentColor);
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
			case 8u:
				RegionId = p1.ReadInt32();
				break;
			case 16u:
				SelectedColorId = p1.ReadInt32();
				break;
			case 26u:
				if (CurrentColor_ == null)
				{
					CurrentColor_ = new ProDunHuangPaintColorRGBInfo();
				}
				p1.ReadMessage(CurrentColor_);
				break;
			}
		}
	}
}

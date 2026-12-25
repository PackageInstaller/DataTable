using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSoulRemakeWaitSelectItemInfo : IMessage<ProSoulRemakeWaitSelectItemInfo>, IMessage, IEquatable<ProSoulRemakeWaitSelectItemInfo>, IDeepCloneable<ProSoulRemakeWaitSelectItemInfo>
{
	private static readonly MessageParser<ProSoulRemakeWaitSelectItemInfo> _parser = new MessageParser<ProSoulRemakeWaitSelectItemInfo>(() => new ProSoulRemakeWaitSelectItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int BagItemInfoFieldNumber = 1;

	private ProBagItemInfo BagItemInfo_;

	public const int IsNewFieldNumber = 2;

	private bool IsNew_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSoulRemakeWaitSelectItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(61);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBagItemInfo BagItemInfo
	{
		get
		{
			return BagItemInfo_;
		}
		set
		{
			BagItemInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsNew
	{
		get
		{
			return IsNew_;
		}
		set
		{
			IsNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSoulRemakeWaitSelectItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSoulRemakeWaitSelectItemInfo(ProSoulRemakeWaitSelectItemInfo p1)
		: this()
	{
		BagItemInfo_ = ((p1.BagItemInfo_ != null) ? p1.BagItemInfo_.Clone() : null);
		IsNew_ = p1.IsNew_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulRemakeWaitSelectItemInfo Clone()
	{
		return new ProSoulRemakeWaitSelectItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSoulRemakeWaitSelectItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulRemakeWaitSelectItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BagItemInfo, p1.BagItemInfo))
		{
			return false;
		}
		if (IsNew != p1.IsNew)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BagItemInfo_ != null)
		{
			num ^= BagItemInfo.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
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
		if (BagItemInfo_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BagItemInfo);
		}
		if (IsNew)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsNew);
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
		if (BagItemInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BagItemInfo);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSoulRemakeWaitSelectItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BagItemInfo_ != null)
		{
			if (BagItemInfo_ == null)
			{
				BagItemInfo_ = new ProBagItemInfo();
			}
			BagItemInfo.MergeFrom(p1.BagItemInfo);
		}
		if (p1.IsNew)
		{
			IsNew = p1.IsNew;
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
			case 10u:
				if (BagItemInfo_ == null)
				{
					BagItemInfo_ = new ProBagItemInfo();
				}
				p1.ReadMessage(BagItemInfo_);
				break;
			case 16u:
				IsNew = p1.ReadBool();
				break;
			}
		}
	}
}

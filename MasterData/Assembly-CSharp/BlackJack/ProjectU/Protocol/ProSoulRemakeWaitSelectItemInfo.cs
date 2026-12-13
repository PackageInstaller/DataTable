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
	public ProSoulRemakeWaitSelectItemInfo(ProSoulRemakeWaitSelectItemInfo _1)
		: this()
	{
		BagItemInfo_ = ((_1.BagItemInfo_ != null) ? _1.BagItemInfo_.Clone() : null);
		IsNew_ = _1.IsNew_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSoulRemakeWaitSelectItemInfo Clone()
	{
		return new ProSoulRemakeWaitSelectItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSoulRemakeWaitSelectItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSoulRemakeWaitSelectItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BagItemInfo, _1.BagItemInfo))
		{
			return false;
		}
		if (IsNew != _1.IsNew)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BagItemInfo_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BagItemInfo);
		}
		if (IsNew)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsNew);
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
	public void MergeFrom(ProSoulRemakeWaitSelectItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BagItemInfo_ != null)
		{
			if (BagItemInfo_ == null)
			{
				BagItemInfo_ = new ProBagItemInfo();
			}
			BagItemInfo.MergeFrom(_1.BagItemInfo);
		}
		if (_1.IsNew)
		{
			IsNew = _1.IsNew;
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
			case 10u:
				if (BagItemInfo_ == null)
				{
					BagItemInfo_ = new ProBagItemInfo();
				}
				_1.ReadMessage(BagItemInfo_);
				break;
			case 16u:
				IsNew = _1.ReadBool();
				break;
			}
		}
	}
}

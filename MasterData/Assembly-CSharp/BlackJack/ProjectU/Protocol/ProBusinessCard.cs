using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBusinessCard : IMessage<ProBusinessCard>, IMessage, IEquatable<ProBusinessCard>, IDeepCloneable<ProBusinessCard>
{
	private static readonly MessageParser<ProBusinessCard> _parser = new MessageParser<ProBusinessCard>(() => new ProBusinessCard());

	private UnknownFieldSet _unknownFields;

	public const int SummaryFieldNumber = 1;

	private ProUserSummary Summary_;

	public const int DetailInfoFieldNumber = 2;

	private ProPlayerDetailInfo DetailInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBusinessCard> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(90);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary Summary
	{
		get
		{
			return Summary_;
		}
		set
		{
			Summary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerDetailInfo DetailInfo
	{
		get
		{
			return DetailInfo_;
		}
		set
		{
			DetailInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBusinessCard()
	{
	}

	[DebuggerNonUserCode]
	public ProBusinessCard(ProBusinessCard p1)
		: this()
	{
		Summary_ = ((p1.Summary_ != null) ? p1.Summary_.Clone() : null);
		DetailInfo_ = ((p1.DetailInfo_ != null) ? p1.DetailInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBusinessCard Clone()
	{
		return new ProBusinessCard(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBusinessCard);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBusinessCard p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(Summary, p1.Summary))
		{
			return false;
		}
		if (!object.Equals(DetailInfo, p1.DetailInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Summary_ != null)
		{
			num ^= Summary.GetHashCode();
		}
		if (DetailInfo_ != null)
		{
			num ^= DetailInfo.GetHashCode();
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
		if (Summary_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(Summary);
		}
		if (DetailInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(DetailInfo);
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
		if (Summary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Summary);
		}
		if (DetailInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DetailInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBusinessCard p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProUserSummary();
			}
			Summary.MergeFrom(p1.Summary);
		}
		if (p1.DetailInfo_ != null)
		{
			if (DetailInfo_ == null)
			{
				DetailInfo_ = new ProPlayerDetailInfo();
			}
			DetailInfo.MergeFrom(p1.DetailInfo);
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
				if (Summary_ == null)
				{
					Summary_ = new ProUserSummary();
				}
				p1.ReadMessage(Summary_);
				break;
			case 18u:
				if (DetailInfo_ == null)
				{
					DetailInfo_ = new ProPlayerDetailInfo();
				}
				p1.ReadMessage(DetailInfo_);
				break;
			}
		}
	}
}

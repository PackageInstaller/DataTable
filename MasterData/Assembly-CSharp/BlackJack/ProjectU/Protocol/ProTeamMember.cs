using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTeamMember : IMessage<ProTeamMember>, IMessage, IEquatable<ProTeamMember>, IDeepCloneable<ProTeamMember>
{
	private static readonly MessageParser<ProTeamMember> _parser = new MessageParser<ProTeamMember>(() => new ProTeamMember());

	private UnknownFieldSet _unknownFields;

	public const int SummaryFieldNumber = 1;

	private ProTeamSummary Summary_;

	public const int PositionFieldNumber = 3;

	private int Position_;

	public const int IsReadyFieldNumber = 4;

	private bool IsReady_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTeamMember> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(119);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProTeamSummary Summary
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
	public int Position
	{
		get
		{
			return Position_;
		}
		set
		{
			Position_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsReady
	{
		get
		{
			return IsReady_;
		}
		set
		{
			IsReady_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTeamMember()
	{
	}

	[DebuggerNonUserCode]
	public ProTeamMember(ProTeamMember p1)
		: this()
	{
		Summary_ = ((p1.Summary_ != null) ? p1.Summary_.Clone() : null);
		Position_ = p1.Position_;
		IsReady_ = p1.IsReady_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamMember Clone()
	{
		return new ProTeamMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTeamMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamMember p1)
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
		if (Position != p1.Position)
		{
			return false;
		}
		if (IsReady != p1.IsReady)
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
		if (Position != 0)
		{
			num ^= Position.GetHashCode();
		}
		if (IsReady)
		{
			num ^= IsReady.GetHashCode();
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
		if (Position != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Position);
		}
		if (IsReady)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsReady);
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
		if (Position != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Position);
		}
		if (IsReady)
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
	public void MergeFrom(ProTeamMember p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProTeamSummary();
			}
			Summary.MergeFrom(p1.Summary);
		}
		if (p1.Position != 0)
		{
			Position = p1.Position;
		}
		if (p1.IsReady)
		{
			IsReady = p1.IsReady;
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
					Summary_ = new ProTeamSummary();
				}
				p1.ReadMessage(Summary_);
				break;
			case 24u:
				Position = p1.ReadInt32();
				break;
			case 32u:
				IsReady = p1.ReadBool();
				break;
			}
		}
	}
}

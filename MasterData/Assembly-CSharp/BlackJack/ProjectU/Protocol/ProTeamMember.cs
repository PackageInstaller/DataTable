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
	public ProTeamMember(ProTeamMember _1)
		: this()
	{
		Summary_ = ((_1.Summary_ != null) ? _1.Summary_.Clone() : null);
		Position_ = _1.Position_;
		IsReady_ = _1.IsReady_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamMember Clone()
	{
		return new ProTeamMember(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTeamMember);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamMember _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Summary, _1.Summary))
		{
			return false;
		}
		if (Position != _1.Position)
		{
			return false;
		}
		if (IsReady != _1.IsReady)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Summary_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Summary);
		}
		if (Position != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Position);
		}
		if (IsReady)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsReady);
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
	public void MergeFrom(ProTeamMember _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Summary_ != null)
		{
			if (Summary_ == null)
			{
				Summary_ = new ProTeamSummary();
			}
			Summary.MergeFrom(_1.Summary);
		}
		if (_1.Position != 0)
		{
			Position = _1.Position;
		}
		if (_1.IsReady)
		{
			IsReady = _1.IsReady;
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
				if (Summary_ == null)
				{
					Summary_ = new ProTeamSummary();
				}
				_1.ReadMessage(Summary_);
				break;
			case 24u:
				Position = _1.ReadInt32();
				break;
			case 32u:
				IsReady = _1.ReadBool();
				break;
			}
		}
	}
}

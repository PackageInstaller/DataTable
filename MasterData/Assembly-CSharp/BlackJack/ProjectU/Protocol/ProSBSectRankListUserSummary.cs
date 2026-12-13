using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectRankListUserSummary : IMessage<ProSBSectRankListUserSummary>, IMessage, IEquatable<ProSBSectRankListUserSummary>, IDeepCloneable<ProSBSectRankListUserSummary>
{
	private static readonly MessageParser<ProSBSectRankListUserSummary> _parser = new MessageParser<ProSBSectRankListUserSummary>(() => new ProSBSectRankListUserSummary());

	private UnknownFieldSet _unknownFields;

	public const int UserSummaryFieldNumber = 1;

	private ProUserSummary UserSummary_;

	public const int RankFieldNumber = 2;

	private int Rank_;

	public const int ForceFieldNumber = 3;

	private int Force_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectRankListUserSummary> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProUserSummary UserSummary
	{
		get
		{
			return UserSummary_;
		}
		set
		{
			UserSummary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rank
	{
		get
		{
			return Rank_;
		}
		set
		{
			Rank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Force
	{
		get
		{
			return Force_;
		}
		set
		{
			Force_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary(ProSBSectRankListUserSummary _1)
		: this()
	{
		UserSummary_ = ((_1.UserSummary_ != null) ? _1.UserSummary_.Clone() : null);
		Rank_ = _1.Rank_;
		Force_ = _1.Force_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectRankListUserSummary Clone()
	{
		return new ProSBSectRankListUserSummary(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectRankListUserSummary);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(UserSummary, _1.UserSummary))
		{
			return false;
		}
		if (Rank != _1.Rank)
		{
			return false;
		}
		if (Force != _1.Force)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserSummary_ != null)
		{
			num ^= UserSummary.GetHashCode();
		}
		if (Rank != 0)
		{
			num ^= Rank.GetHashCode();
		}
		if (Force != 0)
		{
			num ^= Force.GetHashCode();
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
		if (UserSummary_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(UserSummary);
		}
		if (Rank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Rank);
		}
		if (Force != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Force);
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
		if (UserSummary_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserSummary);
		}
		if (Rank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rank);
		}
		if (Force != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Force);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.UserSummary_ != null)
		{
			if (UserSummary_ == null)
			{
				UserSummary_ = new ProUserSummary();
			}
			UserSummary.MergeFrom(_1.UserSummary);
		}
		if (_1.Rank != 0)
		{
			Rank = _1.Rank;
		}
		if (_1.Force != 0)
		{
			Force = _1.Force;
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
				if (UserSummary_ == null)
				{
					UserSummary_ = new ProUserSummary();
				}
				_1.ReadMessage(UserSummary_);
				break;
			case 16u:
				Rank = _1.ReadInt32();
				break;
			case 24u:
				Force = _1.ReadInt32();
				break;
			}
		}
	}
}

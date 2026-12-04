using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class InfinitePoiMainTowerInfo : IMessage<InfinitePoiMainTowerInfo>, IMessage, IEquatable<InfinitePoiMainTowerInfo>, IDeepCloneable<InfinitePoiMainTowerInfo>
{
	private static readonly MessageParser<InfinitePoiMainTowerInfo> _parser = new MessageParser<InfinitePoiMainTowerInfo>(() => new InfinitePoiMainTowerInfo());

	private UnknownFieldSet _unknownFields;

	public const int ScoreFieldNumber = 1;

	private int score_;

	public const int PassFieldNumber = 2;

	private bool pass_;

	[DebuggerNonUserCode]
	public static MessageParser<InfinitePoiMainTowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InfinitePoiMainTowerInfo()
	{
	}

	[DebuggerNonUserCode]
	public InfinitePoiMainTowerInfo(InfinitePoiMainTowerInfo other)
		: this()
	{
		score_ = other.score_;
		pass_ = other.pass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public InfinitePoiMainTowerInfo Clone()
	{
		return new InfinitePoiMainTowerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as InfinitePoiMainTowerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(InfinitePoiMainTowerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Score != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Score);
		}
		if (Pass)
		{
			output.WriteRawTag(16);
			output.WriteBool(Pass);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Pass)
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
	public void MergeFrom(InfinitePoiMainTowerInfo other)
	{
		if (other != null)
		{
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Score = input.ReadInt32();
				break;
			case 16u:
				Pass = input.ReadBool();
				break;
			}
		}
	}
}

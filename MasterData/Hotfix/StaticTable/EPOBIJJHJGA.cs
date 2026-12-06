using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPOBIJJHJGA : FNJFJGIKAEC, IMessage<EPOBIJJHJGA>, IMessage, IEquatable<EPOBIJJHJGA>, IDeepCloneable<EPOBIJJHJGA>
{
	private static readonly MessageParser<EPOBIJJHJGA> MMNJJHHIGGP = new MessageParser<EPOBIJJHJGA>(() => new EPOBIJJHJGA());

	public const int OMPMJHAMKDA = 1;

	private uint MHDBDPPPOCD;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EPOBIJJHJGA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CGEDDMCHJBL
	{
		get
		{
			return MHDBDPPPOCD;
		}
		set
		{
			MHDBDPPPOCD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPOBIJJHJGA);
	}

	[DebuggerNonUserCode]
	public EPOBIJJHJGA Clone()
	{
		return new EPOBIJJHJGA(this);
	}

	[DebuggerNonUserCode]
	public EPOBIJJHJGA(EPOBIJJHJGA FAGMGGJEEDO)
		: this()
	{
		MHDBDPPPOCD = FAGMGGJEEDO.MHDBDPPPOCD;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CGEDDMCHJBL != 0)
		{
			num ^= CGEDDMCHJBL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CGEDDMCHJBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGEDDMCHJBL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EPOBIJJHJGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CGEDDMCHJBL != FAGMGGJEEDO.CGEDDMCHJBL)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				CGEDDMCHJBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return CGEDDMCHJBL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPOBIJJHJGA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CGEDDMCHJBL != 0)
			{
				CGEDDMCHJBL = FAGMGGJEEDO.CGEDDMCHJBL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public EPOBIJJHJGA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CGEDDMCHJBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CGEDDMCHJBL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}

using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class COFGEIDIHDM : FNJFJGIKAEC, IMessage<COFGEIDIHDM>, IMessage, IEquatable<COFGEIDIHDM>, IDeepCloneable<COFGEIDIHDM>
{
	private static readonly MessageParser<COFGEIDIHDM> MMNJJHHIGGP = new MessageParser<COFGEIDIHDM>(() => new COFGEIDIHDM());

	public const int FLFOIOBHBNG = 1;

	private uint KOFGMPLENHC;

	public const int KODPJJEPFAD = 2;

	private static readonly FieldCodec<uint> CGNIKCJOJBD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HKCOBFLGPMC = new RepeatedField<uint>();

	public const int HJAOMBKHNMB = 3;

	private static readonly FieldCodec<uint> GKILOKPIAFD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> INMOACEACJM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<COFGEIDIHDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOccupyGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BBEKEBJGJGJ
	{
		get
		{
			return KOFGMPLENHC;
		}
		set
		{
			KOFGMPLENHC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGANCIMPHNK => HKCOBFLGPMC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OLEACPBGPIB => INMOACEACJM;

	public uint ECLELPKIONA => BBEKEBJGJGJ;

	public RepeatedField<uint> FHPEIBHNCNJ => IGANCIMPHNK;

	public RepeatedField<uint> ODKPJDPIGOE => OLEACPBGPIB;

	[DebuggerNonUserCode]
	public COFGEIDIHDM Clone()
	{
		return new COFGEIDIHDM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BBEKEBJGJGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBEKEBJGJGJ);
		}
		num += HKCOBFLGPMC.CalculateSize(CGNIKCJOJBD);
		return num + INMOACEACJM.CalculateSize(GKILOKPIAFD);
	}

	[DebuggerNonUserCode]
	public COFGEIDIHDM(COFGEIDIHDM FAGMGGJEEDO)
		: this()
	{
		KOFGMPLENHC = FAGMGGJEEDO.KOFGMPLENHC;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC.Clone();
		INMOACEACJM = FAGMGGJEEDO.INMOACEACJM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(COFGEIDIHDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BBEKEBJGJGJ != FAGMGGJEEDO.BBEKEBJGJGJ)
		{
			return false;
		}
		if (!HKCOBFLGPMC.Equals(FAGMGGJEEDO.HKCOBFLGPMC))
		{
			return false;
		}
		if (!INMOACEACJM.Equals(FAGMGGJEEDO.INMOACEACJM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COFGEIDIHDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BBEKEBJGJGJ != 0)
			{
				BBEKEBJGJGJ = FAGMGGJEEDO.BBEKEBJGJGJ;
			}
			HKCOBFLGPMC.Add(FAGMGGJEEDO.HKCOBFLGPMC);
			INMOACEACJM.Add(FAGMGGJEEDO.INMOACEACJM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BBEKEBJGJGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BBEKEBJGJGJ);
		}
		HKCOBFLGPMC.WriteTo(PIDKCNDGKEF, CGNIKCJOJBD);
		INMOACEACJM.WriteTo(PIDKCNDGKEF, GKILOKPIAFD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BBEKEBJGJGJ != 0)
		{
			num ^= BBEKEBJGJGJ.GetHashCode();
		}
		num ^= HKCOBFLGPMC.GetHashCode();
		return num ^ INMOACEACJM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public COFGEIDIHDM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BBEKEBJGJGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HKCOBFLGPMC.AddEntriesFrom(NJLELAOLJLP, CGNIKCJOJBD);
				break;
			case 24u:
			case 26u:
				INMOACEACJM.AddEntriesFrom(NJLELAOLJLP, GKILOKPIAFD);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BBEKEBJGJGJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COFGEIDIHDM);
	}
}

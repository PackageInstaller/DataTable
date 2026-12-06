using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJDOOCKADHB : FNJFJGIKAEC, IMessage<FJDOOCKADHB>, IMessage, IEquatable<FJDOOCKADHB>, IDeepCloneable<FJDOOCKADHB>
{
	private static readonly MessageParser<FJDOOCKADHB> MMNJJHHIGGP = new MessageParser<FJDOOCKADHB>(() => new FJDOOCKADHB());

	public const int PGBEPHMLAHB = 1;

	private uint GCOPAPDHFMH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FJDOOCKADHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2SceneReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DOFBDHPABJD
	{
		get
		{
			return GCOPAPDHFMH;
		}
		set
		{
			GCOPAPDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DOFBDHPABJD != 0)
		{
			num ^= DOFBDHPABJD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJDOOCKADHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DOFBDHPABJD != 0)
			{
				DOFBDHPABJD = FAGMGGJEEDO.DOFBDHPABJD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DOFBDHPABJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOFBDHPABJD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(FJDOOCKADHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DOFBDHPABJD != FAGMGGJEEDO.DOFBDHPABJD)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DOFBDHPABJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DOFBDHPABJD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public FJDOOCKADHB()
	{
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
				DOFBDHPABJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FJDOOCKADHB(FJDOOCKADHB FAGMGGJEEDO)
		: this()
	{
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJDOOCKADHB);
	}

	public override long GetID()
	{
		return DOFBDHPABJD;
	}

	[DebuggerNonUserCode]
	public FJDOOCKADHB Clone()
	{
		return new FJDOOCKADHB(this);
	}
}

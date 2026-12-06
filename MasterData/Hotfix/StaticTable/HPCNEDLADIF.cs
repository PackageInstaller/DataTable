using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPCNEDLADIF : FNJFJGIKAEC, IMessage<HPCNEDLADIF>, IMessage, IEquatable<HPCNEDLADIF>, IDeepCloneable<HPCNEDLADIF>
{
	private static readonly MessageParser<HPCNEDLADIF> MMNJJHHIGGP = new MessageParser<HPCNEDLADIF>(() => new HPCNEDLADIF());

	public const int GBDHDCOKKAH = 1;

	private uint HCOJDKJBFPP;

	public const int CKKJNFPOIEF = 2;

	private string DEMNKNDBLGH = "";

	public const int KGDJANJBDPM = 3;

	private static readonly FieldCodec<uint> PHHPOJBDINO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OKCJCFMGGKO = new RepeatedField<uint>();

	public const int OMNDDOJDFIP = 4;

	private string FLFKDCJDKLO = "";

	[DebuggerNonUserCode]
	public static MessageParser<HPCNEDLADIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEventTreeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> APCFFMPEFMO => OKCJCFMGGKO;

	[DebuggerNonUserCode]
	public string AKOGDHOKKGO
	{
		get
		{
			return FLFKDCJDKLO;
		}
		set
		{
			FLFKDCJDKLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public string FJPEDDJOIPP => AMAINBNGKAK;

	public RepeatedField<uint> ENNEGDCDJPB => APCFFMPEFMO;

	public string LDCJNHNJIGO => AKOGDHOKKGO;

	[DebuggerNonUserCode]
	public HPCNEDLADIF()
	{
	}

	public override long GetID()
	{
		return EGMMPPMFOHG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(AMAINBNGKAK);
		}
		OKCJCFMGGKO.WriteTo(PIDKCNDGKEF, PHHPOJBDINO);
		if (AKOGDHOKKGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AKOGDHOKKGO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMAINBNGKAK);
		}
		num += OKCJCFMGGKO.CalculateSize(PHHPOJBDINO);
		if (AKOGDHOKKGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AKOGDHOKKGO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPCNEDLADIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			if (FAGMGGJEEDO.AMAINBNGKAK.Length != 0)
			{
				AMAINBNGKAK = FAGMGGJEEDO.AMAINBNGKAK;
			}
			OKCJCFMGGKO.Add(FAGMGGJEEDO.OKCJCFMGGKO);
			if (FAGMGGJEEDO.AKOGDHOKKGO.Length != 0)
			{
				AKOGDHOKKGO = FAGMGGJEEDO.AKOGDHOKKGO;
			}
		}
	}

	[DebuggerNonUserCode]
	public HPCNEDLADIF(HPCNEDLADIF FAGMGGJEEDO)
		: this()
	{
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH;
		OKCJCFMGGKO = FAGMGGJEEDO.OKCJCFMGGKO.Clone();
		FLFKDCJDKLO = FAGMGGJEEDO.FLFKDCJDKLO;
	}

	[DebuggerNonUserCode]
	public bool Equals(HPCNEDLADIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (AMAINBNGKAK != FAGMGGJEEDO.AMAINBNGKAK)
		{
			return false;
		}
		if (!OKCJCFMGGKO.Equals(FAGMGGJEEDO.OKCJCFMGGKO))
		{
			return false;
		}
		if (AKOGDHOKKGO != FAGMGGJEEDO.AKOGDHOKKGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (AMAINBNGKAK.Length != 0)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		num ^= OKCJCFMGGKO.GetHashCode();
		if (AKOGDHOKKGO.Length != 0)
		{
			num ^= AKOGDHOKKGO.GetHashCode();
		}
		return num;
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
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				AMAINBNGKAK = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				OKCJCFMGGKO.AddEntriesFrom(NJLELAOLJLP, PHHPOJBDINO);
				break;
			case 34u:
				AKOGDHOKKGO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPCNEDLADIF);
	}

	[DebuggerNonUserCode]
	public HPCNEDLADIF Clone()
	{
		return new HPCNEDLADIF(this);
	}
}

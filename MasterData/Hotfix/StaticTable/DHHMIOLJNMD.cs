using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHHMIOLJNMD : FNJFJGIKAEC, IMessage<DHHMIOLJNMD>, IMessage, IEquatable<DHHMIOLJNMD>, IDeepCloneable<DHHMIOLJNMD>
{
	private static readonly MessageParser<DHHMIOLJNMD> MMNJJHHIGGP = new MessageParser<DHHMIOLJNMD>(() => new DHHMIOLJNMD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DGLBKFOEHPJ = 2;

	private static readonly MapField<uint, uint>.Codec DLPEFBDACND = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> JMONAFLAOKF = new MapField<uint, uint>();

	public const int FNPNDMAKAEH = 3;

	private static readonly MapField<uint, uint>.Codec HOGIOEDDGKA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> HMFAAABMFKM = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DHHMIOLJNMD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModRefineReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FCPOMEEKJMF => JMONAFLAOKF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HFDJLPDAKDL => HMFAAABMFKM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> CDKOPCHEHOC => FCPOMEEKJMF;

	public MapField<uint, uint> PJAAKFGAPCD => HFDJLPDAKDL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		JMONAFLAOKF.WriteTo(PIDKCNDGKEF, DLPEFBDACND);
		HMFAAABMFKM.WriteTo(PIDKCNDGKEF, HOGIOEDDGKA);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JMONAFLAOKF.AddEntriesFrom(NJLELAOLJLP, DLPEFBDACND);
				break;
			case 26u:
				HMFAAABMFKM.AddEntriesFrom(NJLELAOLJLP, HOGIOEDDGKA);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHHMIOLJNMD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= FCPOMEEKJMF.GetHashCode();
		return num ^ HFDJLPDAKDL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DHHMIOLJNMD()
	{
	}

	[DebuggerNonUserCode]
	public DHHMIOLJNMD Clone()
	{
		return new DHHMIOLJNMD(this);
	}

	[DebuggerNonUserCode]
	public DHHMIOLJNMD(DHHMIOLJNMD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JMONAFLAOKF = FAGMGGJEEDO.JMONAFLAOKF.Clone();
		HMFAAABMFKM = FAGMGGJEEDO.HMFAAABMFKM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += JMONAFLAOKF.CalculateSize(DLPEFBDACND);
		return num + HMFAAABMFKM.CalculateSize(HOGIOEDDGKA);
	}

	[DebuggerNonUserCode]
	public bool Equals(DHHMIOLJNMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!FCPOMEEKJMF.Equals(FAGMGGJEEDO.FCPOMEEKJMF))
		{
			return false;
		}
		if (!HFDJLPDAKDL.Equals(FAGMGGJEEDO.HFDJLPDAKDL))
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
	public void MergeFrom(DHHMIOLJNMD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			JMONAFLAOKF.Add(FAGMGGJEEDO.JMONAFLAOKF);
			HMFAAABMFKM.Add(FAGMGGJEEDO.HMFAAABMFKM);
		}
	}
}

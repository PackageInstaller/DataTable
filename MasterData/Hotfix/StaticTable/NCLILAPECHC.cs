using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCLILAPECHC : FNJFJGIKAEC, IMessage<NCLILAPECHC>, IMessage, IEquatable<NCLILAPECHC>, IDeepCloneable<NCLILAPECHC>
{
	private static readonly MessageParser<NCLILAPECHC> MMNJJHHIGGP = new MessageParser<NCLILAPECHC>(() => new NCLILAPECHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DHPCEFGPOGA = 2;

	private static readonly MapField<uint, uint>.Codec BCDANDFEOJO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> ECJMJDHKDBE = new MapField<uint, uint>();

	public const int GIGFMDJOCEO = 3;

	private static readonly FieldCodec<uint> HAFGLGCHEKO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DMINKLBNJJD = new RepeatedField<uint>();

	public const int MADOCJPODNK = 4;

	private static readonly FieldCodec<uint> OFHDNJCBHJA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KAIDBFEEAED = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NCLILAPECHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityCarLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> PNHNHPBKDLF => ECJMJDHKDBE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DOCLFOGOJDA => DMINKLBNJJD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ICAFNFEJLBA => KAIDBFEEAED;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> FLLNDGJMIJC => PNHNHPBKDLF;

	public RepeatedField<uint> PMIFDAIIGDE => DOCLFOGOJDA;

	public RepeatedField<uint> AMEAHHAKEJL => ICAFNFEJLBA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		ECJMJDHKDBE.WriteTo(PIDKCNDGKEF, BCDANDFEOJO);
		DMINKLBNJJD.WriteTo(PIDKCNDGKEF, HAFGLGCHEKO);
		KAIDBFEEAED.WriteTo(PIDKCNDGKEF, OFHDNJCBHJA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += ECJMJDHKDBE.CalculateSize(BCDANDFEOJO);
		num += DMINKLBNJJD.CalculateSize(HAFGLGCHEKO);
		return num + KAIDBFEEAED.CalculateSize(OFHDNJCBHJA);
	}

	[DebuggerNonUserCode]
	public bool Equals(NCLILAPECHC FAGMGGJEEDO)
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
		if (!PNHNHPBKDLF.Equals(FAGMGGJEEDO.PNHNHPBKDLF))
		{
			return false;
		}
		if (!DMINKLBNJJD.Equals(FAGMGGJEEDO.DMINKLBNJJD))
		{
			return false;
		}
		if (!KAIDBFEEAED.Equals(FAGMGGJEEDO.KAIDBFEEAED))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NCLILAPECHC Clone()
	{
		return new NCLILAPECHC(this);
	}

	[DebuggerNonUserCode]
	public NCLILAPECHC(NCLILAPECHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECJMJDHKDBE = FAGMGGJEEDO.ECJMJDHKDBE.Clone();
		DMINKLBNJJD = FAGMGGJEEDO.DMINKLBNJJD.Clone();
		KAIDBFEEAED = FAGMGGJEEDO.KAIDBFEEAED.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PNHNHPBKDLF.GetHashCode();
		num ^= DMINKLBNJJD.GetHashCode();
		return num ^ KAIDBFEEAED.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCLILAPECHC);
	}

	[DebuggerNonUserCode]
	public NCLILAPECHC()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NCLILAPECHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			ECJMJDHKDBE.Add(FAGMGGJEEDO.ECJMJDHKDBE);
			DMINKLBNJJD.Add(FAGMGGJEEDO.DMINKLBNJJD);
			KAIDBFEEAED.Add(FAGMGGJEEDO.KAIDBFEEAED);
		}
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
				ECJMJDHKDBE.AddEntriesFrom(NJLELAOLJLP, BCDANDFEOJO);
				break;
			case 24u:
			case 26u:
				DMINKLBNJJD.AddEntriesFrom(NJLELAOLJLP, HAFGLGCHEKO);
				break;
			case 32u:
			case 34u:
				KAIDBFEEAED.AddEntriesFrom(NJLELAOLJLP, OFHDNJCBHJA);
				break;
			}
		}
	}
}

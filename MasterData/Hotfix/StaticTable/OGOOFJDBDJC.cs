using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGOOFJDBDJC : FNJFJGIKAEC, IMessage<OGOOFJDBDJC>, IMessage, IEquatable<OGOOFJDBDJC>, IDeepCloneable<OGOOFJDBDJC>
{
	private static readonly MessageParser<OGOOFJDBDJC> MMNJJHHIGGP = new MessageParser<OGOOFJDBDJC>(() => new OGOOFJDBDJC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DPFDPANKCPK = 3;

	private static readonly MapField<uint, uint>.Codec KKELMGNGGEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> HJBDMFEPMLA = new MapField<uint, uint>();

	public const int LJGMONLGCCF = 4;

	private uint NHPIBFNCMLG;

	public const int ALKCLKHJGOC = 5;

	private static readonly FieldCodec<uint> PKBAEBBAGPG = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> LDOAMNJMPIE = new RepeatedField<uint>();

	public const int HGDPAEDOMCG = 6;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<OGOOFJDBDJC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IEJMHKIGCLA => HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public uint DLOAGIMEPDF
	{
		get
		{
			return NHPIBFNCMLG;
		}
		set
		{
			NHPIBFNCMLG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KKDPKKJAADO => LDOAMNJMPIE;

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<uint, uint> INKFIDIJJPN => IEJMHKIGCLA;

	public uint COABMBEAKKN => DLOAGIMEPDF;

	public RepeatedField<uint> BGNEBEIDIOK => KKDPKKJAADO;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGOOFJDBDJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			HJBDMFEPMLA.Add(FAGMGGJEEDO.HJBDMFEPMLA);
			if (FAGMGGJEEDO.DLOAGIMEPDF != 0)
			{
				DLOAGIMEPDF = FAGMGGJEEDO.DLOAGIMEPDF;
			}
			LDOAMNJMPIE.Add(FAGMGGJEEDO.LDOAMNJMPIE);
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public OGOOFJDBDJC()
	{
	}

	[DebuggerNonUserCode]
	public OGOOFJDBDJC(OGOOFJDBDJC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HJBDMFEPMLA = FAGMGGJEEDO.HJBDMFEPMLA.Clone();
		NHPIBFNCMLG = FAGMGGJEEDO.NHPIBFNCMLG;
		LDOAMNJMPIE = FAGMGGJEEDO.LDOAMNJMPIE.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGOOFJDBDJC);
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HJBDMFEPMLA.AddEntriesFrom(NJLELAOLJLP, KKELMGNGGEG);
				break;
			case 32u:
				DLOAGIMEPDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				LDOAMNJMPIE.AddEntriesFrom(NJLELAOLJLP, PKBAEBBAGPG);
				break;
			case 48u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OGOOFJDBDJC FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!IEJMHKIGCLA.Equals(FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (DLOAGIMEPDF != FAGMGGJEEDO.DLOAGIMEPDF)
		{
			return false;
		}
		if (!LDOAMNJMPIE.Equals(FAGMGGJEEDO.LDOAMNJMPIE))
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= IEJMHKIGCLA.GetHashCode();
		if (DLOAGIMEPDF != 0)
		{
			num ^= DLOAGIMEPDF.GetHashCode();
		}
		num ^= LDOAMNJMPIE.GetHashCode();
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		HJBDMFEPMLA.WriteTo(PIDKCNDGKEF, KKELMGNGGEG);
		if (DLOAGIMEPDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DLOAGIMEPDF);
		}
		LDOAMNJMPIE.WriteTo(PIDKCNDGKEF, PKBAEBBAGPG);
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public OGOOFJDBDJC Clone()
	{
		return new OGOOFJDBDJC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += HJBDMFEPMLA.CalculateSize(KKELMGNGGEG);
		if (DLOAGIMEPDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLOAGIMEPDF);
		}
		num += LDOAMNJMPIE.CalculateSize(PKBAEBBAGPG);
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}
}

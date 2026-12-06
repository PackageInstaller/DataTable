using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IOOOKKIPOLA : FNJFJGIKAEC, IMessage<IOOOKKIPOLA>, IMessage, IEquatable<IOOOKKIPOLA>, IDeepCloneable<IOOOKKIPOLA>
{
	private static readonly MessageParser<IOOOKKIPOLA> MMNJJHHIGGP = new MessageParser<IOOOKKIPOLA>(() => new IOOOKKIPOLA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJGFJJBDOBJ = 2;

	private uint JNEDAHGMEDE;

	public const int DIPOMJEAGKB = 3;

	private static readonly FieldCodec<uint> FMJKMFAHAAM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> NKDONDIMNPD = new RepeatedField<uint>();

	public const int NFOEPJJFJCH = 4;

	private JPKBLHJDOAI FHGFEBPCHNJ;

	public const int ABFCMNEBFBD = 5;

	private static readonly MapField<uint, uint>.Codec NMIMLFFPBAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> LEBEIGLGKLA = new MapField<uint, uint>();

	public const int ENEPLLHODIB = 6;

	private uint NBNBKLJFLCJ;

	public const int HGMLOGLEBBM = 7;

	private uint JNBAFEFKGLN;

	public const int BBDJJICJJPA = 8;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 9;

	private uint ILMJGEDPJPN;

	public const int MDCFIHIILLO = 10;

	private string LJKNFLPAMMN = "";

	public const int LNINCCGHDEK = 11;

	private string NNOAFCCOIAE = "";

	[DebuggerNonUserCode]
	public static MessageParser<IOOOKKIPOLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskListV3Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HHAOMBCNEJN
	{
		get
		{
			return JNEDAHGMEDE;
		}
		set
		{
			JNEDAHGMEDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BACMBJABKBJ => NKDONDIMNPD;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JFOIFGNFLPH
	{
		get
		{
			return FHGFEBPCHNJ;
		}
		set
		{
			FHGFEBPCHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FKPPNGABKOK => LEBEIGLGKLA;

	[DebuggerNonUserCode]
	public uint IIBBFIKLKGA
	{
		get
		{
			return NBNBKLJFLCJ;
		}
		set
		{
			NBNBKLJFLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OONHIKJGODG
	{
		get
		{
			return JNBAFEFKGLN;
		}
		set
		{
			JNBAFEFKGLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EBCLIPKOGAL
	{
		get
		{
			return NNOAFCCOIAE;
		}
		set
		{
			NNOAFCCOIAE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HPLPFCECJKG => HHAOMBCNEJN;

	public RepeatedField<uint> AIDMMIOOJHD => BACMBJABKBJ;

	public JPKBLHJDOAI FHJMHENOOOG => JFOIFGNFLPH;

	public MapField<uint, uint> KONGOGKNNGB => FKPPNGABKOK;

	public uint MDKNKKPMLJG => IIBBFIKLKGA;

	public uint DJLLJJIECKJ => OONHIKJGODG;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	public string DFBOLKDMABG => EBCLIPKOGAL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOOOKKIPOLA);
	}

	[DebuggerNonUserCode]
	public IOOOKKIPOLA(IOOOKKIPOLA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JNEDAHGMEDE = FAGMGGJEEDO.JNEDAHGMEDE;
		NKDONDIMNPD = FAGMGGJEEDO.NKDONDIMNPD.Clone();
		JFOIFGNFLPH = ((FAGMGGJEEDO.FHGFEBPCHNJ != null) ? FAGMGGJEEDO.JFOIFGNFLPH.Clone() : null);
		LEBEIGLGKLA = FAGMGGJEEDO.LEBEIGLGKLA.Clone();
		NBNBKLJFLCJ = FAGMGGJEEDO.NBNBKLJFLCJ;
		JNBAFEFKGLN = FAGMGGJEEDO.JNBAFEFKGLN;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
		NNOAFCCOIAE = FAGMGGJEEDO.NNOAFCCOIAE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HHAOMBCNEJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHAOMBCNEJN);
		}
		num += NKDONDIMNPD.CalculateSize(FMJKMFAHAAM);
		if (FHGFEBPCHNJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JFOIFGNFLPH);
		}
		num += LEBEIGLGKLA.CalculateSize(NMIMLFFPBAO);
		if (IIBBFIKLKGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OONHIKJGODG);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		if (EBCLIPKOGAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBCLIPKOGAL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOOOKKIPOLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HHAOMBCNEJN != 0)
		{
			HHAOMBCNEJN = FAGMGGJEEDO.HHAOMBCNEJN;
		}
		NKDONDIMNPD.Add(FAGMGGJEEDO.NKDONDIMNPD);
		if (FAGMGGJEEDO.FHGFEBPCHNJ != null)
		{
			if (FHGFEBPCHNJ == null)
			{
				FHGFEBPCHNJ = new JPKBLHJDOAI();
			}
			JFOIFGNFLPH.MergeFrom(FAGMGGJEEDO.JFOIFGNFLPH);
		}
		LEBEIGLGKLA.Add(FAGMGGJEEDO.LEBEIGLGKLA);
		if (FAGMGGJEEDO.IIBBFIKLKGA != 0)
		{
			IIBBFIKLKGA = FAGMGGJEEDO.IIBBFIKLKGA;
		}
		if (FAGMGGJEEDO.OONHIKJGODG != 0)
		{
			OONHIKJGODG = FAGMGGJEEDO.OONHIKJGODG;
		}
		if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
		{
			CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
		}
		if (FAGMGGJEEDO.JANBCAGKDBA != 0)
		{
			JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
		}
		if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
		{
			CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
		}
		if (FAGMGGJEEDO.EBCLIPKOGAL.Length != 0)
		{
			EBCLIPKOGAL = FAGMGGJEEDO.EBCLIPKOGAL;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HHAOMBCNEJN != 0)
		{
			num ^= HHAOMBCNEJN.GetHashCode();
		}
		num ^= NKDONDIMNPD.GetHashCode();
		if (FHGFEBPCHNJ != null)
		{
			num ^= JFOIFGNFLPH.GetHashCode();
		}
		num ^= FKPPNGABKOK.GetHashCode();
		if (IIBBFIKLKGA != 0)
		{
			num ^= IIBBFIKLKGA.GetHashCode();
		}
		if (OONHIKJGODG != 0)
		{
			num ^= OONHIKJGODG.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		if (EBCLIPKOGAL.Length != 0)
		{
			num ^= EBCLIPKOGAL.GetHashCode();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HHAOMBCNEJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				NKDONDIMNPD.AddEntriesFrom(NJLELAOLJLP, FMJKMFAHAAM);
				break;
			case 34u:
				if (FHGFEBPCHNJ == null)
				{
					FHGFEBPCHNJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHGFEBPCHNJ);
				break;
			case 42u:
				LEBEIGLGKLA.AddEntriesFrom(NJLELAOLJLP, NMIMLFFPBAO);
				break;
			case 48u:
				IIBBFIKLKGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OONHIKJGODG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				EBCLIPKOGAL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IOOOKKIPOLA FAGMGGJEEDO)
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
		if (HHAOMBCNEJN != FAGMGGJEEDO.HHAOMBCNEJN)
		{
			return false;
		}
		if (!NKDONDIMNPD.Equals(FAGMGGJEEDO.NKDONDIMNPD))
		{
			return false;
		}
		if (!object.Equals(JFOIFGNFLPH, FAGMGGJEEDO.JFOIFGNFLPH))
		{
			return false;
		}
		if (!FKPPNGABKOK.Equals(FAGMGGJEEDO.FKPPNGABKOK))
		{
			return false;
		}
		if (IIBBFIKLKGA != FAGMGGJEEDO.IIBBFIKLKGA)
		{
			return false;
		}
		if (OONHIKJGODG != FAGMGGJEEDO.OONHIKJGODG)
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		if (EBCLIPKOGAL != FAGMGGJEEDO.EBCLIPKOGAL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HHAOMBCNEJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HHAOMBCNEJN);
		}
		NKDONDIMNPD.WriteTo(PIDKCNDGKEF, FMJKMFAHAAM);
		if (FHGFEBPCHNJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JFOIFGNFLPH);
		}
		LEBEIGLGKLA.WriteTo(PIDKCNDGKEF, NMIMLFFPBAO);
		if (IIBBFIKLKGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IIBBFIKLKGA);
		}
		if (OONHIKJGODG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OONHIKJGODG);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
		if (EBCLIPKOGAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(EBCLIPKOGAL);
		}
	}

	[DebuggerNonUserCode]
	public IOOOKKIPOLA Clone()
	{
		return new IOOOKKIPOLA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IOOOKKIPOLA()
	{
	}
}

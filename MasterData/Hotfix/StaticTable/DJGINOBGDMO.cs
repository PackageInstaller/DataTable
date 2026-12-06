using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJGINOBGDMO : FNJFJGIKAEC, IMessage<DJGINOBGDMO>, IMessage, IEquatable<DJGINOBGDMO>, IDeepCloneable<DJGINOBGDMO>
{
	private static readonly MessageParser<DJGINOBGDMO> MMNJJHHIGGP = new MessageParser<DJGINOBGDMO>(() => new DJGINOBGDMO());

	public const int BPGHPFIOLFJ = 1;

	private uint BLGFJPIEIEI;

	public const int ACGHGLLJJJP = 2;

	private uint LNHPJJNENCC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int CEAKNIIEIGH = 4;

	private static readonly FieldCodec<uint> AFOOHNKAHLL = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LNGDKNOKJDM = new RepeatedField<uint>();

	public const int LPDMKABEHLJ = 5;

	private uint PPEKMLDDNND;

	public const int PGDICCPJIMO = 6;

	private uint LEEGEFDPOFE;

	public const int BPCDEHOLMAG = 7;

	private double OKCCKPNHEDM;

	public const int KOOPCKMKNLH = 8;

	private string PHFFNHLFDGO = "";

	[DebuggerNonUserCode]
	public static MessageParser<DJGINOBGDMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitActionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBNANIEIDMO
	{
		get
		{
			return LNHPJJNENCC;
		}
		set
		{
			LNHPJJNENCC = value;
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
	public RepeatedField<uint> BFPDHEFPEIA => LNGDKNOKJDM;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public double GFDOANFMECB
	{
		get
		{
			return OKCCKPNHEDM;
		}
		set
		{
			OKCCKPNHEDM = value;
		}
	}

	[DebuggerNonUserCode]
	public string LHEBOFHCKNK
	{
		get
		{
			return PHFFNHLFDGO;
		}
		set
		{
			PHFFNHLFDGO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public uint HNIDJCFPKDO => CBNANIEIDMO;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> OGLLMOIOHBO => BFPDHEFPEIA;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint DLPENACKIEB => KPHCPDGPJBC;

	public double AIJFCOCOIDE => GFDOANFMECB;

	public string AHGBFLKGPJG => LHEBOFHCKNK;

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
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBNANIEIDMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				LNGDKNOKJDM.AddEntriesFrom(NJLELAOLJLP, AFOOHNKAHLL);
				break;
			case 40u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 57u:
				GFDOANFMECB = NJLELAOLJLP.ReadDouble();
				break;
			case 66u:
				LHEBOFHCKNK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (CBNANIEIDMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBNANIEIDMO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += LNGDKNOKJDM.CalculateSize(AFOOHNKAHLL);
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (GFDOANFMECB != 0.0)
		{
			num += 9;
		}
		if (LHEBOFHCKNK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHEBOFHCKNK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DJGINOBGDMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (CBNANIEIDMO != FAGMGGJEEDO.CBNANIEIDMO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!LNGDKNOKJDM.Equals(FAGMGGJEEDO.LNGDKNOKJDM))
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (GFDOANFMECB != FAGMGGJEEDO.GFDOANFMECB)
		{
			return false;
		}
		if (LHEBOFHCKNK != FAGMGGJEEDO.LHEBOFHCKNK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (CBNANIEIDMO != 0)
		{
			num ^= CBNANIEIDMO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= LNGDKNOKJDM.GetHashCode();
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (GFDOANFMECB != 0.0)
		{
			num ^= GFDOANFMECB.GetHashCode();
		}
		if (LHEBOFHCKNK.Length != 0)
		{
			num ^= LHEBOFHCKNK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DJGINOBGDMO()
	{
	}

	[DebuggerNonUserCode]
	public DJGINOBGDMO Clone()
	{
		return new DJGINOBGDMO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJGINOBGDMO);
	}

	[DebuggerNonUserCode]
	public DJGINOBGDMO(DJGINOBGDMO FAGMGGJEEDO)
		: this()
	{
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		LNHPJJNENCC = FAGMGGJEEDO.LNHPJJNENCC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		LNGDKNOKJDM = FAGMGGJEEDO.LNGDKNOKJDM.Clone();
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OKCCKPNHEDM = FAGMGGJEEDO.OKCCKPNHEDM;
		PHFFNHLFDGO = FAGMGGJEEDO.PHFFNHLFDGO;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (CBNANIEIDMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBNANIEIDMO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		LNGDKNOKJDM.WriteTo(PIDKCNDGKEF, AFOOHNKAHLL);
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (GFDOANFMECB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(GFDOANFMECB);
		}
		if (LHEBOFHCKNK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LHEBOFHCKNK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJGINOBGDMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.CBNANIEIDMO != 0)
			{
				CBNANIEIDMO = FAGMGGJEEDO.CBNANIEIDMO;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			LNGDKNOKJDM.Add(FAGMGGJEEDO.LNGDKNOKJDM);
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.GFDOANFMECB != 0.0)
			{
				GFDOANFMECB = FAGMGGJEEDO.GFDOANFMECB;
			}
			if (FAGMGGJEEDO.LHEBOFHCKNK.Length != 0)
			{
				LHEBOFHCKNK = FAGMGGJEEDO.LHEBOFHCKNK;
			}
		}
	}

	public override long GetID()
	{
		return IEFEGJGGKMH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}

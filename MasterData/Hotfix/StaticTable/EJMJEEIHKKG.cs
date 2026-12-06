using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EJMJEEIHKKG : FNJFJGIKAEC, IMessage<EJMJEEIHKKG>, IMessage, IEquatable<EJMJEEIHKKG>, IDeepCloneable<EJMJEEIHKKG>
{
	private static readonly MessageParser<EJMJEEIHKKG> MMNJJHHIGGP = new MessageParser<EJMJEEIHKKG>(() => new EJMJEEIHKKG());

	public const int IBMCKOOBAMO = 1;

	private uint FIJJDGBDNFA;

	public const int DBDJDNGEBBE = 2;

	private JPKBLHJDOAI MEGMKEOLLKL;

	public const int MBKDANLEPDK = 3;

	private string GCMIOPOCHGH = "";

	public const int JECGMLODOON = 4;

	private string IELLGLNBKIM = "";

	public const int LAJALFJENKH = 5;

	private uint PIHDDFKBLJN;

	public const int FGEAEPNKLPM = 6;

	private uint PMMOFOEGPKB;

	public const int NBOOAHDCEKD = 7;

	private uint EHCKIMFKAOK;

	public const int FLMHNNCAMHO = 8;

	private uint KMBJJGGDKDG;

	[DebuggerNonUserCode]
	public static MessageParser<EJMJEEIHKKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCustomwallBgpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OJDLLJNFCJJ
	{
		get
		{
			return FIJJDGBDNFA;
		}
		set
		{
			FIJJDGBDNFA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IMDJMHHGNDE
	{
		get
		{
			return MEGMKEOLLKL;
		}
		set
		{
			MEGMKEOLLKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHNNHGGCOIP
	{
		get
		{
			return IELLGLNBKIM;
		}
		set
		{
			IELLGLNBKIM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HIJHNIKPIGO
	{
		get
		{
			return PMMOFOEGPKB;
		}
		set
		{
			PMMOFOEGPKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FECDGNHNNIE
	{
		get
		{
			return KMBJJGGDKDG;
		}
		set
		{
			KMBJJGGDKDG = value;
		}
	}

	public uint NPBEKPGOBEI => OJDLLJNFCJJ;

	public JPKBLHJDOAI KKHHLNCPIEB => IMDJMHHGNDE;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public string PLPDBPGKNLH => NHNNHGGCOIP;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint HJPHJMMIAGJ => HIJHNIKPIGO;

	public uint IGODHGLMPKI => HBLLANIANHO;

	public uint AIKMKKHLGLC => FECDGNHNNIE;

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
				OJDLLJNFCJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (MEGMKEOLLKL == null)
				{
					MEGMKEOLLKL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MEGMKEOLLKL);
				break;
			case 26u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				NHNNHGGCOIP = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HIJHNIKPIGO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FECDGNHNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EJMJEEIHKKG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OJDLLJNFCJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OJDLLJNFCJJ);
		}
		if (MEGMKEOLLKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IMDJMHHGNDE);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(NHNNHGGCOIP);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (HIJHNIKPIGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HIJHNIKPIGO);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (FECDGNHNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(FECDGNHNNIE);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EJMJEEIHKKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OJDLLJNFCJJ != FAGMGGJEEDO.OJDLLJNFCJJ)
		{
			return false;
		}
		if (!object.Equals(IMDJMHHGNDE, FAGMGGJEEDO.IMDJMHHGNDE))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NHNNHGGCOIP != FAGMGGJEEDO.NHNNHGGCOIP)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (HIJHNIKPIGO != FAGMGGJEEDO.HIJHNIKPIGO)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (FECDGNHNNIE != FAGMGGJEEDO.FECDGNHNNIE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJMJEEIHKKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OJDLLJNFCJJ != 0)
		{
			OJDLLJNFCJJ = FAGMGGJEEDO.OJDLLJNFCJJ;
		}
		if (FAGMGGJEEDO.MEGMKEOLLKL != null)
		{
			if (MEGMKEOLLKL == null)
			{
				MEGMKEOLLKL = new JPKBLHJDOAI();
			}
			IMDJMHHGNDE.MergeFrom(FAGMGGJEEDO.IMDJMHHGNDE);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.NHNNHGGCOIP.Length != 0)
		{
			NHNNHGGCOIP = FAGMGGJEEDO.NHNNHGGCOIP;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.HIJHNIKPIGO != 0)
		{
			HIJHNIKPIGO = FAGMGGJEEDO.HIJHNIKPIGO;
		}
		if (FAGMGGJEEDO.HBLLANIANHO != 0)
		{
			HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
		}
		if (FAGMGGJEEDO.FECDGNHNNIE != 0)
		{
			FECDGNHNNIE = FAGMGGJEEDO.FECDGNHNNIE;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJMJEEIHKKG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OJDLLJNFCJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJDLLJNFCJJ);
		}
		if (MEGMKEOLLKL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMDJMHHGNDE);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHNNHGGCOIP);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (HIJHNIKPIGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HIJHNIKPIGO);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (FECDGNHNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FECDGNHNNIE);
		}
		return num;
	}

	public override long GetID()
	{
		return OJDLLJNFCJJ;
	}

	[DebuggerNonUserCode]
	public EJMJEEIHKKG Clone()
	{
		return new EJMJEEIHKKG(this);
	}

	[DebuggerNonUserCode]
	public EJMJEEIHKKG(EJMJEEIHKKG FAGMGGJEEDO)
		: this()
	{
		FIJJDGBDNFA = FAGMGGJEEDO.FIJJDGBDNFA;
		IMDJMHHGNDE = ((FAGMGGJEEDO.MEGMKEOLLKL != null) ? FAGMGGJEEDO.IMDJMHHGNDE.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IELLGLNBKIM = FAGMGGJEEDO.IELLGLNBKIM;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		PMMOFOEGPKB = FAGMGGJEEDO.PMMOFOEGPKB;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		KMBJJGGDKDG = FAGMGGJEEDO.KMBJJGGDKDG;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OJDLLJNFCJJ != 0)
		{
			num ^= OJDLLJNFCJJ.GetHashCode();
		}
		if (MEGMKEOLLKL != null)
		{
			num ^= IMDJMHHGNDE.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NHNNHGGCOIP.Length != 0)
		{
			num ^= NHNNHGGCOIP.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (HIJHNIKPIGO != 0)
		{
			num ^= HIJHNIKPIGO.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (FECDGNHNNIE != 0)
		{
			num ^= FECDGNHNNIE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}

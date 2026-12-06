using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HFIMOAAKHJO : FNJFJGIKAEC, IMessage<HFIMOAAKHJO>, IMessage, IEquatable<HFIMOAAKHJO>, IDeepCloneable<HFIMOAAKHJO>
{
	private static readonly MessageParser<HFIMOAAKHJO> MMNJJHHIGGP = new MessageParser<HFIMOAAKHJO>(() => new HFIMOAAKHJO());

	public const int BNKKNAFEJLO = 1;

	private uint ICFBKCJAPOK;

	public const int LJOJCCCKHDB = 2;

	private JPKBLHJDOAI COPMKJPEAEH;

	public const int OAOPCEAKKEG = 3;

	private JPKBLHJDOAI FCEKGDEPBEI;

	public const int KOLIHFJIJNF = 4;

	private uint MPOBGPJABDG;

	public const int GGNHLJCKBEE = 5;

	private uint DPMHJFDGAJA;

	public const int LDFMKFNFCHM = 6;

	private string OFOMBFKALMF = "";

	public const int JCPOALAGMBC = 7;

	private static readonly MapField<uint, uint>.Codec HHNEICKJJMB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> APGDCJCAGDJ = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HFIMOAAKHJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOMHFEJGMIF
	{
		get
		{
			return COPMKJPEAEH;
		}
		set
		{
			COPMKJPEAEH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AKIBOKFHNDK
	{
		get
		{
			return FCEKGDEPBEI;
		}
		set
		{
			FCEKGDEPBEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMIFKGPFMAG
	{
		get
		{
			return MPOBGPJABDG;
		}
		set
		{
			MPOBGPJABDG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LKIPBBNOKDH
	{
		get
		{
			return DPMHJFDGAJA;
		}
		set
		{
			DPMHJFDGAJA = value;
		}
	}

	[DebuggerNonUserCode]
	public string ICDIMOCMPCA
	{
		get
		{
			return OFOMBFKALMF;
		}
		set
		{
			OFOMBFKALMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JLMBMBFEDOJ => APGDCJCAGDJ;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public JPKBLHJDOAI KFJCBOOLFIP => MOMHFEJGMIF;

	public JPKBLHJDOAI BABDIEADNJA => AKIBOKFHNDK;

	public uint PNNKFFJELIA => FMIFKGPFMAG;

	public uint OHKODDDLIOA => LKIPBBNOKDH;

	public string IBODHPENJCF => ICDIMOCMPCA;

	public MapField<uint, uint> MAAJOGBJMBC => JLMBMBFEDOJ;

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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (COPMKJPEAEH == null)
				{
					COPMKJPEAEH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(COPMKJPEAEH);
				break;
			case 26u:
				if (FCEKGDEPBEI == null)
				{
					FCEKGDEPBEI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FCEKGDEPBEI);
				break;
			case 32u:
				FMIFKGPFMAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LKIPBBNOKDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				ICDIMOCMPCA = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				APGDCJCAGDJ.AddEntriesFrom(NJLELAOLJLP, HHNEICKJJMB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (COPMKJPEAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOMHFEJGMIF);
		}
		if (FCEKGDEPBEI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AKIBOKFHNDK);
		}
		if (FMIFKGPFMAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMIFKGPFMAG);
		}
		if (LKIPBBNOKDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LKIPBBNOKDH);
		}
		if (ICDIMOCMPCA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(ICDIMOCMPCA);
		}
		APGDCJCAGDJ.WriteTo(PIDKCNDGKEF, HHNEICKJJMB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (COPMKJPEAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOMHFEJGMIF);
		}
		if (FCEKGDEPBEI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKIBOKFHNDK);
		}
		if (FMIFKGPFMAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMIFKGPFMAG);
		}
		if (LKIPBBNOKDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKIPBBNOKDH);
		}
		if (ICDIMOCMPCA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ICDIMOCMPCA);
		}
		return num + APGDCJCAGDJ.CalculateSize(HHNEICKJJMB);
	}

	[DebuggerNonUserCode]
	public HFIMOAAKHJO()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (COPMKJPEAEH != null)
		{
			num ^= MOMHFEJGMIF.GetHashCode();
		}
		if (FCEKGDEPBEI != null)
		{
			num ^= AKIBOKFHNDK.GetHashCode();
		}
		if (FMIFKGPFMAG != 0)
		{
			num ^= FMIFKGPFMAG.GetHashCode();
		}
		if (LKIPBBNOKDH != 0)
		{
			num ^= LKIPBBNOKDH.GetHashCode();
		}
		if (ICDIMOCMPCA.Length != 0)
		{
			num ^= ICDIMOCMPCA.GetHashCode();
		}
		return num ^ JLMBMBFEDOJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HFIMOAAKHJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
		{
			KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
		}
		if (FAGMGGJEEDO.COPMKJPEAEH != null)
		{
			if (COPMKJPEAEH == null)
			{
				COPMKJPEAEH = new JPKBLHJDOAI();
			}
			MOMHFEJGMIF.MergeFrom(FAGMGGJEEDO.MOMHFEJGMIF);
		}
		if (FAGMGGJEEDO.FCEKGDEPBEI != null)
		{
			if (FCEKGDEPBEI == null)
			{
				FCEKGDEPBEI = new JPKBLHJDOAI();
			}
			AKIBOKFHNDK.MergeFrom(FAGMGGJEEDO.AKIBOKFHNDK);
		}
		if (FAGMGGJEEDO.FMIFKGPFMAG != 0)
		{
			FMIFKGPFMAG = FAGMGGJEEDO.FMIFKGPFMAG;
		}
		if (FAGMGGJEEDO.LKIPBBNOKDH != 0)
		{
			LKIPBBNOKDH = FAGMGGJEEDO.LKIPBBNOKDH;
		}
		if (FAGMGGJEEDO.ICDIMOCMPCA.Length != 0)
		{
			ICDIMOCMPCA = FAGMGGJEEDO.ICDIMOCMPCA;
		}
		APGDCJCAGDJ.Add(FAGMGGJEEDO.APGDCJCAGDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HFIMOAAKHJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (!object.Equals(MOMHFEJGMIF, FAGMGGJEEDO.MOMHFEJGMIF))
		{
			return false;
		}
		if (!object.Equals(AKIBOKFHNDK, FAGMGGJEEDO.AKIBOKFHNDK))
		{
			return false;
		}
		if (FMIFKGPFMAG != FAGMGGJEEDO.FMIFKGPFMAG)
		{
			return false;
		}
		if (LKIPBBNOKDH != FAGMGGJEEDO.LKIPBBNOKDH)
		{
			return false;
		}
		if (ICDIMOCMPCA != FAGMGGJEEDO.ICDIMOCMPCA)
		{
			return false;
		}
		if (!JLMBMBFEDOJ.Equals(FAGMGGJEEDO.JLMBMBFEDOJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HFIMOAAKHJO Clone()
	{
		return new HFIMOAAKHJO(this);
	}

	[DebuggerNonUserCode]
	public HFIMOAAKHJO(HFIMOAAKHJO FAGMGGJEEDO)
		: this()
	{
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		MOMHFEJGMIF = ((FAGMGGJEEDO.COPMKJPEAEH != null) ? FAGMGGJEEDO.MOMHFEJGMIF.Clone() : null);
		AKIBOKFHNDK = ((FAGMGGJEEDO.FCEKGDEPBEI != null) ? FAGMGGJEEDO.AKIBOKFHNDK.Clone() : null);
		MPOBGPJABDG = FAGMGGJEEDO.MPOBGPJABDG;
		DPMHJFDGAJA = FAGMGGJEEDO.DPMHJFDGAJA;
		OFOMBFKALMF = FAGMGGJEEDO.OFOMBFKALMF;
		APGDCJCAGDJ = FAGMGGJEEDO.APGDCJCAGDJ.Clone();
	}

	public override long GetID()
	{
		return KJCIKGFCDEP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HFIMOAAKHJO);
	}
}

using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NIMFIAEKFGM : FNJFJGIKAEC, IMessage<NIMFIAEKFGM>, IMessage, IEquatable<NIMFIAEKFGM>, IDeepCloneable<NIMFIAEKFGM>
{
	private static readonly MessageParser<NIMFIAEKFGM> MMNJJHHIGGP = new MessageParser<NIMFIAEKFGM>(() => new NIMFIAEKFGM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MKNIKICPGDO = 2;

	private JPKBLHJDOAI IMEMCJGFPPE;

	public const int OLHGAEOKOFC = 3;

	private static readonly FieldCodec<uint> CICJNAHKJPA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OPEILNPJCOH = new RepeatedField<uint>();

	public const int BEKCBDIJDDH = 4;

	private JPKBLHJDOAI LMHCMLBPGCF;

	public const int HEHHGHKAEPK = 5;

	private uint OJGFPFANFPH;

	public const int IJDGNAJHFFP = 6;

	private uint BMKHJBLOHGL;

	public const int HCKKOAKGLGP = 7;

	private static readonly MapField<uint, uint>.Codec KIKDNPOMJML = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> AHHDNMEEEHP = new MapField<uint, uint>();

	public const int IHHKKFJBKHO = 8;

	private string EOHKNJIMDPP = "";

	[DebuggerNonUserCode]
	public static MessageParser<NIMFIAEKFGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackTaskGroupV3Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MJCCJIAMGLI
	{
		get
		{
			return IMEMCJGFPPE;
		}
		set
		{
			IMEMCJGFPPE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JFHGPAIMHEA => OPEILNPJCOH;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FGBIEOJLMIM
	{
		get
		{
			return LMHCMLBPGCF;
		}
		set
		{
			LMHCMLBPGCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NMDLEJMAGLF
	{
		get
		{
			return OJGFPFANFPH;
		}
		set
		{
			OJGFPFANFPH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AKHMGLPNDCP
	{
		get
		{
			return BMKHJBLOHGL;
		}
		set
		{
			BMKHJBLOHGL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NEDHJCEIMIM => AHHDNMEEEHP;

	[DebuggerNonUserCode]
	public string HAJJICBAICH
	{
		get
		{
			return EOHKNJIMDPP;
		}
		set
		{
			EOHKNJIMDPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	public RepeatedField<uint> PBBLNJONGKH => JFHGPAIMHEA;

	public JPKBLHJDOAI EAOFEBCIPEO => FGBIEOJLMIM;

	public uint LJKHBFDMHLB => NMDLEJMAGLF;

	public uint LIACEMKMOFC => AKHMGLPNDCP;

	public MapField<uint, uint> EAPIONKLEPE => NEDHJCEIMIM;

	public string PDIFCPAFNNL => HAJJICBAICH;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NIMFIAEKFGM(NIMFIAEKFGM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
		OPEILNPJCOH = FAGMGGJEEDO.OPEILNPJCOH.Clone();
		FGBIEOJLMIM = ((FAGMGGJEEDO.LMHCMLBPGCF != null) ? FAGMGGJEEDO.FGBIEOJLMIM.Clone() : null);
		OJGFPFANFPH = FAGMGGJEEDO.OJGFPFANFPH;
		BMKHJBLOHGL = FAGMGGJEEDO.BMKHJBLOHGL;
		AHHDNMEEEHP = FAGMGGJEEDO.AHHDNMEEEHP.Clone();
		EOHKNJIMDPP = FAGMGGJEEDO.EOHKNJIMDPP;
	}

	[DebuggerNonUserCode]
	public NIMFIAEKFGM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
		OPEILNPJCOH.WriteTo(PIDKCNDGKEF, CICJNAHKJPA);
		if (LMHCMLBPGCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FGBIEOJLMIM);
		}
		if (NMDLEJMAGLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NMDLEJMAGLF);
		}
		if (AKHMGLPNDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AKHMGLPNDCP);
		}
		AHHDNMEEEHP.WriteTo(PIDKCNDGKEF, KIKDNPOMJML);
		if (HAJJICBAICH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(HAJJICBAICH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		num += OPEILNPJCOH.CalculateSize(CICJNAHKJPA);
		if (LMHCMLBPGCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGBIEOJLMIM);
		}
		if (NMDLEJMAGLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMDLEJMAGLF);
		}
		if (AKHMGLPNDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AKHMGLPNDCP);
		}
		num += AHHDNMEEEHP.CalculateSize(KIKDNPOMJML);
		if (HAJJICBAICH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HAJJICBAICH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIMFIAEKFGM);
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
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			case 24u:
			case 26u:
				OPEILNPJCOH.AddEntriesFrom(NJLELAOLJLP, CICJNAHKJPA);
				break;
			case 34u:
				if (LMHCMLBPGCF == null)
				{
					LMHCMLBPGCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMHCMLBPGCF);
				break;
			case 40u:
				NMDLEJMAGLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AKHMGLPNDCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AHHDNMEEEHP.AddEntriesFrom(NJLELAOLJLP, KIKDNPOMJML);
				break;
			case 66u:
				HAJJICBAICH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(NIMFIAEKFGM FAGMGGJEEDO)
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
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		if (!OPEILNPJCOH.Equals(FAGMGGJEEDO.OPEILNPJCOH))
		{
			return false;
		}
		if (!object.Equals(FGBIEOJLMIM, FAGMGGJEEDO.FGBIEOJLMIM))
		{
			return false;
		}
		if (NMDLEJMAGLF != FAGMGGJEEDO.NMDLEJMAGLF)
		{
			return false;
		}
		if (AKHMGLPNDCP != FAGMGGJEEDO.AKHMGLPNDCP)
		{
			return false;
		}
		if (!NEDHJCEIMIM.Equals(FAGMGGJEEDO.NEDHJCEIMIM))
		{
			return false;
		}
		if (HAJJICBAICH != FAGMGGJEEDO.HAJJICBAICH)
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
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		num ^= OPEILNPJCOH.GetHashCode();
		if (LMHCMLBPGCF != null)
		{
			num ^= FGBIEOJLMIM.GetHashCode();
		}
		if (NMDLEJMAGLF != 0)
		{
			num ^= NMDLEJMAGLF.GetHashCode();
		}
		if (AKHMGLPNDCP != 0)
		{
			num ^= AKHMGLPNDCP.GetHashCode();
		}
		num ^= NEDHJCEIMIM.GetHashCode();
		if (HAJJICBAICH.Length != 0)
		{
			num ^= HAJJICBAICH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIMFIAEKFGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
		OPEILNPJCOH.Add(FAGMGGJEEDO.OPEILNPJCOH);
		if (FAGMGGJEEDO.LMHCMLBPGCF != null)
		{
			if (LMHCMLBPGCF == null)
			{
				LMHCMLBPGCF = new JPKBLHJDOAI();
			}
			FGBIEOJLMIM.MergeFrom(FAGMGGJEEDO.FGBIEOJLMIM);
		}
		if (FAGMGGJEEDO.NMDLEJMAGLF != 0)
		{
			NMDLEJMAGLF = FAGMGGJEEDO.NMDLEJMAGLF;
		}
		if (FAGMGGJEEDO.AKHMGLPNDCP != 0)
		{
			AKHMGLPNDCP = FAGMGGJEEDO.AKHMGLPNDCP;
		}
		AHHDNMEEEHP.Add(FAGMGGJEEDO.AHHDNMEEEHP);
		if (FAGMGGJEEDO.HAJJICBAICH.Length != 0)
		{
			HAJJICBAICH = FAGMGGJEEDO.HAJJICBAICH;
		}
	}

	[DebuggerNonUserCode]
	public NIMFIAEKFGM Clone()
	{
		return new NIMFIAEKFGM(this);
	}
}

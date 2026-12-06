using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHLOAHOIDJA : FNJFJGIKAEC, IMessage<JHLOAHOIDJA>, IMessage, IEquatable<JHLOAHOIDJA>, IDeepCloneable<JHLOAHOIDJA>
{
	private static readonly MessageParser<JHLOAHOIDJA> MMNJJHHIGGP = new MessageParser<JHLOAHOIDJA>(() => new JHLOAHOIDJA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAHBOIHFGID = 2;

	private uint BICKHKBBNGF;

	public const int CHAHPAIDOAG = 3;

	private JJJNGNCGDNO LPPDNEFBFHA;

	public const int EHAFAAMABNL = 4;

	private uint FBJFDFMKIGE;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 6;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int JOCJLIIFEKL = 7;

	private static readonly MapField<uint, uint>.Codec BJALEPNGOLC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> JDGHCDEJDMK = new MapField<uint, uint>();

	public const int LGLGDPMBJEL = 8;

	private static readonly MapField<uint, uint>.Codec MPCILNFKOKD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> HLGPOPNIMHL = new MapField<uint, uint>();

	public const int KKPJCPHHGDP = 9;

	private string EGDNHGEAOLF = "";

	public const int JBGKAFNDNGD = 10;

	private static readonly MapField<uint, uint>.Codec JNFPAOBILCB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> PDKODNMOLBF = new MapField<uint, uint>();

	public const int GIMGFNPEILE = 11;

	private string MHPAHFOKJIL = "";

	[DebuggerNonUserCode]
	public static MessageParser<JHLOAHOIDJA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueChapterCofigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KCMEANHBLBM
	{
		get
		{
			return BICKHKBBNGF;
		}
		set
		{
			BICKHKBBNGF = value;
		}
	}

	[DebuggerNonUserCode]
	public JJJNGNCGDNO BFPDEPBEOAK
	{
		get
		{
			return LPPDNEFBFHA;
		}
		set
		{
			LPPDNEFBFHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNFCLNEMOMK
	{
		get
		{
			return FBJFDFMKIGE;
		}
		set
		{
			FBJFDFMKIGE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> BEDKNNMLHEO => JDGHCDEJDMK;

	[DebuggerNonUserCode]
	public MapField<uint, uint> LIHONOAMPDM => HLGPOPNIMHL;

	[DebuggerNonUserCode]
	public string OCLAIJJGBCK
	{
		get
		{
			return EGDNHGEAOLF;
		}
		set
		{
			EGDNHGEAOLF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LMCGHLIDFMI => PDKODNMOLBF;

	[DebuggerNonUserCode]
	public string DHADGOMECLM
	{
		get
		{
			return MHPAHFOKJIL;
		}
		set
		{
			MHPAHFOKJIL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FICDDKANKGH => KCMEANHBLBM;

	public JJJNGNCGDNO GDOKHMHOCKH => BFPDEPBEOAK;

	public uint EBCHLMNKPNF => DNFCLNEMOMK;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public MapField<uint, uint> MFGGMCDBMPC => BEDKNNMLHEO;

	public MapField<uint, uint> GDAGJOINDGO => LIHONOAMPDM;

	public string CAHJKGAHMLK => OCLAIJJGBCK;

	public MapField<uint, uint> ALAOBJEFBMH => LMCGHLIDFMI;

	public string GNMNOPCJLEL => DHADGOMECLM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHLOAHOIDJA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JHLOAHOIDJA()
	{
	}

	[DebuggerNonUserCode]
	public JHLOAHOIDJA Clone()
	{
		return new JHLOAHOIDJA(this);
	}

	[DebuggerNonUserCode]
	public JHLOAHOIDJA(JHLOAHOIDJA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BICKHKBBNGF = FAGMGGJEEDO.BICKHKBBNGF;
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		FBJFDFMKIGE = FAGMGGJEEDO.FBJFDFMKIGE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JDGHCDEJDMK = FAGMGGJEEDO.JDGHCDEJDMK.Clone();
		HLGPOPNIMHL = FAGMGGJEEDO.HLGPOPNIMHL.Clone();
		EGDNHGEAOLF = FAGMGGJEEDO.EGDNHGEAOLF;
		PDKODNMOLBF = FAGMGGJEEDO.PDKODNMOLBF.Clone();
		MHPAHFOKJIL = FAGMGGJEEDO.MHPAHFOKJIL;
	}

	[DebuggerNonUserCode]
	public bool Equals(JHLOAHOIDJA FAGMGGJEEDO)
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
		if (KCMEANHBLBM != FAGMGGJEEDO.KCMEANHBLBM)
		{
			return false;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		if (DNFCLNEMOMK != FAGMGGJEEDO.DNFCLNEMOMK)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!BEDKNNMLHEO.Equals(FAGMGGJEEDO.BEDKNNMLHEO))
		{
			return false;
		}
		if (!LIHONOAMPDM.Equals(FAGMGGJEEDO.LIHONOAMPDM))
		{
			return false;
		}
		if (OCLAIJJGBCK != FAGMGGJEEDO.OCLAIJJGBCK)
		{
			return false;
		}
		if (!LMCGHLIDFMI.Equals(FAGMGGJEEDO.LMCGHLIDFMI))
		{
			return false;
		}
		if (DHADGOMECLM != FAGMGGJEEDO.DHADGOMECLM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHLOAHOIDJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KCMEANHBLBM != 0)
		{
			KCMEANHBLBM = FAGMGGJEEDO.KCMEANHBLBM;
		}
		if (FAGMGGJEEDO.BFPDEPBEOAK != JJJNGNCGDNO.None)
		{
			BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
		}
		if (FAGMGGJEEDO.DNFCLNEMOMK != 0)
		{
			DNFCLNEMOMK = FAGMGGJEEDO.DNFCLNEMOMK;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		JDGHCDEJDMK.Add(FAGMGGJEEDO.JDGHCDEJDMK);
		HLGPOPNIMHL.Add(FAGMGGJEEDO.HLGPOPNIMHL);
		if (FAGMGGJEEDO.OCLAIJJGBCK.Length != 0)
		{
			OCLAIJJGBCK = FAGMGGJEEDO.OCLAIJJGBCK;
		}
		PDKODNMOLBF.Add(FAGMGGJEEDO.PDKODNMOLBF);
		if (FAGMGGJEEDO.DHADGOMECLM.Length != 0)
		{
			DHADGOMECLM = FAGMGGJEEDO.DHADGOMECLM;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KCMEANHBLBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCMEANHBLBM);
		}
		if (BFPDEPBEOAK != JJJNGNCGDNO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		if (DNFCLNEMOMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNFCLNEMOMK);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		num += JDGHCDEJDMK.CalculateSize(BJALEPNGOLC);
		num += HLGPOPNIMHL.CalculateSize(MPCILNFKOKD);
		if (OCLAIJJGBCK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCLAIJJGBCK);
		}
		num += PDKODNMOLBF.CalculateSize(JNFPAOBILCB);
		if (DHADGOMECLM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DHADGOMECLM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KCMEANHBLBM != 0)
		{
			num ^= KCMEANHBLBM.GetHashCode();
		}
		if (BFPDEPBEOAK != JJJNGNCGDNO.None)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		if (DNFCLNEMOMK != 0)
		{
			num ^= DNFCLNEMOMK.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		num ^= BEDKNNMLHEO.GetHashCode();
		num ^= LIHONOAMPDM.GetHashCode();
		if (OCLAIJJGBCK.Length != 0)
		{
			num ^= OCLAIJJGBCK.GetHashCode();
		}
		num ^= LMCGHLIDFMI.GetHashCode();
		if (DHADGOMECLM.Length != 0)
		{
			num ^= DHADGOMECLM.GetHashCode();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KCMEANHBLBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LPPDNEFBFHA = (JJJNGNCGDNO)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				DNFCLNEMOMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 58u:
				JDGHCDEJDMK.AddEntriesFrom(NJLELAOLJLP, BJALEPNGOLC);
				break;
			case 66u:
				HLGPOPNIMHL.AddEntriesFrom(NJLELAOLJLP, MPCILNFKOKD);
				break;
			case 74u:
				OCLAIJJGBCK = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				PDKODNMOLBF.AddEntriesFrom(NJLELAOLJLP, JNFPAOBILCB);
				break;
			case 90u:
				DHADGOMECLM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KCMEANHBLBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCMEANHBLBM);
		}
		if (BFPDEPBEOAK != JJJNGNCGDNO.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		if (DNFCLNEMOMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DNFCLNEMOMK);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		JDGHCDEJDMK.WriteTo(PIDKCNDGKEF, BJALEPNGOLC);
		HLGPOPNIMHL.WriteTo(PIDKCNDGKEF, MPCILNFKOKD);
		if (OCLAIJJGBCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(OCLAIJJGBCK);
		}
		PDKODNMOLBF.WriteTo(PIDKCNDGKEF, JNFPAOBILCB);
		if (DHADGOMECLM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DHADGOMECLM);
		}
	}
}

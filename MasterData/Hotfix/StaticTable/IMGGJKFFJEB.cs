using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMGGJKFFJEB : FNJFJGIKAEC, IMessage<IMGGJKFFJEB>, IMessage, IEquatable<IMGGJKFFJEB>, IDeepCloneable<IMGGJKFFJEB>
{
	private static readonly MessageParser<IMGGJKFFJEB> MMNJJHHIGGP = new MessageParser<IMGGJKFFJEB>(() => new IMGGJKFFJEB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IGCGDPCLODN = 2;

	private uint FFDHHEFEMLE;

	public const int POEMOGPNLLJ = 3;

	private static readonly MapField<int, int>.Codec IIHFLLKDJHG = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> ILIPFILJMPE = new MapField<int, int>();

	public const int LNIDIIHPILH = 4;

	private static readonly FieldCodec<uint> LFHMMDGCKGI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> ONLGLHKJLHN = new RepeatedField<uint>();

	public const int KOFKMCMBMHP = 5;

	private static readonly FieldCodec<uint> MOBKKHDOPLP = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> MPPBEJOGLHF = new RepeatedField<uint>();

	public const int FGOOJBDIDGB = 6;

	private static readonly MapField<int, int>.Codec JECCJDBHMII = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> JIEJHFDFDKI = new MapField<int, int>();

	public const int FJOKEOPDLID = 7;

	private JPKBLHJDOAI LKEIAACNKFG;

	public const int IDBGDCDFOHA = 8;

	private JPKBLHJDOAI EEGLLLFEPKP;

	public const int JABNOGPNLEP = 9;

	private JPKBLHJDOAI FLEPKKHLBFC;

	public const int IEPPDNNNJBA = 10;

	private JPKBLHJDOAI AEKCEIGBEDA;

	public const int NMFDMMACNMK = 11;

	private JPKBLHJDOAI PJDIPEFHJHD;

	public const int PIIKBIJMPFC = 12;

	private JPKBLHJDOAI AAFCALAHBMK;

	public const int PODAOFFEMKI = 13;

	private uint NAEHFHJBOAG;

	public const int PFFIHLAEOCM = 14;

	private uint ODNKEKFPGCC;

	[DebuggerNonUserCode]
	public static MessageParser<IMGGJKFFJEB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEndlessReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DJMFMMBBNOO
	{
		get
		{
			return FFDHHEFEMLE;
		}
		set
		{
			FFDHHEFEMLE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> KPJOEECFLDA => ILIPFILJMPE;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MIAAMPKPIJO => ONLGLHKJLHN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FBFAOIDENGB => MPPBEJOGLHF;

	[DebuggerNonUserCode]
	public MapField<int, int> FLLHOKDFKGO => JIEJHFDFDKI;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MEICMJKOAII
	{
		get
		{
			return LKEIAACNKFG;
		}
		set
		{
			LKEIAACNKFG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HBIEPNHJGFN
	{
		get
		{
			return EEGLLLFEPKP;
		}
		set
		{
			EEGLLLFEPKP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FKOIDHOMFBH
	{
		get
		{
			return FLEPKKHLBFC;
		}
		set
		{
			FLEPKKHLBFC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IPODKFEJEOJ
	{
		get
		{
			return AEKCEIGBEDA;
		}
		set
		{
			AEKCEIGBEDA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JMDMPKKBIFO
	{
		get
		{
			return PJDIPEFHJHD;
		}
		set
		{
			PJDIPEFHJHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BLIFFAPLFGM
	{
		get
		{
			return AAFCALAHBMK;
		}
		set
		{
			AAFCALAHBMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KDKGJAJGIBN
	{
		get
		{
			return NAEHFHJBOAG;
		}
		set
		{
			NAEHFHJBOAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ELOFGPGIGBI
	{
		get
		{
			return ODNKEKFPGCC;
		}
		set
		{
			ODNKEKFPGCC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CKCNLFBBJOJ => DJMFMMBBNOO;

	public MapField<int, int> MLGBINOIIIF => KPJOEECFLDA;

	public RepeatedField<uint> NCJOAIHMEEO => MIAAMPKPIJO;

	public RepeatedField<uint> MFHLHEIHGIC => FBFAOIDENGB;

	public MapField<int, int> PCFKMKMENCD => FLLHOKDFKGO;

	public JPKBLHJDOAI FKCHMPPMNEH => MEICMJKOAII;

	public JPKBLHJDOAI MEEFOMKPGGO => HBIEPNHJGFN;

	public JPKBLHJDOAI LCHLIKCCHMD => FKOIDHOMFBH;

	public JPKBLHJDOAI IEJIDMJLDPD => IPODKFEJEOJ;

	public JPKBLHJDOAI DIBKOLGIKOM => JMDMPKKBIFO;

	public JPKBLHJDOAI PPJKMIDBJDN => BLIFFAPLFGM;

	public uint PCCPNNOINDB => KDKGJAJGIBN;

	public uint DFOFKAMOOOG => ELOFGPGIGBI;

	[DebuggerNonUserCode]
	public IMGGJKFFJEB Clone()
	{
		return new IMGGJKFFJEB(this);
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
				DJMFMMBBNOO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				ILIPFILJMPE.AddEntriesFrom(NJLELAOLJLP, IIHFLLKDJHG);
				break;
			case 32u:
			case 34u:
				ONLGLHKJLHN.AddEntriesFrom(NJLELAOLJLP, LFHMMDGCKGI);
				break;
			case 40u:
			case 42u:
				MPPBEJOGLHF.AddEntriesFrom(NJLELAOLJLP, MOBKKHDOPLP);
				break;
			case 50u:
				JIEJHFDFDKI.AddEntriesFrom(NJLELAOLJLP, JECCJDBHMII);
				break;
			case 58u:
				if (LKEIAACNKFG == null)
				{
					LKEIAACNKFG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LKEIAACNKFG);
				break;
			case 66u:
				if (EEGLLLFEPKP == null)
				{
					EEGLLLFEPKP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EEGLLLFEPKP);
				break;
			case 74u:
				if (FLEPKKHLBFC == null)
				{
					FLEPKKHLBFC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FLEPKKHLBFC);
				break;
			case 82u:
				if (AEKCEIGBEDA == null)
				{
					AEKCEIGBEDA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AEKCEIGBEDA);
				break;
			case 90u:
				if (PJDIPEFHJHD == null)
				{
					PJDIPEFHJHD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PJDIPEFHJHD);
				break;
			case 98u:
				if (AAFCALAHBMK == null)
				{
					AAFCALAHBMK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AAFCALAHBMK);
				break;
			case 104u:
				KDKGJAJGIBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				ELOFGPGIGBI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DJMFMMBBNOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJMFMMBBNOO);
		}
		num += ILIPFILJMPE.CalculateSize(IIHFLLKDJHG);
		num += ONLGLHKJLHN.CalculateSize(LFHMMDGCKGI);
		num += MPPBEJOGLHF.CalculateSize(MOBKKHDOPLP);
		num += JIEJHFDFDKI.CalculateSize(JECCJDBHMII);
		if (LKEIAACNKFG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MEICMJKOAII);
		}
		if (EEGLLLFEPKP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HBIEPNHJGFN);
		}
		if (FLEPKKHLBFC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKOIDHOMFBH);
		}
		if (AEKCEIGBEDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPODKFEJEOJ);
		}
		if (PJDIPEFHJHD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JMDMPKKBIFO);
		}
		if (AAFCALAHBMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BLIFFAPLFGM);
		}
		if (KDKGJAJGIBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDKGJAJGIBN);
		}
		if (ELOFGPGIGBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELOFGPGIGBI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMGGJKFFJEB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DJMFMMBBNOO != 0)
		{
			DJMFMMBBNOO = FAGMGGJEEDO.DJMFMMBBNOO;
		}
		ILIPFILJMPE.Add(FAGMGGJEEDO.ILIPFILJMPE);
		ONLGLHKJLHN.Add(FAGMGGJEEDO.ONLGLHKJLHN);
		MPPBEJOGLHF.Add(FAGMGGJEEDO.MPPBEJOGLHF);
		JIEJHFDFDKI.Add(FAGMGGJEEDO.JIEJHFDFDKI);
		if (FAGMGGJEEDO.LKEIAACNKFG != null)
		{
			if (LKEIAACNKFG == null)
			{
				LKEIAACNKFG = new JPKBLHJDOAI();
			}
			MEICMJKOAII.MergeFrom(FAGMGGJEEDO.MEICMJKOAII);
		}
		if (FAGMGGJEEDO.EEGLLLFEPKP != null)
		{
			if (EEGLLLFEPKP == null)
			{
				EEGLLLFEPKP = new JPKBLHJDOAI();
			}
			HBIEPNHJGFN.MergeFrom(FAGMGGJEEDO.HBIEPNHJGFN);
		}
		if (FAGMGGJEEDO.FLEPKKHLBFC != null)
		{
			if (FLEPKKHLBFC == null)
			{
				FLEPKKHLBFC = new JPKBLHJDOAI();
			}
			FKOIDHOMFBH.MergeFrom(FAGMGGJEEDO.FKOIDHOMFBH);
		}
		if (FAGMGGJEEDO.AEKCEIGBEDA != null)
		{
			if (AEKCEIGBEDA == null)
			{
				AEKCEIGBEDA = new JPKBLHJDOAI();
			}
			IPODKFEJEOJ.MergeFrom(FAGMGGJEEDO.IPODKFEJEOJ);
		}
		if (FAGMGGJEEDO.PJDIPEFHJHD != null)
		{
			if (PJDIPEFHJHD == null)
			{
				PJDIPEFHJHD = new JPKBLHJDOAI();
			}
			JMDMPKKBIFO.MergeFrom(FAGMGGJEEDO.JMDMPKKBIFO);
		}
		if (FAGMGGJEEDO.AAFCALAHBMK != null)
		{
			if (AAFCALAHBMK == null)
			{
				AAFCALAHBMK = new JPKBLHJDOAI();
			}
			BLIFFAPLFGM.MergeFrom(FAGMGGJEEDO.BLIFFAPLFGM);
		}
		if (FAGMGGJEEDO.KDKGJAJGIBN != 0)
		{
			KDKGJAJGIBN = FAGMGGJEEDO.KDKGJAJGIBN;
		}
		if (FAGMGGJEEDO.ELOFGPGIGBI != 0)
		{
			ELOFGPGIGBI = FAGMGGJEEDO.ELOFGPGIGBI;
		}
	}

	[DebuggerNonUserCode]
	public IMGGJKFFJEB()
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
		if (DJMFMMBBNOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DJMFMMBBNOO);
		}
		ILIPFILJMPE.WriteTo(PIDKCNDGKEF, IIHFLLKDJHG);
		ONLGLHKJLHN.WriteTo(PIDKCNDGKEF, LFHMMDGCKGI);
		MPPBEJOGLHF.WriteTo(PIDKCNDGKEF, MOBKKHDOPLP);
		JIEJHFDFDKI.WriteTo(PIDKCNDGKEF, JECCJDBHMII);
		if (LKEIAACNKFG != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MEICMJKOAII);
		}
		if (EEGLLLFEPKP != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HBIEPNHJGFN);
		}
		if (FLEPKKHLBFC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(FKOIDHOMFBH);
		}
		if (AEKCEIGBEDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(IPODKFEJEOJ);
		}
		if (PJDIPEFHJHD != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(JMDMPKKBIFO);
		}
		if (AAFCALAHBMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(BLIFFAPLFGM);
		}
		if (KDKGJAJGIBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(KDKGJAJGIBN);
		}
		if (ELOFGPGIGBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(ELOFGPGIGBI);
		}
	}

	[DebuggerNonUserCode]
	public IMGGJKFFJEB(IMGGJKFFJEB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FFDHHEFEMLE = FAGMGGJEEDO.FFDHHEFEMLE;
		ILIPFILJMPE = FAGMGGJEEDO.ILIPFILJMPE.Clone();
		ONLGLHKJLHN = FAGMGGJEEDO.ONLGLHKJLHN.Clone();
		MPPBEJOGLHF = FAGMGGJEEDO.MPPBEJOGLHF.Clone();
		JIEJHFDFDKI = FAGMGGJEEDO.JIEJHFDFDKI.Clone();
		MEICMJKOAII = ((FAGMGGJEEDO.LKEIAACNKFG != null) ? FAGMGGJEEDO.MEICMJKOAII.Clone() : null);
		HBIEPNHJGFN = ((FAGMGGJEEDO.EEGLLLFEPKP != null) ? FAGMGGJEEDO.HBIEPNHJGFN.Clone() : null);
		FKOIDHOMFBH = ((FAGMGGJEEDO.FLEPKKHLBFC != null) ? FAGMGGJEEDO.FKOIDHOMFBH.Clone() : null);
		IPODKFEJEOJ = ((FAGMGGJEEDO.AEKCEIGBEDA != null) ? FAGMGGJEEDO.IPODKFEJEOJ.Clone() : null);
		JMDMPKKBIFO = ((FAGMGGJEEDO.PJDIPEFHJHD != null) ? FAGMGGJEEDO.JMDMPKKBIFO.Clone() : null);
		BLIFFAPLFGM = ((FAGMGGJEEDO.AAFCALAHBMK != null) ? FAGMGGJEEDO.BLIFFAPLFGM.Clone() : null);
		NAEHFHJBOAG = FAGMGGJEEDO.NAEHFHJBOAG;
		ODNKEKFPGCC = FAGMGGJEEDO.ODNKEKFPGCC;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DJMFMMBBNOO != 0)
		{
			num ^= DJMFMMBBNOO.GetHashCode();
		}
		num ^= KPJOEECFLDA.GetHashCode();
		num ^= ONLGLHKJLHN.GetHashCode();
		num ^= MPPBEJOGLHF.GetHashCode();
		num ^= FLLHOKDFKGO.GetHashCode();
		if (LKEIAACNKFG != null)
		{
			num ^= MEICMJKOAII.GetHashCode();
		}
		if (EEGLLLFEPKP != null)
		{
			num ^= HBIEPNHJGFN.GetHashCode();
		}
		if (FLEPKKHLBFC != null)
		{
			num ^= FKOIDHOMFBH.GetHashCode();
		}
		if (AEKCEIGBEDA != null)
		{
			num ^= IPODKFEJEOJ.GetHashCode();
		}
		if (PJDIPEFHJHD != null)
		{
			num ^= JMDMPKKBIFO.GetHashCode();
		}
		if (AAFCALAHBMK != null)
		{
			num ^= BLIFFAPLFGM.GetHashCode();
		}
		if (KDKGJAJGIBN != 0)
		{
			num ^= KDKGJAJGIBN.GetHashCode();
		}
		if (ELOFGPGIGBI != 0)
		{
			num ^= ELOFGPGIGBI.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMGGJKFFJEB);
	}

	[DebuggerNonUserCode]
	public bool Equals(IMGGJKFFJEB FAGMGGJEEDO)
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
		if (DJMFMMBBNOO != FAGMGGJEEDO.DJMFMMBBNOO)
		{
			return false;
		}
		if (!KPJOEECFLDA.Equals(FAGMGGJEEDO.KPJOEECFLDA))
		{
			return false;
		}
		if (!ONLGLHKJLHN.Equals(FAGMGGJEEDO.ONLGLHKJLHN))
		{
			return false;
		}
		if (!MPPBEJOGLHF.Equals(FAGMGGJEEDO.MPPBEJOGLHF))
		{
			return false;
		}
		if (!FLLHOKDFKGO.Equals(FAGMGGJEEDO.FLLHOKDFKGO))
		{
			return false;
		}
		if (!object.Equals(MEICMJKOAII, FAGMGGJEEDO.MEICMJKOAII))
		{
			return false;
		}
		if (!object.Equals(HBIEPNHJGFN, FAGMGGJEEDO.HBIEPNHJGFN))
		{
			return false;
		}
		if (!object.Equals(FKOIDHOMFBH, FAGMGGJEEDO.FKOIDHOMFBH))
		{
			return false;
		}
		if (!object.Equals(IPODKFEJEOJ, FAGMGGJEEDO.IPODKFEJEOJ))
		{
			return false;
		}
		if (!object.Equals(JMDMPKKBIFO, FAGMGGJEEDO.JMDMPKKBIFO))
		{
			return false;
		}
		if (!object.Equals(BLIFFAPLFGM, FAGMGGJEEDO.BLIFFAPLFGM))
		{
			return false;
		}
		if (KDKGJAJGIBN != FAGMGGJEEDO.KDKGJAJGIBN)
		{
			return false;
		}
		if (ELOFGPGIGBI != FAGMGGJEEDO.ELOFGPGIGBI)
		{
			return false;
		}
		return true;
	}
}

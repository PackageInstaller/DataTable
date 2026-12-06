using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using Google.Protobuf;
using ProtoObject;
using UnityEngine;

public class FHHNLAPFFLG : PENCEDNKCJF
{
	private DarkZoneStcHeader JHJHOKICFIG;

	[CompilerGenerated]
	private IFABCKAKKFG EONNABFCIOA__BackingField;

	private List<FHOACECHAHK> DGGKKKDNLAD = new List<FHOACECHAHK>(100);

	private List<BPMGPDOJIBJ> ALAMDAGACLB;

	[CompilerGenerated]
	private JPFPHPAMBKA FFEDLGEOMGA__BackingField;

	public IFABCKAKKFG BONJLMMGMMJ
	{
		[CompilerGenerated]
		get
		{
			return EONNABFCIOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EONNABFCIOA__BackingField = value;
		}
	}

	public JPFPHPAMBKA HBDJEKPOJAA
	{
		[CompilerGenerated]
		get
		{
			return FFEDLGEOMGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFEDLGEOMGA__BackingField = value;
		}
	}

	public override AAMLGCPGCCG DEEJLMOGKGK
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public void LKPMNJANEIP(NCNLJOAEJGK EBEGDAHJLMF, fix64 DLGKCNPIMMD, MADPBOMAJEK OIPNMIIEPGM, ref List<NCNLJOAEJGK> FIACHJEPBAI, int MNJOIOEHOLD)
	{
		CNCNIMPHOAM.ELAEOKOONPP(HBDJEKPOJAA, EBEGDAHJLMF, DLGKCNPIMMD, OIPNMIIEPGM, ref FIACHJEPBAI, MNJOIOEHOLD, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		for (int num = FIACHJEPBAI.Count - 1; num >= 0; num--)
		{
			NCNLJOAEJGK nCNLJOAEJGK = FIACHJEPBAI.get_Item(num);
			if (!HBDJEKPOJAA.NDINPIDCIKK(nCNLJOAEJGK) || nCNLJOAEJGK.AFLEEEPAHJC || nCNLJOAEJGK.PPOPJHJABOH || nCNLJOAEJGK.LJENIPPOOHC || !OEOECJDKKGM.ACGPIHIONPP(BONJLMMGMMJ, EBEGDAHJLMF, nCNLJOAEJGK, MNJOIOEHOLD) || nCNLJOAEJGK.PPPFEEDEDIK() <= 0 || BONJLMMGMMJ.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				FIACHJEPBAI.RemoveAt(num);
			}
		}
	}

	public void HIBINFLMALG(out Vector2 KBAGFBEEOLP, out Vector2 MMCDNDLBJID)
	{
		float num = IPDOOONLBFL.MHPACOAEGAP.AEGDKGKFIEC();
		float x = (float)(HBDJEKPOJAA.KCEBGBAJOJJ - HBDJEKPOJAA.OCOKJBLDFFD) * num;
		float y = (float)(HBDJEKPOJAA.AFLNLPINBHC - HBDJEKPOJAA.BEMNKOPKJAG) * num;
		KBAGFBEEOLP = new Vector2(x, y);
		MMCDNDLBJID = new Vector2((float)(int)HBDJEKPOJAA.OCOKJBLDFFD * num, (float)(int)HBDJEKPOJAA.BEMNKOPKJAG * num);
	}

	public void OFHIHCBDLAD(int AGKADOCAFLD)
	{
		HBDJEKPOJAA = new JPFPHPAMBKA();
		BONJLMMGMMJ = new IFABCKAKKFG();
		JOELGOHJOJF(AGKADOCAFLD);
		CONOFKDLHII.OGEDKCPHMHN();
	}

	public MICJOAPKCJA FEPIJFDLKGF(SLGInfo AKLBEIFGDII)
	{
		Dictionary<uint, HashSet<uint>> GCGLPPKMCCH = null;
		Dictionary<uint, CONOFKDLHII.ALJKDHKEDGI> NBCOLMNCAHJ = null;
		CONOFKDLHII.NBLAHAGMJFA(AKLBEIFGDII.Transfer, ref GCGLPPKMCCH, ref NBCOLMNCAHJ);
		MICJOAPKCJA mICJOAPKCJA = new MICJOAPKCJA();
		mICJOAPKCJA.FJLPDJOIEAI = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		mICJOAPKCJA.HLPFBCFMBNI = AKLBEIFGDII;
		mICJOAPKCJA.IDCDOBMGOKG = (byte)AKLBEIFGDII.MapIndex;
		mICJOAPKCJA.MDLJCPCEJCM = (int)(AKLBEIFGDII.X - 1);
		mICJOAPKCJA.JNMGEKPDOCF = (int)(AKLBEIFGDII.Y - 1);
		ushort fABHKIENPEK = (ushort)Mathf.Max(0, OEOECJDKKGM.PNLPOAPCPPF(AKLBEIFGDII.Point));
		ushort lMBGELDDLDF = (ushort)Mathf.Max(0, OEOECJDKKGM.MGPCLHCKCHA(AKLBEIFGDII.Point));
		mICJOAPKCJA.GDNHGDBGDJN(OEOECJDKKGM.OOMJHFMKNCA(fABHKIENPEK, lMBGELDDLDF));
		int mapIndex = (int)AKLBEIFGDII.MapIndex;
		foreach (FHOACECHAHK item in ALAMDAGACLB.get_Item(Mathf.Max(0, mapIndex - 1)).MDOEPDEILIN)
		{
			FHOACECHAHK value = PPFFLGOLCNI(item, GCGLPPKMCCH, NBCOLMNCAHJ);
			mICJOAPKCJA.PHCIBPKGEAC.Add(item.BJHIGAPDGBP, value);
		}
		return mICJOAPKCJA;
	}

	private void JOELGOHJOJF(int AGKADOCAFLD)
	{
		byte[] array = Singleton<JIHMNDGPNMF>.Instance.MGEKGBJNPAF(AGKADOCAFLD.ToString());
		if (array == null)
		{
			return;
		}
		MemoryStream memoryStream = new MemoryStream(array);
		int num = 4;
		byte[] array2 = new byte[num];
		memoryStream.Read(array2, 0, num);
		int num2 = BitConverter.ToInt32(array2, 0);
		byte[] array3 = new byte[num2];
		memoryStream.Read(array3, 0, num2);
		JHJHOKICFIG = new DarkZoneStcHeader();
		ALAMDAGACLB = new List<BPMGPDOJIBJ>();
		JHJHOKICFIG.MergeFrom(array3);
		HashSet<uint> hashSet = new HashSet<uint>();
		HBDJEKPOJAA.PIAPJOMCPMB(2, 2, 100, 100);
		DGGKKKDNLAD.Clear();
		foreach (KeyValuePair<uint, ByteString> gridsDatum in JHJHOKICFIG.GridsData)
		{
			byte[] data = gridsDatum.Value.ToByteArray();
			BPMGPDOJIBJ bPMGPDOJIBJ = new BPMGPDOJIBJ();
			bPMGPDOJIBJ.MergeFrom(data);
			ALAMDAGACLB.Add(bPMGPDOJIBJ);
			foreach (FHOACECHAHK item in bPMGPDOJIBJ.MDOEPDEILIN)
			{
				DGGKKKDNLAD.Add(item);
				NCNLJOAEJGK nCNLJOAEJGK = new NCNLJOAEJGK(item);
				if (hashSet.Add(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					HBDJEKPOJAA.KFPGIFDHNDP(nCNLJOAEJGK);
				}
			}
		}
		memoryStream.Close();
		HBDJEKPOJAA.JFHBGJBFFJP = true;
		BONJLMMGMMJ.MPEHMKBMIGM(DGGKKKDNLAD, HBDJEKPOJAA);
		DGGKKKDNLAD.Clear();
	}

	public byte PPPFEEDEDIK(uint PLBJLNMMDCI)
	{
		return DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.IEOBGDIDEMA(PLBJLNMMDCI);
	}

	public FHOACECHAHK PPFFLGOLCNI(FHOACECHAHK KBIPKMJGFLC, Dictionary<uint, HashSet<uint>> GCGLPPKMCCH, Dictionary<uint, CONOFKDLHII.ALJKDHKEDGI> NBCOLMNCAHJ)
	{
		CONOFKDLHII.CLHABJEFCPK(KBIPKMJGFLC, GCGLPPKMCCH);
		CONOFKDLHII.EACDLAMGFFI(KBIPKMJGFLC, NBCOLMNCAHJ);
		return KBIPKMJGFLC;
	}
}

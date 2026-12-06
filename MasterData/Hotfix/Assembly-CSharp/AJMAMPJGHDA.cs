using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class AJMAMPJGHDA
{
	[CompilerGenerated]
	private readonly AOGPPEHKHIF JELFANEHIHN__BackingField;

	[CompilerGenerated]
	private readonly string JFGNAMIJDGH__BackingField;

	public readonly Dictionary<int, int> GGIPJPMBKJM = new Dictionary<int, int>(32);

	public readonly Dictionary<KPNIDJECOML, int> MOGHJPFIGFM = new Dictionary<KPNIDJECOML, int>(32);

	public readonly Dictionary<KPNIDJECOML, int> BEODMKOFLMC = new Dictionary<KPNIDJECOML, int>(64);

	[CompilerGenerated]
	private bool LGOPBJKLIJC__BackingField;

	public uint OMPKIALFHKL => GOIGHHDIENL.FKAJGHEDAHC;

	public PCODPEIDJAH DLIOGPHHGBC => GOIGHHDIENL.GOIGHHDIENL;

	public bool CHNMJJECDFL => GOIGHHDIENL.CKFLHHDEGKC();

	public AOGPPEHKHIF GOIGHHDIENL
	{
		[CompilerGenerated]
		get
		{
			return JELFANEHIHN__BackingField;
		}
	}

	public string BFBADFOJAOI
	{
		[CompilerGenerated]
		get
		{
			return JFGNAMIJDGH__BackingField;
		}
	}

	public bool JPEPGCHBBKD => GOIGHHDIENL?.FOPDLABIJEF ?? false;

	public bool LFKNJJOCMHA
	{
		[CompilerGenerated]
		get
		{
			return LGOPBJKLIJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGOPBJKLIJC__BackingField = value;
		}
	}

	public AJMAMPJGHDA(GLHJJIHKCFG AHIMLLJCLLP)
	{
		JELFANEHIHN__BackingField = new AOGPPEHKHIF();
		GOIGHHDIENL.PKBKGFGNFBL(AHIMLLJCLLP);
		DPOILOJOIAD();
		uint fKAJGHEDAHC = GOIGHHDIENL.FKAJGHEDAHC;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(fKAJGHEDAHC);
		if (dataById == null)
		{
			JFGNAMIJDGH__BackingField = null;
		}
		else
		{
			JFGNAMIJDGH__BackingField = "Avatar_Head_" + dataById.CLPIBAHMDDP;
		}
	}

	public void IJPJGCPJOAO(RepeatedField<FCCBPBKGKCN> MICCLOKMHLG)
	{
		if (MICCLOKMHLG != null)
		{
			for (int i = 0; i < MICCLOKMHLG.Count; i++)
			{
				FCCBPBKGKCN fCCBPBKGKCN = MICCLOKMHLG[i];
				GGIPJPMBKJM.set_Item(fCCBPBKGKCN.BJHIGAPDGBP, fCCBPBKGKCN.DNKINNAGKKE);
			}
		}
	}

	private void DHBHENFLJEL(uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD == 0)
		{
			return;
		}
		MapField<int, int> mapField = LKPKEOCIFAI.KNCIDPGPNNP.GetDataById(DONIJOKCEHD)?.NOMENHIKNNL;
		if (mapField == null)
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in mapField)
		{
			KPNIDJECOML key = (KPNIDJECOML)item.Key;
			MOGHJPFIGFM.TryGetValue(key, out var value);
			MOGHJPFIGFM.set_Item(key, value + item.Value);
		}
	}

	public void DPOILOJOIAD()
	{
		MOGHJPFIGFM.Clear();
		DHBHENFLJEL(LKPKEOCIFAI.PBKDJDIEMAG.GBDFMBLNLGA);
		if (GOIGHHDIENL?.IDGDKDPFHBM != null)
		{
			DHBHENFLJEL(GOIGHHDIENL.IDGDKDPFHBM.LGCFOBMLIIB);
		}
	}

	public void FHBKOFEONPP()
	{
		BEODMKOFLMC.Clear();
		AFNLIALJFKH aFNLIALJFKH = GOIGHHDIENL?.CBJAMPFONMK;
		if (aFNLIALJFKH != null)
		{
			(KPNIDJECOML, Func<AFNLIALJFKH, uint>)[] fPDBAKAJCPC = LKPOBPIDKMI.FPDBAKAJCPC;
			for (int i = 0; i < fPDBAKAJCPC.Length; i++)
			{
				var (key, func) = fPDBAKAJCPC[i];
				BEODMKOFLMC.TryGetValue(key, out var value);
				BEODMKOFLMC.set_Item(key, value + (int)func(aFNLIALJFKH));
			}
		}
		RepeatedField<NJEDNGHNLKB> repeatedField = GOIGHHDIENL?.GOOJKACKHMK?.JDHPLLHFJOB;
		if (repeatedField == null)
		{
			return;
		}
		foreach (NJEDNGHNLKB item in repeatedField)
		{
			if (item == null || item.LPPNHNIELOA == 0)
			{
				continue;
			}
			IJJCGHOAMOD dataById = LKPKEOCIFAI.KFODGFEEHBF.GetDataById(item.LPPNHNIELOA);
			if (dataById == null || dataById.CBFPNKJJKLB == 0)
			{
				continue;
			}
			FEFLNFPDAKK dataById2 = LKPKEOCIFAI.DFHEMHCEMCP.GetDataById(dataById.CBFPNKJJKLB);
			if (dataById2?.NOMENHIKNNL?.OMLJOLDNBOE != null)
			{
				for (int j = 0; j < dataById2.NOMENHIKNNL.OMLJOLDNBOE.Count; j++)
				{
					KPNIDJECOML key2 = (KPNIDJECOML)dataById2.NOMENHIKNNL.OMLJOLDNBOE[j];
					BEODMKOFLMC.TryGetValue(key2, out var value2);
					BEODMKOFLMC.set_Item(key2, value2 + dataById2.NOMENHIKNNL.DNKINNAGKKE[j]);
				}
			}
		}
	}
}

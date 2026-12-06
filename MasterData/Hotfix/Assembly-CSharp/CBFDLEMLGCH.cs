using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBFDLEMLGCH
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	[CompilerGenerated]
	private uint GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private uint BKNPMDJGFKL__BackingField;

	private uint BLONBAKKMBE;

	private Action EJPBNNJJEDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform ABDALNLHEPI;

	private RectTransform AEJKHIPKDNJ;

	private Text ALECGJNLLNK;

	private Button DODANKLOPFJ;

	private Button MEINNPALLAK;

	private ProgressBar_ItemActive KABAJEGCIAK;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public uint NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public uint CBLHHMLLKCE
	{
		[CompilerGenerated]
		get
		{
			return BKNPMDJGFKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKNPMDJGFKL__BackingField = value;
		}
	}

	public CBFDLEMLGCH(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(DODANKLOPFJ).onClick = KPHALPGMHAH;
		MHCKECCEIAH.DCCGIKDBLPO(MEINNPALLAK).onClick = MJPAFFIBBCO;
	}

	public void GHFBIPNAGJM(bool IMBDBDFDNLH)
	{
		AEJKHIPKDNJ.gameObject.SetActive(IMBDBDFDNLH);
	}

	public void OOBMAFNFHCM()
	{
		DODANKLOPFJ.interactable = CBLHHMLLKCE != 0;
		MEINNPALLAK.interactable = CBLHHMLLKCE != BLONBAKKMBE;
		ALECGJNLLNK.text = CBLHHMLLKCE.ToString();
		BPBNPJJHEKA.PNIJEOPHBEE();
		ABDALNLHEPI?.gameObject.SetActive(CBLHHMLLKCE == 0);
		if (CBLHHMLLKCE == 0)
		{
			KABAJEGCIAK?.EFNODPDPDBH(0);
			return;
		}
		List<uint> list = IKNJDCOHGPN.GMBACJEEACH().AKFBPHIKGDJ.KCFJGOGNLNM(NLCEOGLCJCH);
		if (list != null)
		{
			KABAJEGCIAK?.EFNODPDPDBH((float)CBLHHMLLKCE / (float)list.Count);
			uint iHCHOJFOAAJ = list.get_Item((int)(CBLHHMLLKCE - 1));
			string[] array = IKNJDCOHGPN.GMBACJEEACH().AKFBPHIKGDJ.HAFHJKGEDBP(iHCHOJFOAAJ);
			foreach (string bFMLOLHOLPC in array)
			{
				Transform transform = BPBNPJJHEKA.JBJILGPFMHJ();
				transform.SetParent(BPBNPJJHEKA.transform.parent);
				transform.SetParent(BPBNPJJHEKA.transform);
				new KPOKNNBDKEA(transform).PKBKGFGNFBL(bFMLOLHOLPC);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reduce");
		MEINNPALLAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Increase");
		KABAJEGCIAK = EBPOFLJGDIC.GMBACJEEACH<ProgressBar_ItemActive>("mProgressBar");
	}

	private void MJPAFFIBBCO(GameObject PJIBLJBPEAO)
	{
		if (CBLHHMLLKCE < BLONBAKKMBE)
		{
			CBLHHMLLKCE++;
			OOBMAFNFHCM();
			EJPBNNJJEDL?.Invoke();
		}
	}

	public void PKBKGFGNFBL(uint PAPJDGEPNMB, string LOFOELMBDBM)
	{
		NLCEOGLCJCH = PAPJDGEPNMB;
		BLONBAKKMBE = (uint)(IKNJDCOHGPN.GMBACJEEACH().AKFBPHIKGDJ.KCFJGOGNLNM(NLCEOGLCJCH)?.Count ?? 0);
		MDPHBEDHNFI.text = LOFOELMBDBM;
	}

	public void EPCNDENDMDJ(Action EKKHGACDHMG)
	{
		EJPBNNJJEDL = EKKHGACDHMG;
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		CBLHHMLLKCE = JJDBINEHHEK;
		OOBMAFNFHCM();
	}

	private void KPHALPGMHAH(GameObject PJIBLJBPEAO)
	{
		if (CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE--;
			OOBMAFNFHCM();
			EJPBNNJJEDL?.Invoke();
		}
	}
}

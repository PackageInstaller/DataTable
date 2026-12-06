using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JLLODJFOENO
{
	private Action LJNPMIJKJDJ;

	private RepeatedField<uint> DCLKHKDCPGB;

	private int GBFDGLCHEBG;

	private List<TextMeshProUGUI> CMCDCJMFIIJ = new List<TextMeshProUGUI>();

	private float MFDOOCGEHMM = 0.5f;

	private float PDOKHIIBNJL;

	private bool HHILJFGNNJI;

	private bool IEINFEFNJKI;

	private uint EBGHHMIKNKK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private TextMeshProUGUI EGGFMCMCMOK;

	private RectTransform FIBMHJMKFBD;

	private Button GDAFPBPJKPG;

	private void FJNHIPFPBME()
	{
		if (IEINFEFNJKI)
		{
			NFFMCHGJFPC();
			return;
		}
		HHILJFGNNJI = false;
		PDOKHIIBNJL = 0f;
		CGBMGEDJEOK.BGDBJAEOCMN((int)LKPKEOCIFAI.LHEBPJGJDAB.GetDataById(DCLKHKDCPGB[GBFDGLCHEBG - 1]).PFMGBJIDGNE);
		for (int i = GBFDGLCHEBG; i < DCLKHKDCPGB.Count + 1; i++)
		{
			BDGFOOECIJH(FBOBCFDNMJE: false);
		}
		PMDGGCIDHGD content = new PMDGGCIDHGD(EBGHHMIKNKK, FNEABMPELOI.Monologue, 1);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryPuzzleLog, null, content);
	}

	private void NFFMCHGJFPC()
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LJNPMIJKJDJ?.Invoke();
	}

	public void LKOLLIOIEBI()
	{
		if (!HHILJFGNNJI)
		{
			return;
		}
		if (Time.deltaTime + PDOKHIIBNJL >= MFDOOCGEHMM)
		{
			if (!CriWareAudioController.JGFCMPIDEGA())
			{
				HHILJFGNNJI = false;
				PDOKHIIBNJL = 0f;
				BDGFOOECIJH(FBOBCFDNMJE: true);
			}
		}
		else
		{
			PDOKHIIBNJL += Time.deltaTime;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint LFFPPHOEJDC, Action ECEEOMFCHKE)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		FIBMHJMKFBD.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EGGFMCMCMOK.text = "";
		LJNPMIJKJDJ = ECEEOMFCHKE;
		DCLKHKDCPGB = LKPKEOCIFAI.KJCEECBELEI.GetDataById(LFFPPHOEJDC)?.BJHIGAPDGBP;
		if (DCLKHKDCPGB == null)
		{
			NFFMCHGJFPC();
			return;
		}
		GBFDGLCHEBG = 0;
		HHILJFGNNJI = false;
		PDOKHIIBNJL = 0f;
		IEINFEFNJKI = false;
		BDGFOOECIJH(FBOBCFDNMJE: true);
	}

	private void BDGFOOECIJH(bool FBOBCFDNMJE)
	{
		if (GBFDGLCHEBG >= DCLKHKDCPGB.Count)
		{
			FIBMHJMKFBD.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			IEINFEFNJKI = true;
			return;
		}
		OHNJNCCALDF dataById = LKPKEOCIFAI.LHEBPJGJDAB.GetDataById(DCLKHKDCPGB[GBFDGLCHEBG]);
		string text = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0) ? dataById.NBLHOEDFMFH.EFBNCCHMFCE : dataById.GIALBMCKILN.EFBNCCHMFCE);
		if (EGGFMCMCMOK.text.Length <= 0)
		{
			EGGFMCMCMOK.text = text;
		}
		else
		{
			EGGFMCMCMOK.text = EGGFMCMCMOK.text + "\n" + text;
		}
		GBFDGLCHEBG++;
		if (FBOBCFDNMJE)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.PFMGBJIDGNE);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.LMOCGFBLKKG);
			}
			HHILJFGNNJI = true;
		}
	}

	public JLLODJFOENO(Transform IIHMKDNGOAA, uint PAPNJOHELJJ)
	{
		EBGHHMIKNKK = PAPNJOHELJJ;
		CABFAEFNFJI(IIHMKDNGOAA);
		EGGFMCMCMOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		FJNHIPFPBME();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<TextMeshProUGUI>("mText_Content");
		FIBMHJMKFBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_ClickContinue");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}
}

using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOOCNOKHLLB
{
	private uint IHGDNGKAEBP;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HHLCCPMCHCB;

	private Button MFOACPGPPMN;

	private RectTransform MMCHBCCBLJP;

	private RectTransform GMJGMENDLDL;

	private Text MDPHBEDHNFI;

	private Text PCJFODDCAKF;

	private SmoothMask DFPALKFMADL;

	private RectTransform HJACHMMDFAL;

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = FHFNGGGOEKD;
	}

	private void EFNODPDPDBH()
	{
		PPGKHPHIMED dataById = LKPKEOCIFAI.OGJAKDLHOHC.GetDataById(IHGDNGKAEBP);
		uint val = Singleton<MKEEOCNKMMM>.Instance.NMOEJPCPDPL(IHGDNGKAEBP);
		val = Math.Min(val, dataById.HBKAGACFDJP);
		PCJFODDCAKF.text = $"{val}/{dataById.HBKAGACFDJP}";
		DFPALKFMADL.FillAmount = (float)val * 1f / (float)dataById.HBKAGACFDJP;
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		IHGDNGKAEBP = IHCHOJFOAAJ;
		PPGKHPHIMED dataById = LKPKEOCIFAI.OGJAKDLHOHC.GetDataById(IHGDNGKAEBP);
		MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		KKGGKIDOGJK();
		OKCIDFPCPOB();
		OJEBPCEDGBL();
		EFNODPDPDBH();
		LPPAJJGAGKC();
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<MKEEOCNKMMM>.Instance.KDJBMLGNOLJ(IHGDNGKAEBP);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		MMCHBCCBLJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinished");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PCJFODDCAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Percent");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_ProgressBar");
		HJACHMMDFAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Item");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GOOCNOKHLLB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void OKCIDFPCPOB()
	{
		int num = 1;
		foreach (KeyValuePair<uint, uint> item in LKPKEOCIFAI.OGJAKDLHOHC.GetDataById(IHGDNGKAEBP).AGIAEBKPEIM)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HJACHMMDFAL.Find($"Trans_Empty{num}"), OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			num++;
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
	}

	private void KKGGKIDOGJK()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public void MHEEICBDOEE()
	{
		KKGGKIDOGJK();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void LPPAJJGAGKC()
	{
		int num = Singleton<MKEEOCNKMMM>.Instance.MHGFFEGFPMA(IHGDNGKAEBP);
		PCJFODDCAKF.color = ((num == 0) ? OGHFECDKBND.JPDCCPKBBJJ("1A2C33") : OGHFECDKBND.JPDCCPKBBJJ("F26C1C"));
		HHLCCPMCHCB.gameObject.SetActive(num == 1);
		MFOACPGPPMN.gameObject.SetActive(num == 0);
		GMJGMENDLDL.gameObject.SetActive(num == 2);
		for (int i = 0; i < JHDGFPINPLC.Count; i++)
		{
			JHDGFPINPLC.get_Item(i).OEHACFHOMIH(num == 2);
		}
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			PPGKHPHIMED dataById = LKPKEOCIFAI.OGJAKDLHOHC.GetDataById(IHGDNGKAEBP);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.HDJGHIGNODI))
			{
				GFMLFGLAMAE.DNDBOHANMDC = true;
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(dataById.HDJGHIGNODI));
			}
		}
	}
}

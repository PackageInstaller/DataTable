using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.EventSystems;

public class IMKEPHDNLPG : Singleton<IMKEPHDNLPG>
{
	[CompilerGenerated]
	private long KHAHJCDKNHC__BackingField;

	protected static int EBCJNBAPGBF = 4;

	private float OJECAKGDNPK;

	private List<DKNDONLGHBH> MMMHPMLNKOM;

	private static string OFLGBMBBNOO = "Effect_sum/Other/EFF_Command_Character_Switch";

	[CompilerGenerated]
	private DKNDONLGHBH HLBOJLKBBIB__BackingField;

	public LoungePosManager BJCCHOLBIKL;

	public Light PCICCALDKDH;

	public Light AGJNPHOAGBG;

	public long AOGLCINKCFP
	{
		[CompilerGenerated]
		get
		{
			return KHAHJCDKNHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHAHJCDKNHC__BackingField = value;
		}
	}

	public List<DKNDONLGHBH> IMAKODKGPDI
	{
		get
		{
			if (MMMHPMLNKOM == null)
			{
				MMMHPMLNKOM = new List<DKNDONLGHBH>();
			}
			return MMMHPMLNKOM;
		}
	}

	public DKNDONLGHBH JGEMOIFMFNM
	{
		[CompilerGenerated]
		get
		{
			return HLBOJLKBBIB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLBOJLKBBIB__BackingField = value;
		}
	}

	private GameObject BBKGLFHJDIK => LoungeHelper.GMOEDEAPDJM.BBKGLFHJDIK;

	public GameObject FCFAMLIADFH => BBKGLFHJDIK;

	public int NNOKJELELHD(DKNDONLGHBH BPNAMLNEDMJ)
	{
		return NNOKJELELHD(BPNAMLNEDMJ.GHOANJEJADK, BPNAMLNEDMJ.GALMEHJOKJL);
	}

	private void HIPBJHOKEGD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AOGLCINKCFP = 0L;
	}

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		Singleton<MessageSystemEx>.Instance.RemoveListener(33008u, HIPBJHOKEGD);
	}

	public void JJCILEGIDDC(DKNDONLGHBH BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			int num = NNOKJELELHD(BPNAMLNEDMJ);
			if (num >= 0)
			{
				MMMHPMLNKOM.set_Item(num, BPNAMLNEDMJ);
			}
			if (BBKGLFHJDIK != null)
			{
				BPNAMLNEDMJ.CDGBJPIFIIN(BBKGLFHJDIK.transform);
			}
			if (MMMHPMLNKOM == null)
			{
				MMMHPMLNKOM = new List<DKNDONLGHBH>();
			}
			MMMHPMLNKOM.Add(BPNAMLNEDMJ);
		}
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		Singleton<MessageSystemEx>.Instance.AddListener(33008u, HIPBJHOKEGD);
	}

	public void GCOIBHGFMOC()
	{
		foreach (DKNDONLGHBH item in IMAKODKGPDI)
		{
			item.KNIJAEIAICJ();
			item.BGEOHDGJPOC();
		}
		IMAKODKGPDI.Clear();
		JGEMOIFMFNM?.BGEOHDGJPOC();
		JGEMOIFMFNM = null;
	}

	public void CPGDNBOOPOH()
	{
		if (BJCCHOLBIKL.skinIdlePos != null && JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			JGEMOIFMFNM.PPJGFEAOAKE.rotation = Quaternion.Euler(BJCCHOLBIKL.skinIdlePos.Rotation);
			JGEMOIFMFNM.PPJGFEAOAKE.position = BJCCHOLBIKL.skinIdlePos.Position;
		}
	}

	public int NNOKJELELHD(uint IHCHOJFOAAJ, uint JACONMNICNN)
	{
		if (MMMHPMLNKOM == null || MMMHPMLNKOM.Count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < MMMHPMLNKOM.Count; i++)
		{
			if (MMMHPMLNKOM.get_Item(i).GALMEHJOKJL == JACONMNICNN && MMMHPMLNKOM.get_Item(i).GHOANJEJADK == IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return -1;
	}

	public void FMHDOJFONOB(Vector3 LLKOLAIIBDB, float IGGFEDBPBOJ, Color DEMILDDLMBN)
	{
		if (!(PCICCALDKDH == null))
		{
			PCICCALDKDH.transform.localRotation = Quaternion.Euler(LLKOLAIIBDB);
			PCICCALDKDH.intensity = IGGFEDBPBOJ;
			PCICCALDKDH.color = DEMILDDLMBN;
		}
	}

	public void JEHPGNKGLLJ(uint GLMHFKJLMDP)
	{
		DKNDONLGHBH dKNDONLGHBH = null;
		foreach (DKNDONLGHBH item in IMAKODKGPDI)
		{
			if (item.GHOANJEJADK == GLMHFKJLMDP)
			{
				dKNDONLGHBH = item;
				break;
			}
		}
		if (dKNDONLGHBH != null)
		{
			EGODHNLNHFB(dKNDONLGHBH);
			UnityEngine.Object.Destroy(dKNDONLGHBH.LLJMDMEOLKJ);
			dKNDONLGHBH.BGEOHDGJPOC();
		}
	}

	public void LLALALKCLHG(EOICOPLMKAL HFFBNOLPGEK, bool BFANDOFGJBP = true, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool INNKBEIFIOH = true, bool LIIDBBPNFOI = true, bool AOLPHBJAMHO = true)
	{
		if (JGEMOIFMFNM != null && HFFBNOLPGEK.OMPKIALFHKL == JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL && HFFBNOLPGEK.BHPPBAAOGMK == JGEMOIFMFNM.GALMEHJOKJL)
		{
			JJKNCOLEFOO?.Invoke(JGEMOIFMFNM);
			return;
		}
		int num = NNOKJELELHD(HFFBNOLPGEK.OMPKIALFHKL, HFFBNOLPGEK.BHPPBAAOGMK);
		if (num >= 0)
		{
			DKNDONLGHBH dKNDONLGHBH = MMMHPMLNKOM.get_Item(num);
			if (JGEMOIFMFNM != null && dKNDONLGHBH != null)
			{
				JGEMOIFMFNM.FJCKNDEFDKB(KGLHBNLBMMA: false);
				JGEMOIFMFNM = dKNDONLGHBH;
				dKNDONLGHBH.FJCKNDEFDKB(KGLHBNLBMMA: true);
				dKNDONLGHBH.ELJEPKGBGHM();
				JJKNCOLEFOO?.Invoke(dKNDONLGHBH);
			}
			return;
		}
		DKNDONLGHBH dKNDONLGHBH2 = new DKNDONLGHBH();
		dKNDONLGHBH2.PAPJDGEPNMB = CPEHLOJBOFN.BarrackGun;
		dKNDONLGHBH2.BFANDOFGJBP = BFANDOFGJBP;
		dKNDONLGHBH2.JBBIPFANPKH = JJKNCOLEFOO;
		dKNDONLGHBH2.LIFPHPNPADC(HFFBNOLPGEK);
		JJCILEGIDDC(dKNDONLGHBH2);
		dKNDONLGHBH2.GHHMGPGKEBD();
		EHGCBIIMPEH();
		if (JGEMOIFMFNM != null)
		{
			JGEMOIFMFNM.FJCKNDEFDKB(KGLHBNLBMMA: false);
		}
		JGEMOIFMFNM = dKNDONLGHBH2;
		dKNDONLGHBH2.FJCKNDEFDKB(KGLHBNLBMMA: false);
	}

	public void GOOHHNLMBDP(int JFDBEBMJNEE)
	{
		if (BJCCHOLBIKL.posList.Count <= JFDBEBMJNEE - 1)
		{
			Debug.LogError("动画播放位置异常，访问了不存在的位置下标，请联系策划和美术解决");
		}
		else if (JGEMOIFMFNM != null && !(JGEMOIFMFNM.PPJGFEAOAKE == null) && !Singleton<CBKFICBBIIB>.Instance.PDPKLBOKENI && Singleton<CBKFICBBIIB>.Instance.KNOIJBPDCOI() <= 0)
		{
			JGEMOIFMFNM.PPJGFEAOAKE.rotation = Quaternion.Euler(BJCCHOLBIKL.posList.get_Item(JFDBEBMJNEE - 1).Rotation);
			JGEMOIFMFNM.PPJGFEAOAKE.position = BJCCHOLBIKL.posList.get_Item(JFDBEBMJNEE - 1).Position;
		}
	}

	public void CDODJDILIDJ(EOICOPLMKAL HFFBNOLPGEK, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool LIIDBBPNFOI = true, bool AOLPHBJAMHO = true)
	{
		if (HFFBNOLPGEK != null)
		{
			AOGLCINKCFP = HFFBNOLPGEK.OMPKIALFHKL;
			LLALALKCLHG(HFFBNOLPGEK, BFANDOFGJBP: true, JJKNCOLEFOO, INNKBEIFIOH: true, LIIDBBPNFOI, AOLPHBJAMHO);
		}
	}

	public void CDODJDILIDJ(long GLMHFKJLMDP, Action<PAKFDMOIIFN> JJKNCOLEFOO = null, bool CKMCKBAJMPF = true)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = new EOICOPLMKAL();
			eOICOPLMKAL.PKBKGFGNFBL((uint)GLMHFKJLMDP);
		}
		eOICOPLMKAL.GPKABFLEGDK();
		DECDAPNIKEM(eOICOPLMKAL);
		CDODJDILIDJ(eOICOPLMKAL, JJKNCOLEFOO, LIIDBBPNFOI: false, CKMCKBAJMPF);
	}

	public void EGODHNLNHFB(DKNDONLGHBH BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && NNOKJELELHD(BPNAMLNEDMJ) >= 0)
		{
			MMMHPMLNKOM.Remove(BPNAMLNEDMJ);
		}
	}

	public void FHHFJNBJHBL(GameObject AKGFJPOGHIF)
	{
		AGJNPHOAGBG = AKGFJPOGHIF.GetComponent<Light>();
		OJECAKGDNPK = ((AGJNPHOAGBG != null) ? AGJNPHOAGBG.intensity : 3f);
	}

	public void JCFOLEHMBND(GameObject AKGFJPOGHIF)
	{
		PCICCALDKDH = AKGFJPOGHIF.GetComponent<Light>();
		if (PCICCALDKDH == null)
		{
			Debug.LogError("休息室灯光异常");
		}
	}

	public void CPIKNGNMFGK(PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	public void FJFAIODCPKK()
	{
		if (BJCCHOLBIKL.skinAfterPos != null && JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			JGEMOIFMFNM.PPJGFEAOAKE.rotation = Quaternion.Euler(BJCCHOLBIKL.skinAfterPos.Rotation);
			JGEMOIFMFNM.PPJGFEAOAKE.position = BJCCHOLBIKL.skinAfterPos.Position;
		}
	}

	public void PJACLKDOGIN(string BJJOMCGHLOM)
	{
		switch (BJJOMCGHLOM)
		{
		case "Before":
			COLIMNHAKLK();
			break;
		case "After":
			FJFAIODCPKK();
			break;
		case "Idle":
			CPGDNBOOPOH();
			break;
		}
	}

	public void DECDAPNIKEM(EOICOPLMKAL KHPNDKKKENF)
	{
		if (!(AGJNPHOAGBG == null) && KHPNDKKKENF != null)
		{
			if (KHPNDKKKENF.FFHKAFDGNAD.NELJGBGDLKE > 0.0)
			{
				AGJNPHOAGBG.intensity = (float)KHPNDKKKENF.FFHKAFDGNAD.NELJGBGDLKE;
			}
			else
			{
				AGJNPHOAGBG.intensity = OJECAKGDNPK;
			}
		}
	}

	public void NLEIGGELMFP(GameObject GHOGAOMOFMP)
	{
		BJCCHOLBIKL = GHOGAOMOFMP.GGIKAPJFCNL<LoungePosManager>();
	}

	public void LPGHBBNLIFA()
	{
	}

	public void COLIMNHAKLK()
	{
		if (BJCCHOLBIKL.skinBeforePos != null && JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			JGEMOIFMFNM.PPJGFEAOAKE.rotation = Quaternion.Euler(BJCCHOLBIKL.skinBeforePos.Rotation);
			JGEMOIFMFNM.PPJGFEAOAKE.position = BJCCHOLBIKL.skinBeforePos.Position;
		}
	}

	public void KBJKNDFOAPD(bool JMIBAFKJDJF = true)
	{
		if (JGEMOIFMFNM != null && JGEMOIFMFNM.LLJMDMEOLKJ != null)
		{
			JGEMOIFMFNM.LLJMDMEOLKJ.SetActive(JMIBAFKJDJF);
		}
	}

	public uint DOJDKECEBAL(uint GLMHFKJLMDP)
	{
		return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP)?.BHPPBAAOGMK ?? LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP)?.LOOJIMMPAKK ?? 0;
	}

	private void EHGCBIIMPEH()
	{
		int count = MMMHPMLNKOM.Count;
		if (count <= EBCJNBAPGBF)
		{
			return;
		}
		for (int num = count - EBCJNBAPGBF - 1; num >= 0; num--)
		{
			if (MMMHPMLNKOM.get_Item(num).HKIAHPPIIPP)
			{
				MMMHPMLNKOM.get_Item(num).BGEOHDGJPOC();
				EGODHNLNHFB(MMMHPMLNKOM.get_Item(num));
			}
			else
			{
				MMMHPMLNKOM.get_Item(num).HBDBPEHOLAP = true;
				EGODHNLNHFB(MMMHPMLNKOM.get_Item(num));
			}
		}
	}

	public void EMIKJBACGNA(bool JLDANEKNAAH)
	{
		AGJNPHOAGBG.KJKHOEOBEPE(JLDANEKNAAH);
	}
}

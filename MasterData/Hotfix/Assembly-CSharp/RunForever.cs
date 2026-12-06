using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class RunForever : MonoBehaviour
{
	[HideInInspector]
	public string[] roles = new string[0];

	private List<HCMEGELGGDA> BAMJMCNGEAG = new List<HCMEGELGGDA>();

	[HideInInspector]
	public int SelectIndex;

	public List<Vector3> Path = new List<Vector3>();

	public float RestTime = 0.5f;

	private float ACPNFJHKDOH;

	private DCDGFNLILCJ GBDOOAGFHEP;

	private List<NCNLJOAEJGK> NJPPBFKMPKD = new List<NCNLJOAEJGK>();

	private LOFFNBDMICK IOPKPFFEDEJ = new LOFFNBDMICK();

	private void Update()
	{
		if (GBDOOAGFHEP != null && GBDOOAGFHEP.EJDNGDNKGOK())
		{
			GBDOOAGFHEP = null;
			HCMEGELGGDA hCMEGELGGDA = BAMJMCNGEAG.get_Item(SelectIndex);
			Singleton<MessageSystemEx>.Instance.SendMessage(221032u, hCMEGELGGDA.BHHDFGNPJGE.DNDDFBCEICN, 0f);
			if (RestTime > 0f)
			{
				ACPNFJHKDOH = RestTime;
			}
			else
			{
				Start();
			}
		}
		if (ACPNFJHKDOH > 0f)
		{
			ACPNFJHKDOH -= Time.deltaTime;
			if (ACPNFJHKDOH < 0f)
			{
				Start();
			}
		}
	}

	private Vector3 FOIOCPKOMCD()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xA9*/;
	}

	private List<NCNLJOAEJGK> AJNLBAPOCCC(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, HCMEGELGGDA IOJPEFJHEJM)
	{
		int num = OEOECJDKKGM.MKPBIDFIDEH(IMJEPJKHLDA.HMAFMFPMMAA, IMJEPJKHLDA.PDJKLHDPGMC, IEELGIJIDAL.HMAFMFPMMAA, IEELGIJIDAL.PDJKLHDPGMC);
		PHDNKNBCDJM hIKFOFOOKDP = new PHDNKNBCDJM
		{
			PEOKNHPKIKC = fix64.MEKONCAOKFG(Mathf.Max(20, num + 1)),
			HPMLIOLJFFH = IOJPEFJHEJM.HPMLIOLJFFH,
			OGCNGGFPIIO = IMJEPJKHLDA,
			AENAHKGIEBP = 1u,
			GGCNAAFDMME = IOJPEFJHEJM.GPNEDNDNELJ,
			JJFJOECBHPM = IOJPEFJHEJM.JJFJOECBHPM,
			MJKKDIJGFNA = IOJPEFJHEJM.MJKKDIJGFNA,
			HOEKEBDLMBA = IOJPEFJHEJM.BFNMHCFDELN.IFJABGMAMOB(PLGJGJFGKAP.CanNotBeBlockMoveByEnemies)
		};
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		POAJLPBEHEC pOAJLPBEHEC = new POAJLPBEHEC(mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(IOJPEFJHEJM), mLGCBFDMNPA.PHOLBPNDNGM, mLGCBFDMNPA.PHOLBPNDNGM, mLGCBFDMNPA.NAGCHEHLIDE);
		pOAJLPBEHEC.KAADKPBLKAM(hIKFOFOOKDP);
		IOPKPFFEDEJ.Clear();
		if (!pOAJLPBEHEC.AJNLBAPOCCC(IEELGIJIDAL.GPNEDNDNELJ, ref IOPKPFFEDEJ))
		{
			return null;
		}
		return IOPKPFFEDEJ.CJGGMGEDAPJ;
	}

	private void CAGNMLKGLMD()
	{
		BAMJMCNGEAG.Clear();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(BAMJMCNGEAG);
		roles = new string[BAMJMCNGEAG.Count];
		for (int i = 0; i < BAMJMCNGEAG.Count; i++)
		{
			HCMEGELGGDA hCMEGELGGDA = BAMJMCNGEAG.get_Item(i);
			roles[i] = $"{hCMEGELGGDA.JILALONNJLE.JLJJLHALGAD.name} id = {hCMEGELGGDA.GPNEDNDNELJ}";
		}
	}

	private void OFCHJEBIIKP()
	{
		GBDOOAGFHEP = null;
	}

	public DCDGFNLILCJ FEEJPOONKEC(uint[] GHBCKIDLIMI, HCMEGELGGDA IOJPEFJHEJM)
	{
		List<NCNLJOAEJGK> list = new List<NCNLJOAEJGK>();
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(IOJPEFJHEJM);
		foreach (uint iHCHOJFOAAJ in GHBCKIDLIMI)
		{
			list.Add(pJMCJFAEDFP.EFNOKNLJFLE(iHCHOJFOAAJ));
		}
		return FEEJPOONKEC(list, IOJPEFJHEJM);
	}

	private void Awake()
	{
		CAGNMLKGLMD();
	}

	private void Start()
	{
		if (BAMJMCNGEAG.Count <= 0 || SelectIndex < 0 || SelectIndex >= BAMJMCNGEAG.Count)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = BAMJMCNGEAG.get_Item(SelectIndex);
		if (Path.Count < 2)
		{
			Debug.LogError("路径格子至少要有两个才行！！！");
			return;
		}
		uint[] array = new uint[Path.Count];
		for (int i = 0; i < Path.Count; i++)
		{
			array[i] = OEOECJDKKGM.BOHFMGEONNH(Path.get_Item(i));
		}
		OILMPPCEINN oILMPPCEINN = hCMEGELGGDA.IMGJCKONECM.NKGFNBPBCGI<OILMPPCEINN>();
		oILMPPCEINN.CDAODFOACIO(hCMEGELGGDA.GPNEDNDNELJ);
		uint[] array2;
		if (hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ != array[0])
		{
			array2 = new uint[array.Length + 1];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = array[j];
			}
			array2[array.Length] = array[0];
		}
		else
		{
			array2 = new uint[array.Length];
			for (int k = 0; k < array.Length - 1; k++)
			{
				array2[k] = array[k + 1];
			}
			array2[array.Length - 1] = array[0];
		}
		GBDOOAGFHEP = FEEJPOONKEC(array2, hCMEGELGGDA);
		oILMPPCEINN.PMGDPILBKOB(GBDOOAGFHEP);
	}

	public DCDGFNLILCJ FEEJPOONKEC(List<NCNLJOAEJGK> MGGAMAAKFEI, HCMEGELGGDA IOJPEFJHEJM)
	{
		NJPPBFKMPKD.Clear();
		NCNLJOAEJGK nCNLJOAEJGK = IOJPEFJHEJM.BHHDFGNPJGE;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(IOJPEFJHEJM);
		for (int i = 0; i < MGGAMAAKFEI.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = MGGAMAAKFEI.get_Item(i);
			if (pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK) && pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK2))
			{
				List<NCNLJOAEJGK> list = AJNLBAPOCCC(nCNLJOAEJGK, nCNLJOAEJGK2, IOJPEFJHEJM);
				if (list == null)
				{
					Debug.LogError("角色无法到达第一个关键点，可能是距离太远");
				}
				if (i != MGGAMAAKFEI.Count - 1)
				{
					list.RemoveAt(list.Count - 1);
				}
				NJPPBFKMPKD.AddRange(list);
			}
			else
			{
				NJPPBFKMPKD.Add(nCNLJOAEJGK);
				if (i == MGGAMAAKFEI.Count - 1)
				{
					NJPPBFKMPKD.Add(nCNLJOAEJGK2);
				}
			}
			nCNLJOAEJGK = nCNLJOAEJGK2;
		}
		return new BFLMAKGPPHL(IOJPEFJHEJM)
		{
			BCMNNMBJHIO = BKLMDJGDAFC.eOnlyMove,
			CJGGMGEDAPJ = NJPPBFKMPKD
		};
	}
}

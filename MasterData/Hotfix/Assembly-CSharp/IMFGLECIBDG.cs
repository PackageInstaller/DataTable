using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IMFGLECIBDG : HFHPGDOKJOH, GBGKODMIKAO
{
	private const string HKOCONODHPK = "GridSfx/GridBorder";

	private const string OKEHAGBOGCM = "GridSfx/GridBorderNew";

	private const string JKAJIMKHIJE = "GridSfx/BattleAreaBorder";

	private const string MGOHNOLOMLC = "GridSfx/GridLines";

	private const string CJJHKOHAINN = "GridSfx/GridPicker";

	public const string HLLBMGLMAMO = "CoverNode";

	private const string DPJLIIIHHDA = "GridSfx/GridShowLines";

	private readonly KEJEBIGHEIM MHPBEFPJHEL = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM PFKDEHJECBE = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM KLEKAMLHMMF = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM NCFNDMGPOMF = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM CCGOEIKFAMD = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM FMMOKONHBCH = new KEJEBIGHEIM();

	private readonly KEJEBIGHEIM POJLJBJJJOO = new KEJEBIGHEIM();

	private GridDebugger NFCDEJEFDDH;

	protected GameObject BFMBNCDJCIE;

	private List<GridBorderCtrl> EJPJNFMLGGH = new List<GridBorderCtrl>();

	private GridLinesCtrl AAHGPGDBIAK;

	private List<NCNLJOAEJGK> LLFAJGAMDDN = new List<NCNLJOAEJGK>();

	private List<NCNLJOAEJGK> KDBOBMMEPJK;

	public void ONENKFNFMDC(GameObject NLMIOOHPKMM)
	{
		FMMOKONHBCH.FGMPIHLHFMJ(NLMIOOHPKMM);
	}

	protected virtual PJMCJFAEDFP HCENDBGLEEH()
	{
		return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
	}

	public void GIEGBILCCKE(List<NCNLJOAEJGK> CJGGMGEDAPJ, StageSide ECPLMNIMDGH = StageSide.Player1)
	{
		LLFAJGAMDDN.Clear();
		for (int num = CJGGMGEDAPJ.Count - 1; num >= 0; num--)
		{
			if (CJGGMGEDAPJ.get_Item(num).BEKHOLNEJPB)
			{
				LLFAJGAMDDN.Add(CJGGMGEDAPJ.get_Item(num));
				CJGGMGEDAPJ.RemoveAt(num);
			}
		}
		if (CJGGMGEDAPJ.Count > 0)
		{
			GameObject gameObject = PFKDEHJECBE.HIIHNDCLMKP();
			if (gameObject != null)
			{
				gameObject.transform.position = new Vector3(0f, 0f, 0f);
				gameObject.GetComponent<GridBorderCtrlNew>().HCDOICMOAEB(CJGGMGEDAPJ, ECPLMNIMDGH);
			}
		}
		else
		{
			PFKDEHJECBE.CPGAAFCMHDA();
		}
		if (LLFAJGAMDDN.Count > 0)
		{
			GameObject gameObject2 = NCFNDMGPOMF.HIIHNDCLMKP();
			if (gameObject2 != null)
			{
				gameObject2.transform.position = new Vector3(0f, 0f, 0f);
				gameObject2.GetComponent<GridBorderCtrlNew>().HCDOICMOAEB(LLFAJGAMDDN, ECPLMNIMDGH);
			}
		}
		else
		{
			NCFNDMGPOMF.CPGAAFCMHDA();
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public virtual void Release()
	{
		MHPBEFPJHEL.NIJCKENBIHJ();
		PFKDEHJECBE.NIJCKENBIHJ();
		KLEKAMLHMMF.NIJCKENBIHJ();
		NCFNDMGPOMF.NIJCKENBIHJ();
		CCGOEIKFAMD.NIJCKENBIHJ();
		FMMOKONHBCH.NIJCKENBIHJ();
		POJLJBJJJOO.NIJCKENBIHJ();
		LLFAJGAMDDN.Clear();
		EJPJNFMLGGH.Clear();
		if (BFMBNCDJCIE != null)
		{
			KBEBLHEANKM.BGEOHDGJPOC(BFMBNCDJCIE);
			BFMBNCDJCIE = null;
		}
		if (NFCDEJEFDDH != null)
		{
			NFCDEJEFDDH.NIJCKENBIHJ();
			NFCDEJEFDDH = null;
		}
		AAHGPGDBIAK = null;
	}

	public void MMMEBNLMPOD(bool ECACABAAFDJ)
	{
		BFMBNCDJCIE.SetActive(ECACABAAFDJ);
	}

	public void FAGLKBMDNPK()
	{
		PFKDEHJECBE.CPGAAFCMHDA();
		NCFNDMGPOMF.CPGAAFCMHDA();
	}

	public void OKMFELMAADJ()
	{
		POJLJBJJJOO.CPGAAFCMHDA();
	}

	public void CHFPDEHMAFL(List<NCNLJOAEJGK> CJGGMGEDAPJ, Color DEMILDDLMBN, bool GCHPJJOIIPB = true, bool CAGPDHGMGEG = true, StageSide ECPLMNIMDGH = StageSide.Player1, bool BKJIFAPNIJJ = false)
	{
		if (GCHPJJOIIPB && Singleton<OGNDAJIEOHA>.Instance.NPKHNPLPEAI && !Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO)
		{
			return;
		}
		LLFAJGAMDDN.Clear();
		EJPJNFMLGGH.Clear();
		for (int num = CJGGMGEDAPJ.Count - 1; num >= 0; num--)
		{
			if (CJGGMGEDAPJ.get_Item(num).BEKHOLNEJPB)
			{
				LLFAJGAMDDN.Add(CJGGMGEDAPJ.get_Item(num));
				CJGGMGEDAPJ.RemoveAt(num);
			}
		}
		if (CJGGMGEDAPJ.Count > 0)
		{
			GameObject gameObject = MHPBEFPJHEL.AKDOHIKDENN();
			if (gameObject != null)
			{
				gameObject.transform.position = new Vector3(0f, 0.29f, 0f);
				GridBorderCtrl component = gameObject.GetComponent<GridBorderCtrl>();
				component.DEMILDDLMBN = DEMILDDLMBN;
				component.GPNFPMLCOFO(CJGGMGEDAPJ);
				EJPJNFMLGGH.Add(component);
			}
		}
		if (LLFAJGAMDDN.Count > 0)
		{
			GameObject gameObject2 = KLEKAMLHMMF.AKDOHIKDENN();
			if (gameObject2 != null)
			{
				gameObject2.transform.position = new Vector3(0f, OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() + 0.28f, 0f);
				GridBorderCtrl component2 = gameObject2.GetComponent<GridBorderCtrl>();
				component2.DEMILDDLMBN = DEMILDDLMBN;
				component2.GPNFPMLCOFO(LLFAJGAMDDN);
				EJPJNFMLGGH.Add(component2);
			}
		}
	}

	public void EMDFOFJKDJB(GridDebugger.NMMJJGFKLEO PAPJDGEPNMB, NCNLJOAEJGK NGCHFFCCENI)
	{
		FLGDOICONPG(IDJOLHPECMD: true);
		NFCDEJEFDDH.EMDFOFJKDJB(PAPJDGEPNMB, NGCHFFCCENI);
	}

	private void FIELHDAKOCL()
	{
		BFMBNCDJCIE = Singleton<BACPBJAAMDE>.Instance.JKGHCGJAIDE.gameObject;
		MHPBEFPJHEL.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridBorder", MOAEJIFDJCF: false));
		PFKDEHJECBE.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridBorderNew", MOAEJIFDJCF: false));
		KLEKAMLHMMF.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridBorder", MOAEJIFDJCF: false));
		NCFNDMGPOMF.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridBorderNew", MOAEJIFDJCF: false));
		CCGOEIKFAMD.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridLines", MOAEJIFDJCF: false));
		FMMOKONHBCH.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridPicker", MOAEJIFDJCF: false));
		POJLJBJJJOO.LPGHBBNLIFA(BFMBNCDJCIE, (GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/BattleAreaBorder", MOAEJIFDJCF: false));
	}

	public void GKPOKNNDMFJ()
	{
		FIELHDAKOCL();
	}

	public void FLGDOICONPG(bool IDJOLHPECMD)
	{
		if (NFCDEJEFDDH == null)
		{
			GameObject gameObject = GameObject.Find("_SceneCfg");
			if (gameObject != null)
			{
				NFCDEJEFDDH = gameObject.GetComponent<GridDebugger>();
				if (NFCDEJEFDDH == null)
				{
					NFCDEJEFDDH = gameObject.AddComponent<GridDebugger>();
				}
			}
			if (NFCDEJEFDDH == null)
			{
				return;
			}
		}
		NFCDEJEFDDH.enabled = IDJOLHPECMD;
	}

	public void OHBBFBHOKMB()
	{
		if (AAHGPGDBIAK != null)
		{
			AAHGPGDBIAK.gameObject.SetActive(value: true);
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.JINMJKMEGOE?.KEAOCKHLLPJ() != null)
		{
			GameObject gameObject = Object.Instantiate((GameObject)Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("GridSfx/GridShowLines", MOAEJIFDJCF: false), BFMBNCDJCIE.transform, worldPositionStays: true);
			if (gameObject != null)
			{
				gameObject.transform.position = new Vector3(0f, 0.03f, 0f);
				GridLinesCtrl component = gameObject.GetComponent<GridLinesCtrl>();
				component.GPNFPMLCOFO(1.8f);
				AAHGPGDBIAK = component;
			}
		}
	}

	public GameObject AKDOHIKDENN()
	{
		return FMMOKONHBCH.AKDOHIKDENN();
	}

	public void KIGNGFIDDDN(GridDebugger.NMMJJGFKLEO PAPJDGEPNMB, List<NCNLJOAEJGK> MOPECJCFGMG)
	{
		FLGDOICONPG(IDJOLHPECMD: true);
		NFCDEJEFDDH.KIGNGFIDDDN(PAPJDGEPNMB, MOPECJCFGMG);
	}

	public void HBCDNDLIGBA()
	{
		if (EJPJNFMLGGH != null)
		{
			foreach (GridBorderCtrl item in EJPJNFMLGGH)
			{
				if (item != null)
				{
					item.IBJPMLOIFML();
				}
			}
		}
		EJPJNFMLGGH?.Clear();
		MHPBEFPJHEL.CPGAAFCMHDA();
		KLEKAMLHMMF.CPGAAFCMHDA();
		CCGOEIKFAMD.CPGAAFCMHDA();
		POJLJBJJJOO.CPGAAFCMHDA();
	}

	public void BOFMMMJHGGP()
	{
		if (KDBOBMMEPJK == null)
		{
			KDBOBMMEPJK = new List<NCNLJOAEJGK>();
		}
		KDBOBMMEPJK.Clear();
		POJLJBJJJOO.CPGAAFCMHDA();
		PJMCJFAEDFP pJMCJFAEDFP = HCENDBGLEEH();
		foreach (uint item2 in pJMCJFAEDFP.NDLMDKEGECG)
		{
			NCNLJOAEJGK item = pJMCJFAEDFP.EFNOKNLJFLE(item2);
			KDBOBMMEPJK.Add(item);
		}
		GameObject gameObject = POJLJBJJJOO.AKDOHIKDENN();
		if (gameObject != null)
		{
			gameObject.transform.position = new Vector3(0f, -0.5f, 0f);
			gameObject.transform.localScale = new Vector3(1f, 1.3f, 1f);
			gameObject.GetComponent<GridBorder3DCtrl>().GPNFPMLCOFO(KDBOBMMEPJK);
		}
	}

	public void KCPIJOKGEBO()
	{
		if (AAHGPGDBIAK != null)
		{
			AAHGPGDBIAK.gameObject.SetActive(value: false);
		}
	}
}

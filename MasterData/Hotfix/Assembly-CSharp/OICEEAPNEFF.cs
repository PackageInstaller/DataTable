using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class OICEEAPNEFF
{
	private readonly string GAPBGNBKCLI = "Switch";

	private readonly int CFELKCBJNAD;

	private readonly int ILLDMACHDIC = 1;

	private readonly int EDJDIPHOOEL = 2;

	private readonly int FDCAADKIPPA = 3;

	private readonly int IOJOJHNCGBH = 4;

	private readonly int GMACMHIEHHJ = 5;

	private readonly int MABLKLEAKGG = 6;

	private readonly string MEIHAEIBFLO = "Color";

	private readonly string AIHJCHGCJDI = "2_Reduce";

	private Image LLLJGHBEFGG;

	private Image JACNNMPBNAI;

	private Image KIAGIHBDFLH;

	public GameObject EHINKEJEODJ;

	private Animator EOBHELMIIEL;

	private string MPCBADHNCGH;

	private Sprite IAJOCJHBKOL;

	private Sprite BNKOKGONFNH;

	public OICEEAPNEFF(GameObject PJIBLJBPEAO)
	{
		EHINKEJEODJ = PJIBLJBPEAO;
		LLLJGHBEFGG = EHINKEJEODJ.transform.Find("ImgBg").GetComponent<Image>();
		KIAGIHBDFLH = EHINKEJEODJ.transform.Find("ImgIcon").GetComponent<Image>();
		JACNNMPBNAI = EHINKEJEODJ.transform.Find("ImgNormal").GetComponent<Image>();
		EOBHELMIIEL = PJIBLJBPEAO.GetComponent<Animator>();
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		}
		MPCBADHNCGH = null;
		IAJOCJHBKOL = JACNNMPBNAI.sprite;
		BNKOKGONFNH = KIAGIHBDFLH.sprite;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (EHINKEJEODJ.activeSelf != ECACABAAFDJ)
		{
			EHINKEJEODJ.SetActive(ECACABAAFDJ);
		}
	}

	private void ODPEAEIMGBJ(string IPNFNHOJNCN, out Sprite GEDKENCPEFM, out Sprite BIGFNHAIAHJ)
	{
		GEDKENCPEFM = Singleton<JIHMNDGPNMF>.Instance.BKBKGPKNAFI(IPNFNHOJNCN);
		BIGFNHAIAHJ = Singleton<JIHMNDGPNMF>.Instance.BKBKGPKNAFI(IPNFNHOJNCN + "_Light");
	}

	public void LAENHMMBIHP()
	{
		HKFFJMDINEM(FDCAADKIPPA);
	}

	public void NJPEKOOAJBM()
	{
		HKFFJMDINEM(GMACMHIEHHJ);
	}

	public void NIJCKENBIHJ()
	{
		EHINKEJEODJ = null;
		EOBHELMIIEL = null;
		MPCBADHNCGH = null;
		IAJOCJHBKOL = null;
		BNKOKGONFNH = null;
	}

	public void EMAMIKJJPKD(bool GOLHHIBEAII)
	{
		if (GOLHHIBEAII && EOBHELMIIEL.AFFJPPPMDLD(BOAGOHBBDAA: false))
		{
			HKFFJMDINEM(CFELKCBJNAD);
			EOBHELMIIEL.Update(0f);
		}
		HKFFJMDINEM(ILLDMACHDIC);
	}

	public void FBENHIABNON(string IPNFNHOJNCN)
	{
		if (IPNFNHOJNCN == MPCBADHNCGH)
		{
			return;
		}
		bool flag = !MFOJJCADFLK.FNGCCMMKDEK(MPCBADHNCGH);
		bool flag2 = !MFOJJCADFLK.FNGCCMMKDEK(IPNFNHOJNCN);
		MPCBADHNCGH = IPNFNHOJNCN;
		if (flag)
		{
			if (flag2)
			{
				ODPEAEIMGBJ(IPNFNHOJNCN, out var GEDKENCPEFM, out var BIGFNHAIAHJ);
				EOIOJENFEPA(GEDKENCPEFM, BIGFNHAIAHJ);
			}
			else
			{
				EOIOJENFEPA(IAJOCJHBKOL, BNKOKGONFNH);
			}
		}
		else if (flag2)
		{
			ODPEAEIMGBJ(IPNFNHOJNCN, out var GEDKENCPEFM2, out var BIGFNHAIAHJ2);
			EOIOJENFEPA(GEDKENCPEFM2, BIGFNHAIAHJ2);
		}
	}

	public void EMAMIKJJPKD()
	{
		EMAMIKJJPKD(GOLHHIBEAII: false);
	}

	public void IMIJOLCPFLM()
	{
		if (EOBHELMIIEL != null && EOBHELMIIEL.AFFJPPPMDLD())
		{
			EOBHELMIIEL.Update(0f);
			AnimatorStateInfo currentAnimatorStateInfo = EOBHELMIIEL.GetCurrentAnimatorStateInfo(0);
			if (!currentAnimatorStateInfo.IsName(AIHJCHGCJDI) || !(currentAnimatorStateInfo.normalizedTime < 0.99f))
			{
				HKFFJMDINEM(IOJOJHNCGBH);
			}
		}
	}

	private void EOIOJENFEPA(Sprite IFECOKPIPNB, Sprite KLMCKCBGOLE)
	{
		LLLJGHBEFGG.sprite = IFECOKPIPNB;
		JACNNMPBNAI.sprite = IFECOKPIPNB;
		KIAGIHBDFLH.sprite = KLMCKCBGOLE;
	}

	public void IPNDDIBGHHP()
	{
		HKFFJMDINEM(MABLKLEAKGG);
	}

	private void HKFFJMDINEM(int JFDBEBMJNEE)
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.OEBMANJKJOO(GAPBGNBKCLI, JFDBEBMJNEE, BOAGOHBBDAA: false);
		}
	}

	public void CILJCHFKLKB(int DEMILDDLMBN)
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.OEBMANJKJOO(MEIHAEIBFLO, DEMILDDLMBN, BOAGOHBBDAA: false);
		}
	}

	public void LJCPCLAHIHL()
	{
		HKFFJMDINEM(CFELKCBJNAD);
	}

	public void OGAOEEICHJE()
	{
		LLLJGHBEFGG.gameObject.SetActive(value: true);
		KIAGIHBDFLH.gameObject.SetActive(value: false);
		JACNNMPBNAI.gameObject.SetActive(value: true);
	}

	public void DJOHALDIEHA()
	{
		HKFFJMDINEM(EDJDIPHOOEL);
	}
}

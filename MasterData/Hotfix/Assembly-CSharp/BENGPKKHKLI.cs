using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class BENGPKKHKLI : KODADNOCELN
{
	private GameObject FJFLKMLEKGK;

	private Animator KHGPOFLIMKK;

	private bool FIHGBJHACNC;

	private BGJNMJNAADG HMLPHGNNMOI;

	private const string NKAEHOJDOLE = "_AnimaDoorStateKey_";

	private string FLDOPCEPHNM;

	private LEHLFIHMDPK LCKLIDDDCLI;

	private GameObject PBCPEBCMCLC;

	private string BGKFFGFDLGH = "State";

	private string JPFJGJFHEFD = "Close";

	private string KDHPDBFFMHJ = "Open";

	private bool NFGCEABAMJN;

	private void BCLKJKLOBMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Dictionary<uint, uint> dictionary = (Dictionary<uint, uint>)DKMPBDOFJNA.NGKDJOAJPGD;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in dictionary)
		{
			if (item.Key == JNDFOMBONDE.PMCABJDFNDH && HMLPHGNNMOI != (BGJNMJNAADG)item.Value)
			{
				IPCLKPAHCAF();
			}
		}
	}

	public override void OONPKLNIDAK()
	{
		base.OONPKLNIDAK();
		MODICEEOPPK();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.DualConnectDoor, BCLKJKLOBMA);
	}

	public override List<JJMMCMGCCEC> NLDHIFCKILC()
	{
		List<JJMMCMGCCEC> list = new List<JJMMCMGCCEC>();
		if (KHGPOFLIMKK == null || FIHGBJHACNC)
		{
			return list;
		}
		if (BNBIEELLEML.DEPBNNPGCDC(JNDFOMBONDE).Count <= 0)
		{
			return new List<JJMMCMGCCEC>();
		}
		JJMMCMGCCEC item = new JJMMCMGCCEC(GKLHMFMBJBG: string.Format(HOMJKCMHFCE.OEFJKLGKDEC((HMLPHGNNMOI != BGJNMJNAADG.Open) ? 810162 : 810163), LCKLIDDDCLI.JOAPNCJEPOL.EFBNCCHMFCE), DBNHFHANGLP: this, FAPMMFAGJFE: PJGMCHGLMAD, PEHAAICBIDH: 702u);
		list.Add(item);
		return list;
	}

	private void BGBGELHAGDH()
	{
		FIHGBJHACNC = false;
		GameObject pBCPEBCMCLC = PBCPEBCMCLC;
		if ((object)pBCPEBCMCLC != null)
		{
			pBCPEBCMCLC.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		GAIGLBELALP gAIGLBELALP = new GAIGLBELALP();
		gAIGLBELALP.HGDCIDANMCL = ECPJNEDJIEA();
		gAIGLBELALP.FEFNOHGFJBP = HMLPHGNNMOI;
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ChangeAnimaDoor, null, gAIGLBELALP);
		CKPHIEMEJGA cKPHIEMEJGA = new CKPHIEMEJGA
		{
			HGDCIDANMCL = ECPJNEDJIEA().ToString(),
			OBCNKHDDCMM = ((HMLPHGNNMOI == BGJNMJNAADG.Open) ? "1" : "2")
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyFurnitureAnimationLog, null, cKPHIEMEJGA);
	}

	public override void PJGMCHGLMAD()
	{
		if (!FIHGBJHACNC)
		{
			if (HMLPHGNNMOI == BGJNMJNAADG.Open)
			{
				HMLPHGNNMOI = BGJNMJNAADG.Close;
			}
			else
			{
				HMLPHGNNMOI = BGJNMJNAADG.Open;
			}
			KHGPOFLIMKK.SetTrigger((HMLPHGNNMOI == BGJNMJNAADG.Close) ? JPFJGJFHEFD : KDHPDBFFMHJ);
			FIHGBJHACNC = true;
			PlayerPrefs.SetInt(FLDOPCEPHNM, (int)HMLPHGNNMOI);
			GameObject pBCPEBCMCLC = PBCPEBCMCLC;
			if ((object)pBCPEBCMCLC != null)
			{
				pBCPEBCMCLC.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnClickAnimaDoor, null, null);
		}
	}

	public override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		BKLNOBHICGJ();
		FJFLKMLEKGK = GCOOLHFBGDC();
		KHGPOFLIMKK = FJFLKMLEKGK.GetComponent<Animator>();
		if (KHGPOFLIMKK == null)
		{
			return;
		}
		LCKLIDDDCLI = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(ECPJNEDJIEA());
		if (LCKLIDDDCLI != null)
		{
			PBCPEBCMCLC = FJFLKMLEKGK.transform.Find("Coilder")?.gameObject;
			FLDOPCEPHNM = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_AnimaDoorStateKey_" + ECPJNEDJIEA();
			int num = PlayerPrefs.GetInt(FLDOPCEPHNM, -1);
			if (num > -1)
			{
				HMLPHGNNMOI = (BGJNMJNAADG)num;
			}
			else
			{
				int integer = KHGPOFLIMKK.GetInteger(BGKFFGFDLGH);
				HMLPHGNNMOI = (BGJNMJNAADG)integer;
			}
			KHGPOFLIMKK.Rebind();
			KHGPOFLIMKK.Play((HMLPHGNNMOI == BGJNMJNAADG.Close) ? JPFJGJFHEFD : KDHPDBFFMHJ, 0, 1f);
			KHGPOFLIMKK.Update(0f);
		}
	}

	public override void Update()
	{
		if (FIHGBJHACNC)
		{
			AnimatorStateInfo currentAnimatorStateInfo = KHGPOFLIMKK.GetCurrentAnimatorStateInfo(0);
			if (HMLPHGNNMOI == BGJNMJNAADG.Open)
			{
				if (currentAnimatorStateInfo.IsName(KDHPDBFFMHJ) && currentAnimatorStateInfo.normalizedTime >= 0.99f)
				{
					BGBGELHAGDH();
				}
			}
			else if (HMLPHGNNMOI == BGJNMJNAADG.Close && currentAnimatorStateInfo.IsName(JPFJGJFHEFD) && currentAnimatorStateInfo.normalizedTime >= 0.99f)
			{
				BGBGELHAGDH();
			}
		}
		if (!NFGCEABAMJN && FJFLKMLEKGK.activeInHierarchy && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			NFGCEABAMJN = true;
			KHGPOFLIMKK.Rebind();
			KHGPOFLIMKK.Play((HMLPHGNNMOI == BGJNMJNAADG.Close) ? JPFJGJFHEFD : KDHPDBFFMHJ, 0, 1f);
			KHGPOFLIMKK.Update(0f);
		}
	}

	private void IPCLKPAHCAF()
	{
		if (HMLPHGNNMOI == BGJNMJNAADG.Open)
		{
			HMLPHGNNMOI = BGJNMJNAADG.Close;
		}
		else
		{
			HMLPHGNNMOI = BGJNMJNAADG.Open;
		}
		KHGPOFLIMKK.Rebind();
		KHGPOFLIMKK.Play((HMLPHGNNMOI == BGJNMJNAADG.Close) ? JPFJGJFHEFD : KDHPDBFFMHJ, 0, 1f);
		KHGPOFLIMKK.Update(0f);
		PlayerPrefs.SetInt(FLDOPCEPHNM, (int)HMLPHGNNMOI);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.DualConnectDoor, BCLKJKLOBMA);
	}
}

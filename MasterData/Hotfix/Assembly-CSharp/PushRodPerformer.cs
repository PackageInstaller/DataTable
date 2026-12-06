using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;

public class PushRodPerformer : MonoBehaviour, NAINFDGBLKH
{
	[SerializeField]
	private KeyframeEventEmitter m_EventEmitter;

	[SerializeField]
	private PlayableDirector m_Director;

	[CompilerGenerated]
	private bool JOFJIJJPMBP__BackingField;

	private JNNOPMJGDFF LJFNDAMBKKE;

	private HCMEGELGGDA NNGIKMNDGNF;

	private bool OPFNEFGHPPC;

	private NCNLJOAEJGK PIMCNMPOKDJ;

	public bool GCKEKIHDCJN
	{
		[CompilerGenerated]
		get
		{
			return JOFJIJJPMBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	public void NKIKONFMCMG(NACNOEBLAGK FMMNJDJKPCI)
	{
	}

	public void PADJHECFOCO(IPCDJEOIKLI KENJFFOBAGF)
	{
		NNGIKMNDGNF = null;
		OPFNEFGHPPC = false;
		PIMCNMPOKDJ = null;
		GCKEKIHDCJN = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(221042u, KENJFFOBAGF.BHHDFGNPJGE.DNDDFBCEICN);
		if (m_Director != null)
		{
			m_Director.Play();
			m_Director.stopped += (PlayableDirector DGHDEHALJAN) =>
			{
				GCKEKIHDCJN = false;
			};
		}
	}

	public void HEDCNIKFCDC()
	{
	}

	public void LBDBKENKPGC(NACNOEBLAGK FMMNJDJKPCI)
	{
	}

	public void PADJHECFOCO(IPCDJEOIKLI KENJFFOBAGF, HCMEGELGGDA APIIKFJDKKJ, bool FJNDMJNBEHF, ILCAFMFFHAN PLDNADKNAIA, NCNLJOAEJGK OFAGEBGIOJD)
	{
		NNGIKMNDGNF = APIIKFJDKKJ;
		OPFNEFGHPPC = FJNDMJNBEHF;
		PIMCNMPOKDJ = OFAGEBGIOJD;
		IAIJPDMCEKI(KENJFFOBAGF, PLDNADKNAIA);
		GCKEKIHDCJN = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(221042u, (APIIKFJDKKJ.BHHDFGNPJGE.DNDDFBCEICN + PIMCNMPOKDJ.DNDDFBCEICN) / 2f);
		if (m_Director != null)
		{
			m_Director.Play();
			if (m_EventEmitter != null)
			{
				m_EventEmitter.BJMHHKALLOJ += NELDFCLMCIG;
			}
		}
	}

	public PushRodPerformer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void AKACFDCEELM()
	{
		NNGIKMNDGNF.DIFFLAMCCHH(PIMCNMPOKDJ);
		NNGIKMNDGNF.BEPDNMEENHG(PIMCNMPOKDJ);
		GCKEKIHDCJN = false;
	}

	[CompilerGenerated]
	private void HINLNFGHHCG(PlayableDirector DGHDEHALJAN)
	{
		GCKEKIHDCJN = false;
	}

	private void NELDFCLMCIG(string FCMKJABEDAA)
	{
		NNGIKMNDGNF.EAPGFBMMDBA(LJFNDAMBKKE, OPFNEFGHPPC, GPHJIJCPCJP.eRepel, this);
		m_EventEmitter.BJMHHKALLOJ -= NELDFCLMCIG;
	}

	private void IAIJPDMCEKI(IPCDJEOIKLI KENJFFOBAGF, ILCAFMFFHAN PLDNADKNAIA)
	{
		LJFNDAMBKKE = new JNNOPMJGDFF();
		LJFNDAMBKKE.OLGAMPAGFCE = KENJFFOBAGF.GPNEDNDNELJ;
		LJFNDAMBKKE.CAMPJNBKMBB = 0;
		LJFNDAMBKKE.GLKLEFGAELL.AddRange(PLDNADKNAIA.GLKLEFGAELL);
		LJFNDAMBKKE.JPEMOBGHGEJ = PLDNADKNAIA.JPEMOBGHGEJ;
		LJFNDAMBKKE.PIHMBEGGOHB = PLDNADKNAIA.PIHMBEGGOHB;
		LJFNDAMBKKE.NEOMHGFGIGK = PLDNADKNAIA.NEOMHGFGIGK;
		LJFNDAMBKKE.NLNIOFKGBOH = PLDNADKNAIA.NLNIOFKGBOH;
	}
}

using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public class BarrackCameraManager : BarrackManagerBase
{
	private BarrackCharacterCameraCtrl KAFNDOCGEMP;

	private BarracksCameraController HAJPIKCAFHM;

	private GameObject BOLJNANAMIJ;

	private GameObject PNBKFNEEGLL;

	private CinemachineBlendDefinition HCBGFJDGLDF;

	private int ACEBJEHGEGN;

	public BarrackCharacterCameraCtrl OFGMEIJKOIF => KAFNDOCGEMP;

	public Camera HCLHKANHJGB => KAFNDOCGEMP.HCLHKANHJGB;

	public GameObject JIOEMOJHACM => KAFNDOCGEMP.Barrack3DCanvas;

	public float MKEDPJAADAG
	{
		set
		{
			HAJPIKCAFHM.AAHODAKPGEB = value;
		}
	}

	public void OMMNFFANBKE()
	{
		KAFNDOCGEMP.OMMNFFANBKE();
	}

	private void Awake()
	{
		KAFNDOCGEMP = BIBDIGPBGFA();
		HAJPIKCAFHM = DHLLFFHJBPG();
		HCBGFJDGLDF = KAFNDOCGEMP.brain.m_DefaultBlend;
		ACEBJEHGEGN = HCLHKANHJGB.cullingMask;
	}

	public BarrackCameraManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF8*/;
	}

	public void FKMKLEFNPHC()
	{
		if (ACEBJEHGEGN != 0 && HCLHKANHJGB != null)
		{
			HCLHKANHJGB.cullingMask = ACEBJEHGEGN;
		}
	}

	public void LBDGCEOOMOI(uint GLMHFKJLMDP)
	{
		KAFNDOCGEMP.LBDGCEOOMOI(GLMHFKJLMDP);
	}

	public void CPOEAPPAFAB()
	{
		JLAFADMDNAN();
	}

	private BarracksCameraController DHLLFFHJBPG()
	{
		PNBKFNEEGLL = Singleton<JIHMNDGPNMF>.Instance.OGHIPBNEMIK();
		if (PNBKFNEEGLL == null)
		{
			return null;
		}
		PNBKFNEEGLL.transform.SetParent(transform);
		return PNBKFNEEGLL.GetComponentInChildren<BarracksCameraController>();
	}

	public void INOFPJEPAJG(bool NMBFAHLNFFF)
	{
		OFGMEIJKOIF.FPNPPHIPMGF(NMBFAHLNFFF);
	}

	public void JIICNJANDBA()
	{
		KAFNDOCGEMP.JIICNJANDBA();
	}

	public void IIALALKEMKB()
	{
		KAFNDOCGEMP.brain.m_DefaultBlend = HCBGFJDGLDF;
	}

	public void BKLFACCKGDF(bool HAGLNLAFGNA)
	{
		HAJPIKCAFHM.BKLFACCKGDF(HAGLNLAFGNA);
	}

	private BarrackCharacterCameraCtrl BIBDIGPBGFA()
	{
		BOLJNANAMIJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Character/BarrackCharacterCanvas.prefab");
		BOLJNANAMIJ.transform.SetParent(transform);
		return BOLJNANAMIJ.GGIKAPJFCNL<BarrackCharacterCameraCtrl>();
	}

	public void MAGGFIJLKBI(GameObject PJIBLJBPEAO)
	{
		KAFNDOCGEMP.MAGGFIJLKBI(PJIBLJBPEAO);
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PNBKFNEEGLL);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BOLJNANAMIJ);
	}

	public void DEJNBOGKFLG()
	{
		FKMKLEFNPHC();
	}

	public void PKMCADKMLAF(BBBNMHJHDJO PAPJDGEPNMB, bool HPMKKJHLDFO = false, uint GLMHFKJLMDP = 0u)
	{
		KAFNDOCGEMP.PKMCADKMLAF(PAPJDGEPNMB, HPMKKJHLDFO, GLMHFKJLMDP);
	}

	public float FPLLBKMMGMJ(BKKAJGFFAHG PAPJDGEPNMB)
	{
		return HAJPIKCAFHM.GOKGANAIFGL(PAPJDGEPNMB);
	}

	public float KLFHBMENDAD(BKKAJGFFAHG PAPJDGEPNMB)
	{
		return FPLLBKMMGMJ(PAPJDGEPNMB) - 0.8f;
	}

	public void JLAFADMDNAN()
	{
		HCLHKANHJGB.cullingMask = 1 << Singleton<KELJMBAIJAC>.Instance.OJJJOPJGOKG;
	}

	public void JGLDCKNIBKH(bool KGLHBNLBMMA)
	{
		KAFNDOCGEMP.JGLDCKNIBKH(KGLHBNLBMMA);
	}

	public void CPGHEMHCFMA(CinemachineBlendDefinition.Style CANCDAMJPBC)
	{
		KAFNDOCGEMP.brain.m_DefaultBlend.m_Style = CANCDAMJPBC;
	}

	public void DECCGFMOFKA(BKKAJGFFAHG PAPJDGEPNMB, bool FFCKJDNJJJE = false)
	{
		HAJPIKCAFHM.DECCGFMOFKA(PAPJDGEPNMB, FFCKJDNJJJE);
	}

	public void NKMPHKBDLJK()
	{
		HAJPIKCAFHM.NKMPHKBDLJK();
	}

	private void Start()
	{
	}

	public void DPFICIBAILK(GameObject PJIBLJBPEAO)
	{
		BarrackCharacterTouchController.GMBACJEEACH(HCLHKANHJGB.gameObject).DPFICIBAILK(PJIBLJBPEAO);
		CharacterCameraScaleController.GMBACJEEACH(HCLHKANHJGB.gameObject).DPFICIBAILK(PJIBLJBPEAO);
	}

	public void GFACLPLLHLM(float LMPKNNDBFFF)
	{
		KAFNDOCGEMP.brain.m_DefaultBlend.m_Time = LMPKNNDBFFF;
	}

	public void IEHOBBOACNG()
	{
		KAFNDOCGEMP.IEHOBBOACNG();
	}

	public void LCHLCMBHFBA(bool NMBFAHLNFFF)
	{
		KAFNDOCGEMP.LCHLCMBHFBA(NMBFAHLNFFF);
	}
}

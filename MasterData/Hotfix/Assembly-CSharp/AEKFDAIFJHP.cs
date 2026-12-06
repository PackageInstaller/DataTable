using CommonFrameWork;
using GF2.Battle;
using GF2.Message;
using UnityEngine;

public class AEKFDAIFJHP : MNOMHFOANOC, GBGKODMIKAO, KFINOEEEPJJ
{
	private Transform FGIAILLPFEB;

	private Transform GEEBGAFBJMH;

	private Transform LOJMHAKDEFF;

	private bool DMEGMLIDEOP;

	private bool MKGBCNBJFMH;

	private bool HJMHPBKAJIH;

	private int FAFJCEAEJEG;

	private int LAPEFLICJCJ;

	private int KDPANGEHMKP;

	private void JENDLMKAFDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HJMHPBKAJIH = true;
		EOGOLICEBPL();
	}

	public void EOGOLICEBPL()
	{
		MKGBCNBJFMH = true;
	}

	public void Update()
	{
		LPGHBBNLIFA();
		if (!MKGBCNBJFMH)
		{
			if (FAFJCEAEJEG != FGIAILLPFEB.childCount || LAPEFLICJCJ != GEEBGAFBJMH.childCount || KDPANGEHMKP != LOJMHAKDEFF.childCount)
			{
				MKGBCNBJFMH = true;
			}
			return;
		}
		MKGBCNBJFMH = false;
		int num = JHKBBAOEMDB(FGIAILLPFEB, !HJMHPBKAJIH);
		int num2 = JHKBBAOEMDB(GEEBGAFBJMH, num == 0 && !HJMHPBKAJIH);
		JHKBBAOEMDB(LOJMHAKDEFF, num == 0 && num2 == 0 && !HJMHPBKAJIH);
		FAFJCEAEJEG = FGIAILLPFEB.childCount;
		LAPEFLICJCJ = GEEBGAFBJMH.childCount;
		KDPANGEHMKP = LOJMHAKDEFF.childCount;
	}

	private void FPNPPHIPMGF(Transform PPJGFEAOAKE, bool IMBDBDFDNLH)
	{
		if (PPJGFEAOAKE.gameObject.activeSelf != IMBDBDFDNLH)
		{
			PPJGFEAOAKE.gameObject.SetActive(IMBDBDFDNLH);
		}
	}

	private int AKAPECBBEKL(Transform IIHMKDNGOAA)
	{
		int num = 0;
		ScreenEffectGroupTag screenEffectGroupTag = null;
		for (int num2 = IIHMKDNGOAA.childCount - 1; num2 >= 0; num2--)
		{
			Transform child = IIHMKDNGOAA.GetChild(num2);
			if (child.gameObject.activeSelf)
			{
				num++;
				if (num == 1)
				{
					screenEffectGroupTag = child.GetComponent<ScreenEffectGroupTag>();
					child.transform.localPosition = Vector3.zero;
				}
				else if (screenEffectGroupTag != null)
				{
					ScreenEffectGroupTag component = child.GetComponent<ScreenEffectGroupTag>();
					if (component != null && component.Tag == screenEffectGroupTag.Tag)
					{
						child.transform.localPosition = Vector3.zero;
					}
					else
					{
						child.transform.localPosition = new Vector3(0f, 0f, -1000f);
					}
				}
				else
				{
					child.transform.localPosition = new Vector3(0f, 0f, -1000f);
				}
			}
		}
		return num;
	}

	private void HFDMAHDLCMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HJMHPBKAJIH = false;
		EOGOLICEBPL();
	}

	public Transform MDLHGGKNLML(CPGAMMLPOOP PAPJDGEPNMB)
	{
		LPGHBBNLIFA();
		return PAPJDGEPNMB switch
		{
			CPGAMMLPOOP.eSkill => FGIAILLPFEB, 
			CPGAMMLPOOP.eBuff => GEEBGAFBJMH, 
			_ => LOJMHAKDEFF, 
		};
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		Singleton<MessageSystemEx>.Instance.AddListener(642u, JENDLMKAFDD);
		Singleton<MessageSystemEx>.Instance.AddListener(610u, HFDMAHDLCMK);
		Singleton<MessageSystemEx>.Instance.AddListener(645u, JENDLMKAFDD);
		Singleton<MessageSystemEx>.Instance.AddListener(646u, HFDMAHDLCMK);
	}

	private void LPGHBBNLIFA()
	{
		if (!DMEGMLIDEOP)
		{
			DMEGMLIDEOP = true;
			Transform nMMILDIJDLE = GameObject.FindWithTag("MainCamera").transform.Find("MainCameraEffectRoot");
			FGIAILLPFEB = nMMILDIJDLE.MPEOMEALCON("SkillEffectRoot");
			GEEBGAFBJMH = nMMILDIJDLE.MPEOMEALCON("BuffEffectRoot");
			LOJMHAKDEFF = nMMILDIJDLE.MPEOMEALCON("StageEffectRoot");
		}
	}

	public void Release()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(642u, JENDLMKAFDD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, HFDMAHDLCMK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(645u, JENDLMKAFDD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(646u, HFDMAHDLCMK);
	}

	public AEKFDAIFJHP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private int JHKBBAOEMDB(Transform IIHMKDNGOAA, bool IMBDBDFDNLH)
	{
		FPNPPHIPMGF(IIHMKDNGOAA, IMBDBDFDNLH);
		if (IMBDBDFDNLH)
		{
			return AKAPECBBEKL(IIHMKDNGOAA);
		}
		return 0;
	}
}

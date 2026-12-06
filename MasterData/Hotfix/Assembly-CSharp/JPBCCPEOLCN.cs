using UnityEngine;
using UnityEngine.UI;

public class JPBCCPEOLCN : JMJINBFIBLD
{
	public uint NIHCJIADFKG;

	private IOIPMMCFMGI IENKGAPFDCN;

	private NMMFOOOJLPO KOHCFIJKOMF;

	private PBBJJBLMJEA DGDICDFKIEF;

	private Animator AAGBOKDDIHM;

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		CEKOIIPPFJF();
		JANEGDDIMPC();
		AAGBOKDDIHM = AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mToggle_Range").gameObject.GetComponent<Animator>();
	}

	public override void ENGADFKMDHK()
	{
		base.ENGADFKMDHK();
		if (null != AJFFIPEEMKH.DABGEMBDCEK)
		{
			AJFFIPEEMKH.DABGEMBDCEK.gameObject.SetActive(value: false);
		}
		if (null != AJFFIPEEMKH.CHGDHFKLIFB && null != AJFFIPEEMKH.CHGDHFKLIFB.JOKJKBCBJAG("mTran_Equip").gameObject)
		{
			BMDKKLKAFCI("mTran_Equip", DOPNDNCHIAB: false);
		}
	}

	public JPBCCPEOLCN(Transform NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	private void ILCNHOOIKNN()
	{
		ScrollListChild scrollListChild = AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mTrans_Attribute") as ScrollListChild;
		GameObject gameObject = ((scrollListChild.transform.childCount <= 0) ? GDEMGHFDLJF(scrollListChild.transform.GetComponent<ScrollListChild>()).gameObject : scrollListChild.transform.GetChild(0).gameObject);
		gameObject.gameObject.SetActive(value: true);
		gameObject.transform.Find("GrpContent/GrpList/Text_Name").GetComponent<Text>().text = HOMJKCMHFCE.OEFJKLGKDEC(105011);
		gameObject.transform.Find("GrpContent/Text_Num").GetComponent<Text>().text = DGDICDFKIEF.NFMLLFFDMOF.ToString();
	}

	private void IPMBDHJDEMM(bool JNFINIOCLBP)
	{
		RectTransform rectTransform = AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mTrans_SkillRange") as RectTransform;
		if (JNFINIOCLBP)
		{
			rectTransform.gameObject.SetActive(value: true);
			RectTransform rectTransform2 = AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mTrans_UAVSkillDiagram") as RectTransform;
			GridLayout[] array = new GridLayout[3];
			for (int i = 1; i <= 3; i++)
			{
				array[i - 1] = rectTransform2.GetChild(i).GetComponent<GridLayout>();
			}
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(DGDICDFKIEF.INPCOFHJHIA[0]);
			AJGBDHKNDPM.BGLLNPAGHMF(array, 1u, dataById);
		}
		else
		{
			rectTransform.gameObject.SetActive(value: false);
		}
		AAGBOKDDIHM.SetBool("Selected", JNFINIOCLBP);
	}

	protected override void FCNJOPJOIBN()
	{
		base.FCNJOPJOIBN();
		AJFFIPEEMKH.JCFPCFEECPN.gameObject.SetActive(value: false);
	}

	protected override void JANEGDDIMPC()
	{
		base.JANEGDDIMPC();
		BMDKKLKAFCI("mTran_Equip", DOPNDNCHIAB: true);
	}

	protected override void NHIBLOGKJME()
	{
		base.NHIBLOGKJME();
		AJFFIPEEMKH.DABGEMBDCEK.gameObject.SetActive(value: true);
	}

	private void CEKOIIPPFJF()
	{
		AJFFIPEEMKH.POLLHGLNHMB.gameObject.SetActive(value: false);
		AJFFIPEEMKH.DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(KOHCFIJKOMF.LOFOELMBDBM);
		(AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mText_SkillLevel") as Text).text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), IENKGAPFDCN.CBLHHMLLKCE);
		ILCNHOOIKNN();
		(AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mText_SkillDes") as Text).text = JPKBLHJDOAI.MEKONCAOKFG(DGDICDFKIEF.BJLHMOBMAMJ);
		(AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mToggle_Range") as Toggle).onValueChanged.RemoveAllListeners();
		(AJFFIPEEMKH.DABGEMBDCEK.JOKJKBCBJAG("mToggle_Range") as Toggle).onValueChanged.AddListener(IPMBDHJDEMM);
	}
}

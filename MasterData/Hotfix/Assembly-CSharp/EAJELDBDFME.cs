using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public class EAJELDBDFME : FMABEJIKOKB, HJMBKBNJAML
{
	private const string OPGMMCKPDLJ = "Assets/ArtsResource/Effect/Effect_sum/P_DecalCircle.prefab";

	private GameObject ECPIDJJLDNJ;

	private void JKPGOHCJIEL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DCOPJKFLJHO dataById = LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		if (dataById.BOEJAMKHIJG != 0)
		{
			float iMBDBDFDNLH = (float)dataById.BOEJAMKHIJG * 0.01f;
			ECPIDJJLDNJ.GetComponent<DecalCircleController>().CAKBEDDDAKG = iMBDBDFDNLH;
			ECPIDJJLDNJ.transform.position = GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI;
			ECPIDJJLDNJ.SetActive(value: true);
		}
	}

	private void KGNJHCJHIIB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ECPIDJJLDNJ.SetActive(value: false);
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP.MPLBMOBPADA(out var _))
		{
			ECPIDJJLDNJ.transform.SetParent(DarkGameRoot.Ins.EffectRoot.transform);
			ECPIDJJLDNJ.transform.localPosition = Vector3.zero;
		}
	}

	public override void Destroy()
	{
		Object.Destroy(ECPIDJJLDNJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101002u, KGNJHCJHIIB);
	}

	public override void Init()
	{
		GameObject original = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>("Assets/ArtsResource/Effect/Effect_sum/P_DecalCircle.prefab");
		ECPIDJJLDNJ = Object.Instantiate(original);
		ECPIDJJLDNJ.SetActive(value: false);
		Singleton<MessageSystemEx>.Instance.AddListener(1001001u, JKPGOHCJIEL);
		Singleton<MessageSystemEx>.Instance.AddListener(1101002u, KGNJHCJHIIB);
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
	}

	public EAJELDBDFME(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}
}

using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class BAGIFLICGPN : IALDMMBIMPE
{
	private GameObject JFBFPAKOFDG;

	private string EFEOKBDJHIK = "ProFlareSetup";

	protected override OEPPBAJLEHL ONINIDALKHL
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected override void KMOJODPFGFL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1110013u, GMNDEBJANFP);
	}

	protected override void DOOCCEOCFCO()
	{
		Transform transform = NKKIJGDCLGA.NKAPEHMHMDB.transform.Find(EFEOKBDJHIK);
		ICGIBJMKKJL.IIKAEJAGLLB(transform == null, "场景未配置炫光效果. MainCamera:[{0}]节点未配置ProFlareSetup");
		if (!(transform == null))
		{
			JFBFPAKOFDG = transform.gameObject;
		}
	}

	protected override void KEINKKPOJNL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1110013u, GMNDEBJANFP);
	}

	private void GMNDEBJANFP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		EANDAENIPDI eANDAENIPDI = (EANDAENIPDI)DKMPBDOFJNA.PGLIFEADPLM;
		if (eANDAENIPDI != null)
		{
			JFBFPAKOFDG.SetActive(eANDAENIPDI.BDDMFIDHNCE);
		}
	}

	public BAGIFLICGPN(GameObject GHOGAOMOFMP)
		: base(GHOGAOMOFMP)
	{
	}
}

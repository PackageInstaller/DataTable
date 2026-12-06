using CommonFrameWork;
using UnityEngine;

public class LPMJPNIFHMB : PAKFDMOIIFN
{
	private static string OLLDIFDEGOI = "Effect_sum/Other/BarrackFX_weapon_switch001";

	private GameObject BEKLMNGKCGG;

	public override void BGEOHDGJPOC()
	{
		if (BEKLMNGKCGG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BEKLMNGKCGG);
		}
		base.BGEOHDGJPOC();
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(GHOANJEJADK);
		_ = dataById.DMLMEKCKICG;
		HGMCBKNLAEM bIHKLBCJIJH = new HGMCBKNLAEM(dataById.IHCHOJFOAAJ);
		LLJMDMEOLKJ = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.POMIDPGPJCF(bIHKLBCJIJH);
		LLJMDMEOLKJ = LLJMDMEOLKJ;
		if (LLJMDMEOLKJ != null)
		{
			KBEBLHEANKM.CKHENGIOEJI(LLJMDMEOLKJ.transform, KBEBLHEANKM.HFBHJCMDEBI);
			JBBIPFANPKH?.Invoke(this);
		}
		if (null == BEKLMNGKCGG)
		{
			BEKLMNGKCGG = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(OLLDIFDEGOI);
			BEKLMNGKCGG.transform.SetParent(Singleton<KOOODOBOGBA>.Instance.HADJOKPGPEL.transform);
			BEKLMNGKCGG.transform.localPosition = LLJMDMEOLKJ.transform.localPosition;
		}
		ALKPHMHCNPG();
	}

	public void ALKPHMHCNPG()
	{
		if (!(BEKLMNGKCGG == null))
		{
			BEKLMNGKCGG.gameObject.SetActive(value: false);
			BEKLMNGKCGG.gameObject.SetActive(value: true);
		}
	}
}

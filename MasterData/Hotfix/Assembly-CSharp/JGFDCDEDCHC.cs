using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGFDCDEDCHC
{
	private Text LJOJGPGHLNP;

	private Text PFDBKPGILDB;

	private string OEGJLBAHNMI = "NewEnemyShowDescriptionItemV2";

	private GameObject HKHNLOMKDMN;

	public JGFDCDEDCHC(Transform IIHMKDNGOAA, LBJPEKAOIOD DMLAAAJAFLL)
	{
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Combat/" + OEGJLBAHNMI + ".prefab");
		HKHNLOMKDMN.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		LuaBindingNew component = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
		LJOJGPGHLNP = component.GMBACJEEACH<Text>("mDescriptionWord");
		PFDBKPGILDB = component.GMBACJEEACH<Text>("mDescriptionText");
		LJOJGPGHLNP.text = JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.BJCDJCJFPNF);
		PFDBKPGILDB.text = JPKBLHJDOAI.MEKONCAOKFG(DMLAAAJAFLL.DINPPPAHJCF);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKHNLOMKDMN);
	}
}

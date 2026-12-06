using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APBJFEJCGIM
{
	private BGHLHDGGANB DMLAAAJAFLL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OGCKAOOMKBI;

	private Text DCLHIBHKHKB;

	public void PKBKGFGNFBL(BGHLHDGGANB DMLAAAJAFLL)
	{
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		DCLHIBHKHKB.text = DMLAAAJAFLL.FGEANDDHBBM.EFBNCCHMFCE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OGCKAOOMKBI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterDiaryItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL(GameObject MDLJCPCEJCM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterDiaryRecordDialog, DMLAAAJAFLL);
	}

	public APBJFEJCGIM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(OGCKAOOMKBI.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterDiaryRecordDialog, DMLAAAJAFLL);
		};
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}

using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKGBBIDHOOK
{
	private const string KIKLHJIOMHK = "Win";

	private const string HNPNFENGHJB = "Fail";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NNPJPNINPGD;

	private Text AMCOHCFLBHM;

	private Text MEAMGDDMBKF;

	private Image EFEGNMHMMLE;

	private Animator IIELBLPBLKC;

	public void MHEEICBDOEE()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void JIAGOAIIOPK(string MGECHKNIMJO)
	{
		if (IIELBLPBLKC == null || !IIELBLPBLKC.gameObject.activeInHierarchy)
		{
			return;
		}
		AnimatorControllerParameter[] parameters = IIELBLPBLKC.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].type == AnimatorControllerParameterType.Trigger && parameters[i].name == MGECHKNIMJO)
			{
				IIELBLPBLKC.SetTrigger(MGECHKNIMJO);
				break;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NNPJPNINPGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Start");
		AMCOHCFLBHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Win");
		MEAMGDDMBKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Fail");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void PADJHECFOCO(string FGEANDDHBBM, Sprite DAJLMFKMLJK, string PLDNADKNAIA, bool OENNHHMNBJE)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		MEGBENKDIPG(NNPJPNINPGD, FGEANDDHBBM, IDJOLHPECMD: true);
		MEGBENKDIPG(AMCOHCFLBHM, PLDNADKNAIA, OENNHHMNBJE);
		MEGBENKDIPG(MEAMGDDMBKF, PLDNADKNAIA, !OENNHHMNBJE);
		AGAKLCLLJEN.JCDBOJLIDBB(EFEGNMHMMLE, DAJLMFKMLJK);
		JIAGOAIIOPK(OENNHHMNBJE ? "Win" : "Fail");
		if (OENNHHMNBJE)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9705005);
		}
		else
		{
			CGBMGEDJEOK.GIHGGCIHBLK(9705006);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public EKGBBIDHOOK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private static void MEGBENKDIPG(Text IEELGIJIDAL, string EFAOABPGIJN, bool IDJOLHPECMD)
	{
		if (!(IEELGIJIDAL == null))
		{
			IEELGIJIDAL.text = EFAOABPGIJN ?? string.Empty;
			IEELGIJIDAL.gameObject.SetActive(IDJOLHPECMD && !string.IsNullOrEmpty(EFAOABPGIJN));
		}
	}
}

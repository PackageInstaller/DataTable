using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KPGKMMCHCDE
{
	private uint HHIGMHJBDFC;

	private List<EKNBOLKEEIL> FJCKKPPFOEF = new List<EKNBOLKEEIL>();

	private static readonly int JDPAIHJNFMI = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator IIELBLPBLKC;

	private ScrollListChild OJHIALNCFEH;

	private GFButton FFMKONOGMHJ;

	private RectTransform ENMINDNPMPG;

	private Text CAIIKPFOJIJ;

	private void CINGBNDIAGE()
	{
		KLDHPECOMOF dataById = LKPKEOCIFAI.IHJNICFJENP.GetDataById(HHIGMHJBDFC);
		int num = Singleton<MKEEOCNKMMM>.Instance.GDOHMGNMPND(dataById.KBNKKBJPLHF);
		ENMINDNPMPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		switch (num)
		{
		case 0:
			if (Singleton<MKEEOCNKMMM>.Instance.PJBMKLKKKNL())
			{
				FFMKONOGMHJ.interactable = false;
				IIELBLPBLKC.SetInteger(JDPAIHJNFMI, 0);
				CAIIKPFOJIJ.text = "-";
			}
			else if (Singleton<MKEEOCNKMMM>.Instance.IMDDBDKJNND(dataById.KBNKKBJPLHF) && !PEKOKBHEEOG())
			{
				FFMKONOGMHJ.interactable = false;
				IIELBLPBLKC.SetInteger(JDPAIHJNFMI, 3);
				CAIIKPFOJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(394059);
			}
			else
			{
				FFMKONOGMHJ.interactable = false;
				IIELBLPBLKC.SetInteger(JDPAIHJNFMI, 0);
				CAIIKPFOJIJ.text = "-";
			}
			break;
		case 1:
			FFMKONOGMHJ.interactable = true;
			IIELBLPBLKC.SetInteger(JDPAIHJNFMI, 1);
			CAIIKPFOJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(394080);
			break;
		case 2:
			FFMKONOGMHJ.interactable = false;
			IIELBLPBLKC.SetInteger(JDPAIHJNFMI, 2);
			CAIIKPFOJIJ.text = HOMJKCMHFCE.OEFJKLGKDEC(112037);
			break;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void NIJHPAPBONN(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
			{
				MNCDGGGKNPH(HHIGMHJBDFC);
			}
			Singleton<KOOODOBOGBA>.Instance.CHMDPJHCIGF(null, HHIGMHJBDFC);
		}
	}

	public KPGKMMCHCDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = MMCAMNHHCKN;
		FJCKKPPFOEF.Add(new EKNBOLKEEIL(OJHIALNCFEH.JBJILGPFMHJ()));
		FJCKKPPFOEF.Add(new EKNBOLKEEIL(OJHIALNCFEH.JBJILGPFMHJ()));
		for (int i = 0; i < 2; i++)
		{
			FJCKKPPFOEF.get_Item(i).JMBIMIDECAE(CFHIPHDPNFF);
		}
		IIELBLPBLKC.keepAnimatorControllerStateOnDisable = true;
	}

	private void CFHIPHDPNFF(EKNBOLKEEIL OIAPNLFMIFI)
	{
		KLDHPECOMOF dataById = LKPKEOCIFAI.IHJNICFJENP.GetDataById(HHIGMHJBDFC);
		if (Singleton<MKEEOCNKMMM>.Instance.GDOHMGNMPND(dataById.KBNKKBJPLHF) == 1)
		{
			BCKLBIKHICO();
		}
		else
		{
			OIAPNLFMIFI.GPEGHAICCND();
		}
	}

	private bool PEKOKBHEEOG()
	{
		JCCPKIKHAMA jCCPKIKHAMA = Singleton<MKEEOCNKMMM>.Instance.HLFHFJFLIOA();
		if (jCCPKIKHAMA == null)
		{
			return false;
		}
		uint num = jCCPKIKHAMA.EFKFKDBPGOI;
		return Singleton<MKEEOCNKMMM>.Instance.PLKLABIJMNO() >= num - 1;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		OJHIALNCFEH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_GrpItem");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		CAIIKPFOJIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpState");
	}

	public void MNCDGGGKNPH(uint IHCHOJFOAAJ)
	{
		HHIGMHJBDFC = IHCHOJFOAAJ;
		KLDHPECOMOF dataById = LKPKEOCIFAI.IHJNICFJENP.GetDataById(HHIGMHJBDFC);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AMAOCFJCGKA);
		int i = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (i >= 2)
			{
				break;
			}
			FJCKKPPFOEF.get_Item(i).PKBKGFGNFBL((uint)list.get_Item(j).IMJMMNPMIEH, list.get_Item(j).INBEPFFJIJG);
			i++;
		}
		for (; i < 2; i++)
		{
			FJCKKPPFOEF.get_Item(i).PKBKGFGNFBL(0u, 0);
		}
		ALECGJNLLNK.text = $"0{dataById.KBNKKBJPLHF}";
		CINGBNDIAGE();
	}

	private bool ILMLMOFFDPO()
	{
		if (Singleton<MKEEOCNKMMM>.Instance.MOFJEIECGMD())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRegressV2Panel);
			return true;
		}
		return false;
	}

	private void MMCAMNHHCKN(GameObject BPNAMLNEDMJ)
	{
		if (!ILMLMOFFDPO())
		{
			KLDHPECOMOF dataById = LKPKEOCIFAI.IHJNICFJENP.GetDataById(HHIGMHJBDFC);
			switch (Singleton<MKEEOCNKMMM>.Instance.GDOHMGNMPND(dataById.KBNKKBJPLHF))
			{
			case 0:
			{
				uint num = Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().FKMHEHCPOFH;
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260169), dataById.KBNKKBJPLHF - num));
				break;
			}
			case 2:
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(750072)));
				break;
			default:
				BCKLBIKHICO();
				break;
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void BCKLBIKHICO()
	{
		Singleton<MKEEOCNKMMM>.Instance.HFIGBCPCIDD((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				if (IIOABMACGMK != null && IIOABMACGMK.gameObject != null)
				{
					MNCDGGGKNPH(HHIGMHJBDFC);
				}
				Singleton<KOOODOBOGBA>.Instance.CHMDPJHCIGF(null, HHIGMHJBDFC);
			}
		});
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIJNDIKNIDF
{
	[CompilerGenerated]
	private sealed class JKENDAGDKMI
	{
		public int index;

		public CIJNDIKNIDF _003C_003E4__this;

		internal void JDJFPOIFGLN(object o)
		{
			_003C_003E4__this.IGBLNABFKPG.CHMBEHKCGJE(index);
		}

		public JKENDAGDKMI()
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
	}

	private List<uint> BFCDENLLIAH;

	private List<uint> PKLBCINJFNG = new List<uint>();

	private AJKNCHEJGEA NIOGLFFAGEM;

	private uint OBNLBEABEKE;

	private uint AMGOCFKCFOL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image HBIICEPNCLH;

	private Text ALECGJNLLNK;

	private SuperGridScrollerController IGBLNABFKPG;

	private RectTransform AEJKHIPKDNJ;

	private Button NMLEDDFACCG;

	[CompilerGenerated]
	private void CDGLCOHFAAI(int PIDNIPDOPDI)
	{
		if (PIDNIPDOPDI == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
			{
				IGBLNABFKPG.OOBMAFNFHCM();
				GCCBNNGDNIG();
				Singleton<DJPFBGFCPHG>.Instance.OPLCAHFGOPJ();
			}));
		}
	}

	public CIJNDIKNIDF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = BBBDNDNIHNJ;
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
	}

	private void GCCBNNGDNIG()
	{
		PKLBCINJFNG.Clear();
		for (int i = 0; i < BFCDENLLIAH.Count; i++)
		{
			if (LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(BFCDENLLIAH.get_Item(i)).CFPDINLKEEA <= OBNLBEABEKE && !Singleton<DJPFBGFCPHG>.Instance.DOHAABGHFML(AMGOCFKCFOL).Contains(BFCDENLLIAH.get_Item(i)))
			{
				PKLBCINJFNG.Add(BFCDENLLIAH.get_Item(i));
			}
		}
		AEJKHIPKDNJ.KJKHOEOBEPE(PKLBCINJFNG.Count > 0);
	}

	public void MHEEICBDOEE()
	{
		NIOGLFFAGEM?.OFCHJEBIIKP();
		NIOGLFFAGEM = null;
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		CBPFJBELKGB(PKLBCINJFNG);
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE, uint IKFDAONOKLM)
	{
		CBPFJBELKGB(new List<uint> { IKFDAONOKLM });
	}

	public void IPPHGLHMOEI(uint AMBEGJFIDFJ, List<uint> JMPAMAHIFAE)
	{
		AMGOCFKCFOL = AMBEGJFIDFJ;
		OBNLBEABEKE = Singleton<DJPFBGFCPHG>.Instance.KFFPALMPDGA(AMBEGJFIDFJ);
		uint num = Singleton<DJPFBGFCPHG>.Instance.PMOKFBDIAFG(OBNLBEABEKE, JMPAMAHIFAE);
		JHGHDCBOGME dataById = LKPKEOCIFAI.DBDEMPBCFAM.GetDataById(num);
		ALECGJNLLNK.text = $"{OBNLBEABEKE}/{dataById.CFPDINLKEEA}";
		HBIICEPNCLH.fillAmount = (float)OBNLBEABEKE * 1f / (float)dataById.CFPDINLKEEA;
		BFCDENLLIAH = JMPAMAHIFAE;
		IGBLNABFKPG.NDHGHLJMJKB = BFCDENLLIAH.Count;
		IGBLNABFKPG.OOBMAFNFHCM();
		GCCBNNGDNIG();
		if (PKLBCINJFNG.Count > 0)
		{
			JKENDAGDKMI CS_0024_003C_003E8__locals6 = new JKENDAGDKMI();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.index = BFCDENLLIAH.IndexOf(PKLBCINJFNG.get_Item(0));
			if (CS_0024_003C_003E8__locals6.index > 0)
			{
				CS_0024_003C_003E8__locals6.index--;
			}
			NIOGLFFAGEM?.OFCHJEBIIKP();
			NIOGLFFAGEM = null;
			NIOGLFFAGEM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.IGBLNABFKPG.CHMBEHKCGJE(CS_0024_003C_003E8__locals6.index);
			});
		}
	}

	private void CBPFJBELKGB(List<uint> CJNGNFKPNBF)
	{
		Singleton<DJPFBGFCPHG>.Instance.JBJENNKJEJB(CJNGNFKPNBF, (int PIDNIPDOPDI) =>
		{
			if (PIDNIPDOPDI == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					IGBLNABFKPG.OOBMAFNFHCM();
					GCCBNNGDNIG();
					Singleton<DJPFBGFCPHG>.Instance.OPLCAHFGOPJ();
				}));
			}
		});
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem IIAFALNHEHI)
	{
		(IIAFALNHEHI.DMLAAAJAFLL as GNCDLKIHGDC).PKBKGFGNFBL(JFDBEBMJNEE, BFCDENLLIAH.get_Item(JFDBEBMJNEE), CFHIPHDPNFF, AMGOCFKCFOL);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		GNCDLKIHGDC iMBDBDFDNLH = new GNCDLKIHGDC(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HKFMNCEEBDA()
	{
		IGBLNABFKPG.OOBMAFNFHCM();
		GCCBNNGDNIG();
		Singleton<DJPFBGFCPHG>.Instance.OPLCAHFGOPJ();
	}
}

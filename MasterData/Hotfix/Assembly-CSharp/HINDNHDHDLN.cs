using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HINDNHDHDLN
{
	private const string KPKNOKNFCNO = "UIRes/Atlas/ES/Setting/";

	[CompilerGenerated]
	private uint LEEMPJNJNPO__BackingField;

	private Action<HINDNHDHDLN> ADMKKKHHHOK;

	private Animator EOBHELMIIEL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton BHMBNPHKLKN;

	private RectTransform BONJHNIMOFF;

	private Image GCLAMIDCKEG;

	public uint LKOFFGEAJNJ
	{
		[CompilerGenerated]
		get
		{
			return LEEMPJNJNPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEEMPJNJNPO__BackingField = value;
		}
	}

	public static bool KOBAOGIGHHM()
	{
		HLJKCLIIKPF dataById = LKPKEOCIFAI.POPIJACKMGA.GetDataById(5L, ignoreEmpty: true);
		if (dataById?.FNOENKPNKHI == null || dataById.FNOENKPNKHI.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < dataById.FNOENKPNKHI.Count; i++)
		{
			LFDFIFBFDOJ dataById2 = LKPKEOCIFAI.KKKBDMEEBAJ.GetDataById(dataById.FNOENKPNKHI[i], ignoreEmpty: true);
			if (dataById2 != null && dataById2.KGLHBNLBMMA && dataById2.DFALODJPFCH == 3 && KGOPHGMJJNP.GCLKILDCPMG(dataById2))
			{
				List<uint> list = Singleton<MHJIIPMGNOD>.Instance.EGDOBHKGKPO(dataById2);
				if (list == null || list.Count == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		if (EOBHELMIIEL != null)
		{
			EOBHELMIIEL.ResetTrigger("Normal");
			EOBHELMIIEL.ResetTrigger("Selected");
			EOBHELMIIEL.SetTrigger(BBIDFCCAKMM ? "Selected" : "Normal");
		}
		if (BHMBNPHKLKN != null)
		{
			BHMBNPHKLKN.interactable = !BBIDFCCAKMM;
		}
	}

	public void PKBKGFGNFBL(HHHCLFCNNLL KNPPFIOIELF, Action<HINDNHDHDLN> FAPMMFAGJFE = null)
	{
		if (KNPPFIOIELF != null)
		{
			LKOFFGEAJNJ = KNPPFIOIELF.LKOFFGEAJNJ;
			ADMKKKHHHOK = FAPMMFAGJFE;
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = ((KNPPFIOIELF.GNJJIDLEOAK != null) ? KNPPFIOIELF.GNJJIDLEOAK.EFBNCCHMFCE : string.Empty);
			}
			OGECLIAFPGD();
			DHBLDLJPKHK();
		}
	}

	public HINDNHDHDLN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIHMKDNGOAA.GetComponentInChildren<Animator>(includeInactive: true);
		if (BHMBNPHKLKN != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
		}
		BONJHNIMOFF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BONJHNIMOFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSign");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void OGECLIAFPGD()
	{
		if (!(GCLAMIDCKEG == null))
		{
			string text = HJNJLFEHGOH(LKOFFGEAJNJ);
			if (!string.IsNullOrEmpty(text))
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/Setting/" + text));
			}
		}
	}

	public void DHBLDLJPKHK()
	{
		bool jLDANEKNAAH = LKOFFGEAJNJ == 5 && KOBAOGIGHHM();
		BONJHNIMOFF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private static string HJNJLFEHGOH(uint DLLNHEHNJLO)
	{
		return DLLNHEHNJLO switch
		{
			1u => "Img_ESSetting_Control", 
			2u => "Img_ESSetting_Voice", 
			3u => "Img_ESSetting_Sound", 
			4u => "Img_ESSetting_Image", 
			5u => "Img_ESSetting_Custom", 
			_ => null, 
		};
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		ADMKKKHHHOK?.Invoke(this);
	}
}

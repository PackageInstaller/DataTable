using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPLBHPJEIDE
{
	public int CKBCDPFIMLH;

	public uint KEAMLOCMGJO;

	public string MLFJBEOIKBN;

	private bool BLHAJGGIBFI;

	private Action<OPLBHPJEIDE> EIBNMDKAMAH;

	public List<uint> AIFEJNPCEFH = new List<uint>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private RectTransform BLDJJFDKDJN;

	private RectTransform MHNPHIAOFEN;

	private RectTransform AAEJGBGEGJF;

	private RectTransform FPIAGMCHEII;

	private Text DCLHIBHKHKB;

	private RectTransform ENINPNJOGFG;

	private RectTransform GPODBHLHPDP;

	public void KBHKCIHMBBK(int PLNDEKDFFBJ)
	{
		bool flag = (BLHAJGGIBFI = PLNDEKDFFBJ == KEAMLOCMGJO);
		BHMBNPHKLKN.interactable = !flag;
	}

	public void BAIMCHGAJMC(Action<OPLBHPJEIDE> GLOMABFJPLO)
	{
		EIBNMDKAMAH = GLOMABFJPLO;
	}

	public void MHEEICBDOEE()
	{
	}

	public OPLBHPJEIDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void IIAKIKCFKMP(GameObject PJIBLJBPEAO)
	{
		EIBNMDKAMAH?.Invoke(this);
	}

	public void BGNJBNKOFKF(string EFBNCCHMFCE)
	{
		DCLHIBHKHKB.text = EFBNCCHMFCE;
		MLFJBEOIKBN = EFBNCCHMFCE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		MHNPHIAOFEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPart");
		AAEJGBGEGJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponPartModIcon");
		FPIAGMCHEII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFrame");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ENINPNJOGFG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LastTime");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NGFHOCBBLPB(bool KGLHBNLBMMA)
	{
		GPODBHLHPDP.gameObject.JMHGAPHAOEO(KGLHBNLBMMA);
	}

	public void PKBKGFGNFBL(uint INOOHKKLAAB, int JFDBEBMJNEE, bool JMJHJJFIKFM)
	{
		CKBCDPFIMLH = JFDBEBMJNEE;
		KEAMLOCMGJO = INOOHKKLAAB;
		RepeatedField<uint> source = LKPKEOCIFAI.IGEIHBKLIHA.GetDataById(INOOHKKLAAB).BJHIGAPDGBP;
		AIFEJNPCEFH = source.ToList();
		ENINPNJOGFG.gameObject.SetActive(JMJHJJFIKFM);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EIBNMDKAMAH?.Invoke(this);
		};
	}
}

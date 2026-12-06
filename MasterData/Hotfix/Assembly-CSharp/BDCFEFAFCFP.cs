using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDCFEFAFCFP
{
	private Transform OCJJGAOBAFC;

	private Text DCLHIBHKHKB;

	private Button FFMKONOGMHJ;

	private Animator IIELBLPBLKC;

	private ScrollListChild GCPOGFDJGOK;

	private RectTransform BLDJJFDKDJN;

	public int JGHOMMNALCB;

	public bool IGCFMDGKKEH;

	public uint HFECNFHCGGM;

	private OIJFLKHENML JPCDKDEOKMG;

	private MJHJCPICCOD IFJPLLKBEAI;

	private Action BBOLIGLOAOC;

	public void JPPFKIJODAG(Action EKKHGACDHMG)
	{
		BBOLIGLOAOC = EKKHGACDHMG;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		OCJJGAOBAFC.gameObject.SetActive(ECACABAAFDJ);
	}

	public void PKBKGFGNFBL(int LMOJOLOLOCJ, uint IHCHOJFOAAJ, int INBEPFFJIJG)
	{
		JGHOMMNALCB = LMOJOLOLOCJ;
		HFECNFHCGGM = IHCHOJFOAAJ;
		IGCFMDGKKEH = false;
		JPCDKDEOKMG = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(IHCHOJFOAAJ);
		if (IFJPLLKBEAI == null)
		{
			IFJPLLKBEAI = new MJHJCPICCOD(GCPOGFDJGOK.JBJILGPFMHJ());
		}
		IFJPLLKBEAI.AGBIEHDPONB(JPCDKDEOKMG, INBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		DCLHIBHKHKB.text = JPCDKDEOKMG.MOLMKCBPIAH.EFBNCCHMFCE;
		OOBMAFNFHCM();
	}

	public BDCFEFAFCFP(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OCJJGAOBAFC = IIHMKDNGOAA;
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = component.GMBACJEEACH<Button>("mBtn_Root");
		IIELBLPBLKC = component.GMBACJEEACH<Animator>("mAni_Root");
		GCPOGFDJGOK = component.GMBACJEEACH<ScrollListChild>("mSListChild_GrpItem");
		BLDJJFDKDJN = component.GMBACJEEACH<RectTransform>("mTrans_Sel");
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = LFOBCGNGCPB;
	}

	public void OOBMAFNFHCM()
	{
		BLDJJFDKDJN.gameObject.SetActive(IGCFMDGKKEH);
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke();
	}
}

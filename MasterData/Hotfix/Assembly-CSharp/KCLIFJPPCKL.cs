using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCLIFJPPCKL
{
	[CompilerGenerated]
	private EJMJEEIHKKG IJBCNEIBKNO__BackingField;

	[CompilerGenerated]
	private bool KFDBOGAIKNA__BackingField;

	private Action<KCLIFJPPCKL> BIFACKGDONA;

	private string KKBKKFDPMMH = "Assets/_UI/UIRes/Atlas/Icon/Lobby/{0}.png";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private RectTransform NDKDJMEBOGA;

	private RectTransform NGAHDLCHJLE;

	private RectTransform PMGIGMFDFMD;

	private RectTransform KAPJEDDAHKE;

	private Image FOBCCEGPHCE;

	private RectTransform HKBGGDMJFKF;

	public EJMJEEIHKKG PDPKLPLNKNJ
	{
		[CompilerGenerated]
		get
		{
			return IJBCNEIBKNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJBCNEIBKNO__BackingField = value;
		}
	}

	public bool IGEOKNILOCF
	{
		[CompilerGenerated]
		get
		{
			return KFDBOGAIKNA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFDBOGAIKNA__BackingField = value;
		}
	}

	public void CGKGALNNGAI()
	{
		IGEOKNILOCF = true;
		NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		PMGIGMFDFMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		KAPJEDDAHKE.KJKHOEOBEPE(JLDANEKNAAH: false);
		FOBCCEGPHCE.NOKAKOLECDM(LPLGIAGINAL());
	}

	public KCLIFJPPCKL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.ABKMCKCGHPF(LFOBCGNGCPB);
	}

	public Sprite LPLGIAGINAL()
	{
		if (PDPKLPLNKNJ == null)
		{
			return null;
		}
		return APCFNMEIDEM.FMDKIMCMDMB(string.Format(KKBKKFDPMMH, PDPKLPLNKNJ.PLPDBPGKNLH));
	}

	public void LPGHBBNLIFA(EJMJEEIHKKG PJPDPNCDKHO, Action<KCLIFJPPCKL> OBCBPFPFOEO)
	{
		OnSelect(GFDABLKFBKG: false);
		PKDCFFLAKCN(LDBDNHNOCFN: false);
		if (PJPDPNCDKHO.NPBEKPGOBEI == 1)
		{
			KAPJEDDAHKE.KJKHOEOBEPE(JLDANEKNAAH: true);
			NGAHDLCHJLE.KJKHOEOBEPE(JLDANEKNAAH: false);
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			IGEOKNILOCF = true;
			PDPKLPLNKNJ = PJPDPNCDKHO;
			FOBCCEGPHCE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			FOBCCEGPHCE.KJKHOEOBEPE(JLDANEKNAAH: true);
			PDPKLPLNKNJ = PJPDPNCDKHO;
			if (!(IGEOKNILOCF = PJPDPNCDKHO.IGODHGLMPKI == 1))
			{
				IGEOKNILOCF = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PJPDPNCDKHO.IGODHGLMPKI, MDNIILLFDAD: false, 0L) > 0;
			}
			if (IGEOKNILOCF)
			{
				bool jLDANEKNAAH = Singleton<EFGLCGLPMEC>.Instance.NGFAPBAOCLM(PJPDPNCDKHO.NPBEKPGOBEI);
				NDKDJMEBOGA.KJKHOEOBEPE(jLDANEKNAAH);
				Singleton<EFGLCGLPMEC>.Instance.JMLMMCPKBBP(PJPDPNCDKHO.NPBEKPGOBEI);
			}
			else
			{
				NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			NGAHDLCHJLE.KJKHOEOBEPE(!IGEOKNILOCF);
			KAPJEDDAHKE.KJKHOEOBEPE(JLDANEKNAAH: false);
			FOBCCEGPHCE.NOKAKOLECDM(LPLGIAGINAL());
		}
		BIFACKGDONA = OBCBPFPFOEO;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LFOBCGNGCPB()
	{
		BIFACKGDONA?.Invoke(this);
		NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void PKDCFFLAKCN(bool LDBDNHNOCFN)
	{
		PMGIGMFDFMD.KJKHOEOBEPE(LDBDNHNOCFN);
		if (LDBDNHNOCFN)
		{
			NDKDJMEBOGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		KAPJEDDAHKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UserDefined");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		HKBGGDMJFKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNow");
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}
}

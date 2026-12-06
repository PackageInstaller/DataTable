using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JPIJBBBOIMG
{
	[CompilerGenerated]
	private sealed class PDIHNPHENPL
	{
		public JPIJBBBOIMG _003C_003E4__this;

		public int index;

		public PDIHNPHENPL()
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

		internal void LGGHGIHFCFE(object obj)
		{
			_003C_003E4__this.CHMBEHKCGJE(index);
			_003C_003E4__this.ADFGNJDPJLC = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(301107u, null);
		}
	}

	public bool ADFGNJDPJLC;

	private List<uint> ACJCNAEDBAE = new List<uint>();

	private List<GOEPFFHNCHO> LMONCBPPNJA = new List<GOEPFFHNCHO>();

	private BIEKJCNGBCH HEOHGKFFCKC;

	private RectTransform AIKCIIMDFID;

	private VerticalLayoutGroup GDNNMGFOOKN;

	private RectTransform BNJBFOJJODN;

	private ScrollRect LJNINHIBOJM;

	private List<float> DCJDCOBGENH = new List<float>();

	private ELFHGMIKNKC EFCPNDEPBOP;

	private IdToIndexMapper KHGMDHKJOCK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PPOCIDJDMMH;

	private Animation EEDNBGAEAAL;

	public JPIJBBBOIMG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BECGLGNGOJH();
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		DCJDCOBGENH.Clear();
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			DCJDCOBGENH.Add(LMONCBPPNJA.get_Item(i).LMMECNLGAOD());
		}
		if (JFDBEBMJNEE < LMONCBPPNJA.Count)
		{
			float num = 0f;
			for (int j = 0; j < JFDBEBMJNEE; j++)
			{
				num += DCJDCOBGENH.get_Item(j);
			}
			num += (float)JFDBEBMJNEE * GDNNMGFOOKN.spacing;
			float height = AIKCIIMDFID.rect.height;
			float height2 = BNJBFOJJODN.rect.height;
			float num2 = height - height2;
			float num3 = Mathf.Clamp(num - height2 / 2f + DCJDCOBGENH.get_Item(JFDBEBMJNEE) / 2f, 0f, num2) / num2;
			LJNINHIBOJM.verticalNormalizedPosition = 1f - num3;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
	}

	public void LANGPACDPED(BIEKJCNGBCH GKOADHMPGPA)
	{
		PDIHNPHENPL CS_0024_003C_003E8__locals9 = new PDIHNPHENPL();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		ADFGNJDPJLC = false;
		AGHHMENBCAK(IDJOLHPECMD: true);
		EEDNBGAEAAL.Play();
		HEOHGKFFCKC = GKOADHMPGPA;
		uint fCAIELCBINH = GKOADHMPGPA.FCAIELCBINH;
		CS_0024_003C_003E8__locals9.index = ACJCNAEDBAE.IndexOf(fCAIELCBINH);
		CS_0024_003C_003E8__locals9.index = ((CS_0024_003C_003E8__locals9.index >= 0) ? CS_0024_003C_003E8__locals9.index : 0);
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).LKECMPJDLMJ(i == CS_0024_003C_003E8__locals9.index, GKOADHMPGPA.EOICOPLMKAL.OMPKIALFHKL);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(AIKCIIMDFID);
		EFCPNDEPBOP = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.CHMBEHKCGJE(CS_0024_003C_003E8__locals9.index);
			CS_0024_003C_003E8__locals9._003C_003E4__this.ADFGNJDPJLC = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(301107u, null);
		});
	}

	public void MHEEICBDOEE()
	{
		EFCPNDEPBOP?.OFCHJEBIIKP();
		EFCPNDEPBOP = null;
	}

	private void LCBJPMHOLCJ(uint FGGOFDJBDKM)
	{
		Singleton<FHBNACNALEO>.Instance.BJLDIKGPLIC = true;
		HEOHGKFFCKC.FCAIELCBINH = FGGOFDJBDKM;
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).PKBKGFGNFBL(ACJCNAEDBAE.get_Item(i));
		}
		AGHHMENBCAK(IDJOLHPECMD: false);
		LANGPACDPED(HEOHGKFFCKC);
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnChangeWantRoom, null, HEOHGKFFCKC.ODIOMGCMBHK.OMPKIALFHKL);
		Singleton<FHBNACNALEO>.Instance.GOHEJIADIBP(HEOHGKFFCKC.ODIOMGCMBHK.OMPKIALFHKL, FGGOFDJBDKM);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BECGLGNGOJH()
	{
		AIKCIIMDFID = PPOCIDJDMMH.GetComponent<RectTransform>();
		GDNNMGFOOKN = PPOCIDJDMMH.GetComponent<VerticalLayoutGroup>();
		BNJBFOJJODN = PPOCIDJDMMH.transform.parent.GetComponent<RectTransform>();
		LJNINHIBOJM = PPOCIDJDMMH.transform.parent.parent.GetComponent<ScrollRect>();
		KHGMDHKJOCK = LJNINHIBOJM.GetComponent<IdToIndexMapper>();
		ACJCNAEDBAE.Clear();
		ACJCNAEDBAE.Add(0u);
		PCILLNJIANJ dataById = LKPKEOCIFAI.FPPKEHHMAOA.GetDataById(1L);
		for (int i = 0; i < dataById.EJOEJOKBFHH.Count; i++)
		{
			if (LobbyHelper.AJNNEDLFFAO(dataById.EJOEJOKBFHH[i]) && LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(dataById.EJOEJOKBFHH[i]).IJMNGNHBMDB != 0)
			{
				ACJCNAEDBAE.Add(dataById.EJOEJOKBFHH[i]);
			}
		}
		for (int j = 0; j < ACJCNAEDBAE.Count; j++)
		{
			GOEPFFHNCHO gOEPFFHNCHO = new GOEPFFHNCHO(PPOCIDJDMMH.GHHMGPGKEBD());
			LMONCBPPNJA.Add(gOEPFFHNCHO);
			gOEPFFHNCHO.PKBKGFGNFBL(ACJCNAEDBAE.get_Item(j));
			gOEPFFHNCHO.BDFEHPOIGMM(LCBJPMHOLCJ);
			KHGMDHKJOCK.FKFAJOLPNKL(ACJCNAEDBAE.get_Item(j), j, gOEPFFHNCHO.COAIKOHLHEI());
		}
	}
}

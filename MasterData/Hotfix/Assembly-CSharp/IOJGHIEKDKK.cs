using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IOJGHIEKDKK : global::ONKMKGKDLOA<object>
{
	[CompilerGenerated]
	private sealed class FBJECINDGCA
	{
		public UniTaskCompletionSource source;

		internal void CGOLBCJBELM()
		{
			source.TrySetResult();
		}

		public FBJECINDGCA()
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

	private HMHFJLADFII NCPBBIBJGDL;

	private HMAEJLAHCHP CBNJLKDHBFI;

	private JCICHBFMCLE PHCJCGCABNA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BGOPPOBGGKC;

	private ScrollListChild BAELEOIGFOD;

	private GFButton DHHBIKIMMIE;

	private GFButton HFBJAEHHNAP;

	private RectTransform KPBMKEDCLNC;

	protected override UniTask ABFGFMNBKDO()
	{
		PHCJCGCABNA = JCICHBFMCLE.CPHAJOBJLKL();
		PHCJCGCABNA.DDNEBKNOAPK = true;
		if (NCPBBIBJGDL == null)
		{
			NCPBBIBJGDL = new HMHFJLADFII(BGOPPOBGGKC);
		}
		if (CBNJLKDHBFI == null)
		{
			CBNJLKDHBFI = new HMAEJLAHCHP(BAELEOIGFOD.JBJILGPFMHJ());
		}
		CBNJLKDHBFI.INABEPNOPIG(PHCJCGCABNA);
		CBNJLKDHBFI.IOGCLGKELPJ(PHCJCGCABNA.HLCEPNJOOLH);
		NCPBBIBJGDL.PKMBMEGGPAJ(PHCJCGCABNA.HLCEPNJOOLH);
		UIRedPointWatcher.FNHOIPPPNIL(KPBMKEDCLNC, "Main/NameCardDetail/CardSkin");
		Singleton<MessageSystemEx>.Instance.AddListener(9011u, DLONKJNNIJF);
		Singleton<MessageSystemEx>.Instance.AddListener(42404u, BDPOPHLGOEC);
		return base.ABFGFMNBKDO();
	}

	private void DLONKJNNIJF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CBNJLKDHBFI?.INABEPNOPIG(PHCJCGCABNA);
	}

	private void NDDMBEOKKJI(GameObject PJIBLJBPEAO)
	{
		if (PHCJCGCABNA != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoSkinChangeDialog);
		}
	}

	protected override void IBFLLHDMMKE()
	{
		UIRedPointWatcher.PHPOGLMNDIG(KPBMKEDCLNC);
		MHCKECCEIAH.DCCGIKDBLPO(HFBJAEHHNAP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DHHBIKIMMIE).onClick = null;
		NCPBBIBJGDL?.GCOIBHGFMOC();
		NCPBBIBJGDL = null;
		CBNJLKDHBFI?.MHEEICBDOEE();
		CBNJLKDHBFI = null;
		BAELEOIGFOD.PNIJEOPHBEE();
		base.IBFLLHDMMKE();
	}

	public IOJGHIEKDKK(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HFBJAEHHNAP).onClick = NDDMBEOKKJI;
		MHCKECCEIAH.DCCGIKDBLPO(DHHBIKIMMIE).onClick = EKKPKPPDEJP;
	}

	protected override UniTask HAPIHHEIADM()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(9011u, DLONKJNNIJF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42404u, BDPOPHLGOEC);
		if (CBNJLKDHBFI != null)
		{
			FBJECINDGCA CS_0024_003C_003E8__locals3 = new FBJECINDGCA();
			CBNJLKDHBFI.AKPGFBCHOBE();
			CS_0024_003C_003E8__locals3.source = new UniTaskCompletionSource();
			CBNJLKDHBFI.DJMMMGLPLMB(() =>
			{
				CS_0024_003C_003E8__locals3.source.TrySetResult();
			});
			return CS_0024_003C_003E8__locals3.source.Task;
		}
		return base.HAPIHHEIADM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BGOPPOBGGKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ThemeBg");
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		DHHBIKIMMIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Privacy");
		HFBJAEHHNAP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinEdit");
		KPBMKEDCLNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerCardRedPoint");
	}

	private void BDPOPHLGOEC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCPBBIBJGDL?.PKMBMEGGPAJ(PHCJCGCABNA.HLCEPNJOOLH);
		CBNJLKDHBFI?.IOGCLGKELPJ(PHCJCGCABNA.HLCEPNJOOLH);
	}

	protected override void FLIIGJBBNIH()
	{
		PHCJCGCABNA = JCICHBFMCLE.CPHAJOBJLKL();
		PHCJCGCABNA.DDNEBKNOAPK = true;
		CBNJLKDHBFI?.INABEPNOPIG(PHCJCGCABNA);
		base.FLIIGJBBNIH();
	}

	public override void AKPGFBCHOBE()
	{
		if (CBNJLKDHBFI != null)
		{
			CBNJLKDHBFI.AKPGFBCHOBE();
		}
		NCPBBIBJGDL?.AKPGFBCHOBE();
	}

	private void EKKPKPPDEJP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderPrivacyDialog);
	}

	public override void CCCEDIBMMAM()
	{
		if (CBNJLKDHBFI != null)
		{
			CBNJLKDHBFI.CCCEDIBMMAM();
		}
		NCPBBIBJGDL?.CCCEDIBMMAM();
	}
}

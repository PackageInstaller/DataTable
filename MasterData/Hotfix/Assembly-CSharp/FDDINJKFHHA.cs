using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class FDDINJKFHHA : PAKFDMOIIFN
{
	private static int JFDBEBMJNEE = 0;

	private int LNONGJJNHFK = -1;

	public JFCJDAOEKNB IBABPPPKDJB;

	public LJPHMKHDDBJ MEOHIBDHJDK;

	public Transform AIMCDNPIIOC;

	public Vector3 OPADFCOKLIM;

	public uint MAPBNAFHLBB;

	public bool KHMIPDMAPNE;

	public bool CHAOKAMHDMG;

	public float DBNGLMKAAJJ;

	private HGMCBKNLAEM EGPCDADEGAM;

	private LODCustomGroup MJJHHHAMIGO;

	private DitherSetting CLCKNOFMHBK;

	private GameObject HGOPBODIFCB;

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	private static string MHCMDHDAFIP = "lgp_axis";

	private Transform PDNLFIBNOCF;

	private int LBGMHGEAEED = 1;

	private bool FMOPCBHNLJO;

	public uint AOCJKIDLGLN()
	{
		if (HGOPBODIFCB != null && KHMIPDMAPNE && !CHAOKAMHDMG)
		{
			return (uint)Mathf.RoundToInt((BNBIEELLEML.GBAEPEIHKLE(HGOPBODIFCB.transform.localEulerAngles.y) + 180f) / 3f);
		}
		return 0u;
	}

	public void PCMOOLMCOCH(LJPHMKHDDBJ MEOHIBDHJDK)
	{
		if (this.MEOHIBDHJDK.HOHEFNPLCLH != MEOHIBDHJDK.HOHEFNPLCLH)
		{
			KGKELGJCHDC kGKELGJCHDC = Singleton<ELCLECKEIGP>.Instance.OIOKMBJKLKD(MAPBNAFHLBB);
			if (KHMIPDMAPNE && !CHAOKAMHDMG && kGKELGJCHDC != null && kGKELGJCHDC.HOHEFNPLCLH == MEOHIBDHJDK.HOHEFNPLCLH)
			{
				DBNGLMKAAJJ = (float)kGKELGJCHDC.DCLAJKEOCMC * 3f - 180f;
			}
			else if (CHAOKAMHDMG && null != HGOPBODIFCB)
			{
				DBNGLMKAAJJ = HGOPBODIFCB.transform.localEulerAngles.y;
			}
			else
			{
				DBNGLMKAAJJ = 0f;
			}
			this.MEOHIBDHJDK = MEOHIBDHJDK;
			KOECPJDCLNH(AGGNPJAKJAE: true);
		}
	}

	private async void KOECPJDCLNH(bool AGGNPJAKJAE)
	{
		if (MEOHIBDHJDK != null && MEOHIBDHJDK.CCLIEPEBJPB != null)
		{
			EGPCDADEGAM = new HGMCBKNLAEM(MEOHIBDHJDK.CCLIEPEBJPB.HGMCBKNLAEM);
			BBPNDDICLAP bBPNDDICLAP = EKKKPNLJHHA.HKLKNDGMIDF(NGPFJAOCAOD.LobbyRest, null, EGPCDADEGAM);
			bBPNDDICLAP.IBDCOGICIAG = LBGMHGEAEED;
			bBPNDDICLAP.IDNEKIDAJPJ = AGGNPJAKJAE;
			DMABPAPKDIN.IBCBOAOGLLO(EGPCDADEGAM);
			AKOCIMNBJNM(await DMABPAPKDIN.MJPFBJJGMND(bBPNDDICLAP));
		}
	}

	public void GCOIBHGFMOC()
	{
		DMABPAPKDIN.GENJAPLEAPK();
		if (HGOPBODIFCB != null)
		{
			Object.Destroy(HGOPBODIFCB);
		}
	}

	public FDDINJKFHHA(JFCJDAOEKNB IBABPPPKDJB, uint MAPBNAFHLBB, LJPHMKHDDBJ MEOHIBDHJDK, Transform AIMCDNPIIOC, Vector3 OPADFCOKLIM, bool FNKJOCINKBI, float DBNGLMKAAJJ)
	{
		this.IBABPPPKDJB = IBABPPPKDJB;
		this.MEOHIBDHJDK = MEOHIBDHJDK;
		this.AIMCDNPIIOC = AIMCDNPIIOC;
		this.OPADFCOKLIM = OPADFCOKLIM;
		this.MAPBNAFHLBB = MAPBNAFHLBB;
		KHMIPDMAPNE = FNKJOCINKBI;
		this.DBNGLMKAAJJ = DBNGLMKAAJJ;
		CHAOKAMHDMG = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(MAPBNAFHLBB).PCJHMGFPMNE;
	}

	private void AKOCIMNBJNM(PFINFPEHDME PLDNADKNAIA)
	{
		if (!PLDNADKNAIA.FFLPOHGNOJL)
		{
			return;
		}
		ACGENNOBIBO = true;
		FMOPCBHNLJO = true;
		MJJHHHAMIGO = PLDNADKNAIA.PLPGAAFDHAB;
		GameObject lIAEABPMINF = PLDNADKNAIA.LIAEABPMINF;
		KBEBLHEANKM.CKHENGIOEJI(lIAEABPMINF.transform, Singleton<KELJMBAIJAC>.Instance.OJJJOPJGOKG);
		FMOPCBHNLJO = true;
		MJJHHHAMIGO.FOILKELLMPC(LBGMHGEAEED, EEHMCOEDBDI: true, COCPLDFPOOD: true);
		CLCKNOFMHBK = lIAEABPMINF.GGIKAPJFCNL<DitherSetting>();
		BNBIEELLEML.GEFDPHEJLLL(MJJHHHAMIGO);
		Transform transform = lIAEABPMINF.transform.Find(MHCMDHDAFIP);
		if (transform != null)
		{
			PDNLFIBNOCF = transform;
		}
		uint key = EGPCDADEGAM.JKBFIAPPDKF.PAPJDGEPNMB;
		if (LKPKEOCIFAI.BJMMMPMHJKI.JEHOPHKDJLF.TryGetValue(key, out var value))
		{
			float num = 10f * (float)value / 1000f;
			lIAEABPMINF.transform.localScale = new Vector3(num, num, num);
		}
		if (null == HGOPBODIFCB)
		{
			HGOPBODIFCB = new GameObject($"WL_VirtualPoint(LobbyWeaponGameObject_{JMJJGDMAIHJ()})");
		}
		if (!KHMIPDMAPNE)
		{
			lIAEABPMINF.transform.SetParent(HGOPBODIFCB.transform, worldPositionStays: false);
			if (PDNLFIBNOCF != null)
			{
				Vector3 localPosition = PDNLFIBNOCF.localPosition;
				localPosition.z = 0f;
				lIAEABPMINF.transform.localPosition = Vector3.zero;
				lIAEABPMINF.transform.localPosition = -localPosition;
			}
			HGOPBODIFCB.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDHEOPJKOBH.transform);
			HGOPBODIFCB.transform.position = AIMCDNPIIOC.position;
			HGOPBODIFCB.transform.rotation = AIMCDNPIIOC.rotation;
			return;
		}
		GameObject hGOPBODIFCB = HGOPBODIFCB;
		hGOPBODIFCB.transform.position = OPADFCOKLIM;
		hGOPBODIFCB.transform.localEulerAngles = new Vector3(0f, DBNGLMKAAJJ, 0f);
		lIAEABPMINF.transform.SetParent(hGOPBODIFCB.transform, worldPositionStays: false);
		lIAEABPMINF.transform.localPosition = Vector3.zero;
		if (PDNLFIBNOCF != null)
		{
			Vector3 localPosition2 = PDNLFIBNOCF.localPosition;
			localPosition2.z = 0f;
			lIAEABPMINF.transform.localPosition -= localPosition2;
		}
		hGOPBODIFCB.transform.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.LDHEOPJKOBH.transform);
	}

	public int JMJJGDMAIHJ()
	{
		if (LNONGJJNHFK < 0)
		{
			LNONGJJNHFK = ++JFDBEBMJNEE;
		}
		return LNONGJJNHFK;
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		if (IBABPPPKDJB == JFCJDAOEKNB.Weapon)
		{
			KOECPJDCLNH(AGGNPJAKJAE: true);
		}
	}

	public void Update()
	{
		if (CHAOKAMHDMG && HGOPBODIFCB != null)
		{
			HGOPBODIFCB.transform.Rotate(Vector3.up * 30f * Time.deltaTime);
		}
	}
}

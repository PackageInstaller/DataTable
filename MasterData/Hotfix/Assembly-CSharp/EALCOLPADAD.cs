using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class EALCOLPADAD : global::FKNEGCCBBKM<EALCOLPADAD>
{
	private int HMHHIPOLJFC;

	private List<ulong> IEHMJMMJJKA = new List<ulong>();

	private Dictionary<int, Dictionary<ulong, ENDBHLPHEKC>> AAPJBGMGPCL = new Dictionary<int, Dictionary<ulong, ENDBHLPHEKC>>();

	private int ECAPBPIMNCP = 1;

	private AJHKIJPAOID PJAEBOOGLDP;

	private bool KPGEAJFPKCH;

	private bool IGAKJIIJOFI;

	private AJHKIJPAOID JBBHDJBDOEP = AJHKIJPAOID.None;

	private ulong HGMKGKDOEAB;

	private bool PAGKGGHEJHN;

	private bool NCFBNFLBOPG;

	private FHLBDNCOEOB PLMIMDKDKFH = FHLBDNCOEOB.None;

	private List<NLHOBJAGJCA> CKGBDFBHMHK = new List<NLHOBJAGJCA>();

	public bool LMJMOJEPOHC => KPGEAJFPKCH;

	public bool JLLACHMMKKI => IGAKJIIJOFI;

	public bool HCLIPMLDJHK()
	{
		return PLMIMDKDKFH.HasFlag(FHLBDNCOEOB.Grid);
	}

	protected override void FAGHHFMMNLH()
	{
		HMHHIPOLJFC = MGHLDCELEHE();
		GNFPALNBMMA();
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnClickSelect, COBDAPPKGHM);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnClickCancel, BELMFFBCGBO);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnOnlySelectGroundLayer, GOALODOCLFG);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnSelectAllLayer, FDADMECJFHL);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveStart, FNHIDONLKKF);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveEnd, HLBKJKGGNAL);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveExitGrid, HFEFAPHPDEF);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.InputCameraMoveStay, MJJKPBMLHLM);
	}

	public int KJOPPIHFMKA()
	{
		return DMJFNEDOBIH();
	}

	private AJHKIJPAOID BAFFLIPIFPG(int EMEPNCHKIGI)
	{
		if (EMEPNCHKIGI == KBEBLHEANKM.EPIMNDFOBJG)
		{
			return AJHKIJPAOID.Grid;
		}
		if (EMEPNCHKIGI == KBEBLHEANKM.HFBHJCMDEBI)
		{
			return AJHKIJPAOID.Actor;
		}
		return AJHKIJPAOID.None;
	}

	private void IMMODIPKLIM(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		if (!IGAKJIIJOFI)
		{
			return;
		}
		for (int i = 0; i < CKGBDFBHMHK.Count; i++)
		{
			NLHOBJAGJCA nLHOBJAGJCA = CKGBDFBHMHK.get_Item(i);
			if (nLHOBJAGJCA.IHCHOJFOAAJ == IHCHOJFOAAJ && nLHOBJAGJCA.PAPJDGEPNMB == PAPJDGEPNMB)
			{
				CKGBDFBHMHK.RemoveAt(i);
				break;
			}
		}
	}

	private uint FFGHCLLKNKH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD == null)
		{
			return 0u;
		}
		Vector3 nNMNPMDJJNI = (Vector3)DKMPBDOFJNA.NGKDJOAJPGD;
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(nNMNPMDJJNI);
		if (eKKKHKMDFCI == null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickCancel, null, null);
			return 0u;
		}
		if (eKKKHKMDFCI.AADCAMIDAFA == KNEIEALBCIK.LMHBIGFEIHG.Blank)
		{
			uint num = Singleton<KMLMIFNHHKP>.Instance.JJPJMECCCDJ(eKKKHKMDFCI.BJHIGAPDGBP);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickGrid, num, null);
			return num;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickGrid, eKKKHKMDFCI.BJHIGAPDGBP, null);
		return eKKKHKMDFCI.BJHIGAPDGBP;
	}

	private ENDBHLPHEKC LMCKHAJAAJJ(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ, bool JCCLGCLDMAB = false)
	{
		if (!AAPJBGMGPCL.TryGetValue((int)PAPJDGEPNMB, out var value))
		{
			if (!JCCLGCLDMAB)
			{
				return null;
			}
			value = new Dictionary<ulong, ENDBHLPHEKC>();
			AAPJBGMGPCL.set_Item((int)PAPJDGEPNMB, value);
		}
		if (!value.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			if (!JCCLGCLDMAB)
			{
				return null;
			}
			value2 = LDNNAKACOEJ(PAPJDGEPNMB, IHCHOJFOAAJ);
			value.set_Item(IHCHOJFOAAJ, value2);
		}
		return value2;
	}

	private void DMCIDOILCKE(bool FBMGJMFKGKI = true)
	{
		if (HGMKGKDOEAB != 0)
		{
			if (FBMGJMFKGKI)
			{
				DKJLEFNNDFI(JBBHDJBDOEP, HGMKGKDOEAB);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnHideSelectDetail, (int)JBBHDJBDOEP, HGMKGKDOEAB);
			JBBHDJBDOEP = AJHKIJPAOID.None;
			HGMKGKDOEAB = 0uL;
			PAGKGGHEJHN = false;
		}
	}

	private void GOALODOCLFG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DMJFNEDOBIH();
	}

	public bool DEEIBCBDDAE()
	{
		return PLMIMDKDKFH.HasFlag(FHLBDNCOEOB.Actor);
	}

	public int DMJFNEDOBIH()
	{
		HMHHIPOLJFC = 1 << KBEBLHEANKM.EPIMNDFOBJG;
		return HMHHIPOLJFC;
	}

	private void COBDAPPKGHM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GameObject gameObject = DKMPBDOFJNA.PGLIFEADPLM as GameObject;
		if (gameObject == null || !Singleton<CKLDCNIBFAG>.Instance.BKALHKIEALP() || NCFBNFLBOPG)
		{
			return;
		}
		int layer = gameObject.layer;
		if (layer == KBEBLHEANKM.HFBHJCMDEBI || layer == KBEBLHEANKM.EKCHDEJJGGA)
		{
			if (gameObject.GetComponent<GFSpine>().userData is HIKBIPGBMCJ hIKBIPGBMCJ)
			{
				hIKBIPGBMCJ.LFOBCGNGCPB();
				AGKPEBPCMAF(AJHKIJPAOID.Actor, hIKBIPGBMCJ.IHCHOJFOAAJ);
			}
		}
		else if (layer == KBEBLHEANKM.EPIMNDFOBJG)
		{
			uint num = FFGHCLLKNKH(DKMPBDOFJNA);
			if (num != 0)
			{
				AGKPEBPCMAF(AJHKIJPAOID.Grid, num);
			}
		}
	}

	private void AGKPEBPCMAF(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		ENDBHLPHEKC eNDBHLPHEKC = LMCKHAJAAJJ(PAPJDGEPNMB, IHCHOJFOAAJ, JCCLGCLDMAB: true);
		if (eNDBHLPHEKC == null)
		{
			return;
		}
		if (KPGEAJFPKCH && !eNDBHLPHEKC.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.CanSelect))
		{
			PCEEAHFGBEN(PAPJDGEPNMB, IHCHOJFOAAJ, GOCLAHNPCIL: false);
			if (PJAEBOOGLDP == AJHKIJPAOID.Actor)
			{
				PDOCNHDPILG.DLPJCGHFIBL(BPEABJHNNOE.NHGBACMLBKH((Singleton<HAPJHGJPHMA>.Instance.MCGOKAAOOGO((uint)IHCHOJFOAAJ) == null) ? 270422 : 270421));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(BPEABJHNNOE.NHGBACMLBKH(270423));
			}
			return;
		}
		int num = MGLGGABGKDB();
		if (eNDBHLPHEKC.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected))
		{
			DKJLEFNNDFI(PAPJDGEPNMB, IHCHOJFOAAJ);
			DMCIDOILCKE(FBMGJMFKGKI: false);
		}
		else if (num < ECAPBPIMNCP)
		{
			eNDBHLPHEKC.MLOGMAKDOEA();
			PCEEAHFGBEN(PAPJDGEPNMB, IHCHOJFOAAJ);
		}
		else if (IGAKJIIJOFI)
		{
			if (CKGBDFBHMHK.Count <= 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(BPEABJHNNOE.NHGBACMLBKH(270168), ECAPBPIMNCP));
				return;
			}
			NLHOBJAGJCA nLHOBJAGJCA = CKGBDFBHMHK.get_Item(0);
			DKJLEFNNDFI(nLHOBJAGJCA.PAPJDGEPNMB, nLHOBJAGJCA.IHCHOJFOAAJ);
			DMCIDOILCKE(FBMGJMFKGKI: false);
			eNDBHLPHEKC.MLOGMAKDOEA();
			PCEEAHFGBEN(PAPJDGEPNMB, IHCHOJFOAAJ);
		}
		else
		{
			MJPNMINBPMF(JBBHDJBDOEP, HGMKGKDOEAB);
			eNDBHLPHEKC.MLOGMAKDOEA();
			PCEEAHFGBEN(PAPJDGEPNMB, IHCHOJFOAAJ);
		}
	}

	public int GKKCICFCGLH()
	{
		HMHHIPOLJFC = MGHLDCELEHE();
		return HMHHIPOLJFC;
	}

	private void DKJLEFNNDFI(AJHKIJPAOID PAPJDGEPNMB, bool DBAFOIJIEJH = false)
	{
		if (!AAPJBGMGPCL.TryGetValue((int)PAPJDGEPNMB, out var value))
		{
			return;
		}
		IEHMJMMJJKA.Clear();
		foreach (KeyValuePair<ulong, ENDBHLPHEKC> item in value)
		{
			ENDBHLPHEKC eNDBHLPHEKC = LMCKHAJAAJJ(PAPJDGEPNMB, item.Key);
			if (eNDBHLPHEKC != null)
			{
				if (!DBAFOIJIEJH)
				{
					eNDBHLPHEKC.DKJLEFNNDFI();
				}
				if (DBAFOIJIEJH || eNDBHLPHEKC.OLHHOHBGCGP == BECIJEEFCEB.NoSelect)
				{
					eNDBHLPHEKC.IFDOLALENLD();
					eNDBHLPHEKC.OAIIEPEECLI();
					IEHMJMMJJKA.Add(item.Key);
				}
			}
		}
		for (int i = 0; i < IEHMJMMJJKA.Count; i++)
		{
			value.Remove(IEHMJMMJJKA.get_Item(i));
		}
		IEHMJMMJJKA.Clear();
		MJPNMINBPMF(PAPJDGEPNMB);
	}

	public bool GHBNNLGDGMH()
	{
		return PLMIMDKDKFH == FHLBDNCOEOB.Actor;
	}

	private void MJPNMINBPMF(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		if (JBBHDJBDOEP == PAPJDGEPNMB && HGMKGKDOEAB == IHCHOJFOAAJ)
		{
			DMCIDOILCKE();
		}
	}

	private void FDADMECJFHL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GKKCICFCGLH();
	}

	private void DKJLEFNNDFI(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		if (AAPJBGMGPCL.TryGetValue((int)PAPJDGEPNMB, out var value) && value.TryGetValue(IHCHOJFOAAJ, out var value2))
		{
			value2.DKJLEFNNDFI();
			if (value2.OLHHOHBGCGP == BECIJEEFCEB.NoSelect)
			{
				value2.OAIIEPEECLI();
				value.Remove(IHCHOJFOAAJ);
			}
			IMMODIPKLIM(PAPJDGEPNMB, IHCHOJFOAAJ);
		}
	}

	private int MGHLDCELEHE()
	{
		return KJOPPIHFMKA() | DMJFNEDOBIH();
	}

	private bool BPKCHAJGNHJ(ref ENDBHLPHEKC ENAKNAIKLCI, ref AJHKIJPAOID PAPJDGEPNMB, ref ulong IHCHOJFOAAJ)
	{
		if (KPGEAJFPKCH && PLMIMDKDKFH == FHLBDNCOEOB.Actor && PAPJDGEPNMB == AJHKIJPAOID.Grid)
		{
			HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.MCGOKAAOOGO((uint)IHCHOJFOAAJ);
			if (hIKBIPGBMCJ == null)
			{
				return false;
			}
			PAPJDGEPNMB = AJHKIJPAOID.Actor;
			IHCHOJFOAAJ = hIKBIPGBMCJ.IHCHOJFOAAJ;
			ENAKNAIKLCI = LMCKHAJAAJJ(PAPJDGEPNMB, IHCHOJFOAAJ, JCCLGCLDMAB: true);
			if (ENAKNAIKLCI == null)
			{
				return false;
			}
		}
		return true;
	}

	public void DINEALGBCBF(AJHKIJPAOID PAPJDGEPNMB, List<ulong> CJNGNFKPNBF, bool MOMFJFPJJAK = true)
	{
		if (CJNGNFKPNBF == null)
		{
			return;
		}
		if (MOMFJFPJJAK)
		{
			Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		}
		KPGEAJFPKCH = true;
		PJAEBOOGLDP = PAPJDGEPNMB;
		foreach (ulong item in CJNGNFKPNBF)
		{
			LMCKHAJAAJJ(PAPJDGEPNMB, item, JCCLGCLDMAB: true).APGFNCOCDNP();
		}
		EJKLMAFJHLG(PAPJDGEPNMB, CJNGNFKPNBF);
		GNFPALNBMMA(PAPJDGEPNMB);
	}

	private void GNFPALNBMMA(AJHKIJPAOID PAPJDGEPNMB = AJHKIJPAOID.None)
	{
		switch (PAPJDGEPNMB)
		{
		case AJHKIJPAOID.Actor:
			PLMIMDKDKFH = FHLBDNCOEOB.Actor;
			break;
		case AJHKIJPAOID.Grid:
			PLMIMDKDKFH = FHLBDNCOEOB.Grid;
			break;
		default:
			PLMIMDKDKFH = FHLBDNCOEOB.Actor | FHLBDNCOEOB.Grid;
			break;
		}
	}

	private ENDBHLPHEKC LDNNAKACOEJ(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		ENDBHLPHEKC eNDBHLPHEKC = null;
		switch (PAPJDGEPNMB)
		{
		case AJHKIJPAOID.Grid:
			eNDBHLPHEKC = Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.KIOMHMGBHLJ<KEBBBMKHDNP>();
			break;
		case AJHKIJPAOID.Actor:
			eNDBHLPHEKC = Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.KIOMHMGBHLJ<FCEGDIDIDPG>();
			break;
		}
		if (eNDBHLPHEKC == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"选择地图失败 Select Type：{PAPJDGEPNMB}");
			return null;
		}
		eNDBHLPHEKC.LPGHBBNLIFA(IHCHOJFOAAJ);
		return eNDBHLPHEKC;
	}

	public int MGLGGABGKDB()
	{
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<ulong, ENDBHLPHEKC>> item in AAPJBGMGPCL)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<ulong, ENDBHLPHEKC> item2 in item.Value)
			{
				if (item2.Value != null && item2.Value.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected))
				{
					num++;
				}
			}
		}
		return num;
	}

	private void MJPNMINBPMF(AJHKIJPAOID PAPJDGEPNMB)
	{
		if (JBBHDJBDOEP == PAPJDGEPNMB)
		{
			DMCIDOILCKE();
		}
	}

	private void HFEFAPHPDEF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!KPGEAJFPKCH && JBBHDJBDOEP == AJHKIJPAOID.Grid)
		{
			ENDBHLPHEKC eNDBHLPHEKC = LMCKHAJAAJJ(JBBHDJBDOEP, HGMKGKDOEAB);
			if (eNDBHLPHEKC != null && IHIJNGMLPPK.PGLIFEADPLM is HIKBIPGBMCJ hIKBIPGBMCJ && hIKBIPGBMCJ.OCGEABOCHDJ.BJHIGAPDGBP == eNDBHLPHEKC.GPNEDNDNELJ)
			{
				MJPNMINBPMF(JBBHDJBDOEP, HGMKGKDOEAB);
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		AAPJBGMGPCL.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnClickSelect, COBDAPPKGHM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnClickCancel, BELMFFBCGBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnOnlySelectGroundLayer, GOALODOCLFG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnSelectAllLayer, FDADMECJFHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveStart, FNHIDONLKKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveEnd, HLBKJKGGNAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveExitGrid, HFEFAPHPDEF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.InputCameraMoveStay, MJJKPBMLHLM);
	}

	public RepeatedField<ulong> BHKPECBJHEO()
	{
		RepeatedField<ulong> repeatedField = new RepeatedField<ulong>();
		foreach (KeyValuePair<int, Dictionary<ulong, ENDBHLPHEKC>> item2 in AAPJBGMGPCL)
		{
			if (item2.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<ulong, ENDBHLPHEKC> item3 in item2.Value)
			{
				if (item3.Value == null || !item3.Value.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected))
				{
					continue;
				}
				ulong item = item3.Value.GPNEDNDNELJ;
				if (item3.Value is FCEGDIDIDPG)
				{
					HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
					if (hIKBIPGBMCJ != null)
					{
						item = hIKBIPGBMCJ.OCGEABOCHDJ.BJHIGAPDGBP;
					}
				}
				repeatedField.Add(item);
			}
		}
		return repeatedField;
	}

	public void APKKFIPLIFL(PointerEventData DMLAAAJAFLL)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsDetailHide, null, null);
		if (!KBEBLHEANKM.ACKGOLJHOED(Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB, DMLAAAJAFLL.position, 1000f, HMHHIPOLJFC, out var PFMMHOHNIAA))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickCancel, null, null);
			return;
		}
		GameObject gameObject = PFMMHOHNIAA.transform.gameObject;
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnClickSelect, gameObject, PFMMHOHNIAA.point);
	}

	public void PFJHLOJMFOG(bool DBAFOIJIEJH = false)
	{
		foreach (object value in Enum.GetValues(typeof(AJHKIJPAOID)))
		{
			DKJLEFNNDFI((AJHKIJPAOID)value, DBAFOIJIEJH);
		}
		DMCIDOILCKE();
		if (KPGEAJFPKCH)
		{
			KPGEAJFPKCH = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnExitCanSelectMode, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideActorHudAllTip, Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP(), null);
			GKKCICFCGLH();
		}
		GNFPALNBMMA();
		CKGBDFBHMHK.Clear();
	}

	public int PFANGFDOICP()
	{
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<ulong, ENDBHLPHEKC>> item in AAPJBGMGPCL)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (KeyValuePair<ulong, ENDBHLPHEKC> item2 in item.Value)
			{
				if (item2.Value != null && (item2.Value.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.CanSelect) || item2.Value.OLHHOHBGCGP.HasFlag(BECIJEEFCEB.Selected)))
				{
					num++;
				}
			}
		}
		return num;
	}

	private void AEJOAKDGAAF()
	{
		if (CEJCGMAEDGF.MGGKCHOAANE<FLOJKCBJLJJ>())
		{
			if (JBBHDJBDOEP == AJHKIJPAOID.Actor)
			{
				Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnShowSelectDetail, PLMIMDKDKFH, HGMKGKDOEAB);
			}
		}
	}

	public void DKJLEFNNDFI()
	{
		MJPNMINBPMF(JBBHDJBDOEP, HGMKGKDOEAB);
	}

	public void LPALLNHNIGN(bool PPBBKMAOLAB, int KGEGBJAPOBK = 1)
	{
		IGAKJIIJOFI = PPBBKMAOLAB;
		ECAPBPIMNCP = ((!PPBBKMAOLAB) ? 1 : KGEGBJAPOBK);
		CKGBDFBHMHK.Clear();
	}

	private void HLBKJKGGNAL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCFBNFLBOPG = false;
	}

	private void DNJLHGFIIMN(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ)
	{
		if (!IGAKJIIJOFI)
		{
			return;
		}
		bool flag = true;
		foreach (NLHOBJAGJCA item in CKGBDFBHMHK)
		{
			if (item.IHCHOJFOAAJ == IHCHOJFOAAJ && item.PAPJDGEPNMB == PAPJDGEPNMB)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			CKGBDFBHMHK.Add(new NLHOBJAGJCA(PAPJDGEPNMB, IHCHOJFOAAJ));
		}
	}

	private void FNHIDONLKKF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCFBNFLBOPG = true;
	}

	private void PCEEAHFGBEN(AJHKIJPAOID PAPJDGEPNMB, ulong IHCHOJFOAAJ, bool GOCLAHNPCIL = true)
	{
		if (IHCHOJFOAAJ != 0)
		{
			JBBHDJBDOEP = PAPJDGEPNMB;
			HGMKGKDOEAB = IHCHOJFOAAJ;
			PAGKGGHEJHN = true;
			AEJOAKDGAAF();
			if (GOCLAHNPCIL)
			{
				DNJLHGFIIMN(PAPJDGEPNMB, IHCHOJFOAAJ);
			}
		}
	}

	private void EJKLMAFJHLG(AJHKIJPAOID PAPJDGEPNMB, List<ulong> CJNGNFKPNBF)
	{
		if (PAPJDGEPNMB != AJHKIJPAOID.Actor)
		{
			return;
		}
		foreach (ulong item in CJNGNFKPNBF)
		{
			_ = item;
			HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
			if (hIKBIPGBMCJ != null)
			{
				LMCKHAJAAJJ(AJHKIJPAOID.Grid, hIKBIPGBMCJ.OCGEABOCHDJ.BJHIGAPDGBP, JCCLGCLDMAB: true).APGFNCOCDNP();
			}
		}
	}

	private void BELMFFBCGBO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!IGAKJIIJOFI)
		{
			PFJHLOJMFOG();
		}
	}

	private void MJJKPBMLHLM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JBBHDJBDOEP == AJHKIJPAOID.None || !AAPJBGMGPCL.TryGetValue((int)JBBHDJBDOEP, out var _))
		{
			return;
		}
		if (LMCKHAJAAJJ(JBBHDJBDOEP, HGMKGKDOEAB).AKNNIFMCAHJ())
		{
			if (!PAGKGGHEJHN)
			{
				PAGKGGHEJHN = true;
				AEJOAKDGAAF();
			}
		}
		else if (PAGKGGHEJHN)
		{
			PAGKGGHEJHN = false;
			JPEAOPCAEDK.EBPLGDHFGAM("地格移出屏幕范围");
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnHideSelectDetail, null, null);
		}
	}
}

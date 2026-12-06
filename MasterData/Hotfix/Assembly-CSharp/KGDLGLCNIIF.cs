using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;

public class KGDLGLCNIIF : PNIJFNJEHDI
{
	private Transform FCAFAEEFEEE;

	private Transform BPFILIGKIBI;

	private Dictionary<KGMCKCGNLHH.BMBABILIBMH, Dictionary<uint, PFHGLKPKIMA>> IGNHPOIJOCM = new Dictionary<KGMCKCGNLHH.BMBABILIBMH, Dictionary<uint, PFHGLKPKIMA>>();

	private Transform AILBKOJNBOA;

	private NDGPLFNJGMJ HGDINIHKIMG;

	private bool JGCPOMLCBGJ;

	public NDGPLFNJGMJ OJIKMCPEDGH => HGDINIHKIMG;

	public void JBGJNFGOPGC()
	{
		if (AILBKOJNBOA != null)
		{
			Object.Destroy(AILBKOJNBOA.gameObject);
		}
		AILBKOJNBOA = null;
		HGDINIHKIMG?.BGEOHDGJPOC();
		HGDINIHKIMG = null;
	}

	private Dictionary<uint, PFHGLKPKIMA> KAJHFGFFJJB(KGMCKCGNLHH.BMBABILIBMH FGJJLGHOHLK)
	{
		if (!IGNHPOIJOCM.TryGetValue(FGJJLGHOHLK, out var value))
		{
			value = new Dictionary<uint, PFHGLKPKIMA>();
			IGNHPOIJOCM.set_Item(FGJJLGHOHLK, value);
		}
		return value;
	}

	private bool HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH FGJJLGHOHLK, out Dictionary<uint, PFHGLKPKIMA> GFEGADKNGDJ)
	{
		return IGNHPOIJOCM.TryGetValue(FGJJLGHOHLK, out GFEGADKNGDJ);
	}

	public void MADONAHIFDM(bool IDJOLHPECMD)
	{
		if (!HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.TakePhoto, out var GFEGADKNGDJ))
		{
			return;
		}
		foreach (KeyValuePair<uint, PFHGLKPKIMA> item in GFEGADKNGDJ)
		{
			item.Value.JNHPDEIPAOO(IDJOLHPECMD);
		}
	}

	private void HMBFHAIOEGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.NGKDJOAJPGD is GKCBAPJODHF gKCBAPJODHF))
		{
			return;
		}
		Vector3 oPADFCOKLIM = Vector3.zero;
		Vector3 nHOLIFGCJGI = Vector3.zero;
		if (gKCBAPJODHF.IIDJJJGGNBA.Count >= 3)
		{
			oPADFCOKLIM = new Vector3((float)gKCBAPJODHF.IIDJJJGGNBA[0], (float)gKCBAPJODHF.IIDJJJGGNBA[1], (float)gKCBAPJODHF.IIDJJJGGNBA[2]);
		}
		if (gKCBAPJODHF.ELOLGFLMBIA.Count >= 3)
		{
			nHOLIFGCJGI = new Vector3((float)gKCBAPJODHF.ELOLGFLMBIA[0], (float)gKCBAPJODHF.ELOLGFLMBIA[1], (float)gKCBAPJODHF.ELOLGFLMBIA[2]);
		}
		if (gKCBAPJODHF.MEOBLINMHAE == 1)
		{
			AADILEOKBAK aADILEOKBAK = OODNFEJIGCK(gKCBAPJODHF.IFBNBJDBGCH, gKCBAPJODHF.GKDNIPBPBFM, ALNHMLCPNBP: true, EDCPJBHLNDG: false, oPADFCOKLIM, nHOLIFGCJGI);
			if (aADILEOKBAK.AMGEEMKONGM == null)
			{
				return;
			}
			aADILEOKBAK.GOJPDHDJBDI(513u);
		}
		else
		{
			HGMGJHDIHAM(gKCBAPJODHF.IFBNBJDBGCH, gKCBAPJODHF.GKDNIPBPBFM, EDCPJBHLNDG: false, oPADFCOKLIM, nHOLIFGCJGI);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnCleanliness_CreateItemAfter, null, null);
	}

	public void IPINHBMLKBD(bool IDJOLHPECMD)
	{
		foreach (KeyValuePair<KGMCKCGNLHH.BMBABILIBMH, Dictionary<uint, PFHGLKPKIMA>> item in IGNHPOIJOCM)
		{
			foreach (KeyValuePair<uint, PFHGLKPKIMA> item2 in item.Value)
			{
				item2.Value.JNHPDEIPAOO(IDJOLHPECMD);
			}
		}
		AILBKOJNBOA.KJKHOEOBEPE(IDJOLHPECMD && JGCPOMLCBGJ);
	}

	public void NFFDJEPFJAO()
	{
		foreach (KeyValuePair<KGMCKCGNLHH.BMBABILIBMH, Dictionary<uint, PFHGLKPKIMA>> item in IGNHPOIJOCM)
		{
			foreach (KeyValuePair<uint, PFHGLKPKIMA> item2 in item.Value)
			{
				item2.Value.GEGMMJHKJMP();
			}
		}
		IGNHPOIJOCM.Clear();
	}

	public void EIPJDJAJLDK(HDJNJNKEFCE DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.KELAGKMBLLE && HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.TakePhoto, out var GFEGADKNGDJ) && GFEGADKNGDJ.TryGetValue(DMLAAAJAFLL.OMLLHNECHED, out var value) && value is AFNDNLGEJBF aFNDNLGEJBF)
		{
			aFNDNLGEJBF.GEGMMJHKJMP();
			GFEGADKNGDJ.Remove(DMLAAAJAFLL.OMLLHNECHED);
		}
	}

	private void FACDDABNPNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = OICHEKACGEK(DKMPBDOFJNA.NGKDJOAJPGD.ToString());
		if (num != 0)
		{
			PNJJJEAAPEH(num);
		}
	}

	public void AMMFEFKLEGD(AADILEOKBAK OGJHGIIAFKB)
	{
		if (OGJHGIIAFKB != null)
		{
			OGJHGIIAFKB.GEGMMJHKJMP();
			if (HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.Interaction, out var GFEGADKNGDJ) && GFEGADKNGDJ.TryGetValue(OGJHGIIAFKB.OMLLHNECHED, out var value) && value == OGJHGIIAFKB)
			{
				GFEGADKNGDJ.Remove(OGJHGIIAFKB.OMLLHNECHED);
			}
		}
	}

	private void PNJJJEAAPEH(uint LCOENBNFJBE)
	{
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE);
		if (dataById == null)
		{
			return;
		}
		if (dataById.MEOBLINMHAE == 4)
		{
			string[] array = dataById.GKDNIPBPBFM.Split(':');
			if (array.Length != 2)
			{
				return;
			}
			uint num = OICHEKACGEK(array[0]);
			uint num2 = OICHEKACGEK(array[1]);
			if (num != 0 && num2 != 0)
			{
				AADILEOKBAK aADILEOKBAK = OODNFEJIGCK(LCOENBNFJBE, num);
				if (!(aADILEOKBAK.AMGEEMKONGM == null))
				{
					aADILEOKBAK.GOJPDHDJBDI(num2);
				}
			}
		}
		else if (dataById.MEOBLINMHAE == 6)
		{
			if (uint.TryParse(dataById.GKDNIPBPBFM, out var result))
			{
				HGMGJHDIHAM(LCOENBNFJBE, result);
			}
		}
		else
		{
			if (dataById.MEOBLINMHAE != 7)
			{
				return;
			}
			string[] array2 = dataById.GKDNIPBPBFM.Split(':');
			if (array2.Length == 2)
			{
				uint num3 = OICHEKACGEK(array2[0]);
				uint num4 = OICHEKACGEK(array2[1]);
				if (num3 != 0 && num4 != 0)
				{
					JLDAKFKECBE(LCOENBNFJBE, num3, num4);
				}
			}
		}
	}

	public void CJOCCHEFILI(Vector3 HIBJHKBGELE, EECCAIEJDDD IPBPGCGEHKI, uint PEHAAICBIDH = 0u, bool IDJOLHPECMD = true)
	{
		if (AILBKOJNBOA == null)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.BMONKJBNEEJ("Furniture/TracePoint");
			if (gameObject != null)
			{
				AILBKOJNBOA = gameObject.transform;
			}
		}
		if (!(AILBKOJNBOA == null))
		{
			JGCPOMLCBGJ = IDJOLHPECMD;
			AILBKOJNBOA.KJKHOEOBEPE(IDJOLHPECMD);
			AILBKOJNBOA.position = HIBJHKBGELE;
			if (HGDINIHKIMG == null)
			{
				HGDINIHKIMG = new NDGPLFNJGMJ();
				HGDINIHKIMG.LPGHBBNLIFA(AILBKOJNBOA.gameObject, IPBPGCGEHKI, PEHAAICBIDH);
			}
			HGDINIHKIMG.PHGOAMJKHEP(JGCPOMLCBGJ);
		}
	}

	private uint OICHEKACGEK(string NJLELAOLJLP)
	{
		//IL_0005: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_000a: Stack underflow*/ == checked((nint)/*Error near IL_0005: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Read out of bounds.*/;
	}

	public override void DBACAELENFL()
	{
		base.DBACAELENFL();
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyChangeNodeId, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyInteractPhotoComplete, KLKGDPHEFIO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnCleanliness_ChangeNodeId, HMBFHAIOEGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, MMNKEAONNLB);
		JBGJNFGOPGC();
		IGNHPOIJOCM.Clear();
	}

	public JPDPOHDIMDK JLDAKFKECBE(uint LCOENBNFJBE, uint KOKKEMABOMA, uint CJJKMPMJOGB)
	{
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE);
		if (dataById == null)
		{
			return null;
		}
		PBGJJLLMIJO dataById2 = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(KOKKEMABOMA);
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.BMONKJBNEEJ("Furniture/" + dataById2.MKDPAOGBGHC);
		gameObject.transform.parent = BPFILIGKIBI;
		gameObject.transform.localPosition = new Vector3((float)dataById.IIDJJJGGNBA[0], (float)dataById.IIDJJJGGNBA[1], (float)dataById.IIDJJJGGNBA[2]);
		gameObject.transform.localEulerAngles = new Vector3((float)dataById.ELOLGFLMBIA[0], (float)dataById.ELOLGFLMBIA[1], (float)dataById.ELOLGFLMBIA[2]);
		JPDPOHDIMDK jPDPOHDIMDK = new JPDPOHDIMDK(LCOENBNFJBE, KOKKEMABOMA, gameObject, CJJKMPMJOGB);
		KAJHFGFFJJB(KGMCKCGNLHH.BMBABILIBMH.UnlockFurniture).set_Item(LCOENBNFJBE, (PFHGLKPKIMA)jPDPOHDIMDK);
		return jPDPOHDIMDK;
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		GameObject gameObject = new GameObject("[LobbyItemRoot]");
		FCAFAEEFEEE = gameObject.transform;
		FCAFAEEFEEE.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		GameObject gameObject2 = new GameObject("[LobbyPhotoItemRoot]");
		BPFILIGKIBI = gameObject2.transform;
		BPFILIGKIBI.SetParent(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.transform);
		OCPKOJOMJJE.IBHLNCGFODE(gameObject2, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyChangeNodeId, FACDDABNPNG);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyInteractPhotoComplete, KLKGDPHEFIO);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCleanliness_ChangeNodeId, HMBFHAIOEGN);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnCleanliness_RemoveCLEventData, MMNKEAONNLB);
	}

	private AADILEOKBAK NJOBGGPDHHB(AADILEOKBAK OGJHGIIAFKB)
	{
		if (!HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.Interaction, out var GFEGADKNGDJ))
		{
			return null;
		}
		foreach (KeyValuePair<uint, PFHGLKPKIMA> item in GFEGADKNGDJ)
		{
			if (item.Value is AADILEOKBAK aADILEOKBAK && aADILEOKBAK.HFECNFHCGGM == OGJHGIIAFKB.HFECNFHCGGM)
			{
				return aADILEOKBAK;
			}
		}
		return null;
	}

	private void KLKGDPHEFIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public void CNAPAGAHBPO()
	{
		if (!HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.Interaction, out var GFEGADKNGDJ))
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, PFHGLKPKIMA> item in GFEGADKNGDJ)
		{
			if (item.Value is AADILEOKBAK { BBGNPLHACDB: not null } aADILEOKBAK)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(aADILEOKBAK.BBGNPLHACDB);
			}
			list.Add(item.Key);
		}
		foreach (uint item2 in list)
		{
			if (GFEGADKNGDJ.TryGetValue(item2, out var value))
			{
				value.GEGMMJHKJMP();
				GFEGADKNGDJ.Remove(item2);
			}
		}
	}

	private void MMNKEAONNLB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HGDINIHKIMG?.BGEOHDGJPOC();
		HGDINIHKIMG = null;
	}

	public AADILEOKBAK OODNFEJIGCK(uint LCOENBNFJBE, uint KOKKEMABOMA, bool ALNHMLCPNBP = true, bool EDCPJBHLNDG = true, Vector3 OPADFCOKLIM = default(Vector3), Vector3 NHOLIFGCJGI = default(Vector3))
	{
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE, ignoreEmpty: true);
		if (EDCPJBHLNDG && dataById == null)
		{
			return null;
		}
		PBGJJLLMIJO dataById2 = LKPKEOCIFAI.AFHEMICCHMO.GetDataById(KOKKEMABOMA);
		string text = "";
		GameObject gameObject = null;
		bool aBGIHLELNFI = false;
		if (dataById2.MKDPAOGBGHC.Length > 0)
		{
			text = dataById2.MKDPAOGBGHC;
			gameObject = Singleton<JIHMNDGPNMF>.Instance.BMONKJBNEEJ("Furniture/" + text);
			aBGIHLELNFI = false;
		}
		else if (dataById2.LJAMFCBLDGP.Length > 0)
		{
			text = dataById2.LJAMFCBLDGP;
			gameObject = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF(text);
			aBGIHLELNFI = true;
		}
		ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!componentsInChildren[i].isPlaying)
			{
				componentsInChildren[i].Play();
			}
		}
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.parent = FCAFAEEFEEE;
		if (EDCPJBHLNDG)
		{
			gameObject.transform.localPosition = new Vector3((float)dataById.IIDJJJGGNBA[0], (float)dataById.IIDJJJGGNBA[1], (float)dataById.IIDJJJGGNBA[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)dataById.ELOLGFLMBIA[0], (float)dataById.ELOLGFLMBIA[1], (float)dataById.ELOLGFLMBIA[2]);
		}
		else
		{
			gameObject.transform.localPosition = OPADFCOKLIM;
			gameObject.transform.localEulerAngles = NHOLIFGCJGI;
		}
		AADILEOKBAK aADILEOKBAK = new AADILEOKBAK(LCOENBNFJBE, KOKKEMABOMA, gameObject, ALNHMLCPNBP, aBGIHLELNFI);
		if (EDCPJBHLNDG)
		{
			aADILEOKBAK.MMGEIPNGGIL(dataById.FDDMBOMMIPI);
		}
		AADILEOKBAK oGJHGIIAFKB = NJOBGGPDHHB(aADILEOKBAK);
		AMMFEFKLEGD(oGJHGIIAFKB);
		KAJHFGFFJJB(KGMCKCGNLHH.BMBABILIBMH.Interaction).set_Item(aADILEOKBAK.OMLLHNECHED, (PFHGLKPKIMA)aADILEOKBAK);
		return aADILEOKBAK;
	}

	public AFNDNLGEJBF HGMGJHDIHAM(uint LCOENBNFJBE, uint JPLMBIDLJPA, bool EDCPJBHLNDG = true, Vector3 OPADFCOKLIM = default(Vector3), Vector3 NHOLIFGCJGI = default(Vector3))
	{
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(LCOENBNFJBE, ignoreEmpty: true);
		if (EDCPJBHLNDG && dataById == null)
		{
			return null;
		}
		ALOHBCMAJFB dataById2 = LKPKEOCIFAI.ENIGMJBICON.GetDataById(JPLMBIDLJPA);
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.CNAFAPODFNF(dataById2.JGFKLLAKFCA);
		gameObject.transform.parent = BPFILIGKIBI;
		if (EDCPJBHLNDG)
		{
			gameObject.transform.localPosition = new Vector3((float)dataById.IIDJJJGGNBA[0], (float)dataById.IIDJJJGGNBA[1], (float)dataById.IIDJJJGGNBA[2]);
			gameObject.transform.localEulerAngles = new Vector3((float)dataById.ELOLGFLMBIA[0], (float)dataById.ELOLGFLMBIA[1], (float)dataById.ELOLGFLMBIA[2]);
		}
		else
		{
			gameObject.transform.localPosition = OPADFCOKLIM;
			gameObject.transform.localEulerAngles = NHOLIFGCJGI;
		}
		AFNDNLGEJBF aFNDNLGEJBF = new AFNDNLGEJBF(LCOENBNFJBE, JPLMBIDLJPA, gameObject);
		if (EDCPJBHLNDG)
		{
			aFNDNLGEJBF.MMGEIPNGGIL(dataById.FDDMBOMMIPI);
		}
		KAJHFGFFJJB(KGMCKCGNLHH.BMBABILIBMH.TakePhoto).set_Item(LCOENBNFJBE, (PFHGLKPKIMA)aFNDNLGEJBF);
		return aFNDNLGEJBF;
	}

	public AFNDNLGEJBF BMPKOJIDJHP(uint LCOENBNFJBE)
	{
		if (HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.TakePhoto, out var GFEGADKNGDJ) && GFEGADKNGDJ.TryGetValue(LCOENBNFJBE, out var value) && value is AFNDNLGEJBF result)
		{
			return result;
		}
		return null;
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		foreach (KeyValuePair<KGMCKCGNLHH.BMBABILIBMH, Dictionary<uint, PFHGLKPKIMA>> item in IGNHPOIJOCM)
		{
			foreach (KeyValuePair<uint, PFHGLKPKIMA> item2 in item.Value)
			{
				item2.Value.MMLAALGKDPO();
				item2.Value.Update();
			}
		}
		HGDINIHKIMG?.Update();
	}

	public AADILEOKBAK OMOJADDIPLE(uint LCOENBNFJBE)
	{
		if (HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.Interaction, out var GFEGADKNGDJ) && GFEGADKNGDJ.TryGetValue(LCOENBNFJBE, out var value) && value is AADILEOKBAK result)
		{
			return result;
		}
		return null;
	}

	public void HHJJEBHMJPA(JPDPOHDIMDK DCBMLPEDAFP)
	{
		if (DCBMLPEDAFP != null)
		{
			DCBMLPEDAFP.GEGMMJHKJMP();
			if (HCAKCPPKBIM(KGMCKCGNLHH.BMBABILIBMH.UnlockFurniture, out var GFEGADKNGDJ) && GFEGADKNGDJ.TryGetValue(DCBMLPEDAFP.OMLLHNECHED, out var value) && value == DCBMLPEDAFP)
			{
				GFEGADKNGDJ.Remove(DCBMLPEDAFP.OMLLHNECHED);
			}
		}
	}
}

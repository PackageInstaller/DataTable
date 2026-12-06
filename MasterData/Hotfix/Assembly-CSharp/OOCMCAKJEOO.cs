using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using Lobby.World.Furniture.InteractDoor;
using UnityEngine;

public class OOCMCAKJEOO
{
	public LobbyDoor NCLDIIMMEEC;

	public PJGBHLNFILI JBOMIDILOMG = PJGBHLNFILI.Close;

	public uint BADOOEGGGPL;

	[CompilerGenerated]
	private IMDMKIDNBDE MABKJLLPANK__BackingField;

	private List<CCPPHOGIHJP> EFODEPEGEGP = new List<CCPPHOGIHJP>();

	private KeyValuePair<uint, uint> DPNKMJFOGKI;

	[CompilerGenerated]
	private bool IOGKFCOFCNI__BackingField;

	public List<uint> NJFBIJCLKNB = new List<uint>();

	private DLEOGHBDLKE NLANFLIILIK;

	public IMDMKIDNBDE JBDHJHKJGDI
	{
		[CompilerGenerated]
		get
		{
			return MABKJLLPANK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MABKJLLPANK__BackingField = value;
		}
	}

	public bool EBCDNLHHEFJ
	{
		[CompilerGenerated]
		get
		{
			return IOGKFCOFCNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOGKFCOFCNI__BackingField = value;
		}
	}

	public DLEOGHBDLKE PMIMGMNDPCG => NLANFLIILIK;

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, LPLILFBFDLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, PFHDCMODIKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.OnLobbyRoomChanged, JBELLOILEPB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.PartyNodeUpdate, FACDDABNPNG);
		foreach (CCPPHOGIHJP item in EFODEPEGEGP)
		{
			item.MHEEICBDOEE();
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.LLAFGECPEEC(item);
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GBNCDMBLKMC());
	}

	public void PBGFKLPHAOP(bool JLDANEKNAAH)
	{
		if (NCLDIIMMEEC != null)
		{
			NCLDIIMMEEC.KJKHOEOBEPE(JLDANEKNAAH);
		}
	}

	private void MPCNKJNKGOL()
	{
		List<KIFAHDCJPML> list = HJFIHDFHLNM.IBFBHCPJHPP(JBDHJHKJGDI.PMCABJDFNDH);
		string[] array = JBDHJHKJGDI.KFNMDMCJOCD.Split(',');
		uint key = 0u;
		uint value = 0u;
		if (array.Length != 0)
		{
			key = uint.Parse(array[0]);
		}
		if (array.Length > 1)
		{
			value = uint.Parse(array[1]);
		}
		DPNKMJFOGKI = new KeyValuePair<uint, uint>(key, value);
		if (list.Count <= 0)
		{
			return;
		}
		EBCDNLHHEFJ = BNBIEELLEML.BAPPFLKMIFO(list.get_Item(0)).IndexOf(302u) > -1;
		foreach (KIFAHDCJPML item in list)
		{
			CCPPHOGIHJP cCPPHOGIHJP = new CCPPHOGIHJP();
			cCPPHOGIHJP.PKBKGFGNFBL(this, JBDHJHKJGDI);
			cCPPHOGIHJP.FNMCIBMKENJ(item);
			EFODEPEGEGP.Add(cCPPHOGIHJP);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.CHICLJNEOAB(cCPPHOGIHJP);
		}
	}

	private void LPLILFBFDLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint fGGOFDJBDKM = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		foreach (CCPPHOGIHJP item in EFODEPEGEGP)
		{
			item.LPLILFBFDLD(fGGOFDJBDKM);
		}
	}

	public void LKOLLIOIEBI()
	{
		foreach (CCPPHOGIHJP item in EFODEPEGEGP)
		{
			item.LKOLLIOIEBI();
		}
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.Update();
		}
	}

	public void NMGJODNHENG(uint FGGOFDJBDKM)
	{
		if (NJFBIJCLKNB.Contains(FGGOFDJBDKM))
		{
			NJFBIJCLKNB.Remove(FGGOFDJBDKM);
		}
	}

	public int LJDLJALIBHE()
	{
		return NJFBIJCLKNB.Count;
	}

	public bool BJIGBIFCMGO(uint FGGOFDJBDKM)
	{
		return NJFBIJCLKNB.Contains(FGGOFDJBDKM);
	}

	public bool AHEBHOMJNII(out IPBKBCBBFKC IFBLHGKEHJJ)
	{
		bool result = false;
		IFBLHGKEHJJ = null;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.curThemeMode == LINLGPJHBJL.Party)
		{
			List<KGMCKCGNLHH> list = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyManager.BJEIKPKFIPD();
			if (list != null && list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).PFHPKCEANMK != KGMCKCGNLHH.LJHICHKABBF.InProgress || list.get_Item(i).IHAAMANEKNM != KGMCKCGNLHH.BMBABILIBMH.OpenDoor)
					{
						continue;
					}
					string[] array = list.get_Item(i).CNLMPCFIHMD.GKDNIPBPBFM.Split(':');
					if (array.Length == 2)
					{
						uint.TryParse(array[0], out var result2);
						uint.TryParse(array[1], out var result3);
						if (result2 != 0 && result3 != 0 && result3 == MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH && result2 == BADOOEGGGPL)
						{
							IFBLHGKEHJJ = list.get_Item(i).CNLMPCFIHMD;
							result = true;
							break;
						}
					}
				}
			}
		}
		return result;
	}

	public void JBELLOILEPB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void AJKPNLGIHBK()
	{
		bool flag = AHEBHOMJNII(out var _);
		if (flag && NLANFLIILIK == null)
		{
			NLANFLIILIK = new DLEOGHBDLKE();
			NLANFLIILIK.LPGHBBNLIFA(NCLDIIMMEEC.gameObject, 0u, 0u, 516u);
		}
		if (NLANFLIILIK != null)
		{
			NLANFLIILIK.PHGOAMJKHEP(flag);
		}
	}

	public void DNJPKDKJPIE(uint FGGOFDJBDKM)
	{
		if (!NJFBIJCLKNB.Contains(FGGOFDJBDKM))
		{
			NJFBIJCLKNB.Add(FGGOFDJBDKM);
		}
	}

	public void PKBKGFGNFBL(uint BADOOEGGGPL)
	{
		this.BADOOEGGGPL = BADOOEGGGPL;
		JBDHJHKJGDI = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(BADOOEGGGPL);
		if (JBDHJHKJGDI != null)
		{
			MPCNKJNKGOL();
		}
	}

	public uint HLIBNGJOGAG(uint OHBDFBNBPPB)
	{
		if (OHBDFBNBPPB == DPNKMJFOGKI.Key && LobbyHelper.AJNNEDLFFAO(DPNKMJFOGKI.Value))
		{
			return DPNKMJFOGKI.Value;
		}
		if (OHBDFBNBPPB == DPNKMJFOGKI.Value && LobbyHelper.AJNNEDLFFAO(DPNKMJFOGKI.Key))
		{
			return DPNKMJFOGKI.Key;
		}
		return 0u;
	}

	public void FMGFJKMEOMF()
	{
		NJFBIJCLKNB.Clear();
	}

	private void FACDDABNPNG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PFHDCMODIKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint fGGOFDJBDKM = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		foreach (CCPPHOGIHJP item in EFODEPEGEGP)
		{
			item.PFHDCMODIKF(fGGOFDJBDKM);
		}
	}

	public GameObject GBNCDMBLKMC()
	{
		if (NCLDIIMMEEC != null)
		{
			return NCLDIIMMEEC.gameObject;
		}
		return null;
	}

	public bool ABENNHPNFKF(uint OHBDFBNBPPB)
	{
		if (OHBDFBNBPPB == DPNKMJFOGKI.Key)
		{
			return true;
		}
		if (OHBDFBNBPPB == DPNKMJFOGKI.Value)
		{
			return true;
		}
		return false;
	}

	public CCPPHOGIHJP GBHBDANCHAG()
	{
		foreach (CCPPHOGIHJP item in EFODEPEGEGP)
		{
			if (item.HOMNIILCPIK)
			{
				return item;
			}
		}
		return null;
	}

	public void IMKDENMJHPD(PJGBHLNFILI DCNCKLOKFJM, TweenCallback PCPCAHDNFKK = null)
	{
		JBOMIDILOMG = DCNCKLOKFJM;
		if (JBOMIDILOMG == PJGBHLNFILI.Open)
		{
			NCLDIIMMEEC.JDBONNOJLGD(PCPCAHDNFKK);
		}
		else if (JBOMIDILOMG == PJGBHLNFILI.Close)
		{
			NCLDIIMMEEC.JGKLGBBEHLE(PCPCAHDNFKK);
		}
		else
		{
			PCPCAHDNFKK?.Invoke();
		}
	}

	public void FAGHHFMMNLH(LobbyDoor BCFPOIBIDBB)
	{
		NCLDIIMMEEC = BCFPOIBIDBB;
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomRangeDynamicFurnitureLoaded, LPLILFBFDLD);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomAllDoorLoaded, PFHDCMODIKF);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.OnLobbyRoomChanged, JBELLOILEPB);
		Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.PartyNodeUpdate, FACDDABNPNG);
	}

	public CCPPHOGIHJP FFMIJBGKHMK()
	{
		if (EFODEPEGEGP.Count > 0)
		{
			return EFODEPEGEGP.get_Item(0);
		}
		return null;
	}
}

using System.Collections.Generic;
using AVG3DSystem;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;

public class IOANJPAJHJL
{
	private AVG3DEngine KABEFJGNOMD;

	private List<uint> LHKNBOJBODO = new List<uint>();

	private List<uint> JAJMEKCPNGK = new List<uint>();

	private List<uint> KNICFCJLECG = new List<uint>();

	private List<uint> OOHKMNPNHBE = new List<uint>();

	private bool FMOEFMFJOOK;

	private bool HHKFDLFDICB;

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public void GNHCIMDMLIC(bool CDAAFPJNHEM)
	{
		if (JFIJHGMFIDH.IMEHFOJFKKB != null)
		{
			JFIJHGMFIDH.IMEHFOJFKKB.GOIMPGFCHML = CDAAFPJNHEM;
		}
	}

	private void LPGMNPAAHGP(uint FGGOFDJBDKM, bool MJGPOGGHDLM)
	{
		if (LHKNBOJBODO.Count == 0 || MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr == null)
		{
			return;
		}
		foreach (uint item in LHKNBOJBODO)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
			if (kOALNCOOKKG != null && !(kOALNCOOKKG.GBNCDMBLKMC() == null))
			{
				kOALNCOOKKG.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public bool IMHILIHHPGC(uint FCPGFIFHLFO)
	{
		if (LHKNBOJBODO.Contains(FCPGFIFHLFO))
		{
			return true;
		}
		if (KNICFCJLECG.Contains(FCPGFIFHLFO))
		{
			return true;
		}
		return false;
	}

	public void ENIGIHNEHHE(uint FCPGFIFHLFO)
	{
		if (OOHKMNPNHBE.Contains(FCPGFIFHLFO))
		{
			OOHKMNPNHBE.Remove(FCPGFIFHLFO);
		}
		if (!KNICFCJLECG.Contains(FCPGFIFHLFO))
		{
			KNICFCJLECG.Add(FCPGFIFHLFO);
		}
	}

	internal void HOPNKEKIHHJ()
	{
		if (JFIJHGMFIDH.IMEHFOJFKKB != null)
		{
			JFIJHGMFIDH.IMEHFOJFKKB.GOIMPGFCHML = false;
		}
	}

	public void FPKDCDEOLJJ(uint FCPGFIFHLFO)
	{
		if (LHKNBOJBODO.Contains(FCPGFIFHLFO))
		{
			LHKNBOJBODO.Remove(FCPGFIFHLFO);
		}
		if (!JAJMEKCPNGK.Contains(FCPGFIFHLFO))
		{
			JAJMEKCPNGK.Add(FCPGFIFHLFO);
		}
		if (!FMOEFMFJOOK)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, EEFECIIHEOG);
			FMOEFMFJOOK = true;
		}
		if (!HHKFDLFDICB && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += LPGMNPAAHGP;
			HHKFDLFDICB = true;
		}
	}

	public void EBIHBIICJCF(uint FCPGFIFHLFO)
	{
		if (KNICFCJLECG.Contains(FCPGFIFHLFO))
		{
			KNICFCJLECG.Remove(FCPGFIFHLFO);
		}
		if (!OOHKMNPNHBE.Contains(FCPGFIFHLFO))
		{
			OOHKMNPNHBE.Add(FCPGFIFHLFO);
		}
	}

	private void EEFECIIHEOG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = ((uint[])DKMPBDOFJNA.NGKDJOAJPGD)[1];
		if (!JAJMEKCPNGK.Contains(num) && !LHKNBOJBODO.Contains(num))
		{
			return;
		}
		bool flag = JAJMEKCPNGK.Contains(num) && !LHKNBOJBODO.Contains(num);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(num);
			if (kOALNCOOKKG != null && !(kOALNCOOKKG.GBNCDMBLKMC() == null))
			{
				kOALNCOOKKG.GBNCDMBLKMC().KJKHOEOBEPE(flag);
				LoggerHelper.Info($"[AVG3D] Set furniture [{kOALNCOOKKG.GBNCDMBLKMC().name}] visibility to [{flag}]");
			}
		}
	}

	internal void NIJCKENBIHJ()
	{
		HEALOJCMBGH();
		PNJEEOEMAKC();
		HOPNKEKIHHJ();
	}

	private void HEALOJCMBGH()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
		{
			foreach (uint item in LHKNBOJBODO)
			{
				KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
				if (kOALNCOOKKG != null && !(kOALNCOOKKG.GBNCDMBLKMC() == null))
				{
					kOALNCOOKKG.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		LHKNBOJBODO.Clear();
		JAJMEKCPNGK.Clear();
		if (FMOEFMFJOOK)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, EEFECIIHEOG);
			FMOEFMFJOOK = false;
		}
		if (HHKFDLFDICB && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM -= LPGMNPAAHGP;
			HHKFDLFDICB = false;
		}
	}

	public IOANJPAJHJL(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
		LHKNBOJBODO.Clear();
		JAJMEKCPNGK.Clear();
		KNICFCJLECG.Clear();
		OOHKMNPNHBE.Clear();
	}

	public void PNJEEOEMAKC()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
		{
			foreach (uint item in KNICFCJLECG)
			{
				KOALNCOOKKG kOALNCOOKKG = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(item);
				if (kOALNCOOKKG != null && !(kOALNCOOKKG.GBNCDMBLKMC() == null))
				{
					kOALNCOOKKG.GBNCDMBLKMC().KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
		}
		KNICFCJLECG.Clear();
		OOHKMNPNHBE.Clear();
	}

	public void PAOMINPLODL(uint FCPGFIFHLFO)
	{
		if (JAJMEKCPNGK.Contains(FCPGFIFHLFO))
		{
			JAJMEKCPNGK.Remove(FCPGFIFHLFO);
		}
		if (!LHKNBOJBODO.Contains(FCPGFIFHLFO))
		{
			LHKNBOJBODO.Add(FCPGFIFHLFO);
		}
		if (!FMOEFMFJOOK)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(BEPKGMHGKDF.RoomDynamicFurnitureLoaded, EEFECIIHEOG);
			FMOEFMFJOOK = true;
		}
		if (!HHKFDLFDICB && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.MLFDDCJFJMM += LPGMNPAAHGP;
			HHKFDLFDICB = true;
		}
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class PILGFBADEGJ : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class OMGPCOCHMOG
	{
		public EBDBPDFAMHL gunData;

		public PILGFBADEGJ _003C_003E4__this;

		internal void ADLBHDILIAK()
		{
			Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(gunData.IDCDOBMGOKG, out var value);
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			if (value != null && value.IHGCCNLODPF != null)
			{
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
				{
					dictionary.set_Item(item.Key, (uint)item.Value.EOICOPLMKAL.BJHIGAPDGBP);
				}
			}
			dictionary.set_Item(gunData.IEFEGJGGKMH, gunData.OMPKIALFHKL);
			Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(gunData.OMPKIALFHKL, gunData.IEFEGJGGKMH);
			_003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
		}

		public OMGPCOCHMOG()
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

	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	private void DLPGDNCEDCH(EBDBPDFAMHL KHPNDKKKENF)
	{
		LoggerHelper.Info($"[LobbyTutorial] GunAction Unload: gunId={KHPNDKKKENF.OMPKIALFHKL}, roomId={KHPNDKKKENF.IDCDOBMGOKG}");
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(KHPNDKKKENF.OMPKIALFHKL)?.FJCKNDEFDKB(KGLHBNLBMMA: false);
		Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(KHPNDKKKENF.IDCDOBMGOKG, out var value);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		if (value != null && value.IHGCCNLODPF != null)
		{
			foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
			{
				if (item.Value.EOICOPLMKAL.BJHIGAPDGBP != KHPNDKKKENF.OMPKIALFHKL)
				{
					dictionary.set_Item(item.Key, (uint)item.Value.EOICOPLMKAL.BJHIGAPDGBP);
				}
			}
		}
		uint fGGOFDJBDKM = ((KHPNDKKKENF.IDCDOBMGOKG == 0) ? MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH : KHPNDKKKENF.IDCDOBMGOKG);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.CHBHBEAHJBA(fGGOFDJBDKM, dictionary);
		PEFMBBAICOH(PLDNADKNAIA: true);
	}

	private void LHMINMILPKI(EBDBPDFAMHL KHPNDKKKENF)
	{
		OMGPCOCHMOG CS_0024_003C_003E8__locals18 = new OMGPCOCHMOG();
		CS_0024_003C_003E8__locals18.gunData = KHPNDKKKENF;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		LoggerHelper.Info($"[LobbyTutorial] GunAction Load: gunId={CS_0024_003C_003E8__locals18.gunData.OMPKIALFHKL}, spotId={CS_0024_003C_003E8__locals18.gunData.IEFEGJGGKMH}, roomId={CS_0024_003C_003E8__locals18.gunData.IDCDOBMGOKG}");
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH == CS_0024_003C_003E8__locals18.gunData.IDCDOBMGOKG)
		{
			Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(CS_0024_003C_003E8__locals18.gunData.IDCDOBMGOKG, out var value);
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			if (value != null && value.IHGCCNLODPF != null)
			{
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item in value.IHGCCNLODPF)
				{
					dictionary.set_Item(item.Key, (uint)item.Value.EOICOPLMKAL.BJHIGAPDGBP);
				}
			}
			dictionary.set_Item(CS_0024_003C_003E8__locals18.gunData.IEFEGJGGKMH, CS_0024_003C_003E8__locals18.gunData.OMPKIALFHKL);
			Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(CS_0024_003C_003E8__locals18.gunData.OMPKIALFHKL, CS_0024_003C_003E8__locals18.gunData.IEFEGJGGKMH);
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(CS_0024_003C_003E8__locals18.gunData.IDCDOBMGOKG, () =>
		{
			Singleton<FHBNACNALEO>.Instance.LDJPCIHIOFH.TryGetValue(CS_0024_003C_003E8__locals18.gunData.IDCDOBMGOKG, out var value2);
			Dictionary<uint, uint> dictionary2 = new Dictionary<uint, uint>();
			if (value2 != null && value2.IHGCCNLODPF != null)
			{
				foreach (KeyValuePair<uint, BIEKJCNGBCH> item2 in value2.IHGCCNLODPF)
				{
					dictionary2.set_Item(item2.Key, (uint)item2.Value.EOICOPLMKAL.BJHIGAPDGBP);
				}
			}
			dictionary2.set_Item(CS_0024_003C_003E8__locals18.gunData.IEFEGJGGKMH, CS_0024_003C_003E8__locals18.gunData.OMPKIALFHKL);
			Singleton<FHBNACNALEO>.Instance.CCKONLKPDJB(CS_0024_003C_003E8__locals18.gunData.OMPKIALFHKL, CS_0024_003C_003E8__locals18.gunData.IEFEGJGGKMH);
			CS_0024_003C_003E8__locals18._003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
		});
	}

	public override void OFCHJEBIIKP()
	{
	}

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void MHEEICBDOEE()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		EBDBPDFAMHL dataById = LKPKEOCIFAI.ALHIEFBIMDC.GetDataById(JPOCADNPBHI.AEFGIBDDDPM[0]);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] GunAction: 找不到 GunData id={JPOCADNPBHI.AEFGIBDDDPM[0]}");
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
		else if (dataById.KFGDGKBFAAB)
		{
			LHMINMILPKI(dataById);
		}
		else
		{
			DLPGDNCEDCH(dataById);
		}
	}
}

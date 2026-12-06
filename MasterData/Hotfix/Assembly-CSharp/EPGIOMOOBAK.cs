using System;

public class EPGIOMOOBAK<TEnum, TSubPanelData> : KKJBIFHOBME where TEnum : Enum
{
	private readonly global::KHAAHMLILNE<global::ILIPKMFINDP<TEnum>, TEnum> MJPGHMECBDF = new global::KHAAHMLILNE<global::ILIPKMFINDP<TEnum>, TEnum>();

	private readonly global::FDLHGNGBFGG<global::ONKMKGKDLOA<TSubPanelData>, TEnum, TSubPanelData> EMFOPHCGEEF = new global::FDLHGNGBFGG<global::ONKMKGKDLOA<TSubPanelData>, TEnum, TSubPanelData>();

	private Action<TEnum, TEnum> AKBEBEABMBD;

	public global::FDLHGNGBFGG<global::ONKMKGKDLOA<TSubPanelData>, TEnum, TSubPanelData> CNMPMJAMKAG => EMFOPHCGEEF;

	public void PPLJNFLDJLE()
	{
		EMFOPHCGEEF.MBIMCDNKBDI?.OOBMAFNFHCM();
	}

	public void DKBKLDLGDNG(bool EIJJJNEBLLN = true)
	{
		MJPGHMECBDF.DKBKLDLGDNG(EIJJJNEBLLN);
	}

	public void MLOGMAKDOEA(TEnum OLPJCDCCCHI)
	{
		MJPGHMECBDF.MLOGMAKDOEA(OLPJCDCCCHI);
	}

	public void GCOIBHGFMOC()
	{
		MJPGHMECBDF.GCOIBHGFMOC();
		EMFOPHCGEEF.GCOIBHGFMOC();
	}

	public global::ILIPKMFINDP<TEnum> CLFKLDPMKCE(TEnum OLPJCDCCCHI)
	{
		return MJPGHMECBDF.CLFKLDPMKCE(OLPJCDCCCHI);
	}

	public void DPBOFHKMDAJ()
	{
		MJPGHMECBDF.CPJBEGADIPP();
	}

	public void LPGHBBNLIFA(Func<TEnum, global::ILIPKMFINDP<TEnum>> EIFMICOMBPC, Func<TEnum, global::ONKMKGKDLOA<TSubPanelData>> HLMOECMBABF, Func<TEnum, TSubPanelData> KFAMNKDODCM, Action<TEnum, TEnum> LFOLDJOADHH)
	{
		Array values = Enum.GetValues(typeof(TEnum));
		for (int i = 0; i < values.Length; i++)
		{
			TEnum val = (TEnum)values.GetValue(i);
			global::ILIPKMFINDP<TEnum> iLIPKMFINDP = EIFMICOMBPC?.Invoke(val);
			if (iLIPKMFINDP != null)
			{
				MJPGHMECBDF.EFODBKIKGHK(iLIPKMFINDP, val);
			}
		}
		AKBEBEABMBD = LFOLDJOADHH;
		MJPGHMECBDF.LFGFNNMLBCC(LPNLGJLDGFE);
		EMFOPHCGEEF.LPJIKLHNGFA(HLMOECMBABF, KFAMNKDODCM);
	}

	public void BABDJPIMKML(bool EIJJJNEBLLN = true)
	{
		MJPGHMECBDF.BABDJPIMKML(EIJJJNEBLLN);
	}

	private void LPNLGJLDGFE(TEnum NLAPLMOGJLC, TEnum MBJFDNPFFDM)
	{
		EMFOPHCGEEF.CNDBBOIPNFJ(NLAPLMOGJLC, MBJFDNPFFDM);
		AKBEBEABMBD?.Invoke(NLAPLMOGJLC, MBJFDNPFFDM);
	}

	public T NAFEKOCCLMC<T>(TEnum PAPJDGEPNMB) where T : global::ONKMKGKDLOA<TSubPanelData>
	{
		return EMFOPHCGEEF.GMBACJEEACH<T>(PAPJDGEPNMB);
	}
}

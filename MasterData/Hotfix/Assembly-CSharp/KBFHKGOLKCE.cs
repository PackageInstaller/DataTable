using CommonFrameWork;

public static class KBFHKGOLKCE
{
	public static void POBGIKNJNHE(HJGCGGAPJOO.HBNOENCJMJO BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(11214).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
				BLBAOLKJKLI.CDOGHABEADK = false;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponSkinViewPanel, BLBAOLKJKLI);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(11214).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
				BLBAOLKJKLI.CDOGHABEADK = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponSkinViewPanel, BLBAOLKJKLI);
			}
		}
	}

	public static void INDPGLNEDLG(KNEJPAAENOH.IHAHABMKGHE BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(41010).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandBookWeaponSkinViewPanel, BLBAOLKJKLI);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(41010).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHandBookWeaponSkinViewPanel, BLBAOLKJKLI);
			}
		}
	}

	public static void BMIIKJPJNBL()
	{
		if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
		{
			Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(11111).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowDetailPanel, new MAJOAGHHCEK.MEGNPFKBCJE
			{
				CDOGHABEADK = false
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(11111).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWeaponShowDetailPanel, new MAJOAGHHCEK.MEGNPFKBCJE
			{
				CDOGHABEADK = true
			});
		}
	}

	public static void BAOOBAKNEIN(KCDMAMEOMKH.NBLICLCCCJK BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI != null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(609).NPFPMHCCFCH = OPAIOHOAACK.Barrack;
				BLBAOLKJKLI.EKHKGNPAPCN = false;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPanelV4, BLBAOLKJKLI);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.PINECCAMBFG(609).NPFPMHCCFCH = OPAIOHOAACK.LobbyWeaponDetail;
				BLBAOLKJKLI.EKHKGNPAPCN = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponPanelV4, BLBAOLKJKLI);
			}
		}
	}
}

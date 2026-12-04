namespace IQIGame.Onigao.GamePlay;

public static class APIUIFormation
{
	public const int NoticeCid_FunctionLock = 20110;

	public const int NoticeCid_CantEquip = 20111;

	public const int NoticeCid_NameEmpty = 20155;

	public const int NoticeCid_Unavailable = 20190;

	public const int NoticeCid_NameTooLong = 20154;

	public const int NoticeCid_QuickPickSelectionLimitReached = 20153;

	public static string GetFormIdText(int formId)
	{
		return formId.ToString("D2");
	}

	public static string GetFormNameText(string name, int formId)
	{
		if (string.IsNullOrEmpty(name))
		{
			return string.Format(UIAPI.GetText(1000076), formId);
		}
		return name;
	}

	public static string GetFormOrderText(int formId)
	{
		return $"{formId}";
	}

	public static string GetStrFormUsedState(bool isDefault)
	{
		if (!isDefault)
		{
			return UIAPI.GetText(1000078);
		}
		return UIAPI.GetText(1000077);
	}

	public static string GetFormPopBtnText(int btnState)
	{
		return btnState switch
		{
			1 => UIAPI.GetText(1000079), 
			2 => UIAPI.GetText(1000080), 
			_ => UIAPI.GetText(1000081), 
		};
	}

	public static string GetHeroLvText(int lv)
	{
		if (lv >= 100)
		{
			return lv.ToString();
		}
		return lv.ToString("D2");
	}

	public static string GetHeroFightPowerText(int fightPower)
	{
		return fightPower.ToString();
	}

	public static string GetNameLenOutOfLimitError()
	{
		return UIAPI.GetText(1000082);
	}
}

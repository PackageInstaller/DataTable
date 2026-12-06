using System.Runtime.CompilerServices;

public struct GGDHJOHFDPA
{
	public enum BJKMMHFNKIB
	{
		None,
		Ability,
		Buff,
		LeaveSuppress,
		ChipGlobalAbility
	}

	[CompilerGenerated]
	private BJKMMHFNKIB LLILPHKJAIG__BackingField;

	private uint AFHAENABCLN = 0u;

	public BJKMMHFNKIB CJKLCFFNLKE
	{
		[CompilerGenerated]
		get
		{
			return LLILPHKJAIG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLILPHKJAIG__BackingField = value;
		}
	}

	public uint PIEMDGAANNC
	{
		get
		{
			if (CJKLCFFNLKE != BJKMMHFNKIB.Ability)
			{
				return 0u;
			}
			return AFHAENABCLN;
		}
		set
		{
			CJKLCFFNLKE = BJKMMHFNKIB.Ability;
			AFHAENABCLN = value;
		}
	}

	public uint OKFEAGABAAN
	{
		get
		{
			if (CJKLCFFNLKE != BJKMMHFNKIB.ChipGlobalAbility)
			{
				return 0u;
			}
			return AFHAENABCLN;
		}
		set
		{
			CJKLCFFNLKE = BJKMMHFNKIB.ChipGlobalAbility;
			AFHAENABCLN = value;
		}
	}

	public uint GGFDMPGBHHE
	{
		get
		{
			if (CJKLCFFNLKE != BJKMMHFNKIB.Buff)
			{
				return 0u;
			}
			return AFHAENABCLN;
		}
		set
		{
			CJKLCFFNLKE = BJKMMHFNKIB.Buff;
			AFHAENABCLN = value;
		}
	}

	public uint ILPBKBJOJJO => AFHAENABCLN;

	public static GGDHJOHFDPA LLECENAFMBE(uint FIJKBPEJJIO)
	{
		GGDHJOHFDPA result = new GGDHJOHFDPA(BJKMMHFNKIB.Ability);
		result.AFHAENABCLN = FIJKBPEJJIO;
		return result;
	}

	public static GGDHJOHFDPA JECALPKCGAH(int KHGACEFCKDF)
	{
		GGDHJOHFDPA result = new GGDHJOHFDPA(BJKMMHFNKIB.Buff);
		result.AFHAENABCLN = (uint)KHGACEFCKDF;
		return result;
	}

	public GGDHJOHFDPA(BJKMMHFNKIB IBJNPBOEFDD)
	{
		CJKLCFFNLKE = IBJNPBOEFDD;
	}

	public override string ToString()
	{
		return $"效果来源: {CJKLCFFNLKE}, 表ID：{AFHAENABCLN}";
	}
}

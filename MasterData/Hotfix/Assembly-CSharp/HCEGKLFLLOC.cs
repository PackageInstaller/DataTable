using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;

public class HCEGKLFLLOC
{
	public IJEDOJPGJBD OCHPJOOGPJG;

	public Character KNKKOKLLMCC;

	private GameObject EDGKMACDEKI;

	private EffectFx OBKPGHELJPI;

	public virtual void BABKHNIDEKA()
	{
	}

	public virtual void FAGHHFMMNLH(IJEDOJPGJBD OCHPJOOGPJG)
	{
		this.OCHPJOOGPJG = OCHPJOOGPJG;
		KNKKOKLLMCC = OCHPJOOGPJG.KNKKOKLLMCC;
	}

	public virtual void CGECMKLPJAO()
	{
	}

	public virtual void LKOLLIOIEBI()
	{
		if (EDGKMACDEKI != null)
		{
			EDGKMACDEKI.transform.position = KNKKOKLLMCC.transform.position;
		}
	}

	public virtual void FBAOCFNNCNI()
	{
		if (OBKPGHELJPI != null)
		{
			OBKPGHELJPI.NALMLFBHNBK();
			OBKPGHELJPI = null;
		}
		if (EDGKMACDEKI != null)
		{
			Singleton<DPONOAHHMCK>.Instance.ABMBEAOGANE(EDGKMACDEKI);
			EDGKMACDEKI = null;
		}
	}

	public HCEGKLFLLOC()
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

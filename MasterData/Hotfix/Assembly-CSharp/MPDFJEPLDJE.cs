using System.Collections.Generic;
using UnityEngine;

public abstract class MPDFJEPLDJE
{
	protected IHGEFNCIGEL FKBBOPHFHMA;

	protected Dictionary<HJJOANIALHO, IHGEFNCIGEL> PGBOJOIBNEE = new Dictionary<HJJOANIALHO, IHGEFNCIGEL>();

	protected CJOBBAGLOFM FFFGAJGEOLP;

	public IHGEFNCIGEL GPNEDNDNELJ => FKBBOPHFHMA;

	public abstract void LEMDDNIPBDM(GameObject HLENOEFFOKD);

	public abstract void FBNNFCCJGBN(GameObject HLENOEFFOKD);

	public virtual void FBMACBBBMKD()
	{
	}

	public void BBLHEAJPHKC(HJJOANIALHO OFMMBJAKPIN, IHGEFNCIGEL IHCHOJFOAAJ)
	{
		if (OFMMBJAKPIN == HJJOANIALHO.NullTransition)
		{
			Debug.LogError("不允许NullTransition");
		}
		else if (IHCHOJFOAAJ == IHGEFNCIGEL.NullStateID)
		{
			Debug.LogError("不允许NullStateID");
		}
		else if (PGBOJOIBNEE.ContainsKey(OFMMBJAKPIN))
		{
			Debug.LogError(string.Concat("添加转换条件的时候，", OFMMBJAKPIN, "已经存在于map中"));
		}
		else
		{
			PGBOJOIBNEE.Add(OFMMBJAKPIN, IHCHOJFOAAJ);
		}
	}

	public void PCONFOLJCNK(HJJOANIALHO OFMMBJAKPIN)
	{
		if (OFMMBJAKPIN == HJJOANIALHO.NullTransition)
		{
			Debug.LogError("不允许NullTransition");
		}
		else if (PGBOJOIBNEE.ContainsKey(OFMMBJAKPIN))
		{
			Debug.LogError(string.Concat("添加转换条件的时候，", OFMMBJAKPIN, "已经存在于map中"));
		}
		else
		{
			PGBOJOIBNEE.Remove(OFMMBJAKPIN);
		}
	}

	public virtual void LJLLMKMIHID()
	{
	}

	public IHGEFNCIGEL HBNBALNFHKF(HJJOANIALHO OFMMBJAKPIN)
	{
		if (PGBOJOIBNEE.ContainsKey(OFMMBJAKPIN))
		{
			return PGBOJOIBNEE.get_Item(OFMMBJAKPIN);
		}
		return IHGEFNCIGEL.NullStateID;
	}

	public MPDFJEPLDJE(CJOBBAGLOFM FFFGAJGEOLP)
	{
		this.FFFGAJGEOLP = FFFGAJGEOLP;
	}
}

using System.Collections.Generic;

public sealed class CKJAJCFLFLE
{
	private readonly Dictionary<GNAMGJEJLCM, GEGICPNHHCL> CALGLMJKFMC = new Dictionary<GNAMGJEJLCM, GEGICPNHHCL>();

	public void PIBEJPHFOJI()
	{
		CALGLMJKFMC.Clear();
	}

	public bool NLGLILFJKCM(GEGICPNHHCL JBNDOIKCMOO)
	{
		if (JBNDOIKCMOO == GEGICPNHHCL.None)
		{
			return false;
		}
		foreach (GEGICPNHHCL value in CALGLMJKFMC.Values)
		{
			if ((value & JBNDOIKCMOO) != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void DDFFPKBKAHM(GNAMGJEJLCM LIGNEHLDCCF)
	{
		CALGLMJKFMC.Remove(LIGNEHLDCCF);
	}

	public bool PKHLIKAKGGE()
	{
		return CALGLMJKFMC.Count > 0;
	}

	public void HHMAJHLPDKB(GNAMGJEJLCM LIGNEHLDCCF, GEGICPNHHCL JBNDOIKCMOO)
	{
		CALGLMJKFMC.set_Item(LIGNEHLDCCF, JBNDOIKCMOO);
	}

	public bool IJPBNGKKNBN(GNAMGJEJLCM LIGNEHLDCCF)
	{
		return CALGLMJKFMC.ContainsKey(LIGNEHLDCCF);
	}
}

using System.Collections.Generic;

namespace DarkSpace;

public class DzDecoFxController : GF2MonoBaseComp
{
	public List<DecoPerformFxParam> playList;

	private Dictionary<uint, List<DecoPerformFxParam>> PGAMDIIEMDJ;

	public DzDecoFxController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public List<DecoPerformFxParam> GEOGJELDIDC(uint DCNCKLOKFJM)
	{
		List<DecoPerformFxParam> list = null;
		if (PGAMDIIEMDJ == null && playList != null && playList.Count > 0)
		{
			PGAMDIIEMDJ = new Dictionary<uint, List<DecoPerformFxParam>>();
			foreach (DecoPerformFxParam play in playList)
			{
				if (play.KOOAJMMPKND())
				{
					list = null;
					uint state = (uint)play.state;
					if (!PGAMDIIEMDJ.TryGetValue(state, out list))
					{
						list = new List<DecoPerformFxParam>();
						PGAMDIIEMDJ.Add(state, list);
					}
					list.Add(play);
				}
			}
		}
		list = null;
		PGAMDIIEMDJ?.TryGetValue(DCNCKLOKFJM, out list);
		return list;
	}
}

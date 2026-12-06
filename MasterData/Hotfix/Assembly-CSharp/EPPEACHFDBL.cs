using System;
using System.Collections.Generic;

internal sealed class EPPEACHFDBL
{
	private readonly MNIPMAJMEDJ HDIKOLFDLGJ;

	public int LEMMOOEPCDK(uint KOKKEMABOMA)
	{
		List<AIKPJLGPDMI> list = HDIKOLFDLGJ?.NIPCPBBNHPI()?.EDCLJKGNOLE;
		if (KOKKEMABOMA == 0 || list == null)
		{
			return 0;
		}
		long num = 0L;
		for (int i = 0; i < list.Count; i++)
		{
			HIHIFAFGBPG hLBEMDFFEFE = list.get_Item(i).HLBEMDFFEFE;
			if (hLBEMDFFEFE.KOKKEMABOMA == KOKKEMABOMA && hLBEMDFFEFE.INBEPFFJIJG > 0)
			{
				num += hLBEMDFFEFE.INBEPFFJIJG;
			}
		}
		return (int)Math.Min(2147483647L, num);
	}

	public bool ANPFGCCGNKI(int JHEDMNCMIJJ, HIHIFAFGBPG HCHHAPOMAHK, out string ACDPFEEBAEG)
	{
		ACDPFEEBAEG = string.Empty;
		if (HDIKOLFDLGJ.PBIGBOGKJDO(JHEDMNCMIJJ, HCHHAPOMAHK))
		{
			return true;
		}
		ACDPFEEBAEG = "快捷栏槽位无效或道具不可绑定";
		return false;
	}

	public bool MJGCAKHHDCF(uint KOKKEMABOMA)
	{
		if (KOKKEMABOMA == 0 || HDIKOLFDLGJ == null)
		{
			return false;
		}
		for (int i = 0; i < HDIKOLFDLGJ.LCCIKPOOPAF(); i++)
		{
			if (HDIKOLFDLGJ.BKOBNJGOFMI(i).KOKKEMABOMA == KOKKEMABOMA)
			{
				return true;
			}
		}
		return false;
	}

	public EPPEACHFDBL(MNIPMAJMEDJ OOBAGENFGBB)
	{
		HDIKOLFDLGJ = OOBAGENFGBB;
	}

	internal static bool IMDDHELFELO(uint KOKKEMABOMA, IReadOnlyList<AIKPJLGPDMI> NFKHNKCGMMP, out HIHIFAFGBPG OIAPNLFMIFI)
	{
		OIAPNLFMIFI = default;
		if (KOKKEMABOMA == 0 || NFKHNKCGMMP == null)
		{
			return false;
		}
		for (int i = 0; i < NFKHNKCGMMP.Count; i++)
		{
			HIHIFAFGBPG hLBEMDFFEFE = NFKHNKCGMMP.get_Item(i).HLBEMDFFEFE;
			if (hLBEMDFFEFE.AFFJPPPMDLD && hLBEMDFFEFE.FJLPDJOIEAI > 0 && hLBEMDFFEFE.KOKKEMABOMA == KOKKEMABOMA)
			{
				OIAPNLFMIFI = hLBEMDFFEFE;
				return true;
			}
		}
		return false;
	}
}

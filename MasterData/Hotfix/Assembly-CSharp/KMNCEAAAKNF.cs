using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class KMNCEAAAKNF : KNENPGBDCJE
{
	public override void MGNDPPLEBDM(ACKOOLJKGCD ILCDDLDDHCM, object AAIHONDHEGA)
	{
		if (Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE != PCEKHDLEJFP.Preparing)
		{
			return;
		}
		if (ILCDDLDDHCM == ACKOOLJKGCD.OnDragEntityBegin)
		{
			LoggerHelper.Info("拖拽开始" + ((MIDCHPOCOAJ)AGFOOEIJDHF).IMMJDDPMPDO);
		}
		if (ILCDDLDDHCM == ACKOOLJKGCD.OnDragEntity)
		{
			Ray ray = Camera.main.ScreenPointToRay(GFInput.mousePosition);
			if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out var enter))
			{
				Vector3 point = ray.GetPoint(enter);
				List<AKJAHNFLLBL> list = Singleton<CCIBFPNNJGO>.Instance.LOPBDEJEINL();
				AKJAHNFLLBL aKJAHNFLLBL = list.get_Item(0);
				AKJAHNFLLBL aKJAHNFLLBL2 = list.get_Item(list.Count - 1);
				point.x = Mathf.Max(point.x, aKJAHNFLLBL.IIHMKDNGOAA.position.x - 0.51960003f);
				point.x = Mathf.Min(point.x, aKJAHNFLLBL2.IIHMKDNGOAA.position.x + 0.51960003f);
				point.z = Mathf.Max(point.z, aKJAHNFLLBL2.IIHMKDNGOAA.position.z - 0.6f);
				point.z = Mathf.Min(point.z, aKJAHNFLLBL.IIHMKDNGOAA.position.z + 0.6f);
				((MIDCHPOCOAJ)AGFOOEIJDHF).IKFEKJOELCN(point);
			}
		}
		if (ILCDDLDDHCM != ACKOOLJKGCD.OnDragEntityEnd)
		{
			return;
		}
		Ray ray2 = Camera.main.ScreenPointToRay(GFInput.mousePosition);
		Plane plane = new Plane(Vector3.up, Vector3.zero);
		AKJAHNFLLBL aKJAHNFLLBL3 = null;
		float num = float.MaxValue;
		if (plane.Raycast(ray2, out var enter2))
		{
			Vector3 point2 = ray2.GetPoint(enter2);
			foreach (AKJAHNFLLBL item in Singleton<CCIBFPNNJGO>.Instance.LOPBDEJEINL())
			{
				if (aKJAHNFLLBL3 == null || num > (item.IIHMKDNGOAA.transform.position - point2).sqrMagnitude)
				{
					aKJAHNFLLBL3 = item;
					num = (item.IIHMKDNGOAA.transform.position - point2).sqrMagnitude;
				}
			}
		}
		if (aKJAHNFLLBL3 != null && aKJAHNFLLBL3.OHOBGIGFMNL.GAIPDBJLKGI == 1)
		{
			if (aKJAHNFLLBL3.NMHPJGKAJGK == null)
			{
				KFNJFGGPNCE.IKFEKJOELCN(aKJAHNFLLBL3.JJHIEGJDPCP);
			}
			else if (aKJAHNFLLBL3.NMHPJGKAJGK != KFNJFGGPNCE)
			{
				AKJAHNFLLBL gKHFIMHFEOP = KFNJFGGPNCE.GKHFIMHFEOP;
				KFNJFGGPNCE.GKHFIMHFEOP = null;
				gKHFIMHFEOP.NMHPJGKAJGK = null;
				aKJAHNFLLBL3.NMHPJGKAJGK.IKFEKJOELCN(gKHFIMHFEOP.JJHIEGJDPCP);
				KFNJFGGPNCE.IKFEKJOELCN(aKJAHNFLLBL3.JJHIEGJDPCP);
			}
			else
			{
				KFNJFGGPNCE?.IKFEKJOELCN(KFNJFGGPNCE.KPPMGLIFBPL);
			}
		}
		else
		{
			KFNJFGGPNCE?.IKFEKJOELCN(KFNJFGGPNCE.KPPMGLIFBPL);
		}
		LoggerHelper.Info(((MIDCHPOCOAJ)AGFOOEIJDHF).IMMJDDPMPDO + "拖拽结束" + ((MIDCHPOCOAJ)AGFOOEIJDHF).KPPMGLIFBPL);
	}

	public override void PPDFDNHBAIB()
	{
	}

	public override void FAGHHFMMNLH()
	{
	}
}

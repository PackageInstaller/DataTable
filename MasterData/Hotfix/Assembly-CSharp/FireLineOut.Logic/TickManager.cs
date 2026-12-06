using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace FireLineOut.Logic;

public class TickManager : MonoBehaviour
{
	private class LBCFMICPNAB
	{
		public JGJBDCBPIIK COIJHBCEAHC;

		public bool IHPECKBPHOJ;

		public LBCFMICPNAB()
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

	public const float FrameDeltaTime = 0.022f;

	private static TickManager HIBKCGELMJI;

	private List<LBCFMICPNAB> OKHFJJOONLD = new List<LBCFMICPNAB>();

	private bool NFNIPMDGOJK;

	private float JJGEMMOLKJB;

	public static TickManager IMEHFOJFKKB => HIBKCGELMJI;

	public void DKPIJOFJJNI(JGJBDCBPIIK MPDPCLPCCKI, bool ICICHNFCOBD = false)
	{
		LBCFMICPNAB lBCFMICPNAB = new LBCFMICPNAB();
		lBCFMICPNAB.COIJHBCEAHC = MPDPCLPCCKI;
		lBCFMICPNAB.IHPECKBPHOJ = ICICHNFCOBD;
		OKHFJJOONLD.Add(lBCFMICPNAB);
	}

	public static void LPGHBBNLIFA()
	{
		if (!(HIBKCGELMJI != null))
		{
			HIBKCGELMJI = new GameObject("TickGo").AddComponent<TickManager>();
		}
	}

	public void BGGDJCCDEON()
	{
		OKHFJJOONLD.Clear();
		NFNIPMDGOJK = false;
	}

	public void BJNEOJNPEPI(JGJBDCBPIIK MPDPCLPCCKI)
	{
		for (int i = 0; i < OKHFJJOONLD.Count; i++)
		{
			if (OKHFJJOONLD.get_Item(i).COIJHBCEAHC == MPDPCLPCCKI)
			{
				OKHFJJOONLD.RemoveAt(i);
				break;
			}
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		JJGEMMOLKJB += deltaTime;
		if (JJGEMMOLKJB >= 0.022f)
		{
			for (int i = 0; i < OKHFJJOONLD.Count; i++)
			{
				if (!NFNIPMDGOJK || OKHFJJOONLD.get_Item(i).IHPECKBPHOJ)
				{
					OKHFJJOONLD.get_Item(i).COIJHBCEAHC.OKLKJLAPMGP(JJGEMMOLKJB, unscaledDeltaTime);
				}
			}
			JJGEMMOLKJB = 0f;
		}
		Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC()?.KHEFJPEIGFA(deltaTime, unscaledDeltaTime);
	}

	public void GGEDAFGGFOG(bool HMGDPNIFNOI)
	{
		NFNIPMDGOJK = HMGDPNIFNOI;
	}
}

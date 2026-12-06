using System;
using UnityEngine;
using UnityEngine.Profiling;

public class HEJFLPNOBAM(MCKDKOLAOEB NAKDHOEPBKA) : MCKDKOLAOEB.ANINKHPPHEN(NAKDHOEPBKA)
{
	private long DDIBKJNDFOG = 10000L;

	private long OBHOGDAIDDF;

	private long KOAPIELIPOI = 10000L;

	private long BMCPECEBNCG;

	private long JEJGNFIJJFN = 10000L;

	private long BIHCGJEFIMO;

	private long NPGJBEJADME = 10000L;

	private long ODPFLEOPDNE;

	private long EKKFJJANLAL = 10000L;

	private long PLDNFBIFHFH;

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Invalid branch target*/;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("Memory") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Height(275f));
		long num = Profiler.GetTotalReservedMemoryLong() / 1000000;
		if (num > OBHOGDAIDDF)
		{
			OBHOGDAIDDF = num;
		}
		if (num < DDIBKJNDFOG)
		{
			DDIBKJNDFOG = num;
		}
		GUILayout.Label(string.Format("{0}: {1}MB        [{2}: {3}  {4}: {5}]", IBBCCIFKNNG("Total Memory"), num, IBBCCIFKNNG("Min"), DDIBKJNDFOG, IBBCCIFKNNG("Max"), OBHOGDAIDDF));
		num = Profiler.GetTotalAllocatedMemoryLong() / 1000000;
		if (num > BMCPECEBNCG)
		{
			BMCPECEBNCG = num;
		}
		if (num < KOAPIELIPOI)
		{
			KOAPIELIPOI = num;
		}
		GUILayout.Label(string.Format("{0}: {1}MB        [{2}: {3}  {4}: {5}]", IBBCCIFKNNG("Used Memory"), num, IBBCCIFKNNG("Min"), KOAPIELIPOI, IBBCCIFKNNG("Max"), BMCPECEBNCG));
		num = Profiler.GetTotalUnusedReservedMemoryLong() / 1000000;
		if (num > BIHCGJEFIMO)
		{
			BIHCGJEFIMO = num;
		}
		if (num < JEJGNFIJJFN)
		{
			JEJGNFIJJFN = num;
		}
		GUILayout.Label(string.Format("{0}: {1}MB        [{2}: {3}  {4}: {5}]", IBBCCIFKNNG("Free Memory"), num, IBBCCIFKNNG("Min"), JEJGNFIJJFN, IBBCCIFKNNG("Max"), BIHCGJEFIMO));
		num = Profiler.GetMonoHeapSizeLong() / 1000000;
		if (num > ODPFLEOPDNE)
		{
			ODPFLEOPDNE = num;
		}
		if (num < NPGJBEJADME)
		{
			NPGJBEJADME = num;
		}
		GUILayout.Label(string.Format("{0}: {1}MB        [{2}: {3}  {4}: {5}]", IBBCCIFKNNG("Total Mono Memory"), num, IBBCCIFKNNG("Min"), NPGJBEJADME, IBBCCIFKNNG("Max"), ODPFLEOPDNE));
		num = Profiler.GetMonoUsedSizeLong() / 1000000;
		if (num > PLDNFBIFHFH)
		{
			PLDNFBIFHFH = num;
		}
		if (num < EKKFJJANLAL)
		{
			EKKFJJANLAL = num;
		}
		GUILayout.Label(string.Format("{0}: {1}MB        [{2}: {3}  {4}: {5}]", IBBCCIFKNNG("Used Mono Memory"), num, IBBCCIFKNNG("Min"), EKKFJJANLAL, IBBCCIFKNNG("Max"), PLDNFBIFHFH));
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(IBBCCIFKNNG("Unload unused resources"), GUILayout.Height(20f)))
		{
			Resources.UnloadUnusedAssets();
		}
		if (GUILayout.Button(IBBCCIFKNNG("Garbage Collection"), GUILayout.Height(20f)))
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
		GUILayout.EndHorizontal();
	}
}

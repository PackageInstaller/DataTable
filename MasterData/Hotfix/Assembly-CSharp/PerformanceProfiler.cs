using System.Collections.Generic;
using Google.Protobuf.Collections;
using Unity.Profiling;
using UnityEngine;

public class PerformanceProfiler : MonoBehaviour
{
	private List<int> LJLFDCKFDKK = new List<int>();

	private RepeatedField<int> OGNANMJFNJM = new RepeatedField<int>();

	private RepeatedField<GameObject> ANOAFPHKNNK = new RepeatedField<GameObject>();

	private void Update()
	{
		PAFAHJNBJCM();
		GPMILEEPGHM();
		PGKOCHCGKGF();
		DHHNHKMFMIH();
		KEDMMCKBECE();
	}

	private void Awake()
	{
		for (int i = 0; i < 10000; i++)
		{
			LJLFDCKFDKK.Add(i);
		}
		for (int j = 0; j < 100000; j++)
		{
			OGNANMJFNJM.Add(j);
		}
		for (int k = 0; k < 5000; k++)
		{
			ANOAFPHKNNK.Add(new GameObject(k.ToString()));
		}
		new APNHOPGJGHN();
	}

	public void PAFAHJNBJCM()
	{
		using (new ProfilerMarker("[Test] List<int> foreach").Auto())
		{
			foreach (int item in LJLFDCKFDKK)
			{
				_ = item;
			}
		}
	}

	public void DHHNHKMFMIH()
	{
		using (new ProfilerMarker("[Test] RepeatedField<int> For").Auto())
		{
			for (int i = 0; i < OGNANMJFNJM.Count; i++)
			{
				_ = OGNANMJFNJM[i];
			}
		}
	}

	public void GPMILEEPGHM()
	{
		using (new ProfilerMarker("[Test] RepeatedField<int>").Auto())
		{
			foreach (int item in OGNANMJFNJM)
			{
				_ = item;
			}
		}
	}

	public void PGKOCHCGKGF()
	{
		using (new ProfilerMarker("[Test] RepeatedField<Go>").Auto())
		{
			foreach (GameObject item in ANOAFPHKNNK)
			{
				_ = item;
			}
		}
	}

	public void KEDMMCKBECE()
	{
		using (new ProfilerMarker("[Test] RepeatedField<Go> For").Auto())
		{
			for (int i = 0; i < ANOAFPHKNNK.Count; i++)
			{
				_ = ANOAFPHKNNK[i];
			}
		}
	}
}

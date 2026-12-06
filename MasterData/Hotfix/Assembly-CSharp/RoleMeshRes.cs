using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class RoleMeshRes : MeshResBase
{
	public enum BPAPECOEPIP
	{
		Normal,
		DarkZone
	}

	public Dictionary<string, SkinnedMeshRenderer> TransformPath2SkinMeshRenderer = new Dictionary<string, SkinnedMeshRenderer>();

	public Dictionary<string, Dictionary<string, Mesh>> LoadedMeshDict = new Dictionary<string, Dictionary<string, Mesh>>();

	private HashSet<string> BHHPPMJFKJE = new HashSet<string>();

	public void FECGFMOMJLH(Action<bool, MeshResBase> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, bool NCPFPJADEIP = false, Dictionary<string, string> KBLNMEAAJHC = null)
	{
		BHHPPMJFKJE.Clear();
		BHHPPMJFKJE.Add("lod1");
		if (!GGGGICBGILK())
		{
			BHHPPMJFKJE.Add("lod0");
			if (NCPFPJADEIP)
			{
				BHHPPMJFKJE.Add("lodm0");
			}
		}
		BHHPPMJFKJE.Add("Pearl");
		JMNBIJHEIBM(BHHPPMJFKJE, FGCIBKGCBJL, KEIMLCAEGFL, IDBPFJPDDBN, KBLNMEAAJHC);
	}

	private bool GGGGICBGILK()
	{
		if (IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI())
		{
			return IFONOONFFFM.CEDDLMPJLJD();
		}
		return false;
	}

	public void GCOIBHGFMOC()
	{
		OnDestroy();
	}

	public void JMNBIJHEIBM(string CLNHKOKMOEG, Action<bool, MeshResBase> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, Dictionary<string, string> KBLNMEAAJHC)
	{
		BHHPPMJFKJE.Clear();
		BHHPPMJFKJE.Add(CLNHKOKMOEG);
		BHHPPMJFKJE.Add("Pearl");
		JMNBIJHEIBM(BHHPPMJFKJE, FGCIBKGCBJL, KEIMLCAEGFL, IDBPFJPDDBN, KBLNMEAAJHC);
	}

	protected override void CPEILANIBLM(bool DAEMJHOIEDL, bool MPNENLHGJKN, in List<MGHLKIGPKHH> DGBIOGGEOEG)
	{
		TransformPath2SkinMeshRenderer.Clear();
		LoadedMeshDict.Clear();
		if (!DAEMJHOIEDL || DGBIOGGEOEG == null)
		{
			return;
		}
		foreach (MGHLKIGPKHH item in DGBIOGGEOEG)
		{
			Mesh fBLFMDFCBEN = item.FBLFMDFCBEN;
			string bMOLEMMNHDP = item.BMOLEMMNHDP;
			string iIMMHPPFGCD = item.IIMMHPPFGCD;
			if (!LoadedMeshDict.TryGetValue(iIMMHPPFGCD, out var value))
			{
				value = new Dictionary<string, Mesh>();
				LoadedMeshDict.Add(iIMMHPPFGCD, value);
			}
			value.set_Item(bMOLEMMNHDP, fBLFMDFCBEN);
			Transform transform = item.FKDHDPCECOL(base.transform);
			if ((bool)transform && transform.TryGetComponent<SkinnedMeshRenderer>(out var component))
			{
				TransformPath2SkinMeshRenderer.set_Item(bMOLEMMNHDP, component);
			}
		}
		if (MPNENLHGJKN && (bool)OKFLJFIDGIM)
		{
			CIFHPLOINLI.LMJEEKKJPBE(OKFLJFIDGIM);
		}
	}

	public void ILGOALPGMKA(HashSet<string> ADGOKMCPFAE, Action<bool, MeshResBase> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, bool NCPFPJADEIP = false)
	{
		BHHPPMJFKJE.Clear();
		foreach (string item in ADGOKMCPFAE)
		{
			BHHPPMJFKJE.Add(item);
		}
		BHHPPMJFKJE.Add("Pearl");
		JMNBIJHEIBM(BHHPPMJFKJE, FGCIBKGCBJL, KEIMLCAEGFL, IDBPFJPDDBN, null);
	}
}

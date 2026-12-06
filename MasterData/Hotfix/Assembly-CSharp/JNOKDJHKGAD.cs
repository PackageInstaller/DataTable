using System.Collections.Generic;
using CommonFrameWork;
using DarkSpace;
using LogEngine;
using UnityEngine;

public class JNOKDJHKGAD : PFBMJGNNMAN
{
	private Dictionary<HBKPCEMFBPO, string> FMPACIMLEBH = new Dictionary<HBKPCEMFBPO, string>
	{
		{
			HBKPCEMFBPO.Fire,
			"Effect_sum/GridSfx/Grideffectbase_burn"
		},
		{
			HBKPCEMFBPO.Water,
			"Effect_sum/GridSfx/Grideffectbase_water"
		},
		{
			HBKPCEMFBPO.Posion,
			"Effect_sum/GridSfx/Grideffectbase_corrosion"
		},
		{
			HBKPCEMFBPO.Ice,
			"Effect_sum/GridSfx/Grideffectbase_frosts"
		},
		{
			HBKPCEMFBPO.Electricity,
			"Effect_sum/GridSfx/Grideffectbase_lightning"
		},
		{
			HBKPCEMFBPO.Interfere,
			"Effect_sum/GridSfx/Grideffectbase_interference"
		},
		{
			HBKPCEMFBPO.PreGrass,
			"Effect_sum/scene_darkzone/dz_pregrass_idle"
		}
	};

	private List<GameObject> DGADANLEGNG;

	private Dictionary<uint, SceneGridEffectController> CEJAPODNCJI;

	private Dictionary<uint, Dictionary<Vector3Int, int>> GPOBGIEPJFC;

	private List<Vector3Int> NMIPEGDKAFG;

	private bool LNJIBHAJNFB;

	private Dictionary<uint, List<Vector3Int>> DGAEEOGPKBI;

	private Dictionary<uint, List<Vector3Int>> PKBGHNOGMCI;

	public void BPHECINOEEH(uint IHCHOJFOAAJ, Vector3Int FJGNLLKNIHD)
	{
		if (GFGFLHCBAFO(IHCHOJFOAAJ) && PKBGHNOGMCI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.Add(FJGNLLKNIHD);
			LNJIBHAJNFB = true;
		}
	}

	public override void NICOKPIEMHN()
	{
		LNJIBHAJNFB = false;
		DGADANLEGNG?.Clear();
		CEJAPODNCJI?.Clear();
		GPOBGIEPJFC?.Clear();
		DGAEEOGPKBI?.Clear();
		PKBGHNOGMCI?.Clear();
	}

	public override void FLEEKHBILKG()
	{
	}

	private void LPGHBBNLIFA()
	{
		DGADANLEGNG = new List<GameObject>();
		CEJAPODNCJI = new Dictionary<uint, SceneGridEffectController>();
		GPOBGIEPJFC = new Dictionary<uint, Dictionary<Vector3Int, int>>();
		NMIPEGDKAFG = new List<Vector3Int>(16);
		DGAEEOGPKBI = new Dictionary<uint, List<Vector3Int>>();
		PKBGHNOGMCI = new Dictionary<uint, List<Vector3Int>>();
	}

	public override void GHPCAEGMIMN()
	{
		LPGHBBNLIFA();
	}

	public override void IFEOEGOLKAI(float PHLIBECGKMO)
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.DPNKNGCHECH() || !LNJIBHAJNFB)
		{
			return;
		}
		foreach (KeyValuePair<uint, List<Vector3Int>> item in DGAEEOGPKBI)
		{
			if (item.Value == null || item.Value.Count <= 0)
			{
				continue;
			}
			NMIPEGDKAFG.Clear();
			foreach (Vector3Int item2 in item.Value)
			{
				if (GPOBGIEPJFC.get_Item(item.Key).ContainsKey(item2))
				{
					GPOBGIEPJFC.get_Item(item.Key).get_Item(item2)++;
					continue;
				}
				GPOBGIEPJFC.get_Item(item.Key).Add(item2, 1);
				NMIPEGDKAFG.Add(item2);
			}
			if (NMIPEGDKAFG.Count > 0)
			{
				CEJAPODNCJI.get_Item(item.Key).LICMDGCFBLO(NMIPEGDKAFG.ToArray());
			}
			item.Value.Clear();
		}
		foreach (KeyValuePair<uint, List<Vector3Int>> item3 in PKBGHNOGMCI)
		{
			if (item3.Value == null || item3.Value.Count <= 0)
			{
				continue;
			}
			NMIPEGDKAFG.Clear();
			foreach (Vector3Int item4 in item3.Value)
			{
				if (GPOBGIEPJFC.get_Item(item3.Key).ContainsKey(item4))
				{
					GPOBGIEPJFC.get_Item(item3.Key).get_Item(item4)--;
					if (GPOBGIEPJFC.get_Item(item3.Key).get_Item(item4) <= 0)
					{
						GPOBGIEPJFC.get_Item(item3.Key).Remove(item4);
						NMIPEGDKAFG.Add(item4);
					}
				}
			}
			if (NMIPEGDKAFG.Count > 0)
			{
				CEJAPODNCJI.get_Item(item3.Key).OBKDLDKCGKO(NMIPEGDKAFG.ToArray());
			}
			item3.Value.Clear();
		}
		LNJIBHAJNFB = false;
	}

	public void LDLOOKIHCMO(uint IHCHOJFOAAJ, Vector3Int FJGNLLKNIHD)
	{
		if (GFGFLHCBAFO(IHCHOJFOAAJ) && DGAEEOGPKBI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.Add(FJGNLLKNIHD);
			LNJIBHAJNFB = true;
		}
	}

	private bool GFGFLHCBAFO(uint IHCHOJFOAAJ)
	{
		if (CEJAPODNCJI.ContainsKey(IHCHOJFOAAJ))
		{
			return true;
		}
		if (!FMPACIMLEBH.TryGetValue((HBKPCEMFBPO)IHCHOJFOAAJ, out var value))
		{
			LoggerHelper.Error($"没有定义这个类型元素地格的加载路径，id：{IHCHOJFOAAJ}");
			return false;
		}
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(Singleton<JIHMNDGPNMF>.Instance.PNPAPDLNFPB(value));
		if (gameObject == null)
		{
			LoggerHelper.Error($"无法加载到：{(HBKPCEMFBPO)IHCHOJFOAAJ},path:{value} 的表现预设");
			return false;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject, DarkGameRoot.Ins.GridControlRoot.transform);
		SceneGridEffectController componentInChildren = gameObject2.GetComponentInChildren<SceneGridEffectController>();
		if (componentInChildren == null)
		{
			LoggerHelper.Error($"表现预设：（{(HBKPCEMFBPO)IHCHOJFOAAJ},{gameObject2.name}）上获取不到Ctrl脚本");
			return false;
		}
		CEJAPODNCJI.Add(IHCHOJFOAAJ, componentInChildren);
		GPOBGIEPJFC.Add(IHCHOJFOAAJ, new Dictionary<Vector3Int, int>());
		DGAEEOGPKBI.Add(IHCHOJFOAAJ, new List<Vector3Int>());
		PKBGHNOGMCI.Add(IHCHOJFOAAJ, new List<Vector3Int>());
		DGADANLEGNG.Add(gameObject);
		return true;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DarkSpace;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GF.DarKov;

[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class DarKovBuildingOcclusion : MonoBehaviour
{
	[SerializeField]
	private List<DarKovSceneOcclusionCulling> layers = new List<DarKovSceneOcclusionCulling>();

	private static readonly HashSet<DarKovBuildingOcclusion> KGCDLFIHNCC = new HashSet<DarKovBuildingOcclusion>();

	private static readonly Dictionary<DarKovSceneOcclusionCulling, List<DarKovBuildingOcclusion>> JNHBIFGBOON = new Dictionary<DarKovSceneOcclusionCulling, List<DarKovBuildingOcclusion>>();

	private static readonly HashSet<DarKovBuildingOcclusion> EIDAEAHBNIH = new HashSet<DarKovBuildingOcclusion>();

	private static readonly List<DarKovBuildingOcclusion> JDENBPOLAIJ = new List<DarKovBuildingOcclusion>();

	private static bool GGJGDHNNFMB = true;

	private static bool LCCLLGMMFBO = true;

	private static bool MJLANAPGFKE;

	private readonly List<DarKovOverallDitherFade> IHHLFEFLNHK = new List<DarKovOverallDitherFade>();

	private readonly HashSet<DarKovOverallDitherFade> DNPCHPBAIIE = new HashSet<DarKovOverallDitherFade>();

	private string ABBMEPHEHML;

	[CompilerGenerated]
	private int MMDCABHLAHF__BackingField;

	public int DIPFOJBBAKF
	{
		[CompilerGenerated]
		get
		{
			return MMDCABHLAHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMDCABHLAHF__BackingField = value;
		}
	}

	public IReadOnlyList<DarKovSceneOcclusionCulling> KNNLEEGHJAI => layers;

	public string IIEKDKIFFGH
	{
		get
		{
			HDBONMEAGFJ();
			return ABBMEPHEHML;
		}
	}

	private bool KLIPABIBKOP => !string.IsNullOrEmpty(IIEKDKIFFGH);

	public void IPHBJLADIIF()
	{
		OBIKOMDLJAA();
		HDBONMEAGFJ();
	}

	private static void CKFNHCLHGPO(Scene NKLOIHCAJOG, LoadSceneMode GDOKHMHOCKH)
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xB0*/;
	}

	private static void HDBONMEAGFJ()
	{
		if (!GGJGDHNNFMB || MJLANAPGFKE)
		{
			return;
		}
		MJLANAPGFKE = true;
		try
		{
			if (LCCLLGMMFBO)
			{
				DarKovBuildingOcclusion[] array = Resources.FindObjectsOfTypeAll<DarKovBuildingOcclusion>();
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].gameObject.scene.IsValid())
					{
						KGCDLFIHNCC.Add(array[i]);
					}
				}
				LCCLLGMMFBO = false;
			}
			KGCDLFIHNCC.RemoveWhere((DarKovBuildingOcclusion building) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			HashSet<DarKovSceneOcclusionCulling> hashSet = new HashSet<DarKovSceneOcclusionCulling>(JNHBIFGBOON.Keys);
			JNHBIFGBOON.Clear();
			Dictionary<DarKovOverallDitherFade, DarKovBuildingOcclusion> dictionary = new Dictionary<DarKovOverallDitherFade, DarKovBuildingOcclusion>();
			Dictionary<Renderer, DarKovBuildingOcclusion> dictionary2 = new Dictionary<Renderer, DarKovBuildingOcclusion>();
			List<Renderer> list = new List<Renderer>();
			foreach (DarKovBuildingOcclusion item in KGCDLFIHNCC)
			{
				item.BDAJBGBHPCF();
				item.ABBMEPHEHML = null;
				item.IHHLFEFLNHK.Clear();
				if (item.layers == null || item.layers.Count == 0)
				{
					item.EHPHMEKJBAD("请至少指定一个 Culling 层级。");
				}
				if (item.layers == null)
				{
					continue;
				}
				HashSet<DarKovSceneOcclusionCulling> hashSet2 = new HashSet<DarKovSceneOcclusionCulling>();
				for (int num = 0; num < item.layers.Count; num++)
				{
					DarKovSceneOcclusionCulling darKovSceneOcclusionCulling = item.layers.get_Item(num);
					string text = item.name + " / 第 " + (num + 1) + " 层：";
					item.IHHLFEFLNHK.Add(null);
					if (darKovSceneOcclusionCulling == null)
					{
						item.EHPHMEKJBAD("第 " + (num + 1) + " 层 Culling 为空或 missing。");
						continue;
					}
					if (!JNHBIFGBOON.TryGetValue(darKovSceneOcclusionCulling, out var value))
					{
						JNHBIFGBOON.Add(darKovSceneOcclusionCulling, value = new List<DarKovBuildingOcclusion>());
					}
					if (!value.Contains(item))
					{
						value.Add(item);
					}
					if (!hashSet2.Add(darKovSceneOcclusionCulling))
					{
						item.EHPHMEKJBAD(text + "重复 Culling: " + darKovSceneOcclusionCulling.name);
					}
					if (darKovSceneOcclusionCulling.JAABINEEHBK.Count == 0)
					{
						item.EHPHMEKJBAD(text + "没有有效 BoxCollider: " + darKovSceneOcclusionCulling.name);
					}
					DarKovOverallDitherFade darKovOverallDitherFade = darKovSceneOcclusionCulling.GNCGGKLLICA();
					if (darKovOverallDitherFade == null)
					{
						item.EHPHMEKJBAD(text + "没有 Overall 目标: " + darKovSceneOcclusionCulling.name);
						continue;
					}
					item.IHHLFEFLNHK.set_Item(num, darKovOverallDitherFade);
					if (dictionary.TryGetValue(darKovOverallDitherFade, out var value2))
					{
						item.EHPHMEKJBAD(text + "重复目标: " + darKovOverallDitherFade.name);
						value2.EHPHMEKJBAD("与 " + text + "重复目标: " + darKovOverallDitherFade.name);
					}
					else
					{
						dictionary.Add(darKovOverallDitherFade, item);
					}
					darKovOverallDitherFade.IPAAKNKHELH(list);
					HashSet<Renderer> hashSet3 = new HashSet<Renderer>();
					for (int num2 = 0; num2 < list.Count; num2++)
					{
						Renderer renderer = list.get_Item(num2);
						if (!(renderer == null) && hashSet3.Add(renderer))
						{
							if (dictionary2.TryGetValue(renderer, out value2))
							{
								item.EHPHMEKJBAD(text + "重复 Renderer: " + renderer.name);
								value2.EHPHMEKJBAD("与 " + text + "重复 Renderer: " + renderer.name);
							}
							else
							{
								dictionary2.Add(renderer, item);
							}
						}
					}
					if (hashSet3.Count == 0)
					{
						item.EHPHMEKJBAD(text + "目标没有有效 Renderer: " + darKovOverallDitherFade.name);
					}
				}
			}
			foreach (KeyValuePair<DarKovSceneOcclusionCulling, List<DarKovBuildingOcclusion>> item2 in JNHBIFGBOON)
			{
				if (item2.Value.Count > 1)
				{
					foreach (DarKovBuildingOcclusion item3 in item2.Value)
					{
						item3.EHPHMEKJBAD("第 " + (item3.layers.IndexOf(item2.Key) + 1) + " 层被多个 Building 声明: " + item2.Key.name);
					}
				}
				hashSet.Add(item2.Key);
			}
			GGJGDHNNFMB = false;
			if (!Application.isPlaying)
			{
				return;
			}
			foreach (DarKovSceneOcclusionCulling item4 in hashSet)
			{
				if (item4 != null)
				{
					item4.JEHMOHLNOCD();
				}
			}
			EIDAEAHBNIH.UnionWith(KGCDLFIHNCC);
		}
		finally
		{
			MJLANAPGFKE = false;
		}
	}

	private void OBIKOMDLJAA()
	{
		KGCDLFIHNCC.Add(this);
		OPPANLFBBAN();
	}

	public static DarKovBuildingOcclusion IPDNKGEFHAN(DarKovSceneOcclusionCulling KGKLMFJLFGB)
	{
		HDBONMEAGFJ();
		if (!(KGKLMFJLFGB != null) || !JNHBIFGBOON.TryGetValue(KGKLMFJLFGB, out var value) || value.Count != 1)
		{
			return null;
		}
		return value.get_Item(0);
	}

	private void OICPOCLLCII()
	{
		int num = -1;
		if (isActiveAndEnabled && string.IsNullOrEmpty(ABBMEPHEHML))
		{
			for (int i = 0; i < layers.Count; i++)
			{
				if (layers.get_Item(i) != null && layers.get_Item(i).isActiveAndEnabled && layers.get_Item(i).DNDOBEEJKNA)
				{
					num = i;
				}
			}
		}
		if (num < 0)
		{
			BDAJBGBHPCF();
			return;
		}
		DIPFOJBBAKF = num + 1;
		for (int j = 0; j < IHHLFEFLNHK.Count; j++)
		{
			DarKovOverallDitherFade darKovOverallDitherFade = IHHLFEFLNHK.get_Item(j);
			if (!(darKovOverallDitherFade == null))
			{
				darKovOverallDitherFade.IIGFJFOKPIL(this, j >= num, j < num);
				DNPCHPBAIIE.Add(darKovOverallDitherFade);
			}
		}
	}

	private void Awake()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	internal static void EJPFEDIAIMD(bool BGMKAILIDKJ)
	{
		if (BGMKAILIDKJ)
		{
			if (KGCDLFIHNCC.RemoveWhere((DarKovBuildingOcclusion building) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}) > 0)
			{
				OPPANLFBBAN();
			}
			foreach (KeyValuePair<DarKovSceneOcclusionCulling, List<DarKovBuildingOcclusion>> item in JNHBIFGBOON)
			{
				if (item.Key == null)
				{
					OPPANLFBBAN();
				}
			}
			foreach (DarKovBuildingOcclusion item2 in KGCDLFIHNCC)
			{
				for (int num = 0; num < item2.IHHLFEFLNHK.Count; num++)
				{
					if ((object)item2.IHHLFEFLNHK.get_Item(num) != null && item2.IHHLFEFLNHK.get_Item(num) == null)
					{
						OPPANLFBBAN();
					}
				}
			}
		}
		HDBONMEAGFJ();
		JDENBPOLAIJ.Clear();
		JDENBPOLAIJ.AddRange(EIDAEAHBNIH);
		EIDAEAHBNIH.Clear();
		for (int num2 = 0; num2 < JDENBPOLAIJ.Count; num2++)
		{
			DarKovBuildingOcclusion darKovBuildingOcclusion = JDENBPOLAIJ.get_Item(num2);
			if (darKovBuildingOcclusion != null)
			{
				darKovBuildingOcclusion.OICPOCLLCII();
			}
		}
		JDENBPOLAIJ.Clear();
	}

	private static void BGGMFEDOBJM(Scene NKLOIHCAJOG)
	{
		OPPANLFBBAN();
	}

	public static bool EFFPLEHAMNJ(DarKovSceneOcclusionCulling KGKLMFJLFGB)
	{
		HDBONMEAGFJ();
		if (KGKLMFJLFGB != null)
		{
			return JNHBIFGBOON.ContainsKey(KGKLMFJLFGB);
		}
		return false;
	}

	internal static void CGGKICLGEPE(DarKovSceneOcclusionCulling KGKLMFJLFGB)
	{
		HDBONMEAGFJ();
		if (JNHBIFGBOON.TryGetValue(KGKLMFJLFGB, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				EIDAEAHBNIH.Add(value.get_Item(i));
			}
		}
	}

	private void OnValidate()
	{
		/*Error: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xB0*/;
	}

	public static string EOIFGIDIHBN(DarKovSceneOcclusionCulling KGKLMFJLFGB)
	{
		HDBONMEAGFJ();
		if (!JNHBIFGBOON.TryGetValue(KGKLMFJLFGB, out var value))
		{
			return "独立 Culling：按保存的效果类型运行。";
		}
		if (value.Count != 1)
		{
			return "配置错误：多个 Building 引用此区域，全部暂停；请修复重复归属。";
		}
		DarKovBuildingOcclusion darKovBuildingOcclusion = value.get_Item(0);
		if (darKovBuildingOcclusion == null)
		{
			OPPANLFBBAN();
			return "Building owner 已释放，等待恢复独立控制。";
		}
		return "由 " + darKovBuildingOcclusion.name + " 接管，第 " + (darKovBuildingOcclusion.layers.IndexOf(KGKLMFJLFGB) + 1) + " 层；效果类型仅保留配置，不参与执行。" + ((!string.IsNullOrEmpty(darKovBuildingOcclusion.ABBMEPHEHML)) ? " Building 配置无效，已暂停。" : ((!darKovBuildingOcclusion.isActiveAndEnabled) ? " Building 已停用，成员保持接管。" : ""));
	}

	private void OnDisable()
	{
		EIDAEAHBNIH.Add(this);
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRegistry()
	{
		KGCDLFIHNCC.Clear();
		JNHBIFGBOON.Clear();
		EIDAEAHBNIH.Clear();
		JDENBPOLAIJ.Clear();
		GGJGDHNNFMB = true;
		LCCLLGMMFBO = true;
		MJLANAPGFKE = false;
		SceneManager.sceneLoaded -= CKFNHCLHGPO;
		SceneManager.sceneLoaded += CKFNHCLHGPO;
		SceneManager.sceneUnloaded -= BGGMFEDOBJM;
		SceneManager.sceneUnloaded += BGGMFEDOBJM;
	}

	private void EHPHMEKJBAD(string PGJKIKKCAPJ)
	{
		if (ABBMEPHEHML == null || !ABBMEPHEHML.Contains(PGJKIKKCAPJ))
		{
			ABBMEPHEHML = ABBMEPHEHML + PGJKIKKCAPJ + "\n";
		}
	}

	private void OnDestroy()
	{
		BDAJBGBHPCF();
		KGCDLFIHNCC.Remove(this);
		EIDAEAHBNIH.Remove(this);
		OPPANLFBBAN();
	}

	private void BDAJBGBHPCF()
	{
		DIPFOJBBAKF = 0;
		foreach (DarKovOverallDitherFade item in DNPCHPBAIIE)
		{
			if (item != null)
			{
				item.IIGFJFOKPIL(this, NBFLLOOIEMA: false, PPHIDOPBEJG: false);
			}
		}
		DNPCHPBAIIE.Clear();
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	internal static void OPPANLFBBAN()
	{
		GGJGDHNNFMB = true;
	}
}

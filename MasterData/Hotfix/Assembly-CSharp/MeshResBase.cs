using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class MeshResBase : MonoBehaviour
{
	[Serializable]
	public class MeshResItem
	{
		public string TransfromPath;

		public string MeshResPath;

		private string lodTag;

		private bool isFallbackAsset;

		private static bool IJJCCOPLBAD(string LHFFLIFLOLI)
		{
			if (LHFFLIFLOLI.Contains("_face_"))
			{
				return true;
			}
			return false;
		}

		public bool MLKOCGNMOGK(string FBHHBIHLFPK)
		{
			OHFPFFINGEP();
			if (TransfromPath.Contains(FBHHBIHLFPK))
			{
				return true;
			}
			if (isFallbackAsset && lodTag == "lod0")
			{
				return FBHHBIHLFPK == "lodm0";
			}
			return false;
		}

		public static MeshResItem CPHAJOBJLKL(string LHFFLIFLOLI, string ENBEOIDIBCD)
		{
			return new MeshResItem(LHFFLIFLOLI, ENBEOIDIBCD);
		}

		private static string KJLHDOIKKDK(string LHFFLIFLOLI)
		{
			if (LHFFLIFLOLI.Contains("lod0"))
			{
				return "lod0";
			}
			if (LHFFLIFLOLI.Contains("lod1"))
			{
				return "lod1";
			}
			if (LHFFLIFLOLI.Contains("lodm0"))
			{
				return "lodm0";
			}
			if (LHFFLIFLOLI.Contains("Pearl"))
			{
				return "Pearl";
			}
			return string.Empty;
		}

		public override string ToString()
		{
			return "ResPath = " + MeshResPath + ", TransfromPath = " + TransfromPath;
		}

		private MeshResItem(string LHFFLIFLOLI, string ENBEOIDIBCD)
		{
			TransfromPath = LHFFLIFLOLI;
			MeshResPath = ENBEOIDIBCD;
			lodTag = KJLHDOIKKDK(LHFFLIFLOLI);
			isFallbackAsset = IJJCCOPLBAD(LHFFLIFLOLI);
		}

		private void OHFPFFINGEP()
		{
			if (string.IsNullOrEmpty(lodTag))
			{
				lodTag = KJLHDOIKKDK(TransfromPath);
				isFallbackAsset = IJJCCOPLBAD(TransfromPath);
			}
		}
	}

	[CompilerGenerated]
	private sealed class DGGMGNOEJPL
	{
		public MeshResBase _003C_003E4__this;

		public Action<bool, MeshResBase> LoadingOver;

		public DGGMGNOEJPL()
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

		internal void GODCDGLGFLB(bool isSuccess, bool isRealLoaded)
		{
			_003C_003E4__this.MONOLLCAOAI(isSuccess, isRealLoaded, LoadingOver);
		}
	}

	public List<MeshResItem> MeshResList = new List<MeshResItem>();

	protected Animator OKFLJFIDGIM;

	private Dictionary<Renderer, List<Transform>> NAKKMAAFDFP;

	private Dictionary<Renderer, bool> POLCBJCIICD;

	protected EGKDPIHBGIH HIAMCJAHBNB = new EGKDPIHBGIH();

	private List<MGHLKIGPKHH> FBIKMLFKCFE;

	private int CJPDIFKLPEO = -1;

	private static int CPHIFOPJLLM = 0;

	private static readonly Regex KAGBEBBCNGB = new Regex("_P\\d+_", RegexOptions.Compiled);

	private static StringBuilder KGLMPLILFFD = new StringBuilder();

	public bool HMCJALODAKD()
	{
		return HIAMCJAHBNB.EMKGNJFKGLB();
	}

	public void JIACLGOPPIA(string FBHHBIHLFPK)
	{
		HIAMCJAHBNB.LBKGFODLJCN(FBHHBIHLFPK);
	}

	public void JIACLGOPPIA()
	{
		HIAMCJAHBNB.CBPCMFFEFND();
	}

	private void MONOLLCAOAI(bool DAEMJHOIEDL, bool MPNENLHGJKN, Action<bool, MeshResBase> JEANOLKEFOL)
	{
		if (!DAEMJHOIEDL)
		{
			OAMMGODKAFH(DAEMJHOIEDL: false, MPNENLHGJKN, JEANOLKEFOL);
		}
		else
		{
			if (!gameObject)
			{
				return;
			}
			HIAMCJAHBNB.OCJOEOMPEGE(ref FBIKMLFKCFE);
			foreach (MGHLKIGPKHH item in FBIKMLFKCFE)
			{
				Transform transform = item.FKDHDPCECOL(base.transform);
				if ((bool)transform)
				{
					SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
					MeshFilter component2 = transform.GetComponent<MeshFilter>();
					if ((bool)component)
					{
						bool flag = component.enabled;
						component.enabled = false;
						component.enabled = flag;
						component.sharedMesh = item.FBLFMDFCBEN;
					}
					else if ((bool)component2)
					{
						component2.sharedMesh = item.FBLFMDFCBEN;
					}
				}
			}
			if (NAKKMAAFDFP != null)
			{
				foreach (KeyValuePair<Renderer, List<Transform>> item2 in NAKKMAAFDFP)
				{
					if (!(item2.Key == null) && POLCBJCIICD.TryGetValue(item2.Key, out var value))
					{
						item2.Key.gameObject.KJKHOEOBEPE(value);
					}
				}
			}
			if (HMCJALODAKD() && GGGGICBGILK())
			{
				AAEIAPKHFJL();
			}
			_ = OKFLJFIDGIM != null;
			OAMMGODKAFH(DAEMJHOIEDL: true, MPNENLHGJKN, JEANOLKEFOL);
		}
	}

	public bool CIKDCMJGFKC(string FBHHBIHLFPK)
	{
		return HIAMCJAHBNB.MHBPBPHKIFO(FBHHBIHLFPK);
	}

	public override string ToString()
	{
		KGLMPLILFFD.Clear();
		foreach (MeshResItem meshRes in MeshResList)
		{
			KGLMPLILFFD.Append(meshRes);
			KGLMPLILFFD.Append("|\n");
		}
		return $"ID = {GKNHDIJACPF()}| {KGLMPLILFFD.ToString()}";
	}

	public void OnDestroy()
	{
		HIAMCJAHBNB.CBPCMFFEFND();
		NAKKMAAFDFP = null;
		POLCBJCIICD = null;
	}

	public List<Mesh> IPCFGKPIEJB()
	{
		List<Mesh> list = new List<Mesh>();
		HIAMCJAHBNB.OCJOEOMPEGE(ref FBIKMLFKCFE);
		foreach (MGHLKIGPKHH item in FBIKMLFKCFE)
		{
			if (item.EFPIIBJIGCB() || (bool)item.FBLFMDFCBEN)
			{
				list.Add(item.FBLFMDFCBEN);
			}
		}
		return list;
	}

	public void JMNBIJHEIBM(HashSet<string> BHHPPMJFKJE, Action<bool, MeshResBase> FGCIBKGCBJL, Dictionary<Renderer, List<Transform>> KEIMLCAEGFL, Dictionary<Renderer, bool> IDBPFJPDDBN, Dictionary<string, string> KBLNMEAAJHC)
	{
		DGGMGNOEJPL CS_0024_003C_003E8__locals5 = new DGGMGNOEJPL();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.LoadingOver = FGCIBKGCBJL;
		if (OKFLJFIDGIM == null)
		{
			OKFLJFIDGIM = GetComponent<Animator>();
		}
		if (BHHPPMJFKJE == null || BHHPPMJFKJE.Count == 0 || MeshResList == null || MeshResList.Count == 0)
		{
			OAMMGODKAFH(DAEMJHOIEDL: true, MPNENLHGJKN: false, CS_0024_003C_003E8__locals5.LoadingOver);
			return;
		}
		NAKKMAAFDFP = KEIMLCAEGFL;
		POLCBJCIICD = IDBPFJPDDBN;
		foreach (MeshResItem meshRes in MeshResList)
		{
			foreach (string item in BHHPPMJFKJE)
			{
				if (meshRes.MLKOCGNMOGK(item) && !BMICDGJDFLH(meshRes.TransfromPath))
				{
					HIAMCJAHBNB.HELKFDBANBP(transform, item, meshRes);
					if (KBLNMEAAJHC != null && KBLNMEAAJHC.TryGetValue(meshRes.TransfromPath, out var value))
					{
						MeshResItem fMDBAPMHMOL = MeshResItem.CPHAJOBJLKL(value, meshRes.MeshResPath);
						HIAMCJAHBNB.HELKFDBANBP(transform, item, fMDBAPMHMOL);
					}
				}
			}
		}
		HIAMCJAHBNB.KLCHGOALOBM((bool isSuccess, bool isRealLoaded) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.MONOLLCAOAI(isSuccess, isRealLoaded, CS_0024_003C_003E8__locals5.LoadingOver);
		});
	}

	private int GKNHDIJACPF()
	{
		if (CJPDIFKLPEO < 0)
		{
			CJPDIFKLPEO = ++CPHIFOPJLLM;
		}
		return CJPDIFKLPEO;
	}

	private bool BMICDGJDFLH(string LHFFLIFLOLI)
	{
		if (string.IsNullOrEmpty(LHFFLIFLOLI))
		{
			return false;
		}
		if (LHFFLIFLOLI.Contains("/"))
		{
			return false;
		}
		if (KAGBEBBCNGB.IsMatch(LHFFLIFLOLI))
		{
			ReplaceableModel component = GetComponent<ReplaceableModel>();
			if (component != null && component.BFPEJFIHBEB(LHFFLIFLOLI))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void AAEIAPKHFJL()
	{
		string eHBECDHHMPJ = "lod1";
		List<MGHLKIGPKHH> FJCKKPPFOEF = new List<MGHLKIGPKHH>();
		HIAMCJAHBNB.OCJOEOMPEGE(eHBECDHHMPJ, ref FJCKKPPFOEF);
		foreach (MGHLKIGPKHH item in FJCKKPPFOEF)
		{
			Transform transform = item.FKDHDPCECOL(base.transform);
			if (!(null == transform))
			{
				Mesh eDMOGIMDFGK = MPBPPHIIHIE(transform, FCBMALCHJOI: false, null);
				string text = item.BJHFBCPDCNJ;
				string text2 = AJEAFOEJCCF(text.Replace("lod1", "lod0"));
				Transform transform2 = base.transform.Find(text2.Replace("\\", "/"));
				if ((bool)transform2)
				{
					MPBPPHIIHIE(transform2, FCBMALCHJOI: true, eDMOGIMDFGK);
				}
			}
		}
	}

	[CompilerGenerated]
	private string AJEAFOEJCCF(string IMBDBDFDNLH)
	{
		foreach (MeshResItem meshRes in MeshResList)
		{
			if (meshRes.MeshResPath.Equals(IMBDBDFDNLH))
			{
				return meshRes.TransfromPath;
			}
		}
		return string.Empty;
	}

	[CompilerGenerated]
	internal static Mesh MPBPPHIIHIE(Transform NMHIDLMLBHE, bool FCBMALCHJOI, Mesh EDMOGIMDFGK)
	{
		MeshFilter component2;
		if (NMHIDLMLBHE.TryGetComponent<SkinnedMeshRenderer>(out var component))
		{
			if ((bool)component)
			{
				if (!FCBMALCHJOI)
				{
					return component.sharedMesh;
				}
				component.sharedMesh = EDMOGIMDFGK;
			}
		}
		else if (NMHIDLMLBHE.TryGetComponent<MeshFilter>(out component2) && (bool)component2)
		{
			if (!FCBMALCHJOI)
			{
				return component2.sharedMesh;
			}
			component2.sharedMesh = EDMOGIMDFGK;
		}
		return null;
	}

	protected virtual void CPEILANIBLM(bool DAEMJHOIEDL, bool MPNENLHGJKN, in List<MGHLKIGPKHH> DGBIOGGEOEG)
	{
	}

	private bool GGGGICBGILK()
	{
		if (IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI())
		{
			return IFONOONFFFM.CEDDLMPJLJD();
		}
		return false;
	}

	private void OAMMGODKAFH(bool DAEMJHOIEDL, bool MPNENLHGJKN, Action<bool, MeshResBase> MFFJFKEJCBF)
	{
		CPEILANIBLM(DAEMJHOIEDL, MPNENLHGJKN, in FBIKMLFKCFE);
		MFFJFKEJCBF?.Invoke(DAEMJHOIEDL, this);
	}

	public bool BIHEJGCNEJG(string FBHHBIHLFPK)
	{
		return HIAMCJAHBNB.BIHEJGCNEJG(FBHHBIHLFPK);
	}
}

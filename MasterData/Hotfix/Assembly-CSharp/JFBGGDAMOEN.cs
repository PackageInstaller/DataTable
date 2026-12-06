using System;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class JFBGGDAMOEN
{
	[CompilerGenerated]
	private sealed class EAHAKPEAMOM
	{
		public AnimatorOverrideController overrideController;

		public string preClipName;

		public Action callback;

		public Action<object> _003C_003E9__1;

		internal void CPCMKKPOPIC(string s, UnityEngine.Object o, object arg3)
		{
			AnimationClip value = (AnimationClip)o;
			overrideController.set_Item(preClipName, value);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object obj) =>
			{
				callback?.Invoke();
			});
		}

		internal void FHFHEOMOIPG(object o1)
		{
			callback?.Invoke();
		}

		public EAHAKPEAMOM()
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

	[CompilerGenerated]
	private sealed class CIJPGLPEJNP
	{
		public GameObject effect;

		internal void LMJCHINFOCD(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(effect);
		}

		public CIJPGLPEJNP()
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

	private BEKOAPLJOFP POBDJENGCIB;

	public readonly Transform PPJGFEAOAKE;

	public readonly Animator JODIKCJCEIP;

	public static string OFLGBMBBNOO = "Effect_sum/Other/EFF_Command_Character_Switch";

	public static string BPPKLPNKHNH = "Effect_sum/Other/EFF_Command_Character_Switch_dropback";

	private static string NNJIOFMCBGI = "c_";

	private static string ONMJJNKOBCO = "_slg_face_lod0";

	public static void ALKPHMHCNPG(GameObject POBDJENGCIB, string LJOKKHADJFE = null)
	{
		CIJPGLPEJNP CS_0024_003C_003E8__locals4 = new CIJPGLPEJNP();
		if (null == POBDJENGCIB)
		{
			return;
		}
		if (LJOKKHADJFE == null)
		{
			LJOKKHADJFE = OFLGBMBBNOO;
		}
		CS_0024_003C_003E8__locals4.effect = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(LJOKKHADJFE);
		if (!(null == CS_0024_003C_003E8__locals4.effect))
		{
			Transform transform = null;
			ModelBonesGroup component = POBDJENGCIB.gameObject.GetComponent<ModelBonesGroup>();
			if (null != component)
			{
				transform = component.Root;
			}
			if (null == transform)
			{
				transform = POBDJENGCIB.transform.Find("Bip001");
			}
			CS_0024_003C_003E8__locals4.effect.transform.position = transform.position;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals4.effect);
			});
		}
	}

	public JFBGGDAMOEN(uint PEINIIEDMOK, uint GLMHFKJLMDP, int ENBEDBDHIJG, Transform NMMILDIJDLE)
	{
		GKKGPDNIMGM dataById = LKPKEOCIFAI.DLAABDDFDDB.GetDataById(PEINIIEDMOK);
		if (dataById == null)
		{
			return;
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		HOMJKCMHFCE.NMLFEMACNPN(GLMHFKJLMDP);
		POBDJENGCIB = (BEKOAPLJOFP)Singleton<IMPDNPHCNMH>.Instance.KANGBKKPBOB(1, GLMHFKJLMDP, GNFAEHCLNDI.eFacility, 0u, INNKBEIFIOH: false);
		PPJGFEAOAKE = POBDJENGCIB.PPJGFEAOAKE;
		PPJGFEAOAKE.SetParent(NMMILDIJDLE);
		PPJGFEAOAKE.localPosition = Vector3.zero;
		PPJGFEAOAKE.localEulerAngles = Vector3.zero;
		PPJGFEAOAKE.localScale = Vector3.zero;
		string text = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(pCODPEIDJAH.HFEHAIICHFN).KDOFGHLOOCC;
		IKFMJHAJOFJ(POBDJENGCIB.LLJMDMEOLKJ, text);
		OCPKOJOMJJE.IBHLNCGFODE(POBDJENGCIB.LLJMDMEOLKJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		JODIKCJCEIP = POBDJENGCIB.LLJMDMEOLKJ.GetComponent<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = Singleton<JIHMNDGPNMF>.Instance.KBHCDPKJAEK();
		if (JODIKCJCEIP != null && runtimeAnimatorController != null)
		{
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController
			{
				runtimeAnimatorController = runtimeAnimatorController
			};
			JODIKCJCEIP.runtimeAnimatorController = animatorOverrideController;
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(runtimeAnimatorController);
			string gBMNBEAAHAC = dataById.KPJNECMIFNB[ENBEDBDHIJG];
			string gBMNBEAAHAC2 = dataById.BNHGAFFKELA[ENBEDBDHIJG];
			string cLPIBAHMDDP = text;
			BOBCIJEBEBK(animatorOverrideController, cLPIBAHMDDP, "idle", gBMNBEAAHAC);
			BOBCIJEBEBK(animatorOverrideController, cLPIBAHMDDP, "standby", gBMNBEAAHAC2, () =>
			{
				ALKPHMHCNPG(POBDJENGCIB.LLJMDMEOLKJ, BPPKLPNKHNH);
			});
		}
		string[] array = dataById.HFKPKGMLDDL[ENBEDBDHIJG].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		string[] array2 = dataById.DOMIMONMPDP[ENBEDBDHIJG].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array.Length == 3 && array2.Length == 3)
		{
			NMMILDIJDLE.localPosition = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			NMMILDIJDLE.localEulerAngles = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
		}
		else
		{
			Debug.LogError($"气氛组坐标格式不正确！Index:{ENBEDBDHIJG} PositionStr:{dataById.HFKPKGMLDDL[ENBEDBDHIJG]} RotationStr:{dataById.DOMIMONMPDP[ENBEDBDHIJG]}");
		}
		LODCustomGroup lODCustomGroup = POBDJENGCIB.LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
		if (lODCustomGroup == null)
		{
			lODCustomGroup = POBDJENGCIB.LLJMDMEOLKJ.AddComponent<LODCustomGroup>();
		}
		lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
		lODCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: true);
	}

	private void BOBCIJEBEBK(AnimatorOverrideController LBDKKCNBCDK, string CLPIBAHMDDP, string OOJOHPLMHAL, string GBMNBEAAHAC, Action JJKNCOLEFOO = null)
	{
		EAHAKPEAMOM CS_0024_003C_003E8__locals6 = new EAHAKPEAMOM();
		CS_0024_003C_003E8__locals6.overrideController = LBDKKCNBCDK;
		CS_0024_003C_003E8__locals6.preClipName = OOJOHPLMHAL;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		Singleton<JIHMNDGPNMF>.Instance.JCNEDICJGPH(CLPIBAHMDDP, GBMNBEAAHAC, (string s, UnityEngine.Object o, object arg3) =>
		{
			AnimationClip value = (AnimationClip)o;
			CS_0024_003C_003E8__locals6.overrideController.set_Item(CS_0024_003C_003E8__locals6.preClipName, value);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(3, (object obj) =>
			{
				CS_0024_003C_003E8__locals6.callback?.Invoke();
			});
		});
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB()
	{
		ALKPHMHCNPG(POBDJENGCIB.LLJMDMEOLKJ, BPPKLPNKHNH);
	}

	public void EFOMOIDCHDN()
	{
		POBDJENGCIB.BGEOHDGJPOC();
	}

	public void BFOEHPLGIAK(bool ECACABAAFDJ, bool BNKKHIKEKBK = true)
	{
		POBDJENGCIB.LLJMDMEOLKJ.SetActive(ECACABAAFDJ);
		if (BNKKHIKEKBK)
		{
			ALKPHMHCNPG(POBDJENGCIB.LLJMDMEOLKJ, BPPKLPNKHNH);
		}
	}

	public static void IKFMJHAJOFJ(GameObject NBMNFGMMBOH, string PDCHCEKANEN)
	{
		string value = NBMNFGMMBOH.name.Replace("(Clone)", "");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(NNJIOFMCBGI);
		stringBuilder.Append(value);
		stringBuilder.Append(ONMJJNKOBCO);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append(NNJIOFMCBGI);
		stringBuilder2.Append(PDCHCEKANEN);
		stringBuilder2.Append(ONMJJNKOBCO);
		Transform transform = NBMNFGMMBOH.transform.Find(stringBuilder.ToString());
		if (null != transform)
		{
			transform.name = stringBuilder2.ToString();
		}
	}
}

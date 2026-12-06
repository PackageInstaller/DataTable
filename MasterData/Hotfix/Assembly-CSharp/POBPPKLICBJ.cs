using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POBPPKLICBJ : OHHIHILEOGG
{
	private class BBGNPFOOLHA : global::IEHFMHJIOKH<OHLJACBFFMJ>
	{
		[CompilerGenerated]
		private sealed class BNFFKHOAFMP
		{
			public BBGNPFOOLHA _003C_003E4__this;

			public float fillAmount;

			public string layers;

			public CIMLEMMOIHL energyData;

			internal int DCPIDNEOBCK()
			{
				return _003C_003E4__this.IDJMEONLMGI.MMINIJCHMDB;
			}

			public BNFFKHOAFMP()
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

			internal float OFLGEJKPIPJ()
			{
				return _003C_003E4__this.HBIICEPNCLH.fillAmount;
			}

			internal void LAMIMHAJHIO(int x)
			{
				if (!(_003C_003E4__this.ALECGJNLLNK == null))
				{
					_003C_003E4__this.ALECGJNLLNK.text = (Mathf.Approximately(fillAmount, 1f) ? "MAX" : x.ToString());
				}
			}

			internal void OMFAJLFIAHD(float x)
			{
				if (_003C_003E4__this.HBIICEPNCLH == null)
				{
					return;
				}
				float num = _003C_003E4__this.HBIICEPNCLH.fillAmount;
				List<int> AKPDMDMOEBL = ListPool<int>.Get();
				AKPDMDMOEBL.Clear();
				_003C_003E4__this.ECFIBGLJHDB(layers, ref AKPDMDMOEBL);
				foreach (int item in AKPDMDMOEBL)
				{
					float num2 = _003C_003E4__this.FFMNBLGNJML(in AKPDMDMOEBL, item);
					if (num <= num2 && num2 <= x)
					{
						_003C_003E4__this.EOBHELMIIEL.SetTrigger("Light_FadeInOut");
						_003C_003E4__this.KEBGKAJEMGP(energyData.NGECABJHALA);
					}
				}
				AKPDMDMOEBL.Clear();
				ListPool<int>.Release(AKPDMDMOEBL);
				_003C_003E4__this.HBIICEPNCLH.fillAmount = x;
			}
		}

		private Text ALECGJNLLNK;

		private Image GBPKIOJKBPO;

		private Image IFLPGBBGFBO;

		private Image JDGPHPHPFGE;

		private Image JBKDPKMOFJM;

		private Image HBIICEPNCLH;

		private Image GCLAMIDCKEG;

		private Animator EOBHELMIIEL;

		private Material AJKFHOCAGEL;

		private Material BMFFODOANJO;

		private Material LLPLFGIHJJP;

		private Material MMBEDHBBIDG;

		private OHLJACBFFMJ IDJMEONLMGI;

		private float HLMGHCOMJBK = 1f;

		private TweenerCore<int, int, NoOptions> NMJNHIHFJGO;

		private TweenerCore<float, float, FloatOptions> ABICJHJLHCJ;

		private EFHAFGNGNDK NFLIGMKGBEI;

		public BBGNPFOOLHA(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
			GBPKIOJKBPO = component.GMBACJEEACH<Image>("mImg_Bg");
			IFLPGBBGFBO = component.GMBACJEEACH<Image>("mImg_Max");
			JDGPHPHPFGE = component.GMBACJEEACH<Image>("mImg_Light");
			HBIICEPNCLH = component.GMBACJEEACH<Image>("mImg_Bar");
			GCLAMIDCKEG = component.GMBACJEEACH<Image>("mImg_Icon");
			JBKDPKMOFJM = component.GMBACJEEACH<Image>("mImg_Glow");
			EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
			LLPLFGIHJJP = GBPKIOJKBPO.material;
			AJKFHOCAGEL = new Material(LLPLFGIHJJP);
			GBPKIOJKBPO.material = AJKFHOCAGEL;
			MMBEDHBBIDG = HBIICEPNCLH.material;
			BMFFODOANJO = new Material(MMBEDHBBIDG);
			HBIICEPNCLH.material = BMFFODOANJO;
		}

		private string CBKEHLMAAIF(CIMLEMMOIHL EPPEJNDCLJL)
		{
			string text = EPPEJNDCLJL.AKPDMDMOEBL;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = EPPEJNDCLJL.CNIHOGFHDON;
			}
			return text;
		}

		public void MPNMGCFLNIE()
		{
			BNFFKHOAFMP CS_0024_003C_003E8__locals23 = new BNFFKHOAFMP();
			CS_0024_003C_003E8__locals23._003C_003E4__this = this;
			if (JPCDKDEOKMG == null || IDJMEONLMGI == null)
			{
				return;
			}
			OHLJACBFFMJ jPCDKDEOKMG = JPCDKDEOKMG;
			CS_0024_003C_003E8__locals23.energyData = LKPKEOCIFAI.FMHCNCJCEMH.GetDataById(jPCDKDEOKMG.ILPBKBJOJJO);
			if (CS_0024_003C_003E8__locals23.energyData == null)
			{
				return;
			}
			List<int> AKPDMDMOEBL = ListPool<int>.Get();
			AKPDMDMOEBL.Clear();
			CS_0024_003C_003E8__locals23.layers = CBKEHLMAAIF(CS_0024_003C_003E8__locals23.energyData);
			ECFIBGLJHDB(CS_0024_003C_003E8__locals23.layers, ref AKPDMDMOEBL);
			CS_0024_003C_003E8__locals23.fillAmount = FFMNBLGNJML(in AKPDMDMOEBL, jPCDKDEOKMG.MMINIJCHMDB);
			DOTween.Kill(NMJNHIHFJGO);
			NMJNHIHFJGO = DOTween.To(() => CS_0024_003C_003E8__locals23._003C_003E4__this.IDJMEONLMGI.MMINIJCHMDB, (int x) =>
			{
				if (!(CS_0024_003C_003E8__locals23._003C_003E4__this.ALECGJNLLNK == null))
				{
					CS_0024_003C_003E8__locals23._003C_003E4__this.ALECGJNLLNK.text = (Mathf.Approximately(CS_0024_003C_003E8__locals23.fillAmount, 1f) ? "MAX" : x.ToString());
				}
			}, JPCDKDEOKMG.MMINIJCHMDB, HLMGHCOMJBK).SetEase(Ease.OutQuad);
			DOTween.Kill(ABICJHJLHCJ);
			ABICJHJLHCJ = DOTween.To(() => CS_0024_003C_003E8__locals23._003C_003E4__this.HBIICEPNCLH.fillAmount, (float x) =>
			{
				if (!(CS_0024_003C_003E8__locals23._003C_003E4__this.HBIICEPNCLH == null))
				{
					float fillAmount = CS_0024_003C_003E8__locals23._003C_003E4__this.HBIICEPNCLH.fillAmount;
					List<int> AKPDMDMOEBL2 = ListPool<int>.Get();
					AKPDMDMOEBL2.Clear();
					CS_0024_003C_003E8__locals23._003C_003E4__this.ECFIBGLJHDB(CS_0024_003C_003E8__locals23.layers, ref AKPDMDMOEBL2);
					foreach (int item in AKPDMDMOEBL2)
					{
						float num = CS_0024_003C_003E8__locals23._003C_003E4__this.FFMNBLGNJML(in AKPDMDMOEBL2, item);
						if (fillAmount <= num && num <= x)
						{
							CS_0024_003C_003E8__locals23._003C_003E4__this.EOBHELMIIEL.SetTrigger("Light_FadeInOut");
							CS_0024_003C_003E8__locals23._003C_003E4__this.KEBGKAJEMGP(CS_0024_003C_003E8__locals23.energyData.NGECABJHALA);
						}
					}
					AKPDMDMOEBL2.Clear();
					ListPool<int>.Release(AKPDMDMOEBL2);
					CS_0024_003C_003E8__locals23._003C_003E4__this.HBIICEPNCLH.fillAmount = x;
				}
			}, CS_0024_003C_003E8__locals23.fillAmount, HLMGHCOMJBK).SetEase(Ease.OutQuad);
			IGPENFOELBO(CS_0024_003C_003E8__locals23.fillAmount, ref AKPDMDMOEBL);
			AKPDMDMOEBL.Clear();
			ListPool<int>.Release(AKPDMDMOEBL);
		}

		protected override void GHDICDFDIKN(OHLJACBFFMJ KEMFIJPIDNC)
		{
			IDJMEONLMGI = (KEMFIJPIDNC.ECPMNOLFOHM ? KEMFIJPIDNC : JPCDKDEOKMG);
		}

		private void ECFIBGLJHDB(string JDEKGKJGDDC, ref List<int> AKPDMDMOEBL)
		{
			string[] array = JDEKGKJGDDC.Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					AKPDMDMOEBL.Add(result);
				}
			}
		}

		private void KCNFLIGLGHP(string BAALFJFKOCA, out Color DEMILDDLMBN)
		{
			if (!BAALFJFKOCA.StartsWith("#"))
			{
				BAALFJFKOCA = "#" + BAALFJFKOCA;
			}
			ColorUtility.TryParseHtmlString(BAALFJFKOCA, out DEMILDDLMBN);
		}

		private EFHAFGNGNDK OBEKJHLPOOA(string LJOKKHADJFE)
		{
			if (NFLIGMKGBEI == null)
			{
				NFLIGMKGBEI = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(LJOKKHADJFE);
				NFLIGMKGBEI.PADJHECFOCO();
				NFLIGMKGBEI.FENHMIJEFPN(Singleton<INILNBIPACN>.Instance.DKECNKEOGHK, EMHHKPEMBGH: false);
			}
			return NFLIGMKGBEI;
		}

		protected override void IBFLLHDMMKE()
		{
			NFLIGMKGBEI?.BGEOHDGJPOC();
			DOTween.Kill(NMJNHIHFJGO);
			DOTween.Kill(ABICJHJLHCJ);
			UnityEngine.Object.Destroy(OCJJGAOBAFC.gameObject);
			GBPKIOJKBPO.material = LLPLFGIHJJP;
			HBIICEPNCLH.material = MMBEDHBBIDG;
			if (AJKFHOCAGEL != null)
			{
				UnityEngine.Object.Destroy(AJKFHOCAGEL);
			}
			if (BMFFODOANJO != null)
			{
				UnityEngine.Object.Destroy(BMFFODOANJO);
			}
		}

		private static float GFDMEPDIIJE(float OPECJMCDENM, float ILDEBEKHMED)
		{
			if (ILDEBEKHMED <= 0f)
			{
				Debug.LogWarning("MapTo360: maxValue must be greater than zero.");
				return 0f;
			}
			return Mathf.Clamp(OPECJMCDENM, 0f, ILDEBEKHMED) / ILDEBEKHMED * 360f;
		}

		private float FFMNBLGNJML(in List<int> AKPDMDMOEBL, int MNKKAIGENCD)
		{
			if (AKPDMDMOEBL == null || AKPDMDMOEBL.Count == 0)
			{
				return 0f;
			}
			int num = AKPDMDMOEBL.get_Item(AKPDMDMOEBL.Count - 1);
			if (num == 0)
			{
				return 0f;
			}
			return (float)MNKKAIGENCD / (float)num;
		}

		private void KEBGKAJEMGP(string LJOKKHADJFE)
		{
			if (!string.IsNullOrWhiteSpace(LJOKKHADJFE))
			{
				OBEKJHLPOOA(LJOKKHADJFE);
			}
		}

		public override void OOBMAFNFHCM()
		{
			if (JPCDKDEOKMG != null)
			{
				FCHGPGONDMM(JPCDKDEOKMG.MMINIJCHMDB > 0);
				OHLJACBFFMJ jPCDKDEOKMG = JPCDKDEOKMG;
				CIMLEMMOIHL dataById = LKPKEOCIFAI.FMHCNCJCEMH.GetDataById(jPCDKDEOKMG.ILPBKBJOJJO);
				if (dataById != null)
				{
					List<int> AKPDMDMOEBL = ListPool<int>.Get();
					AKPDMDMOEBL.Clear();
					string jDEKGKJGDDC = CBKEHLMAAIF(dataById);
					ECFIBGLJHDB(jDEKGKJGDDC, ref AKPDMDMOEBL);
					float num = FFMNBLGNJML(in AKPDMDMOEBL, jPCDKDEOKMG.MMINIJCHMDB);
					HBIICEPNCLH.fillAmount = num;
					IGPENFOELBO(num, ref AKPDMDMOEBL);
					ACCALENCIHK(num);
					AKPDMDMOEBL.Clear();
					ListPool<int>.Release(AKPDMDMOEBL);
				}
			}
		}

		private void ACCALENCIHK(float EBJKNHPFAMB)
		{
			if (Mathf.Approximately(EBJKNHPFAMB, 1f))
			{
				ALECGJNLLNK.text = "MAX";
				return;
			}
			OHLJACBFFMJ jPCDKDEOKMG = JPCDKDEOKMG;
			ALECGJNLLNK.text = jPCDKDEOKMG.MMINIJCHMDB.ToString();
		}

		public void CENFAKPOOGE()
		{
			NFLIGMKGBEI?.BGEOHDGJPOC();
			NFLIGMKGBEI = null;
		}

		private void IGPENFOELBO(float EBJKNHPFAMB, ref List<int> PACLIKDJLDF)
		{
			if (JPCDKDEOKMG == null)
			{
				return;
			}
			OHLJACBFFMJ jPCDKDEOKMG = JPCDKDEOKMG;
			CIMLEMMOIHL dataById = LKPKEOCIFAI.FMHCNCJCEMH.GetDataById(jPCDKDEOKMG.ILPBKBJOJJO);
			if (dataById != null)
			{
				if (Mathf.Approximately(EBJKNHPFAMB, 1f))
				{
					EOBHELMIIEL.ResetTrigger("Max_FadeOut");
					EOBHELMIIEL.SetTrigger("Max_FadeIn");
				}
				else
				{
					EOBHELMIIEL.ResetTrigger("Max_FadeIn");
					EOBHELMIIEL.SetTrigger("Max_FadeOut");
				}
				EOBHELMIIEL.Update(0f);
				HBIICEPNCLH.material.SetInt("_AngleThreshold", 3);
				GBPKIOJKBPO.material.SetInt("_AngleThreshold", 3);
				int value = ((PACLIKDJLDF.Count != 1) ? PACLIKDJLDF.Count : 0);
				HBIICEPNCLH.material.SetInt("_SplitCount", value);
				GBPKIOJKBPO.material.SetInt("_SplitCount", value);
				int num = PACLIKDJLDF.PIDHLKAKPIE(PACLIKDJLDF.Count - 1, 0);
				float x = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(0, 0), num);
				float y = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(1, 0), num);
				float z = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(2, 0), num);
				float w = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(3, 0), num);
				Vector4 value2 = new Vector4(x, y, z, w);
				float x2 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(4, 0), num);
				float y2 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(5, 0), num);
				float z2 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(6, 0), num);
				float w2 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(7, 0), num);
				Vector4 value3 = new Vector4(x2, y2, z2, w2);
				float x3 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(8, 0), num);
				float y3 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(9, 0), num);
				float z3 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(10, 0), num);
				float w3 = GFDMEPDIIJE(PACLIKDJLDF.PIDHLKAKPIE(11, 0), num);
				Vector4 value4 = new Vector4(x3, y3, z3, w3);
				HBIICEPNCLH.material.SetVector("_SplitAngles0", value2);
				HBIICEPNCLH.material.SetVector("_SplitAngles1", value3);
				HBIICEPNCLH.material.SetVector("_SplitAngles2", value4);
				GBPKIOJKBPO.material.SetVector("_SplitAngles0", value2);
				GBPKIOJKBPO.material.SetVector("_SplitAngles1", value3);
				GBPKIOJKBPO.material.SetVector("_SplitAngles2", value4);
				GCLAMIDCKEG.sprite = APCFNMEIDEM.HJOOAFGFCGB(dataById.DHFDLIIJLKP);
				KCNFLIGLGHP(dataById.KIJAHEMHLMK, out var DEMILDDLMBN);
				HBIICEPNCLH.color = (Mathf.Approximately(EBJKNHPFAMB, 1f) ? Color.white : DEMILDDLMBN);
				JDGPHPHPFGE.color = DEMILDDLMBN;
				IFLPGBBGFBO.color = DEMILDDLMBN;
			}
		}
	}

	private readonly List<BBGNPFOOLHA> LLOKMJLDAHB = new List<BBGNPFOOLHA>();

	private readonly Dictionary<uint, List<StageSide>> PFHAOGJNBIA = new Dictionary<uint, List<StageSide>>();

	private ScrollListChild BPBNPJJHEKA;

	private void FICAECBOHCJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0017: Stack underflow*/ != -58)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ != 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0021: Stack underflow*/ > (int)(short)checked(/*Error near IL_001e: Stack underflow*/ * 7))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void CENFAKPOOGE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (BBGNPFOOLHA item in LLOKMJLDAHB)
		{
			item.FCHGPGONDMM(KGLHBNLBMMA: false);
			item.CENFAKPOOGE();
		}
	}

	private bool NDOLJEAHMHD(StageSide AEDDJEGCEEN, List<StageSide> CBJLNAIEMCE)
	{
		foreach (StageSide item in CBJLNAIEMCE)
		{
			if (AEDDJEGCEEN.HasFlag(item))
			{
				return true;
			}
		}
		return false;
	}

	private List<StageSide> HCHJPBACHGO(string GBIPBOPBIME)
	{
		if (string.IsNullOrWhiteSpace(GBIPBOPBIME))
		{
			return null;
		}
		string[] array = GBIPBOPBIME.Split(FOLNGIKNDAM.DLOCGCPIOLD, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return null;
		}
		List<StageSide> list = new List<StageSide>(array.Length);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (int.TryParse(text, out var result) && Enum.IsDefined(typeof(StageSide), result))
			{
				list.Add((StageSide)result);
			}
			else
			{
				Debug.LogWarning("无效的阵营配置（battle_energ表字段show_faction）：" + text + "，跳过该配置");
			}
		}
		return list;
	}

	public override void OOBMAFNFHCM()
	{
		foreach (KeyValuePair<StageSide, OHLJACBFFMJ> item in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BHOAAGOEDEJ.GIOKHMJOOPM)
		{
			OHLJACBFFMJ value = item.Value;
			if (IGAOGMJDHIL(value))
			{
				PDFLJJPJMOG(value).PKBKGFGNFBL(value);
			}
		}
		LLOKMJLDAHB.HDHBFBKEMND();
	}

	private void MMIMPCDPMME(OHLJACBFFMJ KEMFIJPIDNC)
	{
		BBGNPFOOLHA bBGNPFOOLHA = PDFLJJPJMOG(KEMFIJPIDNC);
		if (KEMFIJPIDNC.BKEPFEAFBCI || KEMFIJPIDNC.ECPMNOLFOHM)
		{
			bBGNPFOOLHA.PKBKGFGNFBL(KEMFIJPIDNC);
			bBGNPFOOLHA.OOBMAFNFHCM();
			bBGNPFOOLHA.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		else
		{
			bBGNPFOOLHA.PKBKGFGNFBL(KEMFIJPIDNC);
			bBGNPFOOLHA.MPNMGCFLNIE();
		}
	}

	private BBGNPFOOLHA PDFLJJPJMOG(OHLJACBFFMJ KEMFIJPIDNC)
	{
		BBGNPFOOLHA bBGNPFOOLHA = ELIDNFBPAMI(KEMFIJPIDNC.ILPBKBJOJJO);
		if (bBGNPFOOLHA == null)
		{
			bBGNPFOOLHA = new BBGNPFOOLHA(BPBNPJJHEKA.AGKMMNILDEP());
			LLOKMJLDAHB.Add(bBGNPFOOLHA);
		}
		return bBGNPFOOLHA;
	}

	private bool IGAOGMJDHIL(OHLJACBFFMJ KEMFIJPIDNC)
	{
		if (KEMFIJPIDNC == null)
		{
			return false;
		}
		if (!PFHAOGJNBIA.TryGetValue(KEMFIJPIDNC.ILPBKBJOJJO, out var value))
		{
			CIMLEMMOIHL dataById = LKPKEOCIFAI.FMHCNCJCEMH.GetDataById(KEMFIJPIDNC.ILPBKBJOJJO);
			if (dataById == null)
			{
				PFHAOGJNBIA.set_Item(KEMFIJPIDNC.ILPBKBJOJJO, (List<StageSide>)null);
			}
			else
			{
				value = HCHJPBACHGO(dataById.JGLDFNJGGBL);
				PFHAOGJNBIA.set_Item(KEMFIJPIDNC.ILPBKBJOJJO, value);
			}
		}
		if (value != null)
		{
			return NDOLJEAHMHD(KEMFIJPIDNC.HPMLIOLJFFH, value);
		}
		return true;
	}

	private BBGNPFOOLHA ELIDNFBPAMI(uint GHOANJEJADK)
	{
		foreach (BBGNPFOOLHA item in LLOKMJLDAHB)
		{
			if (item.MDOEPDEILIN.ILPBKBJOJJO == GHOANJEJADK)
			{
				return item;
			}
		}
		return null;
	}

	protected override void IBFLLHDMMKE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(721u, HLCIJAMNDNI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(722u, FICAECBOHCJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(726u, CENFAKPOOGE);
		LLOKMJLDAHB.HIBOLFFMMNI();
		LLOKMJLDAHB.Clear();
		PFHAOGJNBIA.Clear();
	}

	public POBPPKLICBJ(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BPBNPJJHEKA = IIHMKDNGOAA.GetComponent<ScrollListChild>();
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(721u, HLCIJAMNDNI);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(722u, FICAECBOHCJ);
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(726u, CENFAKPOOGE);
	}

	private void HLCIJAMNDNI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ != checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ == /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0017: Stack underflow*/ != -58)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ != 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0021: Stack underflow*/ > (int)(short)checked(/*Error near IL_001e: Stack underflow*/ * 7))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}

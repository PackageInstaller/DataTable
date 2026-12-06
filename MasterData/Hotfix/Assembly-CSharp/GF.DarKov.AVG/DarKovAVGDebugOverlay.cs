using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using CustomLive2d;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

namespace GF.DarKov.AVG;

public sealed class DarKovAVGDebugOverlay : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private sealed class FCEBKOIHGAE
	{
		private const int BOABLDIIIFF = 3;

		private readonly DarKovAVGDebugOverlay DNCPDCJEAIG;

		private readonly string JHIAEDENAFC;

		private readonly bool FPOJOEIFMDB;

		private readonly RectTransform HFDIDHOHCOL;

		private readonly RectTransform ODHEBIHJFJG;

		private readonly RawImage ODFAHLCHEFD;

		private readonly RawImage HBHNOFNLBOG;

		private readonly int OBBICPDEHIK;

		private readonly Vector2 KKEADAMIEPD;

		private readonly Vector3 DNAGNKKBBGN;

		private GameObject KAIJBONJCBE;

		private Transform MNCBJFHHFDG;

		private Camera IGDNDKGPKKB;

		private RenderTexture FAAOKMBPBPG;

		private GameObject EIEHNBDLOGD;

		private NIJMBBKFCHF PDODLOKIHCM;

		private bool NILGCGJNAFC;

		private int OINDKNFADHA;

		private CustomLive2dMouthController LMPADPJGEDA;

		private CustomLive2dAudioMouthInput PHJHNBOBCJE;

		private CustomLive2dAutoMouthInput DHCJGCGGJLP;

		private CriAtomExOutputAnalyzer IFBGBCANCAL;

		private CriAtomSource CDFPKBJDOKE;

		private Material LFANFKCPHHH;

		private Material KEFAFJKKNDP;

		private string FMNJODDKPCE = string.Empty;

		private float IDCEJGKKOHH;

		private bool IPAPEOBFBCC;

		private bool BJDICMMDAEP;

		private float IBOENLENLNC;

		private float INJONILBHCK;

		private float PEAEILEIEBE;

		private Color AEBGLOLPGKH = PCLLOLKPBJH;

		private Vector2 IJMDLGIGPDA;

		private float FGOHEAEAIAI;

		private float NKPKDEFKMKM;

		private float BCICJBHLIII;

		private float MFOCECHMNIJ;

		private float FGCFKEJMFOC;

		private float EOBNKHIDLGO;

		private bool GEFBIANBFDD;

		private Vector2 LEHIBDGJGLP;

		private Vector2 FJIKJEHNHMC;

		private Vector3 MEBPAGFFPCD;

		private Vector3 IGJMMCHPECO;

		private float NIEEFFKIFFK;

		private float AMOJNBPOGBL;

		private float HBMABMDMNKA;

		private float KHLLGCHOGNA;

		private bool GDDEHCBOCBH;

		private bool EMEKFGGFHKH;

		private bool KIJCPFLJDNI;

		private bool MCPEJKLPAKK;

		private int HIMFPPPECOM;

		private float MMNHOPAMDNO;

		private string DCMHDKCGKEE = string.Empty;

		private string HFPAENGPNFP = string.Empty;

		private bool BAJHANFODFD;

		private Vector4 FCPOBODAJMK;

		private float AOCOEOCBNEE;

		private float PKFMKNICFCI;

		private Vector3 MBHMCOINJCL;

		private float EMNHAEEFIHI;

		private float CELDHEEKJKD;

		private Vector2Int JEFFHHDIBPM;

		private string KONJOGPOBPK = string.Empty;

		private int CJHMLBNAGAH = -1;

		private string JLKFLPPICDO = string.Empty;

		private bool NFPAMIILEBF;

		private List<JHJKNJPLOHO> NABKGHDILJN;

		private int HPDANBNKMDN = -1;

		private int BHFDHGHNMHF;

		private float BLNNEGKBIFG;

		[CompilerGenerated]
		private string FKHLKCHKBEB__BackingField;

		[CompilerGenerated]
		private string FCEGGLKOGOM__BackingField;

		public GameObject EMMIJJBEHFO
		{
			get
			{
				if (!(ODFAHLCHEFD != null))
				{
					return null;
				}
				return ODFAHLCHEFD.gameObject;
			}
		}

		public string AGNKAHGDDOH
		{
			[CompilerGenerated]
			get
			{
				return FKHLKCHKBEB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FKHLKCHKBEB__BackingField = value;
			}
		}

		public string LJADNMHNAMP
		{
			[CompilerGenerated]
			get
			{
				return FCEGGLKOGOM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FCEGGLKOGOM__BackingField = value;
			}
		}

		public GameObject NHIDKNACLDE => EIEHNBDLOGD;

		public bool GHBBPPICJHA => EIEHNBDLOGD != null;

		private static float JHIGPPEHGLA(DarKovAVGCommand IPGDKGJKDNO)
		{
			if (FEGAKPCFNID(IPGDKGJKDNO))
			{
				return Mathf.Max(1f, IPGDKGJKDNO.renderRectWidth) * Mathf.Max(0.01f, (IPGDKGJKDNO.renderTextureScale <= 0f) ? 1f : IPGDKGJKDNO.renderTextureScale);
			}
			return (IPGDKGJKDNO.renderTextureWidth <= 0) ? 1024 : IPGDKGJKDNO.renderTextureWidth;
		}

		private static string PGPCCHOPLGL(DarKovAVGCommand IPGDKGJKDNO)
		{
			return (string.IsNullOrWhiteSpace(IPGDKGJKDNO.advPattern) ? IPGDKGJKDNO.expression : IPGDKGJKDNO.advPattern)?.Trim() ?? string.Empty;
		}

		public void NMEDOGEHNGA(float PHLIBECGKMO)
		{
			if (GDDEHCBOCBH || EMEKFGGFHKH || KIJCPFLJDNI)
			{
				HBMABMDMNKA += Mathf.Max(0f, PHLIBECGKMO);
				float num = ((KHLLGCHOGNA <= 0f) ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(HBMABMDMNKA / KHLLGCHOGNA)));
				if (GDDEHCBOCBH)
				{
					HFDIDHOHCOL.anchoredPosition = Vector2.Lerp(LEHIBDGJGLP, FJIKJEHNHMC, num);
				}
				if (EMEKFGGFHKH)
				{
					HFDIDHOHCOL.localScale = Vector3.Lerp(MEBPAGFFPCD, IGJMMCHPECO, num);
				}
				if (KIJCPFLJDNI)
				{
					Color color = ODFAHLCHEFD.color;
					color.a = Mathf.Lerp(NIEEFFKIFFK, AMOJNBPOGBL, num);
					ODFAHLCHEFD.color = color;
				}
				if (num >= 1f)
				{
					HPLOEBCCNDO();
				}
			}
		}

		private static bool GCCFHCIBJNK(Vector3 MDANKFBCFDK, Vector3 KOKKONFAHHP)
		{
			if (Mathf.Approximately(MDANKFBCFDK.x, KOKKONFAHHP.x) && Mathf.Approximately(MDANKFBCFDK.y, KOKKONFAHHP.y))
			{
				return Mathf.Approximately(MDANKFBCFDK.z, KOKKONFAHHP.z);
			}
			return false;
		}

		private static float GCOABEJMHDD(DarKovAVGCommand IPGDKGJKDNO)
		{
			if (FEGAKPCFNID(IPGDKGJKDNO))
			{
				return Mathf.Max(1f, IPGDKGJKDNO.renderRectHeight) * Mathf.Max(0.01f, (IPGDKGJKDNO.renderTextureScale <= 0f) ? 1f : IPGDKGJKDNO.renderTextureScale);
			}
			return (IPGDKGJKDNO.renderTextureHeight <= 0) ? 1024 : IPGDKGJKDNO.renderTextureHeight;
		}

		public void BOCBHOJNNHF()
		{
			if (!(KAIJBONJCBE == null))
			{
				Transform transform = KAIJBONJCBE.transform;
				Vector3 vector = ((transform.parent != null) ? transform.parent.lossyScale : Vector3.one);
				transform.localScale = new Vector3(MCMBKMLICKE(vector.x), MCMBKMLICKE(vector.y), MCMBKMLICKE(vector.z));
				transform.rotation = Quaternion.identity;
				transform.position = new Vector3(10000f + (FPOJOEIFMDB ? 0f : 100f), 0f, 0f);
			}
		}

		public void CGMPAAHDOJP()
		{
			if (MCPEJKLPAKK && !(EIEHNBDLOGD == null) && !(IGDNDKGPKKB == null))
			{
				HIMFPPPECOM++;
				if (EMODBFIAIMD(out var FOIIFIGFMDJ))
				{
					KCONDIEFFGL(FOIIFIGFMDJ);
				}
				else if (HIMFPPPECOM >= 3)
				{
					UnityEngine.Debug.LogWarning("[DarKovAVG] Live2D 可见边界计算失败，使用 Adv 默认取景 slot=" + JHIAEDENAFC + ", character=" + AGNKAHGDDOH);
					KCONDIEFFGL(0f);
				}
			}
		}

		private void PGCLLJALENP()
		{
			MCPEJKLPAKK = true;
			HIMFPPPECOM = 0;
			MMNHOPAMDNO = 0f;
			GPCPKICJOPP();
			ODFAHLCHEFD.gameObject.SetActive(value: false);
		}

		public void BNOEJEOFLMI(float MKLGCENPBKL, float FIKGBNBAOAI, float POCDAAGHMCP, float JHEENGKIABB, int GAEBINCMKIO)
		{
			NDEPLDIBLCL();
			IJMDLGIGPDA = HFDIDHOHCOL.anchoredPosition;
			FGOHEAEAIAI = Mathf.Max(0.01f, MKLGCENPBKL);
			NKPKDEFKMKM = ((GAEBINCMKIO <= 0) ? float.PositiveInfinity : (FGOHEAEAIAI * (float)GAEBINCMKIO));
			BCICJBHLIII = Mathf.Max(0.016f, FIKGBNBAOAI);
			MFOCECHMNIJ = 0f;
			FGCFKEJMFOC = Mathf.Abs(POCDAAGHMCP);
			EOBNKHIDLGO = Mathf.Abs(JHEENGKIABB);
			GEFBIANBFDD = true;
		}

		public void OAHJBCCEDKP()
		{
			NABKGHDILJN = null;
			HPDANBNKMDN = -1;
			BHFDHGHNMHF = 0;
			BLNNEGKBIFG = 0f;
		}

		public void JFHMLEBGAKL(Vector2 OPADFCOKLIM, float MKLGCENPBKL)
		{
			FJIKJEHNHMC = HFDIDHOHCOL.anchoredPosition;
			LEHIBDGJGLP = IJMDLGIGPDA + OPADFCOKLIM;
			HFDIDHOHCOL.anchoredPosition = LEHIBDGJGLP;
			DKHJILKPBMA(MKLGCENPBKL);
			GDDEHCBOCBH = true;
		}

		private static bool FEGAKPCFNID(DarKovAVGCommand IPGDKGJKDNO)
		{
			if (IPGDKGJKDNO != null)
			{
				if (!(IPGDKGJKDNO.renderRectWidth > 0f))
				{
					return IPGDKGJKDNO.renderRectHeight > 0f;
				}
				return true;
			}
			return false;
		}

		public void LPEPMCHJHGC(float NCAKKBGLALN, float MKLGCENPBKL)
		{
			NIEEFFKIFFK = ODFAHLCHEFD.color.a;
			AMOJNBPOGBL = Mathf.Clamp01(NCAKKBGLALN);
			AEBGLOLPGKH.a = AMOJNBPOGBL;
			DKHJILKPBMA(MKLGCENPBKL);
			KIJCPFLJDNI = true;
		}

		public void AOMCEFDJCLN(Vector2 NLEPJEHDPIN, float MKLGCENPBKL)
		{
			IGJMMCHPECO = HFDIDHOHCOL.localScale;
			MEBPAGFFPCD = new Vector3(Mathf.Max(0f, NLEPJEHDPIN.x), Mathf.Max(0f, NLEPJEHDPIN.y), 1f);
			HFDIDHOHCOL.localScale = MEBPAGFFPCD;
			DKHJILKPBMA(MKLGCENPBKL);
			EMEKFGGFHKH = true;
		}

		private void GGFALJIEIBI()
		{
			LMPADPJGEDA = PDODLOKIHCM.AHAGKCAHNIN;
			PHJHNBOBCJE = PDODLOKIHCM.PGKEDIPBHFK;
			DHCJGCGGJLP = PDODLOKIHCM.NEKKNDBAPCJ;
		}

		public void BIGMFEBDOHO(CriAtomSource FBFJCFJIMBJ)
		{
			BKDDLNHKCCM();
			if (!(LMPADPJGEDA == null) && !(FBFJCFJIMBJ == null))
			{
				if (DHCJGCGGJLP != null)
				{
					DHCJGCGGJLP.enabled = false;
				}
				if (PHJHNBOBCJE != null)
				{
					PHJHNBOBCJE.enabled = false;
				}
				CriAtomExOutputAnalyzer.Config config = new CriAtomExOutputAnalyzer.Config
				{
					enableLevelmeter = true,
					numCapturedPcmSamples = 2048
				};
				IFBGBCANCAL = new CriAtomExOutputAnalyzer(config);
				CDFPKBJDOKE = FBFJCFJIMBJ;
				CDFPKBJDOKE.AttachToAnalyzer(IFBGBCANCAL);
				IBOENLENLNC = 0f;
				INJONILBHCK = 0f;
				PEAEILEIEBE = 0f;
				PDODLOKIHCM.EKJDNDKOBHC(NABNPGELLIP: true);
			}
		}

		private void GPCPKICJOPP()
		{
			if (!(ODHEBIHJFJG == null) && !(HFDIDHOHCOL == null))
			{
				ODHEBIHJFJG.anchoredPosition = new Vector2(0f, (0f - MMNHOPAMDNO) * Mathf.Max(0f, HFDIDHOHCOL.rect.height));
			}
		}

		public void FDNEIHLKGGJ()
		{
			DarKovAVGShaderTween.ONDBKMNLPHI(EMMIJJBEHFO);
			if (GDDEHCBOCBH || EMEKFGGFHKH || KIJCPFLJDNI)
			{
				HBMABMDMNKA = KHLLGCHOGNA;
				NMEDOGEHNGA(0f);
			}
		}

		public bool KNFFMILJLHG(string IPCJDOKIDCP, out string PGJKIKKCAPJ)
		{
			PGJKIKKCAPJ = string.Empty;
			if (KEFAFJKKNDP != null && string.Equals(FMNJODDKPCE, IPCJDOKIDCP, StringComparison.OrdinalIgnoreCase) && HBHNOFNLBOG.texture == FAAOKMBPBPG)
			{
				return true;
			}
			DCHCAENKJLF();
			if (string.IsNullOrWhiteSpace(IPCJDOKIDCP))
			{
				PGJKIKKCAPJ = "Live2D 通讯特效材质路径为空 slot=" + JHIAEDENAFC;
				return false;
			}
			LFANFKCPHHH = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(IPCJDOKIDCP);
			if (LFANFKCPHHH == null)
			{
				PGJKIKKCAPJ = "Live2D 通讯特效材质加载失败 path=" + IPCJDOKIDCP;
				return false;
			}
			KEFAFJKKNDP = new Material(LFANFKCPHHH)
			{
				name = LFANFKCPHHH.name + "_" + JHIAEDENAFC + "_Instance"
			};
			if (KEFAFJKKNDP.HasProperty("_MainColor"))
			{
				KEFAFJKKNDP.SetColor("_MainColor", EGEKMMDHLGO.ODGCLPGNFJB);
			}
			HBHNOFNLBOG.texture = FAAOKMBPBPG;
			HBHNOFNLBOG.material = KEFAFJKKNDP;
			HBHNOFNLBOG.color = new Color(1f, 1f, 1f, 0f);
			HBHNOFNLBOG.gameObject.SetActive(!NILGCGJNAFC);
			FMNJODDKPCE = IPCJDOKIDCP;
			IDCEJGKKOHH = 0f;
			IPAPEOBFBCC = true;
			AEBGLOLPGKH = PAOGOHCIPKE(BJDICMMDAEP);
			ODFAHLCHEFD.color = AEBGLOLPGKH;
			return true;
		}

		public void EJICLOFECOB(float? FBLKFLFEGKO, float? AKLJBIAOCOD, float MKLGCENPBKL)
		{
			MEBPAGFFPCD = HFDIDHOHCOL.localScale;
			IGJMMCHPECO = new Vector3(FBLKFLFEGKO.HasValue ? Mathf.Max(0f, FBLKFLFEGKO.Value) : MEBPAGFFPCD.x, AKLJBIAOCOD.HasValue ? Mathf.Max(0f, AKLJBIAOCOD.Value) : MEBPAGFFPCD.y, MEBPAGFFPCD.z);
			DKHJILKPBMA(MKLGCENPBKL);
			EMEKFGGFHKH = true;
		}

		public void BKDDLNHKCCM(bool HMNFEPEIKIO = true)
		{
			if (PHJHNBOBCJE != null)
			{
				PHJHNBOBCJE.enabled = false;
				PHJHNBOBCJE.PGKEDIPBHFK = null;
			}
			if (CDFPKBJDOKE != null && IFBGBCANCAL != null)
			{
				try
				{
					CDFPKBJDOKE.DetachFromAnalyzer(IFBGBCANCAL);
				}
				catch (Exception)
				{
				}
			}
			IFBGBCANCAL?.Dispose();
			IFBGBCANCAL = null;
			CDFPKBJDOKE = null;
			IBOENLENLNC = 0f;
			INJONILBHCK = 0f;
			PEAEILEIEBE = 0f;
			if (DHCJGCGGJLP != null)
			{
				DHCJGCGGJLP.enabled = false;
			}
			if (HMNFEPEIKIO)
			{
				PDODLOKIHCM?.EKJDNDKOBHC(NABNPGELLIP: false);
			}
		}

		public void NDEPLDIBLCL()
		{
			if (GEFBIANBFDD && HFDIDHOHCOL != null)
			{
				HFDIDHOHCOL.anchoredPosition = IJMDLGIGPDA;
			}
			GEFBIANBFDD = false;
		}

		private void FNJEGBGIJFP(DarKovAVGCommand IPGDKGJKDNO, bool IKBFJJGLFNH)
		{
			if (!(MNCBJFHHFDG == null))
			{
				if (!IKBFJJGLFNH)
				{
					MNCBJFHHFDG.localPosition = Vector3.zero;
					MNCBJFHHFDG.localRotation = Quaternion.identity;
					MNCBJFHHFDG.localScale = Vector3.one;
				}
				else
				{
					float num = Mathf.Max(0.01f, (IPGDKGJKDNO.advScale <= 0f) ? 1f : IPGDKGJKDNO.advScale);
					MNCBJFHHFDG.localPosition = new Vector3((0f - IPGDKGJKDNO.renderRectX) / 100f, (0f - IPGDKGJKDNO.renderRectY) / 100f, 0f);
					MNCBJFHHFDG.localRotation = Quaternion.identity;
					MNCBJFHHFDG.localScale = Vector3.one * (num / 100f);
				}
			}
		}

		private static bool KHJMECKLPGG(float IMBDBDFDNLH)
		{
			if (!float.IsNaN(IMBDBDFDNLH))
			{
				return !float.IsInfinity(IMBDBDFDNLH);
			}
			return false;
		}

		private static bool GCCFHCIBJNK(Vector4 MDANKFBCFDK, Vector4 KOKKONFAHHP)
		{
			if (Mathf.Approximately(MDANKFBCFDK.x, KOKKONFAHHP.x) && Mathf.Approximately(MDANKFBCFDK.y, KOKKONFAHHP.y) && Mathf.Approximately(MDANKFBCFDK.z, KOKKONFAHHP.z))
			{
				return Mathf.Approximately(MDANKFBCFDK.w, KOKKONFAHHP.w);
			}
			return false;
		}

		private static float PAPNEELBOGO(DarKovAVGCommand IPGDKGJKDNO)
		{
			if (FEGAKPCFNID(IPGDKGJKDNO))
			{
				float num = ((IPGDKGJKDNO.renderRectHeight > 0f) ? IPGDKGJKDNO.renderRectHeight : 1024f);
				return Mathf.Max(0.01f, num / 100f * 0.5f);
			}
			if (!(IPGDKGJKDNO.cameraOrthographicSize <= 0f))
			{
				return IPGDKGJKDNO.cameraOrthographicSize;
			}
			return 1.15f;
		}

		public FCEBKOIHGAE(DarKovAVGDebugOverlay AGFOOEIJDHF, string BFGHLAPMFDM, RectTransform BDMBPLGJLBB, bool OCIDBBHAIGP)
		{
			DNCPDCJEAIG = AGFOOEIJDHF;
			JHIAEDENAFC = BFGHLAPMFDM;
			FPOJOEIFMDB = OCIDBBHAIGP;
			OBBICPDEHIK = DLPEADBMAJF();
			HFDIDHOHCOL = BDMBPLGJLBB;
			KKEADAMIEPD = BDMBPLGJLBB.anchoredPosition;
			DNAGNKKBBGN = BDMBPLGJLBB.localScale;
			IJMDLGIGPDA = KKEADAMIEPD;
			GameObject gameObject = new GameObject("Live2D_" + BFGHLAPMFDM + "_Render", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
			ODHEBIHJFJG = (RectTransform)gameObject.transform;
			ODHEBIHJFJG.SetParent(BDMBPLGJLBB, worldPositionStays: false);
			ODFAHLCHEFD = gameObject.GetComponent<RawImage>();
			ODFAHLCHEFD.color = PCLLOLKPBJH;
			ODFAHLCHEFD.raycastTarget = false;
			ODFAHLCHEFD.gameObject.SetActive(value: false);
			GameObject gameObject2 = new GameObject("Live2D_" + BFGHLAPMFDM + "_CommunicationEffect", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
			RectTransform rectTransform = (RectTransform)gameObject2.transform;
			rectTransform.SetParent(ODHEBIHJFJG, worldPositionStays: false);
			JNBLJPKPKDA(rectTransform, 0f, 0f, 0f, 0f);
			HBHNOFNLBOG = gameObject2.GetComponent<RawImage>();
			HBHNOFNLBOG.color = Color.clear;
			HBHNOFNLBOG.raycastTarget = false;
			HBHNOFNLBOG.gameObject.SetActive(value: false);
		}

		private void OBJJOEIKNEL(string IMBDBDFDNLH)
		{
			OAHJBCCEDKP();
			if (!EOKNGDNNOPM.FOAONKGEGFK(IMBDBDFDNLH, out var JMAFPFLOEDO, out var PGJKIKKCAPJ))
			{
				throw new InvalidOperationException("Live2D 表情序列无效: " + PGJKIKKCAPJ);
			}
			if (JMAFPFLOEDO.Count != 0)
			{
				int num = (string.Equals(JMAFPFLOEDO.get_Item(0).LOPIOJPHBAN, KONJOGPOBPK, StringComparison.OrdinalIgnoreCase) ? CJHMLBNAGAH : (-1));
				for (int i = 0; i < JMAFPFLOEDO.Count; i++)
				{
					PDODLOKIHCM.CFJPDAPLDJA(JMAFPFLOEDO.get_Item(i).LOPIOJPHBAN, (i == 0) ? num : (-1));
				}
				HPDANBNKMDN = num;
				NABKGHDILJN = JMAFPFLOEDO;
				HAHCCLBFKKH();
			}
		}

		private void ENMECCIOGPM(DarKovAVGCommand IPGDKGJKDNO)
		{
			PFJJBKMHGEO();
			int width = Mathf.Clamp(Mathf.RoundToInt(JHIGPPEHGLA(IPGDKGJKDNO)), 64, 4096);
			int height = Mathf.Clamp(Mathf.RoundToInt(GCOABEJMHDD(IPGDKGJKDNO)), 64, 4096);
			FAAOKMBPBPG = new RenderTexture(width, height, 16, RenderTextureFormat.ARGB32)
			{
				name = "DarKovAVG_Live2D_" + JHIAEDENAFC + "_RT"
			};
			FAAOKMBPBPG.Create();
			if (IGDNDKGPKKB != null)
			{
				IGDNDKGPKKB.targetTexture = FAAOKMBPBPG;
				IGDNDKGPKKB.enabled = true;
			}
		}

		public void GINLOPPCLKJ(string OCMDNBHCBEH)
		{
			OAHJBCCEDKP();
			KDDAABIBIPD(OCMDNBHCBEH, -1);
		}

		private bool CLHAOPENJEE(out float CIKPCHLJHCP)
		{
			CIKPCHLJHCP = 0.5f;
			if (IGDNDKGPKKB == null || !CDIJOKJLJBN(out var DFADCJIPDON))
			{
				return false;
			}
			Vector3 vector = IGDNDKGPKKB.WorldToViewportPoint(new Vector3(DFADCJIPDON.min.x, DFADCJIPDON.center.y, DFADCJIPDON.center.z));
			Vector3 vector2 = IGDNDKGPKKB.WorldToViewportPoint(new Vector3(DFADCJIPDON.max.x, DFADCJIPDON.center.y, DFADCJIPDON.center.z));
			if (!KHJMECKLPGG(vector.x) || !KHJMECKLPGG(vector2.x) || vector.z <= 0f || vector2.z <= 0f)
			{
				return false;
			}
			float num = Mathf.Clamp01(Mathf.Min(vector.x, vector2.x));
			float num2 = Mathf.Clamp01(Mathf.Max(vector.x, vector2.x));
			CIKPCHLJHCP = (num + num2) * 0.5f;
			return true;
		}

		private static Vector3 PLJNMNBFJPI(DarKovAVGCommand IPGDKGJKDNO)
		{
			return new Vector3(IPGDKGJKDNO.modelX, IPGDKGJKDNO.modelY, IPGDKGJKDNO.modelZ);
		}

		private void HKBAFMBNGMN(DarKovAVGCommand IPGDKGJKDNO, bool IKBFJJGLFNH)
		{
			if (IKBFJJGLFNH)
			{
				ODHEBIHJFJG.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(1f, IPGDKGJKDNO.renderRectWidth));
				ODHEBIHJFJG.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(1f, IPGDKGJKDNO.renderRectHeight));
			}
		}

		public bool MKFAGKHNEND(RectTransform NNBBCNJPFJK, out float LLJHPMJBHMP)
		{
			LLJHPMJBHMP = 0f;
			if (HFDIDHOHCOL == null || NNBBCNJPFJK == null)
			{
				return false;
			}
			float CIKPCHLJHCP = 0.5f;
			CLHAOPENJEE(out CIKPCHLJHCP);
			Rect rect = ODHEBIHJFJG.rect;
			Vector3 position = new Vector3(Mathf.Lerp(rect.xMin, rect.xMax, CIKPCHLJHCP), rect.center.y, 0f);
			Vector3 position2 = ODHEBIHJFJG.TransformPoint(position);
			LLJHPMJBHMP = NNBBCNJPFJK.InverseTransformPoint(position2).x;
			return true;
		}

		private void PGJGMJANDMD(DarKovAVGCommand IPGDKGJKDNO)
		{
			if (KAIJBONJCBE == null)
			{
				KAIJBONJCBE = new GameObject("Live2DStage_" + JHIAEDENAFC);
				KAIJBONJCBE.transform.SetParent(DNCPDCJEAIG.transform, worldPositionStays: false);
			}
			BOCBHOJNNHF();
			if (MNCBJFHHFDG == null)
			{
				GameObject gameObject = new GameObject("Live2DModelLayout_" + JHIAEDENAFC);
				MNCBJFHHFDG = gameObject.transform;
				MNCBJFHHFDG.SetParent(KAIJBONJCBE.transform, worldPositionStays: false);
			}
			BFBADCOFBBE(KAIJBONJCBE, OBBICPDEHIK);
			if (IGDNDKGPKKB == null)
			{
				GameObject gameObject2 = new GameObject("Live2DCamera_" + JHIAEDENAFC);
				gameObject2.transform.SetParent(KAIJBONJCBE.transform, worldPositionStays: false);
				gameObject2.transform.localPosition = new Vector3(0f, 0f, -10f);
				IGDNDKGPKKB = gameObject2.AddComponent<Camera>();
				IGDNDKGPKKB.clearFlags = CameraClearFlags.Color;
				IGDNDKGPKKB.backgroundColor = Color.clear;
				IGDNDKGPKKB.orthographic = true;
				IGDNDKGPKKB.nearClipPlane = 0.01f;
				IGDNDKGPKKB.farClipPlane = 100f;
				IGDNDKGPKKB.allowHDR = false;
				IGDNDKGPKKB.enabled = false;
			}
			IGDNDKGPKKB.cullingMask = 1 << OBBICPDEHIK;
			IGDNDKGPKKB.orthographicSize = PAPNEELBOGO(IPGDKGJKDNO);
		}

		private static int DLPEADBMAJF()
		{
			int num = LayerMask.NameToLayer("UI");
			if (num >= 0)
			{
				return num;
			}
			return 0;
		}

		public void FAGBGLMGPPH(Vector2 OPADFCOKLIM, float MKLGCENPBKL)
		{
			LEHIBDGJGLP = HFDIDHOHCOL.anchoredPosition;
			FJIKJEHNHMC = IJMDLGIGPDA + OPADFCOKLIM;
			DKHJILKPBMA(MKLGCENPBKL);
			GDDEHCBOCBH = true;
		}

		public void NHFLCGDIOHO(float PHLIBECGKMO)
		{
			if (IFBGBCANCAL != null && !(CDFPKBJDOKE == null) && !(LMPADPJGEDA == null))
			{
				IBOENLENLNC += PHLIBECGKMO;
				float num = ((PHJHNBOBCJE != null) ? Mathf.Max(0.01f, PHJHNBOBCJE.DeltaTime) : 0.15f);
				if (!(IBOENLENLNC < num))
				{
					IBOENLENLNC = 0f;
					float num2 = ((PHJHNBOBCJE != null) ? PHJHNBOBCJE.Gain : 1f);
					float num3 = ((PHJHNBOBCJE != null) ? PHJHNBOBCJE.Smoothing : 0.15f);
					float target = Mathf.Clamp01(IFBGBCANCAL.GetRms(0) * num2);
					target = Mathf.SmoothDamp(INJONILBHCK, target, ref PEAEILEIEBE, Mathf.Max(0.01f, num3 * 0.1f));
					LMPADPJGEDA.MouthOpening = target;
					INJONILBHCK = target;
				}
			}
		}

		public void FJCKNDEFDKB(DarKovAVGCommand IPGDKGJKDNO, string IPHKEPIABKB)
		{
			BNMIMODLHDJ();
			bool flag = FEGAKPCFNID(IPGDKGJKDNO);
			HKBAFMBNGMN(IPGDKGJKDNO, flag);
			PGJGMJANDMD(IPGDKGJKDNO);
			ENMECCIOGPM(IPGDKGJKDNO);
			FNJEGBGIJFP(IPGDKGJKDNO, flag);
			Transform nMMILDIJDLE = (flag ? MNCBJFHHFDG : KAIJBONJCBE.transform);
			if (DNCPDCJEAIG.FDANKIADLKG == null)
			{
				DNCPDCJEAIG.FDANKIADLKG = DarKovAVGCustomLive2dSession.CGMPJKBBACA();
			}
			EIEHNBDLOGD = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(IPHKEPIABKB, nMMILDIJDLE);
			if (EIEHNBDLOGD == null)
			{
				throw new InvalidOperationException("Live2D prefab 加载失败 path=" + IPHKEPIABKB);
			}
			if (!flag)
			{
				EIEHNBDLOGD.transform.localPosition = PLJNMNBFJPI(IPGDKGJKDNO);
				EIEHNBDLOGD.transform.localScale = BEOMFILDBPB(IPGDKGJKDNO);
			}
			BFBADCOFBBE(EIEHNBDLOGD, OBBICPDEHIK);
			PDODLOKIHCM = new NIJMBBKFCHF(EIEHNBDLOGD);
			OINDKNFADHA = Time.frameCount;
			NILGCGJNAFC = true;
			PDODLOKIHCM.GINLOPPCLKJ(string.IsNullOrWhiteSpace(IPGDKGJKDNO.advPattern) ? IPGDKGJKDNO.expression : IPGDKGJKDNO.advPattern, IPGDKGJKDNO.expressionIndex);
			PDODLOKIHCM.BOFEPGOECPL(IPGDKGJKDNO.motion, IPGDKGJKDNO.motionLoop);
			PPOPJNABLEA(IPGDKGJKDNO, IPHKEPIABKB, flag);
			OBJJOEIKNEL(IPGDKGJKDNO.expressionSequence);
			GGFALJIEIBI();
			BKDDLNHKCCM();
			AGNKAHGDDOH = IPGDKGJKDNO.advCharacterName ?? string.Empty;
			LJADNMHNAMP = IPGDKGJKDNO.advNameText ?? string.Empty;
			ODFAHLCHEFD.texture = FAAOKMBPBPG;
			BJDICMMDAEP = false;
			ODFAHLCHEFD.color = PCLLOLKPBJH;
			AEBGLOLPGKH = PCLLOLKPBJH;
			ODFAHLCHEFD.gameObject.SetActive(value: false);
		}

		private bool BDNFKIFGKMN(DarKovAVGCommand IPGDKGJKDNO, string IPHKEPIABKB)
		{
			if (EIEHNBDLOGD == null || IPGDKGJKDNO == null || !string.Equals(DCMHDKCGKEE, IPHKEPIABKB, StringComparison.OrdinalIgnoreCase) || !string.Equals(HFPAENGPNFP, IPGDKGJKDNO.advCharacterName ?? string.Empty, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			bool flag = FEGAKPCFNID(IPGDKGJKDNO);
			if (BAJHANFODFD != flag)
			{
				return false;
			}
			if (flag)
			{
				if (GCCFHCIBJNK(FCPOBODAJMK, new Vector4(IPGDKGJKDNO.renderRectX, IPGDKGJKDNO.renderRectY, IPGDKGJKDNO.renderRectWidth, IPGDKGJKDNO.renderRectHeight)) && Mathf.Approximately(AOCOEOCBNEE, IPGDKGJKDNO.renderTextureScale))
				{
					return Mathf.Approximately(PKFMKNICFCI, IPGDKGJKDNO.advScale);
				}
				return false;
			}
			if (GCCFHCIBJNK(MBHMCOINJCL, new Vector3(IPGDKGJKDNO.modelX, IPGDKGJKDNO.modelY, IPGDKGJKDNO.modelZ)) && Mathf.Approximately(EMNHAEEFIHI, IPGDKGJKDNO.scale) && Mathf.Approximately(CELDHEEKJKD, IPGDKGJKDNO.cameraOrthographicSize))
			{
				return JEFFHHDIBPM == new Vector2Int(IPGDKGJKDNO.renderTextureWidth, IPGDKGJKDNO.renderTextureHeight);
			}
			return false;
		}

		private static float MCMBKMLICKE(float IMBDBDFDNLH)
		{
			if (!(Mathf.Abs(IMBDBDFDNLH) > 1E-05f))
			{
				return 1f;
			}
			return 1f / IMBDBDFDNLH;
		}

		public void IGLNKPCMODL()
		{
			if (!NILGCGJNAFC || EIEHNBDLOGD == null || Time.frameCount <= OINDKNFADHA || !EIEHNBDLOGD.activeInHierarchy)
			{
				return;
			}
			try
			{
				PDODLOKIHCM.DKPNPNLCNPB();
				NILGCGJNAFC = false;
				if (BAJHANFODFD)
				{
					PGCLLJALENP();
				}
				else
				{
					ODFAHLCHEFD.gameObject.SetActive(value: true);
				}
				if (KEFAFJKKNDP != null)
				{
					HBHNOFNLBOG.gameObject.SetActive(value: true);
				}
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[DarKovAVG] Live2D 初始化失败 slot={JHIAEDENAFC}, path={DCMHDKCGKEE}\n{arg}");
				BNMIMODLHDJ();
				FCEBKOIHGAE kIAEPCAHCEO = DNCPDCJEAIG.KIAEPCAHCEO;
				if (kIAEPCAHCEO == null || !kIAEPCAHCEO.GHBBPPICJHA)
				{
					FCEBKOIHGAE kNMGJAKIKMH = DNCPDCJEAIG.KNMGJAKIKMH;
					if (kNMGJAKIKMH == null || !kNMGJAKIKMH.GHBBPPICJHA)
					{
						DNCPDCJEAIG.FAGMPMCOPHF();
					}
				}
			}
		}

		private void PFJJBKMHGEO()
		{
			if (IGDNDKGPKKB != null)
			{
				IGDNDKGPKKB.enabled = false;
				IGDNDKGPKKB.targetTexture = null;
			}
			if (!(FAAOKMBPBPG == null))
			{
				FAAOKMBPBPG.Release();
				IGCJAKDKJNG(FAAOKMBPBPG);
				FAAOKMBPBPG = null;
			}
		}

		private bool EMODBFIAIMD(out float FOIIFIGFMDJ)
		{
			FOIIFIGFMDJ = 0f;
			if (!CDIJOKJLJBN(out var DFADCJIPDON))
			{
				return false;
			}
			Vector3 position = new Vector3(DFADCJIPDON.center.x, DFADCJIPDON.min.y, DFADCJIPDON.center.z);
			Vector3 vector = IGDNDKGPKKB.WorldToViewportPoint(position);
			if (!KHJMECKLPGG(vector.y) || vector.z <= 0f)
			{
				return false;
			}
			FOIIFIGFMDJ = Mathf.Clamp01(vector.y);
			return true;
		}

		private Color PAOGOHCIPKE(bool POGANAJEJPK)
		{
			if (KEFAFJKKNDP == null)
			{
				if (!POGANAJEJPK)
				{
					return PCLLOLKPBJH;
				}
				return JDCFKAEEABO;
			}
			if (!POGANAJEJPK)
			{
				return DAELHIAJEFH;
			}
			return DAELHIAJEFH * AIJENHKILOD;
		}

		public void GCBAHENPKIN(float PHLIBECGKMO)
		{
			if (NABKGHDILJN != null && BHFDHGHNMHF < NABKGHDILJN.Count && !(EIEHNBDLOGD == null))
			{
				BLNNEGKBIFG += Mathf.Max(0f, PHLIBECGKMO);
				HAHCCLBFKKH();
			}
		}

		private void MNFKACODLFF()
		{
			if (!(HFDIDHOHCOL == null))
			{
				HFDIDHOHCOL.anchoredPosition = KKEADAMIEPD;
				HFDIDHOHCOL.localScale = DNAGNKKBBGN;
				IJMDLGIGPDA = KKEADAMIEPD;
			}
		}

		private void GPHLPGPMBIM()
		{
			DCMHDKCGKEE = string.Empty;
			HFPAENGPNFP = string.Empty;
			BAJHANFODFD = false;
			FCPOBODAJMK = Vector4.zero;
			AOCOEOCBNEE = 0f;
			PKFMKNICFCI = 0f;
			MBHMCOINJCL = Vector3.zero;
			EMNHAEEFIHI = 0f;
			CELDHEEKJKD = 0f;
			JEFFHHDIBPM = Vector2Int.zero;
			KONJOGPOBPK = string.Empty;
			CJHMLBNAGAH = -1;
			JLKFLPPICDO = string.Empty;
			NFPAMIILEBF = false;
		}

		public bool DFNBBNLPCJJ(DarKovAVGCommand IPGDKGJKDNO, string IPHKEPIABKB)
		{
			if (!BDNFKIFGKMN(IPGDKGJKDNO, IPHKEPIABKB))
			{
				return false;
			}
			string text = PGPCCHOPLGL(IPGDKGJKDNO);
			if (CJHMLBNAGAH != IPGDKGJKDNO.expressionIndex || !string.Equals(KONJOGPOBPK, text, StringComparison.OrdinalIgnoreCase))
			{
				PDODLOKIHCM.GINLOPPCLKJ(text, IPGDKGJKDNO.expressionIndex);
				KONJOGPOBPK = text;
				CJHMLBNAGAH = IPGDKGJKDNO.expressionIndex;
			}
			string text2 = IPGDKGJKDNO.motion?.Trim() ?? string.Empty;
			if (NFPAMIILEBF != IPGDKGJKDNO.motionLoop || !string.Equals(JLKFLPPICDO, text2, StringComparison.OrdinalIgnoreCase))
			{
				PDODLOKIHCM.BOFEPGOECPL(text2, IPGDKGJKDNO.motionLoop);
				JLKFLPPICDO = text2;
				NFPAMIILEBF = IPGDKGJKDNO.motionLoop;
			}
			AGNKAHGDDOH = IPGDKGJKDNO.advCharacterName ?? string.Empty;
			LJADNMHNAMP = IPGDKGJKDNO.advNameText ?? string.Empty;
			OBJJOEIKNEL(IPGDKGJKDNO.expressionSequence);
			return true;
		}

		private void KDDAABIBIPD(string OCMDNBHCBEH, int DDAOIHHCADB)
		{
			string text = OCMDNBHCBEH?.Trim() ?? string.Empty;
			if (!string.Equals(KONJOGPOBPK, text, StringComparison.OrdinalIgnoreCase) || (DDAOIHHCADB >= 0 && CJHMLBNAGAH != DDAOIHHCADB))
			{
				PDODLOKIHCM.GINLOPPCLKJ(text, DDAOIHHCADB);
				KONJOGPOBPK = text;
				CJHMLBNAGAH = DDAOIHHCADB;
			}
		}

		public void FDKFONNOPEB(float PHLIBECGKMO)
		{
			if (!GEFBIANBFDD || !GHBBPPICJHA)
			{
				return;
			}
			if (!float.IsPositiveInfinity(NKPKDEFKMKM))
			{
				NKPKDEFKMKM -= PHLIBECGKMO;
				if (NKPKDEFKMKM <= 0f)
				{
					NDEPLDIBLCL();
					return;
				}
			}
			MFOCECHMNIJ -= PHLIBECGKMO;
			if (!(MFOCECHMNIJ > 0f))
			{
				MFOCECHMNIJ = BCICJBHLIII;
				HFDIDHOHCOL.anchoredPosition = IJMDLGIGPDA + new Vector2(UnityEngine.Random.Range(0f - FGCFKEJMFOC, FGCFKEJMFOC), UnityEngine.Random.Range(0f - EOBNKHIDLGO, EOBNKHIDLGO));
			}
		}

		public void IIEFBJAADLA(float NCAKKBGLALN, float MKLGCENPBKL)
		{
			AMOJNBPOGBL = ODFAHLCHEFD.color.a;
			NIEEFFKIFFK = Mathf.Clamp01(NCAKKBGLALN);
			Color color = ODFAHLCHEFD.color;
			color.a = NIEEFFKIFFK;
			ODFAHLCHEFD.color = color;
			AEBGLOLPGKH.a = AMOJNBPOGBL;
			DKHJILKPBMA(MKLGCENPBKL);
			KIJCPFLJDNI = true;
		}

		private bool CDIJOKJLJBN(out Bounds DFADCJIPDON)
		{
			DFADCJIPDON = default;
			if (EIEHNBDLOGD != null && PDODLOKIHCM != null)
			{
				return PDODLOKIHCM.CDIJOKJLJBN(out DFADCJIPDON);
			}
			return false;
		}

		public void KGDAHDABKML(float PHLIBECGKMO)
		{
			if (!GHBBPPICJHA || ODFAHLCHEFD == null)
			{
				return;
			}
			if (IPAPEOBFBCC && HBHNOFNLBOG != null)
			{
				IDCEJGKKOHH += Mathf.Max(0f, PHLIBECGKMO);
				float num = Mathf.Clamp01(IDCEJGKKOHH / 0.2f);
				Color color = HBHNOFNLBOG.color;
				color.a = num;
				HBHNOFNLBOG.color = color;
				if (num >= 1f)
				{
					IPAPEOBFBCC = false;
				}
			}
			if (ODFAHLCHEFD.color != AEBGLOLPGKH)
			{
				float t = Mathf.Clamp01(PHLIBECGKMO / 0.2f);
				ODFAHLCHEFD.color = Color.Lerp(ODFAHLCHEFD.color, AEBGLOLPGKH, t);
			}
		}

		private void NIFFAIIJFIG()
		{
			MCPEJKLPAKK = false;
			HIMFPPPECOM = 0;
			MMNHOPAMDNO = 0f;
			GPCPKICJOPP();
		}

		private void HAHCCLBFKKH()
		{
			while (NABKGHDILJN != null && BHFDHGHNMHF < NABKGHDILJN.Count && NABKGHDILJN.get_Item(BHFDHGHNMHF).OLFFCCHBKAN <= BLNNEGKBIFG)
			{
				KDDAABIBIPD(NABKGHDILJN.get_Item(BHFDHGHNMHF).LOPIOJPHBAN, (BHFDHGHNMHF == 0) ? HPDANBNKMDN : (-1));
				BHFDHGHNMHF++;
			}
		}

		private void KCONDIEFFGL(float FOIIFIGFMDJ)
		{
			MCPEJKLPAKK = false;
			MMNHOPAMDNO = Mathf.Clamp01(FOIIFIGFMDJ);
			GPCPKICJOPP();
			if (EIEHNBDLOGD != null)
			{
				ODFAHLCHEFD.color = AEBGLOLPGKH;
				ODFAHLCHEFD.gameObject.SetActive(value: true);
			}
		}

		public void BOFEPGOECPL(string AHOHJDKHGJH, bool EIJJJNEBLLN)
		{
			PDODLOKIHCM.BOFEPGOECPL(AHOHJDKHGJH, EIJJJNEBLLN);
			JLKFLPPICDO = AHOHJDKHGJH?.Trim() ?? string.Empty;
			NFPAMIILEBF = EIJJJNEBLLN;
		}

		public void BNMIMODLHDJ()
		{
			NILGCGJNAFC = false;
			DarKovAVGShaderTween.ECLACEIMMMJ(EMMIJJBEHFO);
			OAHJBCCEDKP();
			BKDDLNHKCCM(HMNFEPEIKIO: false);
			NDEPLDIBLCL();
			DCHCAENKJLF();
			NIFFAIIJFIG();
			HPLOEBCCNDO();
			MNFKACODLFF();
			if (EIEHNBDLOGD != null)
			{
				EIEHNBDLOGD.SetActive(value: false);
				try
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EIEHNBDLOGD);
				}
				catch
				{
					IGCJAKDKJNG(EIEHNBDLOGD);
				}
				EIEHNBDLOGD = null;
			}
			PDODLOKIHCM = null;
			LMPADPJGEDA = null;
			PHJHNBOBCJE = null;
			DHCJGCGGJLP = null;
			PFJJBKMHGEO();
			AGNKAHGDDOH = string.Empty;
			LJADNMHNAMP = string.Empty;
			GPHLPGPMBIM();
			if (ODFAHLCHEFD != null)
			{
				ODFAHLCHEFD.texture = null;
				ODFAHLCHEFD.color = PCLLOLKPBJH;
				ODFAHLCHEFD.gameObject.SetActive(value: false);
			}
			BJDICMMDAEP = false;
		}

		private static Vector3 BEOMFILDBPB(DarKovAVGCommand IPGDKGJKDNO)
		{
			return Vector3.one * Mathf.Max(0.01f, (IPGDKGJKDNO.scale <= 0f) ? 1f : IPGDKGJKDNO.scale);
		}

		private void DCHCAENKJLF()
		{
			FMNJODDKPCE = string.Empty;
			IPAPEOBFBCC = false;
			IDCEJGKKOHH = 0f;
			if (HBHNOFNLBOG != null)
			{
				HBHNOFNLBOG.material = null;
				HBHNOFNLBOG.texture = null;
				HBHNOFNLBOG.color = Color.clear;
				HBHNOFNLBOG.gameObject.SetActive(value: false);
			}
			if (KEFAFJKKNDP != null)
			{
				IGCJAKDKJNG(KEFAFJKKNDP);
				KEFAFJKKNDP = null;
			}
			if (LFANFKCPHHH != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(LFANFKCPHHH);
				LFANFKCPHHH = null;
			}
			AEBGLOLPGKH = PAOGOHCIPKE(BJDICMMDAEP);
			if (ODFAHLCHEFD != null)
			{
				ODFAHLCHEFD.color = AEBGLOLPGKH;
			}
		}

		private void DKHJILKPBMA(float MKLGCENPBKL)
		{
			HPLOEBCCNDO();
			HBMABMDMNKA = 0f;
			KHLLGCHOGNA = Mathf.Max(0f, MKLGCENPBKL);
		}

		private void HPLOEBCCNDO()
		{
			GDDEHCBOCBH = false;
			EMEKFGGFHKH = false;
			KIJCPFLJDNI = false;
		}

		private void PPOPJNABLEA(DarKovAVGCommand IPGDKGJKDNO, string IPHKEPIABKB, bool IKBFJJGLFNH)
		{
			DCMHDKCGKEE = IPHKEPIABKB ?? string.Empty;
			HFPAENGPNFP = IPGDKGJKDNO.advCharacterName ?? string.Empty;
			BAJHANFODFD = IKBFJJGLFNH;
			FCPOBODAJMK = new Vector4(IPGDKGJKDNO.renderRectX, IPGDKGJKDNO.renderRectY, IPGDKGJKDNO.renderRectWidth, IPGDKGJKDNO.renderRectHeight);
			AOCOEOCBNEE = IPGDKGJKDNO.renderTextureScale;
			PKFMKNICFCI = IPGDKGJKDNO.advScale;
			MBHMCOINJCL = new Vector3(IPGDKGJKDNO.modelX, IPGDKGJKDNO.modelY, IPGDKGJKDNO.modelZ);
			EMNHAEEFIHI = IPGDKGJKDNO.scale;
			CELDHEEKJKD = IPGDKGJKDNO.cameraOrthographicSize;
			JEFFHHDIBPM = new Vector2Int(IPGDKGJKDNO.renderTextureWidth, IPGDKGJKDNO.renderTextureHeight);
			KONJOGPOBPK = PGPCCHOPLGL(IPGDKGJKDNO);
			CJHMLBNAGAH = IPGDKGJKDNO.expressionIndex;
			JLKFLPPICDO = IPGDKGJKDNO.motion?.Trim() ?? string.Empty;
			NFPAMIILEBF = IPGDKGJKDNO.motionLoop;
		}

		public void JBOGAKNJHJG(bool POGANAJEJPK)
		{
			if (GHBBPPICJHA)
			{
				BJDICMMDAEP = POGANAJEJPK;
				AEBGLOLPGKH = PAOGOHCIPKE(POGANAJEJPK);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JKPEBBNNOKM : IEnumerable<GameObject>, IEnumerable, IEnumerator<GameObject>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private GameObject _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private string characterName;

		public string _003C_003E3__characterName;

		public DarKovAVGDebugOverlay _003C_003E4__this;

		GameObject IEnumerator<GameObject>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBD*/;
			}
		}

		[DebuggerHidden]
		public JKPEBBNNOKM(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DarKovAVGDebugOverlay darKovAVGDebugOverlay = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (string.Equals(characterName, "All", StringComparison.OrdinalIgnoreCase) || characterName == "全部" || string.Equals(characterName, "AllCharacterObjects", StringComparison.OrdinalIgnoreCase) || string.Equals(characterName, "AllCharacterLayers", StringComparison.OrdinalIgnoreCase))
				{
					if (darKovAVGDebugOverlay.KIAEPCAHCEO != null && darKovAVGDebugOverlay.KIAEPCAHCEO.GHBBPPICJHA)
					{
						_003C_003E2__current = darKovAVGDebugOverlay.KIAEPCAHCEO.EMMIJJBEHFO;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_00b1;
				}
				FCEBKOIHGAE fCEBKOIHGAE = darKovAVGDebugOverlay.KILEHIEEDCD(characterName, EGODEPKGLHK: true);
				if (fCEBKOIHGAE != null && fCEBKOIHGAE.GHBBPPICJHA)
				{
					_003C_003E2__current = fCEBKOIHGAE.EMMIJJBEHFO;
					_003C_003E1__state = 3;
					return true;
				}
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00b1;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_00b1:
				if (darKovAVGDebugOverlay.KNMGJAKIKMH != null && darKovAVGDebugOverlay.KNMGJAKIKMH.GHBBPPICJHA)
				{
					_003C_003E2__current = darKovAVGDebugOverlay.KNMGJAKIKMH.EMMIJJBEHFO;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<GameObject> IEnumerable<GameObject>.GetEnumerator()
		{
			JKPEBBNNOKM jKPEBBNNOKM;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				jKPEBBNNOKM = this;
			}
			else
			{
				jKPEBBNNOKM = new JKPEBBNNOKM(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			jKPEBBNNOKM.characterName = _003C_003E3__characterName;
			return jKPEBBNNOKM;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<GameObject>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class AELNBIOBLPJ
	{
		public Action<int> selected;

		public AELNBIOBLPJ()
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
	private sealed class EPMECHBLDFI
	{
		public int index;

		public AELNBIOBLPJ CS_0024_003C_003E8__locals1;

		public EPMECHBLDFI()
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

		internal void LCFOGNJMPFM()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		internal void JKJLEMCDEJC()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	[CompilerGenerated]
	private sealed class DLEGFOJOJCH
	{
		public int index;

		public DarKovAVGDebugOverlay _003C_003E4__this;

		public DLEGFOJOJCH()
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

		internal void JFCLNJJLCMH()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}

		internal void KFBFKKIDAAJ()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xAF*/;
		}
	}

	[CompilerGenerated]
	private sealed class OHGKACDJHEC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarKovAVGDebugOverlay _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA8*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA8*/;
			}
		}

		[DebuggerHidden]
		public OHGKACDJHEC(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DarKovAVGDebugOverlay darKovAVGDebugOverlay = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				darKovAVGDebugOverlay.NEDOLKECBBI = true;
				darKovAVGDebugOverlay.JDEGFFBKPCH(UIFadeOutHelper.FadeOut);
				_003C_003E2__current = new WaitForSecondsRealtime(0.33f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (darKovAVGDebugOverlay.IKCGLCNGELM)
				{
					darKovAVGDebugOverlay.KHAMIDKFIEK(ABNNCEIBMHB: true);
				}
				else if (darKovAVGDebugOverlay.IDHEHBFPIOD != null)
				{
					darKovAVGDebugOverlay.IDHEHBFPIOD.gameObject.SetActive(value: false);
				}
				darKovAVGDebugOverlay.NIEOIMGCECF.text = (string.IsNullOrWhiteSpace(darKovAVGDebugOverlay.OGHGDNFGEPC) ? darKovAVGDebugOverlay.DMOBOAPKKHE : darKovAVGDebugOverlay.OGHGDNFGEPC);
				darKovAVGDebugOverlay.AEFFJFIAHHJ.SetActive(value: true);
				darKovAVGDebugOverlay.AEFFJFIAHHJ.GetComponent<UISortingOrderController>()?.GNFDKJFLNKC(ABGIDPCIHHI: true);
				Canvas.ForceUpdateCanvases();
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				if (darKovAVGDebugOverlay.FCOGKGBINDA != null)
				{
					darKovAVGDebugOverlay.FCOGKGBINDA.verticalNormalizedPosition = 0f;
				}
				darKovAVGDebugOverlay.NEDOLKECBBI = false;
				darKovAVGDebugOverlay.MKNEJNDGHJH = null;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class OBICDMHICPP
	{
		public bool callbackInvoked;

		internal void JHHGFLFHGBC()
		{
			callbackInvoked = true;
		}

		public OBICDMHICPP()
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
	private sealed class EFLAANMPGIG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarKovAVGDebugOverlay _003C_003E4__this;

		private OBICDMHICPP _003C_003E8__1;

		public Action closed;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		[DebuggerHidden]
		public EFLAANMPGIG(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DarKovAVGDebugOverlay darKovAVGDebugOverlay = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new OBICDMHICPP();
				darKovAVGDebugOverlay.NEDOLKECBBI = true;
				darKovAVGDebugOverlay.CKJJFBIGLOG?.EGINPECIHKM(MCHCBNJDIDL: false);
				_003C_003E8__1.callbackInvoked = false;
				if (darKovAVGDebugOverlay.MALHJADBLND != null)
				{
					darKovAVGDebugOverlay.MALHJADBLND.NLDOADIGHNG(UIFadeOutHelper.FadeOut, () =>
					{
						_003C_003E8__1.callbackInvoked = true;
					});
					goto IL_00a1;
				}
				_003C_003E2__current = new WaitForSecondsRealtime(0.33f);
				_003C_003E1__state = 2;
				return true;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a1;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_00a1:
				if (!_003C_003E8__1.callbackInvoked)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			darKovAVGDebugOverlay.AEFFJFIAHHJ.SetActive(value: false);
			darKovAVGDebugOverlay.KHAMIDKFIEK(ABNNCEIBMHB: false);
			if (darKovAVGDebugOverlay.IDHEHBFPIOD != null)
			{
				darKovAVGDebugOverlay.IDHEHBFPIOD.gameObject.SetActive(value: true);
			}
			darKovAVGDebugOverlay.JDEGFFBKPCH(UIFadeOutHelper.FadeIn);
			if (darKovAVGDebugOverlay.OMNPJLHIIBP != null)
			{
				darKovAVGDebugOverlay.OMNPJLHIIBP.FANBMNGPLKC = false;
			}
			darKovAVGDebugOverlay.NGJKALGKKDC = false;
			darKovAVGDebugOverlay.NEDOLKECBBI = false;
			darKovAVGDebugOverlay.MKNEJNDGHJH = null;
			darKovAVGDebugOverlay.HJODLPIOPPO();
			closed?.Invoke();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class JJKOOFJHLGO
	{
		public string objectName;

		public JJKOOFJHLGO()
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

		internal bool MHHLJILOJOD(Transform item)
		{
			return string.Equals(item.name, objectName, StringComparison.Ordinal);
		}
	}

	private const float EAKLPJIDJKI = 1920f;

	private const float PEAGPDALPHM = 1080f;

	private const float BFABEIOCFLG = 10000f;

	private const string KBCFCINLDKI = "Assets/_UI/ES/AVG/ESAVG3DPanel.prefab";

	private const string IPPMJDFOGEP = "Assets/_UI/ES/AVG/Btn_ESAVG3DInteractiveItem.prefab";

	private const string LOLFAJILHDN = "Assets/_UI/ES/AVG/ESAVG3DLogDialog.prefab";

	private const float LHKEOIGLNOA = 0.33f;

	private const float GLIIEIEBOHO = 100f;

	private const float MGGEOGILEOI = 0.2f;

	private const float CFJPPGPOONG = 0.2f;

	private const int LGHBGNGEDOF = 1000;

	private const int OMBFONJNEEC = 100;

	private const int NHONAAGLHPA = 101;

	private const int LGNDHNMHDGH = 300;

	internal const int DCFPJLJFGIN = 400;

	private static readonly Color PCLLOLKPBJH = Color.white;

	private static readonly Color JDCFKAEEABO = Color.gray;

	private static readonly Color DAELHIAJEFH = new Color(0.61f, 0.78f, 0.91f, 1f);

	private static readonly Color AIJENHKILOD = new Color(0.61f, 0.78f, 0.91f, 0.78f);

	private TextMeshProUGUI MOEDMIKOLLM;

	private TextMeshProUGUI NILJJMPKEJF;

	private TextMeshProUGUI GDOGAHGLELM;

	private TextMeshProNovelText DKELDIFGIHF;

	private UguiTextFadeTMP OMNPJLHIIBP;

	private TextMeshProUGUI PHKIKIEPEDA;

	private TextMeshProNovelText EIINKDNGPIM;

	private UguiTextFadeTMP GANDCFGOOPP;

	private AOFGOJNFGOH EMOADGJODNK;

	private bool IKCGLCNGELM;

	private CanvasGroup MJIGHMEIJBF;

	private float PEGEOPPGGEM;

	private bool KCEDIBNFPBG;

	private bool OCGGANKDEKO;

	private FCEBKOIHGAE KIAEPCAHCEO;

	private FCEBKOIHGAE KNMGJAKIKMH;

	private IDisposable FDANKIADLKG;

	private Canvas NCJNIAKGDKG;

	private RectTransform EEBGDDIAHBB;

	private RectTransform MPDIJJFEKNE;

	private Camera EACOILHKGIO;

	private GameObject FDAFGEHPHBB;

	private RectTransform KDEOFGCFKKP;

	private RectTransform IFEBDFBPNBF;

	private RectTransform GINABCCOGHE;

	private RectTransform JCHFNGHKJND;

	private RectTransform HLECLHJJANP;

	private Transform JNKFLONDIGO;

	private Button EGKJHOHLIBN;

	private Button DGGNCDHFCDF;

	private Button BLNINMPAABC;

	private Animator DMEEDDANGAA;

	private Animator GNDMAADLEOH;

	private bool CGPLBGJFGGE;

	private bool ABHIJNGIBLM;

	private float PDOPGABEMGJ;

	private AnimatorUpdateMode IPPMLNMDPBF;

	private float FDAJLHMCPDE;

	private Transform ALPPMJFNHJJ;

	private Transform PCKFNAAAJGJ;

	private LuaBindingNew IDHEHBFPIOD;

	private readonly List<GameObject> OPHJEHGMFNE = new List<GameObject>();

	private readonly List<Button> CIEMKNOIIAF = new List<Button>();

	private GameObject AEFFJFIAHHJ;

	private GameObject BHIJGFLOJBG;

	private ScrollListChild BDKIJBNJLEL;

	private ScrollRect FCOGKGBINDA;

	private Text NIEOIMGCECF;

	private string DMOBOAPKKHE;

	private string OGHGDNFGEPC;

	private Button MINFCIPCAJM;

	private UIFadeOutHelper MALHJADBLND;

	private GrabScreen CKJJFBIGLOG;

	private Coroutine MKNEJNDGHJH;

	private bool NGJKALGKKDC;

	private bool NEDOLKECBBI;

	private bool NNBBPEIAKCH;

	private bool LNNOKDKLBIP;

	private bool IHDLHHPFCMI = true;

	private bool MDHKHJMLLIM;

	private FCEBKOIHGAE FJOKGKDKHMI;

	private GameObject CJPBAMBADCO;

	private HAEODNNIKHD FMNODFKBIBK;

	private bool FHHDIJIOFJJ;

	private float MMCHMGJPHMM;

	private DMKMMCGGAKC? JPPJHNHFIEB;

	private bool IIDLELCBEKH;

	private bool DDGJAFGCFDA = true;

	private bool EDAAOLCAOPF;

	private bool JCPEIFOBNMM;

	private IHLPEFLBBGC JJKNJKMJLMH = new GGBNABBFCGJ();

	private string OKMKEGGEOND = string.Empty;

	private bool JKJHMFNELJJ;

	public Action Clicked;

	public Action SkipClicked;

	public Action BackClicked;

	public Action LogClicked;

	public Action BacklogCloseRequested;

	[CompilerGenerated]
	private int EAKIFHENLIN__BackingField;

	public int FBENCFKBLLJ
	{
		[CompilerGenerated]
		get
		{
			return EAKIFHENLIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EAKIFHENLIN__BackingField = value;
		}
	}

	public bool GADBBELKONH => NGJKALGKKDC;

	private FCEBKOIHGAE LBDLGMEBKAF(string OPADFCOKLIM)
	{
		if (!(ILHNJMBBAMN(OPADFCOKLIM) == "right"))
		{
			return KIAEPCAHCEO;
		}
		return KNMGJAKIKMH;
	}

	public void GAAMPHKHEIN()
	{
		GAAMPHKHEIN("All");
	}

	private void DMJDICPAFOC()
	{
		if (NGJKALGKKDC)
		{
			BacklogCloseRequested?.Invoke();
		}
		else
		{
			LogClicked?.Invoke();
		}
	}

	public bool MLDINDIIKHN(string EEOJANDGDGI, string AHOHJDKHGJH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE?.NHIDKNACLDE == null)
		{
			return false;
		}
		try
		{
			fCEBKOIHGAE.BOFEPGOECPL(AHOHJDKHGJH, EIJJJNEBLLN: false);
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "PlayCharAnim character=" + EEOJANDGDGI + ", motion=" + AHOHJDKHGJH + ": " + ex.Message;
			return false;
		}
	}

	private void CLJLGFPHODI()
	{
		RectTransform rectTransform = FDAFGEHPHBB.transform as RectTransform;
		if (rectTransform != null)
		{
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
		}
		IDHEHBFPIOD = FDAFGEHPHBB.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KDEOFGCFKKP = IDHEHBFPIOD?.GMBACJEEACH<RectTransform>("mTrans_Live2dLeft");
		IFEBDFBPNBF = IDHEHBFPIOD?.GMBACJEEACH<RectTransform>("mTrans_Live2dRight");
		JCHFNGHKJND = IDHEHBFPIOD?.GMBACJEEACH<RectTransform>("mTrans_GrpDialogue") ?? MKADAHGKDAH<RectTransform>(FDAFGEHPHBB.transform, "GrpDialogue");
		RectTransform iIHMKDNGOAA = IDHEHBFPIOD?.GMBACJEEACH<RectTransform>("mTrans_Content") ?? JCHFNGHKJND;
		NILJJMPKEJF = MKADAHGKDAH<TextMeshProUGUI>(iIHMKDNGOAA, "Text_Content");
		MOEDMIKOLLM = MKADAHGKDAH<TextMeshProUGUI>(iIHMKDNGOAA, "Text_Name") ?? MKADAHGKDAH<TextMeshProUGUI>(iIHMKDNGOAA, "TextName");
		EGKJHOHLIBN = IDHEHBFPIOD?.GMBACJEEACH<Button>("mBtn_Skip");
		BLNINMPAABC = IDHEHBFPIOD?.GMBACJEEACH<Button>("mBtn_ShowLog");
		DGGNCDHFCDF = MKADAHGKDAH<Button>(FDAFGEHPHBB.transform, "Btn_Back");
		DMEEDDANGAA = IDHEHBFPIOD?.GMBACJEEACH<Animator>("mAnimator_GrpBottom");
		GNDMAADLEOH = IDHEHBFPIOD?.GMBACJEEACH<Animator>("mAnimator_Root");
		ALPPMJFNHJJ = JECNNFFMLHE(FDAFGEHPHBB.transform, "GrpArrow");
		HLECLHJJANP = MKADAHGKDAH<RectTransform>(FDAFGEHPHBB.transform, "GrpInteractiveList");
		JNKFLONDIGO = HLECLHJJANP?.GetComponentInChildren<VerticalLayoutGroup>(includeInactive: true)?.transform;
		Transform iIHMKDNGOAA2 = IDHEHBFPIOD?.BOPCJOMIGAC("mTrans_GrpBg")?.transform ?? JECNNFFMLHE(FDAFGEHPHBB.transform, "GrpBg");
		PCKFNAAAJGJ = JECNNFFMLHE(iIHMKDNGOAA2, "ImgBg");
		if (KDEOFGCFKKP == null || IFEBDFBPNBF == null || JCHFNGHKJND == null || NILJJMPKEJF == null || MOEDMIKOLLM == null || EGKJHOHLIBN == null || BLNINMPAABC == null || DGGNCDHFCDF == null || ALPPMJFNHJJ == null || HLECLHJJANP == null || JNKFLONDIGO == null)
		{
			throw new InvalidOperationException($"正式 AVG UI 节点不完整：Live2DLeft={KDEOFGCFKKP != null}, " + $"Live2DRight={IFEBDFBPNBF != null}, Dialogue={JCHFNGHKJND != null}, Body={NILJJMPKEJF != null}, " + $"Speaker={MOEDMIKOLLM != null}, Back={DGGNCDHFCDF != null}, Log={BLNINMPAABC != null}, " + $"Skip={EGKJHOHLIBN != null}, Arrow={ALPPMJFNHJJ != null}, " + $"OptionRoot={HLECLHJJANP != null}, OptionContent={JNKFLONDIGO != null}");
		}
		CKKGNLJGGJD(FDAFGEHPHBB);
		CMFNBIAPOFI(FDAFGEHPHBB);
		OMNPJLHIIBP = NILJJMPKEJF.GetComponent<UguiTextFadeTMP>() ?? NILJJMPKEJF.gameObject.AddComponent<UguiTextFadeTMP>();
		DKELDIFGIHF = NILJJMPKEJF.GetComponent<TextMeshProNovelText>() ?? NILJJMPKEJF.gameObject.AddComponent<TextMeshProNovelText>();
		PHKIKIEPEDA = NILJJMPKEJF;
		EIINKDNGPIM = DKELDIFGIHF;
		GANDCFGOOPP = OMNPJLHIIBP;
		EGKJHOHLIBN.onClick.RemoveAllListeners();
		EGKJHOHLIBN.onClick.AddListener(() =>
		{
			SkipClicked?.Invoke();
		});
		DGGNCDHFCDF.onClick.RemoveAllListeners();
		DGGNCDHFCDF.onClick.AddListener(() =>
		{
			BackClicked?.Invoke();
		});
		BLNINMPAABC.onClick.RemoveAllListeners();
		BLNINMPAABC.onClick.AddListener(() =>
		{
			LogClicked?.Invoke();
		});
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnAutoPlay", NNBBPEIAKCH);
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnShowLog", IHDLHHPFCMI);
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnVisual", ECACABAAFDJ: false);
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_AllSkip", LNNOKDKLBIP);
		OKINIBDCFAA(IDHEHBFPIOD, "mBtn_AllSkip", LNNOKDKLBIP);
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnMeiling", ECACABAAFDJ: false);
		OKINIBDCFAA(IDHEHBFPIOD, "mBtn_Meiling", ECACABAAFDJ: false);
		HLECLHJJANP.gameObject.SetActive(value: false);
		HBOODNPBADD(KGLHBNLBMMA: false);
		GDOGAHGLELM = null;
	}

	[CompilerGenerated]
	private void PHJFLCEANHP()
	{
		BackClicked?.Invoke();
	}

	public RectTransform OJBAOMMPPNJ()
	{
		GOGCMOGPIBM();
		return GINABCCOGHE;
	}

	private void FEIDIGMABNN()
	{
		if (JCPEIFOBNMM && JJKNJKMJLMH != null)
		{
			JCPEIFOBNMM = false;
			JJKNJKMJLMH.GNCHLMIOCBK(KeyCode.Escape);
			JJKNJKMJLMH.GNCHLMIOCBK(KeyCode.L);
			JJKNJKMJLMH.GNCHLMIOCBK(KeyCode.Space);
			for (int i = 0; i < 9; i++)
			{
				JJKNJKMJLMH.GNCHLMIOCBK((KeyCode)(49 + i));
				JJKNJKMJLMH.GNCHLMIOCBK((KeyCode)(257 + i));
			}
		}
	}

	private void NIACJGJBLCC(GameObject HMEFPACFEBG)
	{
		if (!IIDLELCBEKH || (object)FDAFGEHPHBB != HMEFPACFEBG || !(IDHEHBFPIOD != null))
		{
			IIDLELCBEKH = true;
			DDGJAFGCFDA = false;
			FDAFGEHPHBB = HMEFPACFEBG;
			Image image = HMEFPACFEBG.GetComponent<Image>() ?? HMEFPACFEBG.AddComponent<Image>();
			image.color = Color.clear;
			image.raycastTarget = true;
			NCJNIAKGDKG = HMEFPACFEBG.GetComponentInParent<Canvas>();
			EEBGDDIAHBB = HMEFPACFEBG.transform as RectTransform;
			MPDIJJFEKNE = HMEFPACFEBG.transform.Find("WindowRoot") as RectTransform;
			if (MPDIJJFEKNE == null)
			{
				throw new InvalidOperationException("正式 AVG UI 缺少全屏 WindowRoot");
			}
			EACOILHKGIO = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.worldCamera : null);
			CLJLGFPHODI();
			EIIHGDHMAMK();
			KIAEPCAHCEO = new FCEBKOIHGAE(this, "Left", KDEOFGCFKKP, OCIDBBHAIGP: true);
			KNMGJAKIKMH = new FCEBKOIHGAE(this, "Right", IFEBDFBPNBF, OCIDBBHAIGP: false);
			int num = LayerMask.NameToLayer("UI");
			if (num < 0)
			{
				num = 0;
			}
			GINABCCOGHE = MLFNNNICDKM(HMEFPACFEBG.transform, num, EACOILHKGIO);
			BFBADCOFBBE(HMEFPACFEBG, num);
		}
	}

	internal static void NPNALBMDEMA(GameObject IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		try
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IEELGIJIDAL);
		}
		catch
		{
			IGCJAKDKJNG(IEELGIJIDAL);
		}
	}

	private static RectTransform MLFNNNICDKM(Transform NMMILDIJDLE, int EMGPAPOMHNA, Camera CHDILGJOOFN)
	{
		GameObject gameObject = new GameObject("AVGItemLayers", typeof(RectTransform), typeof(Canvas));
		gameObject.layer = EMGPAPOMHNA;
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		Vector2 anchorMin = (component.anchorMax = new Vector2(0.5f, 0.5f));
		component.anchorMin = anchorMin;
		component.pivot = new Vector2(0.5f, 0.5f);
		component.sizeDelta = new Vector2(1920f, 1080f);
		component.localPosition = Vector3.zero;
		component.localRotation = Quaternion.identity;
		component.localScale = Vector3.one / 100f;
		Canvas component2 = gameObject.GetComponent<Canvas>();
		component2.renderMode = RenderMode.WorldSpace;
		component2.worldCamera = CHDILGJOOFN;
		component2.sortingOrder = 0;
		component2.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
		return component;
	}

	private static string FHDGEHAADBM(string IPHKEPIABKB)
	{
		return IINMFOCDJEG.IEGPOKKDJJL(IPHKEPIABKB);
	}

	internal void OJPNKMBCNJK(HAEODNNIKHD GJJGFHGGOGN)
	{
		NIFKNICFMKK();
		FMNODFKBIBK = GJJGFHGGOGN;
	}

	private void JLDGGELFEJC()
	{
		if (NGJKALGKKDC)
		{
			BacklogCloseRequested?.Invoke();
		}
		else
		{
			BackClicked?.Invoke();
		}
	}

	internal void NIADHNAEFIP(string BBKGLKJHKAJ)
	{
		bool flag = KHHJLJGONBG.IKBACHHINGG(BBKGLKJHKAJ);
		if (IKCGLCNGELM == flag)
		{
			return;
		}
		AEADIBBHODK();
		if (flag)
		{
			if (EMOADGJODNK == null)
			{
				EMOADGJODNK = AOFGOJNFGOH.CPHAJOBJLKL(MPDIJJFEKNE, OnPointerClick, EACOILHKGIO, 100, IIDLELCBEKH);
			}
			NILJJMPKEJF = EMOADGJODNK.MDLMLFGBILC;
			DKELDIFGIHF = EMOADGJODNK.DOJCGBBIEPH;
			OMNPJLHIIBP = EMOADGJODNK.EJBDHNIMHNG;
			EMOADGJODNK.FJCKNDEFDKB();
		}
		else
		{
			EMOADGJODNK?.GGMBBFPLMHH();
			NILJJMPKEJF = PHKIKIEPEDA;
			DKELDIFGIHF = EIINKDNGPIM;
			OMNPJLHIIBP = GANDCFGOOPP;
			DKELDIFGIHF?.Clear();
			if (NILJJMPKEJF != null)
			{
				NILJJMPKEJF.text = string.Empty;
			}
			if (MOEDMIKOLLM != null)
			{
				MOEDMIKOLLM.text = string.Empty;
			}
			if (OMNPJLHIIBP != null)
			{
				OMNPJLHIIBP.FANBMNGPLKC = false;
			}
		}
		IKCGLCNGELM = flag;
		JCHFNGHKJND.gameObject.SetActive(!flag);
		HBOODNPBADD(KGLHBNLBMMA: false);
	}

	public void FKBEHNIDJED()
	{
		EHMAIGAACAG();
		IJHHMDFBELJ();
		NIADHNAEFIP("AVGWindow");
		AEADIBBHODK();
		LBLDLGMGLDM();
		GAAMPHKHEIN();
		FAGMPMCOPHF();
		if (BHIJGFLOJBG != null)
		{
			NPNALBMDEMA(BHIJGFLOJBG);
			BHIJGFLOJBG = null;
			NIEOIMGCECF = null;
			DMOBOAPKKHE = null;
			OGHGDNFGEPC = null;
		}
		if (IIDLELCBEKH)
		{
			return;
		}
		EMOADGJODNK?.FKBEHNIDJED();
		EMOADGJODNK = null;
		if (EGKJHOHLIBN != null)
		{
			EGKJHOHLIBN.onClick.RemoveAllListeners();
		}
		if (DGGNCDHFCDF != null)
		{
			DGGNCDHFCDF.onClick.RemoveAllListeners();
		}
		if (BLNINMPAABC != null)
		{
			BLNINMPAABC.onClick.RemoveAllListeners();
		}
		if (MINFCIPCAJM != null)
		{
			MINFCIPCAJM.onClick.RemoveAllListeners();
		}
		if (FDAFGEHPHBB != null && DDGJAFGCFDA)
		{
			NPNALBMDEMA(FDAFGEHPHBB);
			FDAFGEHPHBB = null;
		}
		if (!(gameObject == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
	}

	public void DBBOEIFBHIP()
	{
		KIAEPCAHCEO?.FDNEIHLKGGJ();
		KNMGJAKIKMH?.FDNEIHLKGGJ();
	}

	internal static void CKKGNLJGGJD(GameObject IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null)
		{
			return;
		}
		MonoBehaviour[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if (!(monoBehaviour == null) && string.Equals(monoBehaviour.GetType().Namespace, "AVG3DSystem", StringComparison.Ordinal))
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
		}
	}

	private static TextMeshProUGUI PKDAKJPLAOJ(string LOFOELMBDBM, RectTransform NMMILDIJDLE, int JANPGDKKKIN, FontStyles CMOOPCGNONF, TextAlignmentOptions BBKENADMBEK)
	{
		TextMeshProUGUI textMeshProUGUI = FCMHJLKADPB(LOFOELMBDBM, NMMILDIJDLE).gameObject.AddComponent<TextMeshProUGUI>();
		if (TMP_Settings.defaultFontAsset != null)
		{
			textMeshProUGUI.font = TMP_Settings.defaultFontAsset;
		}
		textMeshProUGUI.fontSize = JANPGDKKKIN;
		textMeshProUGUI.fontStyle = CMOOPCGNONF;
		textMeshProUGUI.alignment = BBKENADMBEK;
		textMeshProUGUI.color = Color.white;
		textMeshProUGUI.richText = true;
		textMeshProUGUI.raycastTarget = false;
		return textMeshProUGUI;
	}

	private void PAGHEGHMDEN(float PHLIBECGKMO)
	{
		if (FBENCFKBLLJ <= 0)
		{
			return;
		}
		if (OFOIINBMGBH())
		{
			FHHDIJIOFJJ = true;
			return;
		}
		MMCHMGJPHMM += PHLIBECGKMO;
		if (FHHDIJIOFJJ || MMCHMGJPHMM >= 1f)
		{
			NIFKNICFMKK();
		}
	}

	internal static void BCPNPINKPAA(GameObject IEELGIJIDAL, Camera CHDILGJOOFN, int LNEKGKCMAKI, bool BJOMCKIBMOB)
	{
		Canvas canvas = IEELGIJIDAL.GetComponent<Canvas>();
		if (canvas == null)
		{
			canvas = IEELGIJIDAL.AddComponent<Canvas>();
		}
		canvas.worldCamera = CHDILGJOOFN;
		Canvas canvas2 = ((IEELGIJIDAL.transform.parent != null) ? IEELGIJIDAL.transform.parent.GetComponentInParent<Canvas>() : null);
		if (canvas2 != null)
		{
			canvas.sortingLayerID = canvas2.sortingLayerID;
		}
		canvas.overrideSorting = true;
		canvas.sortingOrder = ((!BJOMCKIBMOB) ? 1000 : ((canvas2 != null) ? canvas2.sortingOrder : 0)) + LNEKGKCMAKI;
		if (IEELGIJIDAL.GetComponent<GraphicRaycaster>() == null)
		{
			IEELGIJIDAL.AddComponent<GraphicRaycaster>();
		}
		if (!BJOMCKIBMOB)
		{
			return;
		}
		UISortingOrderController uISortingOrderController = IEELGIJIDAL.GetComponent<UISortingOrderController>();
		if (uISortingOrderController == null)
		{
			uISortingOrderController = IEELGIJIDAL.AddComponent<UISortingOrderController>();
		}
		uISortingOrderController.PrefabRelativeSortingOrder = LNEKGKCMAKI;
		uISortingOrderController.Awake();
		uISortingOrderController.CDGBJPIFIIN((IEELGIJIDAL.transform.parent != null) ? IEELGIJIDAL.transform.parent.GetComponentsInParent<UISortingOrderController>(includeInactive: true).FirstOrDefault() : null);
		UISortingOrderController[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<UISortingOrderController>(includeInactive: true);
		foreach (UISortingOrderController uISortingOrderController2 in componentsInChildren)
		{
			if (uISortingOrderController2 != uISortingOrderController)
			{
				uISortingOrderController2.JLIHDMMCKED();
			}
		}
		uISortingOrderController.GNFDKJFLNKC(ABGIDPCIHHI: true);
	}

	private void KNCMOPDDNOD(Transform NMMILDIJDLE)
	{
		FDAFGEHPHBB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/ES/AVG/ESAVG3DPanel.prefab", NMMILDIJDLE);
		if (FDAFGEHPHBB == null)
		{
			throw new InvalidOperationException("正式 AVG UI Prefab 加载失败 path=Assets/_UI/ES/AVG/ESAVG3DPanel.prefab");
		}
		DDGJAFGCFDA = true;
		CLJLGFPHODI();
	}

	private void JDEGFFBKPCH(int MGECHKNIMJO)
	{
		if (!(DMEEDDANGAA == null))
		{
			DMEEDDANGAA.ResetTrigger(UIFadeOutHelper.FadeIn);
			DMEEDDANGAA.ResetTrigger(UIFadeOutHelper.FadeOut);
			DMEEDDANGAA.SetTrigger(MGECHKNIMJO);
		}
	}

	public bool DPHDPEKKKJC(float MDIJHOFAPFM)
	{
		bool flag = AIEOCCFPLOB(MDIJHOFAPFM);
		bool flag2 = AGGNPABDLLC(MDIJHOFAPFM);
		return flag & flag2;
	}

	public bool HBLJFPFINAF(string EEOJANDGDGI, float NCAKKBGLALN, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.IIEFBJAADLA(NCAKKBGLALN, MKLGCENPBKL);
		return true;
	}

	public bool JFIKLHEIBIF(string EEOJANDGDGI, float? FBLKFLFEGKO, float? AKLJBIAOCOD, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.EJICLOFECOB(FBLKFLFEGKO, AKLJBIAOCOD, MKLGCENPBKL);
		return true;
	}

	public static DarKovAVGDebugOverlay CPHAJOBJLKL()
	{
		GameObject gameObject = new GameObject("DarKovAVGRuntimeView");
		try
		{
			DarKovAVGDebugOverlay darKovAVGDebugOverlay = gameObject.AddComponent<DarKovAVGDebugOverlay>();
			darKovAVGDebugOverlay.EHGLJBBGFFH(gameObject);
			darKovAVGDebugOverlay.BNMIMODLHDJ();
			return darKovAVGDebugOverlay;
		}
		catch
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
			throw;
		}
	}

	private FCEBKOIHGAE KILEHIEEDCD(string FCLKOPMCDAO, bool EGODEPKGLHK)
	{
		HashSet<string> kBDNCBAAOBL = NOEIOIODJNF(FCLKOPMCDAO);
		if (FEIFIHHEGKK(KIAEPCAHCEO, kBDNCBAAOBL, EGODEPKGLHK))
		{
			return KIAEPCAHCEO;
		}
		if (FEIFIHHEGKK(KNMGJAKIKMH, kBDNCBAAOBL, EGODEPKGLHK))
		{
			return KNMGJAKIKMH;
		}
		return null;
	}

	private void CGDAIHOBLLI()
	{
		if (!(BHIJGFLOJBG != null))
		{
			RectTransform rectTransform = FCMHJLKADPB("DarKovAVGBacklogHost", EEBGDDIAHBB);
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			AEFFJFIAHHJ = rectTransform.gameObject;
			AEFFJFIAHHJ.SetActive(value: false);
			BCPNPINKPAA(AEFFJFIAHHJ, EACOILHKGIO, 300, IIDLELCBEKH);
			BHIJGFLOJBG = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/ES/AVG/ESAVG3DLogDialog.prefab", rectTransform);
			if (BHIJGFLOJBG == null)
			{
				throw new InvalidOperationException("AVG 对话记录 Prefab 加载失败 path=Assets/_UI/ES/AVG/ESAVG3DLogDialog.prefab");
			}
			BFBADCOFBBE(AEFFJFIAHHJ, EEBGDDIAHBB.gameObject.layer);
			RectTransform rectTransform2 = BHIJGFLOJBG.transform as RectTransform;
			if (rectTransform2 != null)
			{
				rectTransform2.anchorMin = Vector2.zero;
				rectTransform2.anchorMax = Vector2.one;
				rectTransform2.offsetMin = Vector2.zero;
				rectTransform2.offsetMax = Vector2.zero;
			}
			CMFNBIAPOFI(BHIJGFLOJBG);
			LuaBindingNew componentInChildren = BHIJGFLOJBG.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MINFCIPCAJM = componentInChildren?.GMBACJEEACH<Button>("mBtn_Close") ?? MKADAHGKDAH<Button>(BHIJGFLOJBG.transform, "Btn_Close");
			BDKIJBNJLEL = componentInChildren?.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content") ?? BHIJGFLOJBG.GetComponentInChildren<ScrollListChild>(includeInactive: true);
			FCOGKGBINDA = BHIJGFLOJBG.GetComponentInChildren<ScrollRect>(includeInactive: true);
			NIEOIMGCECF = MKADAHGKDAH<Text>(BHIJGFLOJBG.transform, "TextTitle");
			MALHJADBLND = BHIJGFLOJBG.GetComponentInChildren<UIFadeOutHelper>(includeInactive: true);
			CKJJFBIGLOG = BHIJGFLOJBG.GetComponentInChildren<GrabScreen>(includeInactive: true);
			if (MINFCIPCAJM == null || BDKIJBNJLEL == null || FCOGKGBINDA == null || NIEOIMGCECF == null)
			{
				throw new InvalidOperationException($"AVG backlog nodes are missing: Close={MINFCIPCAJM != null}, " + $"List={BDKIJBNJLEL != null}, Scroll={FCOGKGBINDA != null}, Title={NIEOIMGCECF != null}");
			}
			DMOBOAPKKHE = PNBDFCIFHCH(NIEOIMGCECF);
			CKKGNLJGGJD(BHIJGFLOJBG);
			MINFCIPCAJM.onClick.RemoveAllListeners();
			MINFCIPCAJM.onClick.AddListener(() =>
			{
				BacklogCloseRequested?.Invoke();
			});
		}
	}

	private void OnDestroy()
	{
		try
		{
			NIFKNICFMKK(HMNFEPEIKIO: false);
			try
			{
				KIAEPCAHCEO?.BNMIMODLHDJ();
			}
			finally
			{
				KNMGJAKIKMH?.BNMIMODLHDJ();
			}
		}
		finally
		{
			FAGMPMCOPHF();
			EMOADGJODNK?.FKBEHNIDJED();
			EMOADGJODNK = null;
		}
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if ((!IIDLELCBEKH && !IKCGLCNGELM) || !MDHKHJMLLIM || IKDKPBFGCLO == null || IKDKPBFGCLO.dragging)
		{
			return;
		}
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Right)
		{
			if (NGJKALGKKDC)
			{
				BacklogCloseRequested?.Invoke();
			}
		}
		else if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left)
		{
			GameObject gameObject = IKDKPBFGCLO.pointerPressRaycast.gameObject;
			if (!(gameObject != null) || !(gameObject.GetComponentInParent<Selectable>() != null))
			{
				Clicked?.Invoke();
			}
		}
	}

	internal void HGBHMNDBGPL(IHLPEFLBBGC EIPIMJNNHOG)
	{
		FEIDIGMABNN();
		JJKNJKMJLMH = EIPIMJNNHOG;
		ECBHFEPGIDG();
	}

	[CompilerGenerated]
	private void CPHDFMANOAN()
	{
		LogClicked?.Invoke();
	}

	internal void FOAKJIFHOEH()
	{
		JLDGGELFEJC();
	}

	public bool CJDHPMOONNO(string EEOJANDGDGI)
	{
		string lOFOELMBDBM = NNMKIGFMLJM(EEOJANDGDGI);
		if (CHBNOHIFPEE(KIAEPCAHCEO, lOFOELMBDBM))
		{
			KIAEPCAHCEO.NDEPLDIBLCL();
			return true;
		}
		if (CHBNOHIFPEE(KNMGJAKIKMH, lOFOELMBDBM))
		{
			KNMGJAKIKMH.NDEPLDIBLCL();
			return true;
		}
		return false;
	}

	public void LBLDLGMGLDM()
	{
		foreach (GameObject item in OPHJEHGMFNE)
		{
			NPNALBMDEMA(item);
		}
		OPHJEHGMFNE.Clear();
		CIEMKNOIIAF.Clear();
		if (HLECLHJJANP != null)
		{
			HLECLHJJANP.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void PPIHCLGDKIP()
	{
		SkipClicked?.Invoke();
	}

	public void BNMIMODLHDJ()
	{
		EHMAIGAACAG();
		NIFKNICFMKK();
		AEADIBBHODK();
		IJHHMDFBELJ();
		NIADHNAEFIP("AVGWindow");
		MDHKHJMLLIM = false;
		FEIDIGMABNN();
		if (IIDLELCBEKH && FDAFGEHPHBB != null)
		{
			FDAFGEHPHBB.SetActive(value: false);
		}
		else if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.enabled = false;
		}
	}

	private static Transform JECNNFFMLHE(Transform IIHMKDNGOAA, string BKMKLPILHGN)
	{
		JJKOOFJHLGO CS_0024_003C_003E8__locals3 = new JJKOOFJHLGO();
		CS_0024_003C_003E8__locals3.objectName = BKMKLPILHGN;
		if (IIHMKDNGOAA == null || string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals3.objectName))
		{
			return null;
		}
		return IIHMKDNGOAA.GetComponentsInChildren<Transform>(includeInactive: true).FirstOrDefault((Transform item) => string.Equals(item.name, CS_0024_003C_003E8__locals3.objectName, StringComparison.Ordinal));
	}

	public bool OJACHNFHIDJ()
	{
		if (OMNPJLHIIBP != null)
		{
			return OMNPJLHIIBP.BFNMHCFDELN == BOBGKELDCPO.Outputting;
		}
		return false;
	}

	private void FAGMPMCOPHF()
	{
		IDisposable fDANKIADLKG = FDANKIADLKG;
		FDANKIADLKG = null;
		fDANKIADLKG?.Dispose();
	}

	public bool MHOFNNLDAFO(string EEOJANDGDGI, string IPCJDOKIDCP, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		string lOFOELMBDBM = NNMKIGFMLJM(EEOJANDGDGI);
		FCEBKOIHGAE fCEBKOIHGAE = null;
		if (CHBNOHIFPEE(KIAEPCAHCEO, lOFOELMBDBM))
		{
			fCEBKOIHGAE = KIAEPCAHCEO;
		}
		else if (CHBNOHIFPEE(KNMGJAKIKMH, lOFOELMBDBM))
		{
			fCEBKOIHGAE = KNMGJAKIKMH;
		}
		if (fCEBKOIHGAE == null)
		{
			PGJKIKKCAPJ = "AddEffect 未找到已显示的 Live2D 角色 character=" + EEOJANDGDGI;
			return false;
		}
		return fCEBKOIHGAE.KNFFMILJLHG(IPCJDOKIDCP, out PGJKIKKCAPJ);
	}

	internal bool AIEOCCFPLOB(float PHLIBECGKMO)
	{
		if (EMOADGJODNK != null)
		{
			return EMOADGJODNK.HIJJLECJEHJ(PHLIBECGKMO);
		}
		return true;
	}

	public void PELPBLMCPPH(IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB, bool BCICJFDEPCI, string HIJCLIPIHLO = null)
	{
		if (!NGJKALGKKDC && !NEDOLKECBBI)
		{
			CGDAIHOBLLI();
			OGHGDNFGEPC = HIJCLIPIHLO;
			NIFKNICFMKK();
			if (OMNPJLHIIBP != null)
			{
				OMNPJLHIIBP.FANBMNGPLKC = true;
			}
			NGJKALGKKDC = true;
			HBOODNPBADD(KGLHBNLBMMA: false);
			BMHLFDNGFCG(IINEHHIDJBB, BCICJFDEPCI);
			BHDJGGGHNJA(AKCLMKBOACK());
		}
	}

	public Transform DAAKNBNCNJC()
	{
		GOGCMOGPIBM();
		if (IIDLELCBEKH)
		{
			return MPDIJJFEKNE;
		}
		return transform;
	}

	private void Update()
	{
		KIAEPCAHCEO?.BOCBHOJNNHF();
		KNMGJAKIKMH?.BOCBHOJNNHF();
		KIAEPCAHCEO?.IGLNKPCMODL();
		KNMGJAKIKMH?.IGLNKPCMODL();
		KIAEPCAHCEO?.CGMPAAHDOJP();
		KNMGJAKIKMH?.CGMPAAHDOJP();
		if (NGJKALGKKDC)
		{
			if (!NEDOLKECBBI && (Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1)))
			{
				BacklogCloseRequested?.Invoke();
			}
			return;
		}
		KIAEPCAHCEO?.KGDAHDABKML(Time.unscaledDeltaTime);
		KNMGJAKIKMH?.KGDAHDABKML(Time.unscaledDeltaTime);
		KIAEPCAHCEO?.FDKFONNOPEB(Time.unscaledDeltaTime);
		KNMGJAKIKMH?.FDKFONNOPEB(Time.unscaledDeltaTime);
		KIAEPCAHCEO?.NMEDOGEHNGA(Time.unscaledDeltaTime);
		KNMGJAKIKMH?.NMEDOGEHNGA(Time.unscaledDeltaTime);
		KIAEPCAHCEO?.NHFLCGDIOHO(Time.unscaledDeltaTime);
		KNMGJAKIKMH?.NHFLCGDIOHO(Time.unscaledDeltaTime);
		KIAEPCAHCEO?.GCBAHENPKIN(Time.unscaledDeltaTime);
		KNMGJAKIKMH?.GCBAHENPKIN(Time.unscaledDeltaTime);
		PAGHEGHMDEN(Time.unscaledDeltaTime);
		if (!MDHKHJMLLIM)
		{
			return;
		}
		HJODLPIOPPO();
		if (IIDLELCBEKH)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			BackClicked?.Invoke();
			return;
		}
		if (Input.GetKeyDown(KeyCode.L))
		{
			LogClicked?.Invoke();
			return;
		}
		if (CIEMKNOIIAF.Count > 0)
		{
			for (int i = 0; i < Mathf.Min(9, CIEMKNOIIAF.Count); i++)
			{
				int key = 49 + i;
				KeyCode key2 = (KeyCode)(257 + i);
				if (Input.GetKeyDown((KeyCode)key) || Input.GetKeyDown(key2))
				{
					CIEMKNOIIAF.get_Item(i).onClick.Invoke();
					return;
				}
			}
		}
		else if (Input.GetKeyDown(KeyCode.Space))
		{
			Clicked?.Invoke();
			return;
		}
		if (!IKCGLCNGELM && Input.GetMouseButtonDown(0) && !BBPCPDCKALC())
		{
			Clicked?.Invoke();
		}
	}

	public bool MHPJLMAGLHK(string EEOJANDGDGI, Vector2 NLEPJEHDPIN, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.AOMCEFDJCLN(NLEPJEHDPIN, MKLGCENPBKL);
		return true;
	}

	internal void CKMKHBDCEAI()
	{
		RectTransform rectTransform = IDHEHBFPIOD?.GMBACJEEACH<RectTransform>("mTrans_OutGameBg");
		if (rectTransform == null)
		{
			throw new InvalidOperationException("局外 AVG 背景 Lua bind 缺失：mTrans_OutGameBg");
		}
		rectTransform.gameObject.SetActive(value: true);
	}

	public bool DMGCHDGNCFG(string EEOJANDGDGI, float MKLGCENPBKL, float FIKGBNBAOAI, float POCDAAGHMCP, float JHEENGKIABB, int GAEBINCMKIO)
	{
		string lOFOELMBDBM = NNMKIGFMLJM(EEOJANDGDGI);
		if (CHBNOHIFPEE(KIAEPCAHCEO, lOFOELMBDBM))
		{
			KIAEPCAHCEO.BNOEJEOFLMI(MKLGCENPBKL, FIKGBNBAOAI, POCDAAGHMCP, JHEENGKIABB, GAEBINCMKIO);
			return true;
		}
		if (CHBNOHIFPEE(KNMGJAKIKMH, lOFOELMBDBM))
		{
			KNMGJAKIKMH.BNOEJEOFLMI(MKLGCENPBKL, FIKGBNBAOAI, POCDAAGHMCP, JHEENGKIABB, GAEBINCMKIO);
			return true;
		}
		return false;
	}

	public bool IGNGMPNENMA(string EEOJANDGDGI, string OCMDNBHCBEH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE?.NHIDKNACLDE == null)
		{
			return false;
		}
		try
		{
			fCEBKOIHGAE.GINLOPPCLKJ(OCMDNBHCBEH);
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "CharacterExpression character=" + EEOJANDGDGI + ", expression=" + OCMDNBHCBEH + ": " + ex.Message;
			return false;
		}
	}

	public void HFHGEMIDCCP(bool EADIPOMDBDN, bool LMMPDBDGJBO)
	{
		NNBBPEIAKCH = EADIPOMDBDN;
		LNNOKDKLBIP = LMMPDBDGJBO;
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnAutoPlay", NNBBPEIAKCH);
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_AllSkip", LNNOKDKLBIP);
		OKINIBDCFAA(IDHEHBFPIOD, "mBtn_AllSkip", LNNOKDKLBIP);
	}

	public bool OGBCLGAODEG(string EEOJANDGDGI, bool ECACABAAFDJ)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		if (!ECACABAAFDJ)
		{
			fCEBKOIHGAE.BKDDLNHKCCM();
			return true;
		}
		GameObject bPNAMLNEDMJ = fCEBKOIHGAE.NHIDKNACLDE;
		CriAtomSource criAtomSource = ((FMNODFKBIBK != null) ? FMNODFKBIBK.AOBHKAPHPBJ : CriWareAudioController.DALDAHBEEEL(bPNAMLNEDMJ)?.BIOFEJMNAIB);
		if (criAtomSource == null)
		{
			return false;
		}
		fCEBKOIHGAE.BIGMFEBDOHO(criAtomSource);
		return true;
	}

	private static void BFBADCOFBBE(GameObject PJIBLJBPEAO, int MOOIAKONNFG)
	{
		if (PJIBLJBPEAO == null)
		{
			return;
		}
		PJIBLJBPEAO.layer = MOOIAKONNFG;
		foreach (Transform item in PJIBLJBPEAO.transform)
		{
			BFBADCOFBBE(item.gameObject, MOOIAKONNFG);
		}
	}

	public bool MIIKDKMICJD(string EEOJANDGDGI)
	{
		string text = NNMKIGFMLJM(EEOJANDGDGI);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (CHBNOHIFPEE(KIAEPCAHCEO, text))
		{
			GAAMPHKHEIN("Left");
			return true;
		}
		if (CHBNOHIFPEE(KNMGJAKIKMH, text))
		{
			GAAMPHKHEIN("Right");
			return true;
		}
		return false;
	}

	public void IIECHKEBJMM(DMKMMCGGAKC? LJOFMCLKPKA)
	{
		JPPJHNHFIEB = LJOFMCLKPKA;
	}

	private void BMHLFDNGFCG(IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB, bool BCICJFDEPCI)
	{
		BDKIJBNJLEL.PNIJEOPHBEE();
		if (IINEHHIDJBB != null)
		{
			for (int i = 0; i < IINEHHIDJBB.Count; i++)
			{
				DAADHFFBHKI(BDKIJBNJLEL.DADLGCOOECC(), IINEHHIDJBB.get_Item(i), GDOHPHAFIEO: false);
			}
		}
		if (BCICJFDEPCI)
		{
			DAADHFFBHKI(BDKIJBNJLEL.DADLGCOOECC(), null, GDOHPHAFIEO: true);
		}
	}

	public void GAAMPHKHEIN(string OPADFCOKLIM)
	{
		GOGCMOGPIBM();
		string text = CJBCIGAPJDA(OPADFCOKLIM);
		if (text == "all" || (text == "left" && FJOKGKDKHMI == KIAEPCAHCEO) || (text == "right" && FJOKGKDKHMI == KNMGJAKIKMH))
		{
			NIFKNICFMKK(HMNFEPEIKIO: false);
		}
		if (text == "all" || text == "left")
		{
			KIAEPCAHCEO?.BNMIMODLHDJ();
		}
		if (text == "all" || text == "right")
		{
			KNMGJAKIKMH?.BNMIMODLHDJ();
		}
	}

	public void FJCKNDEFDKB(DarKovAVGScenario NMLOGDNDIPP, DarKovAVGDialogueLine ODKPJDPIGOE, int GLNDALCDJJO, int CAPJLKIJNKM)
	{
		GOGCMOGPIBM();
		bool mDHKHJMLLIM = MDHKHJMLLIM;
		MDHKHJMLLIM = true;
		if (IIDLELCBEKH && FDAFGEHPHBB != null)
		{
			FDAFGEHPHBB.SetActive(value: true);
		}
		else if (NCJNIAKGDKG != null)
		{
			NCJNIAKGDKG.enabled = true;
		}
		ECBHFEPGIDG();
		string text = ODKPJDPIGOE?.displayName ?? string.Empty;
		string text2 = (OKMKEGGEOND = ODKPJDPIGOE?.speaker ?? string.Empty);
		JKJHMFNELJJ = string.IsNullOrWhiteSpace(text);
		TextMeshProUGUI mOEDMIKOLLM = MOEDMIKOLLM;
		string text3;
		if (string.IsNullOrWhiteSpace(text))
		{
			text3 = (string.IsNullOrWhiteSpace(text2) ? "旁白" : text2);
		}
		else
		{
			text3 = text;
		}
		mOEDMIKOLLM.text = text3;
		if (GDOGAHGLELM != null)
		{
			GDOGAHGLELM.text = $"{GLNDALCDJJO + 1}/{Mathf.Max(0, CAPJLKIJNKM)}";
		}
		OGKOIDHPDNC(text2, ODKPJDPIGOE?.noGrayOut);
		MFKHPDKIFGK(ODKPJDPIGOE?.text ?? string.Empty);
		HBOODNPBADD(KGLHBNLBMMA: false);
		if (!mDHKHJMLLIM)
		{
			if (GNDMAADLEOH != null)
			{
				GNDMAADLEOH.ResetTrigger(UIFadeOutHelper.FadeOut);
				GNDMAADLEOH.SetTrigger(UIFadeOutHelper.FadeIn);
			}
			JDEGFFBKPCH(UIFadeOutHelper.FadeIn);
		}
	}

	private void OGKOIDHPDNC(string FCLKOPMCDAO, string EBGNEPMLEAE = null)
	{
		HashSet<string> kBDNCBAAOBL = NOEIOIODJNF(FCLKOPMCDAO);
		HashSet<string> kBDNCBAAOBL2 = NOEIOIODJNF(EBGNEPMLEAE);
		KIAEPCAHCEO?.JBOGAKNJHJG(!FEIFIHHEGKK(KIAEPCAHCEO, kBDNCBAAOBL, JKJHMFNELJJ) && !FEIFIHHEGKK(KIAEPCAHCEO, kBDNCBAAOBL2, EGODEPKGLHK: true));
		KNMGJAKIKMH?.JBOGAKNJHJG(!FEIFIHHEGKK(KNMGJAKIKMH, kBDNCBAAOBL, JKJHMFNELJJ) && !FEIFIHHEGKK(KNMGJAKIKMH, kBDNCBAAOBL2, EGODEPKGLHK: true));
	}

	public void PBCNACDDGOE(DHGFHPBEKHN.CBDILAGHPPG GDOKHMHOCKH)
	{
		EDAAOLCAOPF = GDOKHMHOCKH == DHGFHPBEKHN.CBDILAGHPPG.Mobile;
		for (int i = 0; i < OPHJEHGMFNE.Count; i++)
		{
			PCKeyComponent pCKeyComponent = ((OPHJEHGMFNE.get_Item(i) != null) ? OPHJEHGMFNE.get_Item(i).GetComponent<LuaBindingNew>() : null)?.GMBACJEEACH<PCKeyComponent>("mPCKey");
			if (pCKeyComponent != null)
			{
				pCKeyComponent.gameObject.SetActive(!EDAAOLCAOPF && i < 9);
			}
		}
		if (EDAAOLCAOPF)
		{
			FEIDIGMABNN();
		}
		else
		{
			ECBHFEPGIDG();
		}
	}

	[IteratorStateMachine(typeof(EFLAANMPGIG))]
	private IEnumerator BNJDAEBKCDL(Action MEIFHFPEKJG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new EFLAANMPGIG(0)
		{
			_003C_003E4__this = this,
			closed = MEIFHFPEKJG
		};
	}

	private static void JNBLJPKPKDA(RectTransform ODKMBEEDKME, float MDANKFBCFDK, float KJAICMGBEOB, float KOKKONFAHHP, float CFNDFBIBMJE)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000f: Stack underflow*/ > /*Error near IL_000f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ != /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0012: Stack underflow*// /*Error near IL_0012: Stack underflow*/;
	}

	public bool AEADIBBHODK()
	{
		if (!OJACHNFHIDJ())
		{
			return false;
		}
		DKELDIFGIHF?.ClearDelay();
		DKELDIFGIHF?.ForceUpdate(ignoreActiveState: true);
		OMNPJLHIIBP.HBBBCLOIDPP();
		return true;
	}

	public void CEENGEIKLPH(bool PPPEAFMFOCE)
	{
		if (!(EGKJHOHLIBN == null))
		{
			EGKJHOHLIBN.interactable = PPPEAFMFOCE;
			Component component = IDHEHBFPIOD?.BOPCJOMIGAC("mTrans_Skip");
			if (component != null)
			{
				component.gameObject.SetActive(PPPEAFMFOCE);
			}
			else
			{
				EGKJHOHLIBN.gameObject.SetActive(PPPEAFMFOCE);
			}
		}
	}

	private void ECBHFEPGIDG()
	{
		if (!IIDLELCBEKH || !MDHKHJMLLIM || EDAAOLCAOPF || JCPEIFOBNMM || JJKNJKMJLMH == null)
		{
			return;
		}
		JCPEIFOBNMM = true;
		JJKNJKMJLMH.HBADCEFODGB(KeyCode.Escape, JLDGGELFEJC);
		JJKNJKMJLMH.HBADCEFODGB(KeyCode.L, DMJDICPAFOC);
		JJKNJKMJLMH.HBADCEFODGB(KeyCode.Space, GNANMLPBMIA);
		for (int i = 0; i < 9; i++)
		{
			DLEGFOJOJCH CS_0024_003C_003E8__locals2 = new DLEGFOJOJCH();
			CS_0024_003C_003E8__locals2._003C_003E4__this = this;
			CS_0024_003C_003E8__locals2.index = i;
			JJKNJKMJLMH.HBADCEFODGB((KeyCode)(49 + i), () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			});
			JJKNJKMJLMH.HBADCEFODGB((KeyCode)(257 + i), () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAF*/;
			});
		}
	}

	[IteratorStateMachine(typeof(JKPEBBNNOKM))]
	internal IEnumerable<GameObject> HHFOKILAPHL(string EEOJANDGDGI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JKPEBBNNOKM(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__characterName = EEOJANDGDGI
		};
	}

	[CompilerGenerated]
	private void AMIHHCDDBCC()
	{
		BacklogCloseRequested?.Invoke();
	}

	internal static string PNBDFCIFHCH(Text FGEANDDHBBM)
	{
		LocalizedText component = FGEANDDHBBM.GetComponent<LocalizedText>();
		if (component != null)
		{
			if (component.needChange && component.JAIKGBBLLNO > 0)
			{
				LJKAONNAMOB lJKAONNAMOB = LKPKEOCIFAI.FJHELPGOLFH(component.JAIKGBBLLNO);
				if (lJKAONNAMOB != null)
				{
					FGEANDDHBBM.text = JPKBLHJDOAI.MEKONCAOKFG(lJKAONNAMOB.EIMFKKINHMG);
				}
				else
				{
					UnityEngine.Debug.LogError($"[DarKovAVG] Backlog title hint is missing: {component.JAIKGBBLLNO}");
				}
			}
			component.needChange = false;
		}
		return FGEANDDHBBM.text;
	}

	public void ANFLADNALAO(bool KGLHBNLBMMA)
	{
		IHDLHHPFCMI = KGLHBNLBMMA;
		OKINIBDCFAA(IDHEHBFPIOD, "mTrans_BtnShowLog", IHDLHHPFCMI);
	}

	private void KHAMIDKFIEK(bool ABNNCEIBMHB)
	{
		EMOADGJODNK?.LMKNPKMIFCF(ABNNCEIBMHB);
		if (ABNNCEIBMHB)
		{
			if (!(MJIGHMEIJBF != null))
			{
				GameObject gameObject = IDHEHBFPIOD.gameObject;
				CanvasGroup canvasGroup = gameObject.GetComponent<CanvasGroup>();
				if (canvasGroup == null)
				{
					canvasGroup = gameObject.AddComponent<CanvasGroup>();
				}
				MJIGHMEIJBF = canvasGroup;
				PEGEOPPGGEM = MJIGHMEIJBF.alpha;
				KCEDIBNFPBG = MJIGHMEIJBF.blocksRaycasts;
				OCGGANKDEKO = MJIGHMEIJBF.interactable;
				MJIGHMEIJBF.alpha = 0f;
				MJIGHMEIJBF.blocksRaycasts = false;
				MJIGHMEIJBF.interactable = false;
			}
		}
		else if (MJIGHMEIJBF != null)
		{
			MJIGHMEIJBF.alpha = PEGEOPPGGEM;
			MJIGHMEIJBF.blocksRaycasts = KCEDIBNFPBG;
			MJIGHMEIJBF.interactable = OCGGANKDEKO;
			MJIGHMEIJBF = null;
		}
	}

	public bool JGFCMPIDEGA()
	{
		if (FBENCFKBLLJ > 0)
		{
			return OFOIINBMGBH();
		}
		return false;
	}

	public void IBINBMPJNIO()
	{
		KIAEPCAHCEO?.OAHJBCCEDKP();
		KNMGJAKIKMH?.OAHJBCCEDKP();
	}

	private static RectTransform FCMHJLKADPB(string LOFOELMBDBM, Transform NMMILDIJDLE)
	{
		RectTransform component = new GameObject(LOFOELMBDBM, typeof(RectTransform)).GetComponent<RectTransform>();
		component.SetParent(NMMILDIJDLE, worldPositionStays: false);
		return component;
	}

	private bool OFOIINBMGBH()
	{
		if (FMNODFKBIBK == null)
		{
			return CriWareAudioController.JGFCMPIDEGA(CJPBAMBADCO);
		}
		return FMNODFKBIBK.JGFCMPIDEGA;
	}

	private byte EKMMLNOJJID()
	{
		if (JPPJHNHFIEB.HasValue)
		{
			try
			{
				return (byte)Mathf.Clamp(NEHJGGJBEDO.CBLDDEDLAKD(JPPJHNHFIEB.Value), 1, 255);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[DarKovAVG] 预览字幕默认速度读取失败，使用默认值 30: " + ex.Message);
				return 30;
			}
		}
		if (GameRoot.Instance == null)
		{
			return 30;
		}
		try
		{
			return (byte)Mathf.Clamp(NEHJGGJBEDO.OBMOBGIMDIG(), 1, 255);
		}
		catch (Exception ex2)
		{
			UnityEngine.Debug.LogWarning("[DarKovAVG] 字幕速度读取失败，使用预览默认值 30: " + ex2.Message);
			return 30;
		}
	}

	public bool EGAGJCAPPKG(DarKovAVGCommand IPGDKGJKDNO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		GOGCMOGPIBM();
		if (IPGDKGJKDNO == null)
		{
			PGJKIKKCAPJ = "ShowLive2D 指令为空";
			return false;
		}
		string text = FHDGEHAADBM((!string.IsNullOrWhiteSpace(IPGDKGJKDNO.femalePrefabPath) && Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1) ? IPGDKGJKDNO.femalePrefabPath : IPGDKGJKDNO.prefabPath);
		if (string.IsNullOrEmpty(text))
		{
			PGJKIKKCAPJ = "ShowLive2D prefabPath 为空";
			return false;
		}
		FCEBKOIHGAE fCEBKOIHGAE = LBDLGMEBKAF(IPGDKGJKDNO.position);
		try
		{
			if (fCEBKOIHGAE.DFNBBNLPCJJ(IPGDKGJKDNO, text))
			{
				OGKOIDHPDNC(OKMKEGGEOND);
				return true;
			}
			if (FJOKGKDKHMI == fCEBKOIHGAE)
			{
				NIFKNICFMKK(HMNFEPEIKIO: false);
			}
			fCEBKOIHGAE.FJCKNDEFDKB(IPGDKGJKDNO, text);
			OGKOIDHPDNC(OKMKEGGEOND);
			return true;
		}
		catch (Exception arg)
		{
			fCEBKOIHGAE.BNMIMODLHDJ();
			FCEBKOIHGAE kIAEPCAHCEO = KIAEPCAHCEO;
			if (kIAEPCAHCEO == null || !kIAEPCAHCEO.GHBBPPICJHA)
			{
				FCEBKOIHGAE kNMGJAKIKMH = KNMGJAKIKMH;
				if (kNMGJAKIKMH == null || !kNMGJAKIKMH.GHBBPPICJHA)
				{
					FAGMPMCOPHF();
				}
			}
			PGJKIKKCAPJ = $"Live2D 显示失败 path={text}\n{arg}";
			return false;
		}
	}

	public bool JAJDIGCGOLP(string BKMKLPILHGN, float NCAKKBGLALN)
	{
		Transform transform = JECNNFFMLHE((FDAFGEHPHBB != null) ? FDAFGEHPHBB.transform : NCJNIAKGDKG?.transform, BKMKLPILHGN);
		if (transform == null)
		{
			return false;
		}
		CanvasGroup canvasGroup = transform.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = transform.gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = Mathf.Clamp01(NCAKKBGLALN);
		return true;
	}

	private static bool FEIFIHHEGKK(FCEBKOIHGAE LIIAEDJDEMG, HashSet<string> KBDNCBAAOBL, bool EGODEPKGLHK)
	{
		if (LIIAEDJDEMG == null || !LIIAEDJDEMG.GHBBPPICJHA || KBDNCBAAOBL == null || KBDNCBAAOBL.Count == 0)
		{
			return false;
		}
		if (KBDNCBAAOBL.Contains(NNMKIGFMLJM(LIIAEDJDEMG.AGNKAHGDDOH)))
		{
			return true;
		}
		if (EGODEPKGLHK)
		{
			return KBDNCBAAOBL.Contains(NNMKIGFMLJM(LIIAEDJDEMG.LJADNMHNAMP));
		}
		return false;
	}

	internal static T MKADAHGKDAH<T>(Transform IIHMKDNGOAA, string BKMKLPILHGN) where T : Component
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		T[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<T>(includeInactive: true);
		foreach (T val in componentsInChildren)
		{
			if (val != null && string.Equals(val.gameObject.name, BKMKLPILHGN, StringComparison.Ordinal))
			{
				return val;
			}
		}
		return null;
	}

	private bool BBPCPDCKALC()
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			position = Input.mousePosition
		};
		List<RaycastResult> list = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, list);
		foreach (RaycastResult item in list)
		{
			Selectable selectable = item.gameObject?.GetComponentInParent<Selectable>();
			if (!(selectable == null))
			{
				if (selectable == EGKJHOHLIBN)
				{
					return true;
				}
				if (selectable == DGGNCDHFCDF || selectable == BLNINMPAABC || selectable == MINFCIPCAJM)
				{
					return true;
				}
				if (HLECLHJJANP != null && selectable.transform.IsChildOf(HLECLHJJANP))
				{
					return true;
				}
				if (BHIJGFLOJBG != null && selectable.transform.IsChildOf(BHIJGFLOJBG.transform))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool AGGNPABDLLC(float MDIJHOFAPFM)
	{
		if (!CGPLBGJFGGE || GNDMAADLEOH == null || !GNDMAADLEOH.isActiveAndEnabled || GNDMAADLEOH.runtimeAnimatorController == null)
		{
			return true;
		}
		PDOPGABEMGJ += MDIJHOFAPFM;
		AnimatorStateInfo currentAnimatorStateInfo = GNDMAADLEOH.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("FadeOut"))
		{
			ABHIJNGIBLM = true;
			if (currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				return true;
			}
		}
		else if (ABHIJNGIBLM)
		{
			return true;
		}
		return PDOPGABEMGJ >= 5f;
	}

	private static bool CHBNOHIFPEE(FCEBKOIHGAE LIIAEDJDEMG, string LOFOELMBDBM)
	{
		if (LIIAEDJDEMG != null && LIIAEDJDEMG.GHBBPPICJHA)
		{
			if (!string.Equals(NNMKIGFMLJM(LIIAEDJDEMG.AGNKAHGDDOH), LOFOELMBDBM, StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(NNMKIGFMLJM(LIIAEDJDEMG.LJADNMHNAMP), LOFOELMBDBM, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static HashSet<string> NOEIOIODJNF(string FCLKOPMCDAO)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(FCLKOPMCDAO))
		{
			return hashSet;
		}
		string[] array = FCLKOPMCDAO.Split(new char[6] { ',', '，', '、', '/', '|', '&' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = NNMKIGFMLJM(array[i]);
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	public bool AEBKIKIFKMO(int JLJHBKBMGJD, string FCLKOPMCDAO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		NIFKNICFMKK();
		if (JLJHBKBMGJD <= 0)
		{
			return true;
		}
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			PGJKIKKCAPJ = $"语音播放失败：CRI 音频系统未初始化 voiceId={JLJHBKBMGJD}";
			return false;
		}
		if (LKPKEOCIFAI.KFHLCPMNANK == null)
		{
			PGJKIKKCAPJ = $"语音播放失败：Audio 表未初始化 voiceId={JLJHBKBMGJD}";
			return false;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(JLJHBKBMGJD, ignoreEmpty: true);
		if (dataById == null || !CGBMGEDJEOK.APBHHJMBOJF(dataById.DNJKIJKGJMI, out var MBLPFGDKBDM) || MBLPFGDKBDM != PIHHLFFNOCK.Voice)
		{
			PGJKIKKCAPJ = $"语音播放失败：Audio 表不存在该 Voice 类型配置 voiceId={JLJHBKBMGJD}";
			return false;
		}
		FJOKGKDKHMI = KILEHIEEDCD(FCLKOPMCDAO, JKJHMFNELJJ);
		CJPBAMBADCO = FJOKGKDKHMI?.NHIDKNACLDE;
		try
		{
			if (FMNODFKBIBK != null)
			{
				if (!FMNODFKBIBK.BDMJNEDNEBM(JLJHBKBMGJD, out PGJKIKKCAPJ))
				{
					return false;
				}
			}
			else
			{
				CGBMGEDJEOK.NKKGDLBIJJL(JLJHBKBMGJD, CJPBAMBADCO);
			}
			FBENCFKBLLJ = JLJHBKBMGJD;
			FHHDIJIOFJJ = OFOIINBMGBH();
			MMCHMGJPHMM = 0f;
			if (FJOKGKDKHMI != null)
			{
				CriAtomSource criAtomSource = ((FMNODFKBIBK != null) ? FMNODFKBIBK.AOBHKAPHPBJ : CriWareAudioController.DALDAHBEEEL(CJPBAMBADCO)?.BIOFEJMNAIB);
				if (criAtomSource != null)
				{
					FJOKGKDKHMI.BIGMFEBDOHO(criAtomSource);
				}
			}
			return true;
		}
		catch (Exception arg)
		{
			NIFKNICFMKK();
			PGJKIKKCAPJ = $"语音播放异常 voiceId={JLJHBKBMGJD}\n{arg}";
			return false;
		}
	}

	private void HBOODNPBADD(bool KGLHBNLBMMA)
	{
		KGLHBNLBMMA &= !IKCGLCNGELM;
		if (ALPPMJFNHJJ != null && ALPPMJFNHJJ.gameObject.activeSelf != KGLHBNLBMMA)
		{
			ALPPMJFNHJJ.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	private static void IGCJAKDKJNG(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(BPNAMLNEDMJ);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(BPNAMLNEDMJ);
			}
		}
	}

	private void CBAPAHLGFGL(int JFDBEBMJNEE)
	{
		if (!NGJKALGKKDC && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < CIEMKNOIIAF.Count)
		{
			CIEMKNOIIAF.get_Item(JFDBEBMJNEE).onClick.Invoke();
		}
	}

	public bool IGNGMPNENMA(string EEOJANDGDGI, string OCMDNBHCBEH)
	{
		string PGJKIKKCAPJ;
		return IGNGMPNENMA(EEOJANDGDGI, OCMDNBHCBEH, out PGJKIKKCAPJ);
	}

	public void FFCNKILAMDJ(Action MEIFHFPEKJG = null)
	{
		if (NGJKALGKKDC && !NEDOLKECBBI)
		{
			BHDJGGGHNJA(BNJDAEBKCDL(MEIFHFPEKJG));
		}
	}

	public bool DBKMEDNILIF(string EEOJANDGDGI, Vector2 OPADFCOKLIM, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.FAGBGLMGPPH(OPADFCOKLIM, MKLGCENPBKL);
		return true;
	}

	public void EHMAIGAACAG()
	{
		if (CGPLBGJFGGE && GNDMAADLEOH != null)
		{
			GNDMAADLEOH.ResetTrigger(UIFadeOutHelper.FadeOut);
			GNDMAADLEOH.updateMode = IPPMLNMDPBF;
			GNDMAADLEOH.speed = FDAJLHMCPDE;
		}
		CGPLBGJFGGE = false;
	}

	private void MFKHPDKIFGK(string EFAOABPGIJN)
	{
		if (!(NILJJMPKEJF == null))
		{
			if (DKELDIFGIHF == null)
			{
				DKELDIFGIHF = NILJJMPKEJF.gameObject.GetComponent<TextMeshProNovelText>();
			}
			if (OMNPJLHIIBP == null)
			{
				OMNPJLHIIBP = NILJJMPKEJF.gameObject.GetComponent<UguiTextFadeTMP>();
			}
			if (OMNPJLHIIBP != null)
			{
				OMNPJLHIIBP.DMCJEMINDPK = EKMMLNOJJID();
			}
			if (DKELDIFGIHF == null)
			{
				NILJJMPKEJF.text = EFAOABPGIJN ?? string.Empty;
				return;
			}
			DKELDIFGIHF.SetDelayNovelTextData(GJDPMDEIOPG(EFAOABPGIJN));
			DKELDIFGIHF.ForceUpdate(ignoreActiveState: true);
		}
	}

	public bool LIMMJBHKMIH(string BKMKLPILHGN, bool ECACABAAFDJ)
	{
		Transform transform = JECNNFFMLHE((FDAFGEHPHBB != null) ? FDAFGEHPHBB.transform : NCJNIAKGDKG?.transform, BKMKLPILHGN);
		if (transform == null)
		{
			return false;
		}
		transform.gameObject.SetActive(ECACABAAFDJ);
		return true;
	}

	public bool NDBDMADLOCI(string EEOJANDGDGI, Vector2 OPADFCOKLIM, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.JFHMLEBGAKL(OPADFCOKLIM, MKLGCENPBKL);
		return true;
	}

	public bool GLFMAKPPKDC(string JPPNLLAHIOL, string ILCCKGIIDBC, out float CAOAPJAAPHP)
	{
		CAOAPJAAPHP = 0f;
		GOGCMOGPIBM();
		FCEBKOIHGAE fCEBKOIHGAE = null;
		if (!string.IsNullOrWhiteSpace(JPPNLLAHIOL))
		{
			fCEBKOIHGAE = KILEHIEEDCD(JPPNLLAHIOL, EGODEPKGLHK: true);
		}
		if (fCEBKOIHGAE == null)
		{
			string text = ILCCKGIIDBC?.Trim() ?? string.Empty;
			if (text.IndexOf("左", StringComparison.Ordinal) >= 0)
			{
				fCEBKOIHGAE = KIAEPCAHCEO;
			}
			else if (text.IndexOf("右", StringComparison.Ordinal) >= 0)
			{
				fCEBKOIHGAE = KNMGJAKIKMH;
			}
			else if (KIAEPCAHCEO.GHBBPPICJHA != KNMGJAKIKMH.GHBBPPICJHA)
			{
				fCEBKOIHGAE = (KIAEPCAHCEO.GHBBPPICJHA ? KIAEPCAHCEO : KNMGJAKIKMH);
			}
		}
		return fCEBKOIHGAE?.MKFAGKHNEND(GINABCCOGHE, out CAOAPJAAPHP) ?? false;
	}

	public bool EPDECJJCADF()
	{
		EHMAIGAACAG();
		IJHHMDFBELJ();
		NIFKNICFMKK();
		if (OMNPJLHIIBP != null)
		{
			OMNPJLHIIBP.FANBMNGPLKC = true;
		}
		MDHKHJMLLIM = false;
		FEIDIGMABNN();
		HBOODNPBADD(KGLHBNLBMMA: false);
		bool result = ABEHEMFLMAE();
		if (GNDMAADLEOH == null || !GNDMAADLEOH.isActiveAndEnabled || GNDMAADLEOH.runtimeAnimatorController == null || GNDMAADLEOH.layerCount == 0 || !GNDMAADLEOH.HasState(0, Animator.StringToHash(GNDMAADLEOH.GetLayerName(0) + ".FadeOut")))
		{
			return result;
		}
		IPPMLNMDPBF = GNDMAADLEOH.updateMode;
		FDAJLHMCPDE = GNDMAADLEOH.speed;
		GNDMAADLEOH.updateMode = AnimatorUpdateMode.UnscaledTime;
		GNDMAADLEOH.speed = 1f;
		CGPLBGJFGGE = true;
		ABHIJNGIBLM = false;
		PDOPGABEMGJ = 0f;
		GNDMAADLEOH.ResetTrigger(UIFadeOutHelper.FadeIn);
		GNDMAADLEOH.SetTrigger(UIFadeOutHelper.FadeOut);
		return true;
	}

	private void BHDJGGGHNJA(IEnumerator EEPBANFOHEC)
	{
		if (MKNEJNDGHJH != null)
		{
			StopCoroutine(MKNEJNDGHJH);
		}
		MKNEJNDGHJH = StartCoroutine(EEPBANFOHEC);
	}

	[IteratorStateMachine(typeof(OHGKACDJHEC))]
	private IEnumerator AKCLMKBOACK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OHGKACDJHEC(0)
		{
			_003C_003E4__this = this
		};
	}

	public void BCDANIFDOMP(DarKovAVGOptionData GMIPMGAEFIL, Action<int> AEGBDPPNNHC)
	{
		AELNBIOBLPJ aELNBIOBLPJ = new AELNBIOBLPJ();
		aELNBIOBLPJ.selected = AEGBDPPNNHC;
		LBLDLGMGLDM();
		if (HLECLHJJANP == null || JNKFLONDIGO == null || GMIPMGAEFIL?.items == null || GMIPMGAEFIL.items.Count == 0)
		{
			return;
		}
		HLECLHJJANP.gameObject.SetActive(value: false);
		for (int i = 0; i < GMIPMGAEFIL.items.Count; i++)
		{
			EPMECHBLDFI CS_0024_003C_003E8__locals2 = new EPMECHBLDFI();
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1 = aELNBIOBLPJ;
			CS_0024_003C_003E8__locals2.index = i;
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/ES/AVG/Btn_ESAVG3DInteractiveItem.prefab", JNKFLONDIGO);
			if (gameObject == null)
			{
				UnityEngine.Debug.LogError("[DarKovAVG] 正式选项 Prefab 加载失败 path=Assets/_UI/ES/AVG/Btn_ESAVG3DInteractiveItem.prefab");
				continue;
			}
			CMFNBIAPOFI(gameObject);
			CKKGNLJGGJD(gameObject);
			LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
			Text text = component?.GMBACJEEACH<Text>("mText_Name") ?? MKADAHGKDAH<Text>(gameObject.transform, "Text_Name");
			TextMeshProUGUI textMeshProUGUI = component?.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text") ?? gameObject.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
			Button button = component?.GMBACJEEACH<Button>("mBtn_Interactive") ?? gameObject.GetComponentInChildren<Button>(includeInactive: true);
			RectTransform rectTransform = component?.GMBACJEEACH<RectTransform>("mTrans_Chat");
			RectTransform rectTransform2 = component?.GMBACJEEACH<RectTransform>("mTrans_End");
			RectTransform rectTransform3 = component?.GMBACJEEACH<RectTransform>("mTrans_GrpCost");
			PCKeyComponent pCKeyComponent = component?.GMBACJEEACH<PCKeyComponent>("mPCKey");
			if (text != null)
			{
				text.text = GMIPMGAEFIL.items.get_Item(i).text ?? string.Empty;
			}
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.text = GMIPMGAEFIL.items.get_Item(i).text ?? string.Empty;
			}
			if (rectTransform != null)
			{
				rectTransform.gameObject.SetActive(value: true);
			}
			if (rectTransform2 != null)
			{
				rectTransform2.gameObject.SetActive(value: false);
			}
			if (rectTransform3 != null)
			{
				rectTransform3.gameObject.SetActive(value: false);
			}
			if (pCKeyComponent != null)
			{
				bool flag = i < 9 && !EDAAOLCAOPF && GameRoot.Instance != null;
				pCKeyComponent.gameObject.SetActive(flag);
				if (flag)
				{
					JLAOALIBKFD jLAOALIBKFD = new JLAOALIBKFD(pCKeyComponent.GPJCOMGOKNB().transform);
					jLAOALIBKFD.MHCBHMHCEJC((i + 1).ToString());
					if (jLAOALIBKFD.NJLJPBDMGMN != null)
					{
						jLAOALIBKFD.NJLJPBDMGMN.onClick.RemoveAllListeners();
						jLAOALIBKFD.NJLJPBDMGMN.onClick.AddListener(() =>
						{
							if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Not a type handle*/;
						});
					}
				}
			}
			if (button != null)
			{
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Not a type handle*/;
				});
				CIEMKNOIIAF.Add(button);
			}
			OPHJEHGMFNE.Add(gameObject);
		}
		HLECLHJJANP.gameObject.SetActive(value: true);
		HLECLHJJANP.GetComponent<UISortingOrderController>()?.GNFDKJFLNKC(ABGIDPCIHHI: true);
		CEENGEIKLPH(PPPEAFMFOCE: false);
		HBOODNPBADD(KGLHBNLBMMA: false);
		if (CIEMKNOIIAF.Count > 0 && EventSystem.current != null)
		{
			EventSystem.current.SetSelectedGameObject(CIEMKNOIIAF.get_Item(0).gameObject);
		}
	}

	private void NIFKNICFMKK(bool HMNFEPEIKIO)
	{
		if (FBENCFKBLLJ > 0)
		{
			if (FMNODFKBIBK != null)
			{
				FMNODFKBIBK.NIFKNICFMKK();
			}
			else
			{
				CriWareAudioController.NIFKNICFMKK(CJPBAMBADCO);
			}
		}
		FJOKGKDKHMI?.BKDDLNHKCCM(HMNFEPEIKIO);
		FJOKGKDKHMI = null;
		CJPBAMBADCO = null;
		FBENCFKBLLJ = 0;
		FHHDIJIOFJJ = false;
		MMCHMGJPHMM = 0f;
	}

	private static Camera CHEOHJFGEMK(Transform NMMILDIJDLE, int EMGPAPOMHNA)
	{
		GameObject gameObject = new GameObject("DarKovAVGUICamera");
		gameObject.layer = EMGPAPOMHNA;
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		gameObject.transform.localPosition = new Vector3(0f, 0f, -10f);
		Camera camera = gameObject.AddComponent<Camera>();
		camera.clearFlags = CameraClearFlags.Nothing;
		camera.backgroundColor = new Color(49f / 255f, 77f / 255f, 121f / 255f, 1f / 51f);
		camera.orthographic = true;
		camera.orthographicSize = 5.4f;
		camera.nearClipPlane = 0.3f;
		camera.farClipPlane = 1000f;
		camera.depth = 60f;
		camera.cullingMask = 1 << EMGPAPOMHNA;
		camera.allowHDR = false;
		camera.allowMSAA = true;
		UniversalAdditionalCameraData universalAdditionalCameraData = gameObject.AddComponent<UniversalAdditionalCameraData>();
		universalAdditionalCameraData.renderType = CameraRenderType.CustomUILinear;
		universalAdditionalCameraData.SetRenderer(1);
		universalAdditionalCameraData.needAlpha = false;
		universalAdditionalCameraData.requiresColorTexture = false;
		universalAdditionalCameraData.requiresDepthTexture = false;
		return camera;
	}

	public void NIFKNICFMKK()
	{
		NIFKNICFMKK(HMNFEPEIKIO: true);
	}

	private static void OKINIBDCFAA(LuaBindingNew NFOHEPHCHGM, string JMEHJMHMAMH, bool ECACABAAFDJ)
	{
		Component component = NFOHEPHCHGM?.BOPCJOMIGAC(JMEHJMHMAMH);
		if (component != null)
		{
			component.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	private static string NNMKIGFMLJM(string IMBDBDFDNLH)
	{
		return (IMBDBDFDNLH ?? string.Empty).Trim().Replace(" ", string.Empty);
	}

	internal static void DAADHFFBHKI(Transform OIAPNLFMIFI, DarKovAVGBacklogEntry AKOPIEPIMGE, bool GDOHPHAFIEO)
	{
		if (!(OIAPNLFMIFI == null))
		{
			if (OIAPNLFMIFI.parent != null)
			{
				BFBADCOFBBE(OIAPNLFMIFI.gameObject, OIAPNLFMIFI.parent.gameObject.layer);
			}
			CKKGNLJGGJD(OIAPNLFMIFI.gameObject);
			LuaBindingNew component = OIAPNLFMIFI.GetComponent<LuaBindingNew>();
			TextMeshProUGUI textMeshProUGUI = component?.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Name") ?? MKADAHGKDAH<TextMeshProUGUI>(OIAPNLFMIFI, "Text_Name");
			TextMeshProUGUI textMeshProUGUI2 = component?.GMBACJEEACH<TextMeshProUGUI>("mTextMeshProUGUI_Text_Content") ?? MKADAHGKDAH<TextMeshProUGUI>(OIAPNLFMIFI, "Text_Content");
			RectTransform rectTransform = component?.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
			RectTransform rectTransform2 = component?.GMBACJEEACH<RectTransform>("mTrans_BtnSound");
			Button button = component?.GMBACJEEACH<Button>("mBtn_Sound");
			RectTransform rectTransform3 = component?.GMBACJEEACH<RectTransform>("mTrans_NameMask");
			bool flag = AKOPIEPIMGE != null && AKOPIEPIMGE.Type == NPKCMHBECDP.Selection;
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.text = (GDOHPHAFIEO ? string.Empty : (AKOPIEPIMGE?.DisplayName ?? string.Empty));
			}
			if (textMeshProUGUI2 != null)
			{
				textMeshProUGUI2.text = (GDOHPHAFIEO ? "." : (AKOPIEPIMGE?.Text ?? string.Empty));
			}
			if (textMeshProUGUI != null)
			{
				textMeshProUGUI.gameObject.SetActive(!GDOHPHAFIEO && !flag && !string.IsNullOrWhiteSpace(AKOPIEPIMGE?.DisplayName));
			}
			if (rectTransform3 != null)
			{
				rectTransform3.gameObject.SetActive(value: false);
			}
			if (rectTransform != null)
			{
				rectTransform.gameObject.SetActive(flag);
			}
			if (rectTransform2 != null)
			{
				rectTransform2.gameObject.SetActive(value: false);
			}
			if (button != null)
			{
				button.interactable = false;
			}
			(OIAPNLFMIFI.GetComponent<DarKovAVGBacklogEllipsis>() ?? OIAPNLFMIFI.gameObject.AddComponent<DarKovAVGBacklogEllipsis>()).OKKCCPOEPCF(textMeshProUGUI2, GDOHPHAFIEO);
		}
	}

	private void GOGCMOGPIBM()
	{
		if (IDHEHBFPIOD == null)
		{
			EHGLJBBGFFH(gameObject);
		}
	}

	private void KNKFKGNCJLC()
	{
		if (!(FDAFGEHPHBB == null))
		{
			if (FDAFGEHPHBB.GetComponent<Canvas>() == null)
			{
				FDAFGEHPHBB.AddComponent<Canvas>();
			}
			if (FDAFGEHPHBB.GetComponent<GraphicRaycaster>() == null)
			{
				FDAFGEHPHBB.AddComponent<GraphicRaycaster>();
			}
			Canvas[] componentsInChildren = FDAFGEHPHBB.GetComponentsInChildren<Canvas>(includeInactive: true);
			foreach (Canvas canvas in componentsInChildren)
			{
				canvas.overrideSorting = true;
				canvas.sortingOrder = 1000 + Mathf.Max(0, canvas.sortingOrder);
			}
		}
	}

	private void IJHHMDFBELJ()
	{
		KHAMIDKFIEK(ABNNCEIBMHB: false);
		if (MKNEJNDGHJH != null)
		{
			StopCoroutine(MKNEJNDGHJH);
			MKNEJNDGHJH = null;
		}
		if (AEFFJFIAHHJ != null)
		{
			AEFFJFIAHHJ.SetActive(value: false);
		}
		if (IDHEHBFPIOD != null)
		{
			IDHEHBFPIOD.gameObject.SetActive(value: true);
		}
		if (OMNPJLHIIBP != null)
		{
			OMNPJLHIIBP.FANBMNGPLKC = false;
		}
		NGJKALGKKDC = false;
		NEDOLKECBBI = false;
	}

	private void HJODLPIOPPO()
	{
		bool kGLHBNLBMMA = MDHKHJMLLIM && !NGJKALGKKDC && CIEMKNOIIAF.Count == 0 && !OJACHNFHIDJ();
		HBOODNPBADD(kGLHBNLBMMA);
	}

	public void CMHKIJOIMMJ(bool KGLHBNLBMMA)
	{
		if (PCKFNAAAJGJ != null)
		{
			PCKFNAAAJGJ.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	private void EIIHGDHMAMK()
	{
		Transform transform = JECNNFFMLHE(IDHEHBFPIOD.transform, "GrpTop");
		if (transform == null)
		{
			throw new InvalidOperationException("正式 AVG UI 缺少 GrpTop");
		}
		BCPNPINKPAA(transform.gameObject, EACOILHKGIO, 101, IIDLELCBEKH);
		BCPNPINKPAA(HLECLHJJANP.gameObject, EACOILHKGIO, 101, IIDLELCBEKH);
	}

	public static DarKovAVGDebugOverlay OFCOCHELHCL(GameObject HMEFPACFEBG)
	{
		if (HMEFPACFEBG == null)
		{
			throw new ArgumentNullException("panelView");
		}
		DarKovAVGDebugOverlay darKovAVGDebugOverlay = HMEFPACFEBG.GetComponent<DarKovAVGDebugOverlay>() ?? HMEFPACFEBG.AddComponent<DarKovAVGDebugOverlay>();
		darKovAVGDebugOverlay.NIACJGJBLCC(HMEFPACFEBG);
		return darKovAVGDebugOverlay;
	}

	private void EHGLJBBGFFH(GameObject IIHMKDNGOAA)
	{
		IIHMKDNGOAA.SetActive(value: false);
		int num = LayerMask.NameToLayer("UI");
		if (num < 0)
		{
			num = 0;
		}
		IIHMKDNGOAA.layer = num;
		EACOILHKGIO = CHEOHJFGEMK(IIHMKDNGOAA.transform, num);
		GameObject gameObject = new GameObject("DarKovAVGCanvas", typeof(RectTransform));
		gameObject.layer = num;
		EEBGDDIAHBB = gameObject.GetComponent<RectTransform>();
		MPDIJJFEKNE = EEBGDDIAHBB;
		EEBGDDIAHBB.SetParent(IIHMKDNGOAA.transform, worldPositionStays: false);
		NCJNIAKGDKG = gameObject.AddComponent<Canvas>();
		NCJNIAKGDKG.renderMode = RenderMode.ScreenSpaceCamera;
		NCJNIAKGDKG.worldCamera = EACOILHKGIO;
		NCJNIAKGDKG.planeDistance = 15f;
		NCJNIAKGDKG.sortingOrder = 0;
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = new Vector2(1920f, 1080f);
		canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		canvasScaler.matchWidthOrHeight = 1f;
		gameObject.AddComponent<GraphicRaycaster>();
		if (EventSystem.current == null)
		{
			new GameObject("DarKovAVGEventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(IIHMKDNGOAA.transform, worldPositionStays: false);
		}
		KNCMOPDDNOD(EEBGDDIAHBB);
		KIAEPCAHCEO = new FCEBKOIHGAE(this, "Left", KDEOFGCFKKP, OCIDBBHAIGP: true);
		KNMGJAKIKMH = new FCEBKOIHGAE(this, "Right", IFEBDFBPNBF, OCIDBBHAIGP: false);
		GINABCCOGHE = MLFNNNICDKM(IIHMKDNGOAA.transform, num, EACOILHKGIO);
		KNKFKGNCJLC();
		EIIHGDHMAMK();
		BFBADCOFBBE(IIHMKDNGOAA, num);
		IIHMKDNGOAA.SetActive(value: true);
	}

	private static string ILHNJMBBAMN(string OPADFCOKLIM)
	{
		switch (OPADFCOKLIM?.Trim().ToLowerInvariant())
		{
		default:
			return "left";
		case "right":
		case "r":
		case "右":
			return "right";
		}
	}

	private void GNANMLPBMIA()
	{
		if (!NGJKALGKKDC && CIEMKNOIIAF.Count == 0)
		{
			Clicked?.Invoke();
		}
	}

	public bool APAOHNDOIHC(string BKMKLPILHGN)
	{
		if (string.IsNullOrWhiteSpace(BKMKLPILHGN))
		{
			return true;
		}
		if (KHHJLJGONBG.IKBACHHINGG(BKMKLPILHGN) || string.Equals(BKMKLPILHGN.Trim(), "AVGWindow", StringComparison.OrdinalIgnoreCase))
		{
			NIADHNAEFIP(BKMKLPILHGN);
			return true;
		}
		return LIMMJBHKMIH(BKMKLPILHGN, ECACABAAFDJ: true);
	}

	internal bool ABEHEMFLMAE()
	{
		if (IKCGLCNGELM && EMOADGJODNK != null)
		{
			return EMOADGJODNK.GLCBHDHMPPN();
		}
		return false;
	}

	private static string CJBCIGAPJDA(string OPADFCOKLIM)
	{
		switch (OPADFCOKLIM?.Trim().ToLowerInvariant())
		{
		case "left":
		case "l":
		case "左":
			return "left";
		case "right":
		case "r":
		case "右":
			return "right";
		default:
			return "all";
		}
	}

	public bool FKNACDLFHNG(string EEOJANDGDGI, float NCAKKBGLALN, float MKLGCENPBKL)
	{
		FCEBKOIHGAE fCEBKOIHGAE = KILEHIEEDCD(EEOJANDGDGI, EGODEPKGLHK: true);
		if (fCEBKOIHGAE == null)
		{
			return false;
		}
		fCEBKOIHGAE.LPEPMCHJHGC(NCAKKBGLALN, MKLGCENPBKL);
		return true;
	}

	internal static void CMFNBIAPOFI(GameObject IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null || GameRoot.Instance != null)
		{
			return;
		}
		MonoBehaviour[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
		foreach (MonoBehaviour monoBehaviour in componentsInChildren)
		{
			if (!(monoBehaviour == null) && string.Equals(monoBehaviour.GetType().FullName, "UI.MultiPlatform.UIElementSwitch", StringComparison.Ordinal))
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
		}
	}

	private static TextData GJDPMDEIOPG(string EFAOABPGIJN)
	{
		Func<string, TextParserBase> createCustomTextParser = TextData.CreateCustomTextParser;
		if (createCustomTextParser != null)
		{
			return new TextData(EFAOABPGIJN ?? string.Empty);
		}
		try
		{
			TextData.CreateCustomTextParser = (string value) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Read out of bounds.*/;
			};
			return new TextData(EFAOABPGIJN ?? string.Empty);
		}
		finally
		{
			TextData.CreateCustomTextParser = createCustomTextParser;
		}
	}
}

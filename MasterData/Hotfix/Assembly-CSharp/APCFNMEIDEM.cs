using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class APCFNMEIDEM
{
	[CompilerGenerated]
	private sealed class CDLDGAMOGDF
	{
		public Image image;

		public string avatarCode;

		public CDLDGAMOGDF()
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

		internal void NMKCFJJNGNG(string s, UnityEngine.Object o, object arg3)
		{
			Sprite sprite = o as Sprite;
			if (!(null == sprite) && !(null == image))
			{
				if (!FBEBKHMBNNL.ContainsKey(avatarCode))
				{
					FBEBKHMBNNL.Add(avatarCode, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && !(value != avatarCode))
				{
					image.sprite = sprite;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class KFKLDIFJLBA
	{
		public Image image;

		public string code;

		public KFKLDIFJLBA()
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

		internal void AAOPJFALFIL(string s, UnityEngine.Object o, object arg3)
		{
			Sprite sprite = o as Sprite;
			if (!(null == sprite) && !(null == image))
			{
				if (!PHLBGHLFKFH.ContainsKey(code))
				{
					PHLBGHLFKFH.Add(code, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && code == value)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class NMKKMBDMCLG
	{
		public string key;

		internal void HOELOBKHEMB(string path, UnityEngine.Object loadedObj, object data)
		{
			Sprite sprite = loadedObj as Sprite;
			if ((bool)sprite)
			{
				if (!HCNKMJKLDGP.ContainsKey(key))
				{
					HCNKMJKLDGP.Add(key, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
			}
		}

		public NMKKMBDMCLG()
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
	private sealed class PKOKIBIJHHL
	{
		public Image image;

		public string key;

		internal void HOELOBKHEMB(string path, UnityEngine.Object loadedObj, object data)
		{
			Sprite sprite = loadedObj as Sprite;
			if (!(null == sprite) && !(null == image))
			{
				if (!HCNKMJKLDGP.ContainsKey(key))
				{
					HCNKMJKLDGP.Add(key, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && key == value)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}

		public PKOKIBIJHHL()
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
	private sealed class EMBFICPIBAA
	{
		public Sprite sprite;

		public Image image;

		public string key;

		internal void KJNDEMKJIEM(string s, UnityEngine.Object o, object arg3)
		{
			sprite = (Sprite)o;
			if (!(sprite == null) && !(null == image))
			{
				if (!HCNKMJKLDGP.ContainsKey(key))
				{
					HCNKMJKLDGP.Add(key, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && value == key)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}

		public EMBFICPIBAA()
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
	private sealed class NCPEODKOEJC
	{
		public Image image;

		public string allPath;

		internal void PACMFCCOAKG(string s, UnityEngine.Object o, object arg3)
		{
			Sprite sprite = (Sprite)o;
			if (!(null == sprite) && !(null == image))
			{
				if (!BLJPAGLMOPO.ContainsKey(allPath))
				{
					BLJPAGLMOPO.Add(allPath, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && value == allPath)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}

		public NCPEODKOEJC()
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
	private sealed class HBKCMMCHDGP
	{
		public Image image;

		internal void AGJOKCGNBNM(string path, UnityEngine.Object obj, object userData)
		{
			if (obj is Sprite sprite && !(image == null))
			{
				image.sprite = sprite;
				OPAPBLEFEPA.Add(sprite);
			}
		}

		public HBKCMMCHDGP()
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
	private sealed class NCEACIACPHG
	{
		public Action<string, UnityEngine.Object, object> callback;

		internal void MAIHCMKEJDD(string s, UnityEngine.Object o, object arg)
		{
			Sprite item = o as Sprite;
			OPAPBLEFEPA.Add(item);
			callback(s, o, arg);
		}

		public NCEACIACPHG()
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
	private sealed class IDMOAPAJLMN
	{
		public Image image;

		public IDMOAPAJLMN()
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

		internal void MPEIIOCBIIN(string path, UnityEngine.Object obj, object userData)
		{
			if (obj is Sprite sprite && !(image == null))
			{
				image.sprite = sprite;
				OPAPBLEFEPA.Add(sprite);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BAFFCKOAKIE
	{
		public Image image;

		public string resCodeName;

		public BAFFCKOAKIE()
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

		internal void BBPFGGDLHKC(string s, UnityEngine.Object o, object arg3)
		{
			Sprite sprite = (Sprite)o;
			if (!(sprite == null) && !(null == image))
			{
				if (!EEMALMBJKLG.ContainsKey(resCodeName))
				{
					EEMALMBJKLG.Add(resCodeName, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && value == resCodeName)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class GDDMNPNNNAO
	{
		public Image image;

		public string resCodeName;

		internal void NAEJLCJOLEA(string s, UnityEngine.Object o, object arg3)
		{
			Sprite sprite = (Sprite)o;
			if (!(sprite == null) && !(null == image))
			{
				if (!EEMALMBJKLG.ContainsKey(resCodeName))
				{
					EEMALMBJKLG.Add(resCodeName, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && value == resCodeName)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}

		public GDDMNPNNNAO()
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
	private sealed class MFDOIDCMHKF
	{
		public Image image;

		public string res_code;

		public Action<string, UnityEngine.Object, object> callback;

		public MFDOIDCMHKF()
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

		internal void FGIILLKIDOC(string s, UnityEngine.Object o, object arg3)
		{
			if (null == image)
			{
				return;
			}
			Sprite sprite = (Sprite)o;
			if (!(null == sprite))
			{
				if (!EEMALMBJKLG.ContainsKey(res_code))
				{
					EEMALMBJKLG.Add(res_code, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(image, out var value) && res_code == value)
				{
					image.sprite = sprite;
					FFHOFPFFGNN.Remove(image);
				}
				callback?.Invoke(s, o, arg3);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JMNDECPAPFL
	{
		public Dictionary<string, Sprite> cache;

		public string cacheKey;

		public Image image;

		internal void AJHHFJIIEJC(string path, UnityEngine.Object obj, object userData)
		{
			Sprite sprite = obj as Sprite;
			if (!(null == sprite))
			{
				if (!cache.ContainsKey(cacheKey))
				{
					cache.Add(cacheKey, sprite);
					OPAPBLEFEPA.Add(sprite);
				}
				if (!(null == image) && FFHOFPFFGNN.TryGetValue(image, out var value) && cacheKey == value)
				{
					image.sprite = sprite;
					image.enabled = true;
					FFHOFPFFGNN.Remove(image);
				}
			}
		}

		public JMNDECPAPFL()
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

	private static Dictionary<string, Texture2D> HBANDIGEBCO = new Dictionary<string, Texture2D>();

	private static Dictionary<string, Sprite> FBEBKHMBNNL = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> LCLCFJMAKJG = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> AHOFHKJHABN = new Dictionary<string, Sprite>();

	private static Dictionary<string, Texture2D> BKJPINOKIAN = new Dictionary<string, Texture2D>();

	private static Dictionary<string, Sprite> MDKIAMKMOHN = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> LHAEMBCKFCL = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> IBNGEOJGPCB = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> PHLBGHLFKFH = new Dictionary<string, Sprite>();

	private static Dictionary<string, Texture2D> KJKAHEIHDLB = new Dictionary<string, Texture2D>();

	private static Dictionary<string, Sprite>[] GBKINPBJNPL = null;

	private static Dictionary<string, Sprite>[] EOKAAPEHGDK = null;

	private static Dictionary<string, Sprite> OBIKDEJJCGL = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> EEMALMBJKLG = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> HCNKMJKLDGP = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> HICIHIOINEK = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> BLJPAGLMOPO = new Dictionary<string, Sprite>();

	private static Dictionary<string, Sprite> FNFDBCBHIAL = new Dictionary<string, Sprite>();

	private static string[] OGJLHIJHGIJ = null;

	private static string[] NIIFILMAJMD = null;

	private const string MCKGKPMGNLA = "Bust.png";

	private const string JILAPABINPB = "Head.png";

	private const string PJFMFABPFJD = "Half.png";

	private const string DJNOMGMCBAE = "Gacha.png";

	private const string JLLCJMDFCBP = "Head_circle.png";

	private const string OFLFLGIBMKE = "Rank_";

	private const string NDDFBKODGCD = "CommonResource_Common_Icon_equipType_";

	private const string JEDBBNEIMNF = "EquipmentCategory_";

	private const string DHLPLFAJCBG = "NewCommonResource_Common_Frame_";

	private const string ONEKGHJMCEJ = "Grade_BG_";

	private const string OIBKFKLCCNB = "Img_ItemQualityBg_";

	private const string PGBBKPMDOJJ = "Img_WeaponQualityBg_";

	public const string KDBGPILEEDL = "Bust";

	public const string KALOMMEMLFJ = "Half";

	public const string GLJPGHAPPFG = "Head";

	public const string OLLEGPLJIBI = "Whole";

	public const string LBIDEECIDBK = "Gacha";

	public const string CJHONILLCFP = "Monster";

	public const string DPIMADIFOHA = "Avatar";

	public const string PACILEJDDCA = "Summon";

	public const string GEFHLACPOCL = "Img_PVPRank_Chess_";

	public const string LNMIJFMHNNN = "Img_PVPRank_Num_";

	private const string AIKBDIACACJ = "Activity";

	public const string JNGNILPOCAJ = "_256";

	public const string MIAKAECOIGE = "_512";

	public static List<Sprite> OPAPBLEFEPA = new List<Sprite>();

	private static Dictionary<Image, string> FFHOFPFFGNN = new Dictionary<Image, string>();

	private static StringBuilder PPONOKJECGK = new StringBuilder();

	private static Sprite NKKAKNLKONI;

	private static Sprite JCMGKPFBECJ
	{
		get
		{
			if (NKKAKNLKONI == null)
			{
				Texture2D texture2D = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false);
				texture2D.SetPixel(0, 0, new Color(0f, 0f, 0f, 0f));
				texture2D.Apply();
				NKKAKNLKONI = Sprite.Create(texture2D, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
				NKKAKNLKONI.name = "IconUtils_BlankIcon";
			}
			return NKKAKNLKONI;
		}
	}

	public static Sprite OLNAPJDDHDK(string CLPIBAHMDDP, bool HPHEEBFEICL = false)
	{
		return CEDEKFNOHFJ(HPHEEBFEICL ? "Avatar" : "Monster", CLPIBAHMDDP);
	}

	public static void CMJHGGJAGLG(string NOAHFPNCGBI, Image HOLIGFLIEDK, bool LEMLBJJJKHP = true)
	{
		BAFFCKOAKIE CS_0024_003C_003E8__locals24 = new BAFFCKOAKIE();
		CS_0024_003C_003E8__locals24.image = HOLIGFLIEDK;
		if (null == CS_0024_003C_003E8__locals24.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals24.image.enabled = false;
		CS_0024_003C_003E8__locals24.resCodeName = NOAHFPNCGBI;
		if (LEMLBJJJKHP)
		{
			CS_0024_003C_003E8__locals24.resCodeName += "_256";
		}
		if (EEMALMBJKLG.TryGetValue(CS_0024_003C_003E8__locals24.resCodeName, out var value))
		{
			CS_0024_003C_003E8__locals24.image.sprite = value;
			CS_0024_003C_003E8__locals24.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals24.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals24.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals24.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals24.image, CS_0024_003C_003E8__locals24.resCodeName);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals24.image, CS_0024_003C_003E8__locals24.resCodeName);
		}
		Singleton<JIHMNDGPNMF>.Instance.EAEJBHGPCCI("Weapon/" + CS_0024_003C_003E8__locals24.resCodeName, (string s, UnityEngine.Object o, object arg3) =>
		{
			Sprite sprite = (Sprite)o;
			if (!(sprite == null) && !(null == CS_0024_003C_003E8__locals24.image))
			{
				if (!EEMALMBJKLG.ContainsKey(CS_0024_003C_003E8__locals24.resCodeName))
				{
					EEMALMBJKLG.Add(CS_0024_003C_003E8__locals24.resCodeName, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals24.image, out var value2) && value2 == CS_0024_003C_003E8__locals24.resCodeName)
				{
					CS_0024_003C_003E8__locals24.image.sprite = sprite;
					CS_0024_003C_003E8__locals24.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals24.image);
				}
			}
		});
	}

	public static void BHEFNJMLEOD()
	{
		if (GBKINPBJNPL != null)
		{
			for (int i = 0; i < GBKINPBJNPL.Length; i++)
			{
				if (GBKINPBJNPL[i] != null)
				{
					GBKINPBJNPL[i].Clear();
				}
			}
		}
		EEMALMBJKLG.Clear();
		HCNKMJKLDGP.Clear();
		OBIKDEJJCGL.Clear();
	}

	public static Sprite MIDMCBKJPIM(string OICLNGFHCKK)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityCafe/" + OICLNGFHCKK + ".png");
	}

	public static void JEIEKOIDMOJ(string NOAHFPNCGBI, Image HOLIGFLIEDK, bool LEMLBJJJKHP, Sprite LPFCFCPOCMH)
	{
		if (!(null == HOLIGFLIEDK) && !string.IsNullOrEmpty(NOAHFPNCGBI))
		{
			string text = (LEMLBJJJKHP ? (NOAHFPNCGBI + "_1024") : NOAHFPNCGBI);
			IAMOGLPPFPG(HOLIGFLIEDK, "Assets/_UI/UIRes/Atlas/Icon/Weapon/" + text + ".png", text, EEMALMBJKLG, LPFCFCPOCMH);
		}
	}

	public static Sprite BFPDFLJOIIE(string CLPIBAHMDDP)
	{
		string key = "Avatar" + CLPIBAHMDDP;
		if (AHOFHKJHABN.TryGetValue(key, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH("Avatar", "Bust", CLPIBAHMDDP);
		AHOFHKJHABN.Add(key, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite NKNPPPJIJLH(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Item/" + CLPIBAHMDDP + text);
	}

	public static Sprite CGGGHEGHMEE(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Rarity, FMEGPAFPPMG);
	}

	public static Sprite PJMEHGNFJAN(string FMEGPAFPPMG)
	{
		return NBGFBKGKBJN(FMEGPAFPPMG ?? "");
	}

	public static Sprite EHJPICLNKMO(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/PushPackage/" + FMEGPAFPPMG + text);
	}

	public static Sprite GOHMGLIPIEM(string CLPIBAHMDDP)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.GOHMGLIPIEM(CLPIBAHMDDP);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite JKJJINICGJN(string OICLNGFHCKK)
	{
		string text = Regex.Replace(OICLNGFHCKK, "^Assets/_UI/|\\.png$", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		if (HCNKMJKLDGP.TryGetValue(text, out var value))
		{
			return value;
		}
		value = Singleton<JIHMNDGPNMF>.Instance.CBCCOEEJCOB(text);
		if (value == null)
		{
			return null;
		}
		HCNKMJKLDGP.Add(text, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite PLFANNNABBO(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Inter/" + PPLJJKBFGDO + text);
	}

	public static Sprite ILHMGECGOBN(int JJDBINEHHEK)
	{
		string text = ".png";
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/ActivityCafe/Icon_ActivityCafe_Star_LeveUp_" + JJDBINEHHEK.ToString("00") + text;
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite CKOFPPACCAC(int NLICOIEBJDC)
	{
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(NLICOIEBJDC);
		if (dataById == null)
		{
			return null;
		}
		return EHPGOAAHIPF(dataById.HJANMMINPGN);
	}

	public static Sprite INEKGADGFHL(int JJDBINEHHEK)
	{
		string text = ".png";
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/ActivityCafe/Icon_ActivityCafe_Grade_" + JJDBINEHHEK + text;
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite NHJEDHPGNFD(string CLPIBAHMDDP)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.NHJEDHPGNFD(CLPIBAHMDDP);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite BFKKBFKLAOE(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/DarkzoneAchievement/" + PPLJJKBFGDO + text);
	}

	public static Sprite LOHFDBGMBJO(string FMEGPAFPPMG)
	{
		return NBGFBKGKBJN(FMEGPAFPPMG ?? "");
	}

	public static Sprite HKAOKHNKAIE(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Chess/" + PPLJJKBFGDO + text);
	}

	public static Sprite EIDICMGOFBF(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("NewFunctionUnlock", FMEGPAFPPMG);
	}

	public static void NDHENKIILAO(string JMEANDNHGMI)
	{
		string key = "Avatar" + JMEANDNHGMI;
		if (!FBEBKHMBNNL.ContainsKey(key))
		{
			Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN(JMEANDNHGMI);
			FBEBKHMBNNL.Add(key, sprite);
			OPAPBLEFEPA.Add(sprite);
		}
	}

	public static void AKDIHBJBPAC(string FMEGPAFPPMG, Image HOLIGFLIEDK)
	{
		EAEJBHGPCCI(string.Concat(MGODIIBOBOL.ItemIcon, "/", FMEGPAFPPMG), HOLIGFLIEDK);
	}

	public static Sprite EHPGOAAHIPF(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool GGJBABEHCFB(UnityEngine.Object GNBFEIFBMOJ)
	{
		if (GNBFEIFBMOJ is Sprite)
		{
			return OPAPBLEFEPA.Contains((Sprite)GNBFEIFBMOJ);
		}
		return false;
	}

	public static Sprite FLPDNCIEBPK(string PODGGNCCEDL, string FMEGPAFPPMG)
	{
		return CBCCOEEJCOB("UIRes/Sprites/StoryChapter/" + PODGGNCCEDL + "/" + FMEGPAFPPMG);
	}

	public static Sprite GPGMEIDMOBK(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Attribute/" + LOFOELMBDBM + text);
	}

	public static Sprite IIJIOGDLGDF(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (int)/*Error near IL_0008: Stack underflow*/;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 3688711582943163696L;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite EBFECBFALFN(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Welfare, FMEGPAFPPMG);
	}

	public static void NAPOIKEJFPP(string OICLNGFHCKK, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		NCEACIACPHG CS_0024_003C_003E8__locals2 = new NCEACIACPHG();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		Singleton<JIHMNDGPNMF>.Instance.OLEOJDEHIMH(OICLNGFHCKK, (string s, UnityEngine.Object o, object arg) =>
		{
			Sprite item = o as Sprite;
			OPAPBLEFEPA.Add(item);
			CS_0024_003C_003E8__locals2.callback(s, o, arg);
		});
	}

	public static Sprite MACCCIEPAOO(string FMEGPAFPPMG)
	{
		return DJPIJMGCPPB(string.Concat(MGODIIBOBOL.KittyCafe, "/", FMEGPAFPPMG));
	}

	public static Sprite FFHGFODGADD(string FMEGPAFPPMG)
	{
		return NBGFBKGKBJN(FMEGPAFPPMG ?? "");
	}

	public static Sprite BLNEPIMBPJC(string PPLJJKBFGDO)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Not a type handle*/;
	}

	public static Sprite NIJPKPFLBDL(string JLLKLMCCEAK)
	{
		return OOIALDOLBOF("Assets/_UI/UIRes/Sprites/CommanderInfo/CardPic/" + JLLKLMCCEAK, "Img_CommanderInfo_1");
	}

	public static void IFLHJFALGCP(string FMEGPAFPPMG, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		MCMGHPFJECJ("BattleIndexBg", FMEGPAFPPMG, JJKNCOLEFOO);
	}

	public static Sprite KHDDHNLINFK(int PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB <= LKPKEOCIFAI.NFHGNKKDPII.BAIPDNLHLMD.Count)
		{
			return DJKAINFHFAD(MGODIIBOBOL.StageSpecialMark, LKPKEOCIFAI.NFHGNKKDPII.BAIPDNLHLMD[PAPJDGEPNMB - 1]);
		}
		Debug.LogError("不存在type = " + PAPJDGEPNMB + "的Icon");
		return null;
	}

	public static Sprite EPAMJHLCOBH(string FMEGPAFPPMG)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.Story, FMEGPAFPPMG);
	}

	public static Sprite OPEIOOGNNDD(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite MIKPJGDINJI(uint MIGNINMBJFH)
	{
		return CJLKCPOHAAF(LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(MIGNINMBJFH)?.PLEPNHLPONK ?? "");
	}

	public static Sprite NMAMLHNHDEO(string FMEGPAFPPMG)
	{
		return FMDKIMCMDMB(DLCGHGPNHNE(FMEGPAFPPMG));
	}

	public unsafe static Sprite IIIPKEMOKOD(string FMEGPAFPPMG)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_000b: Stack underflow*/))
		{
			if ((int)/*Error near IL_0010: Stack underflow*/ != 3)
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Invalid branch target*/;
			}
			if (/*Error near IL_0047: Stack underflow*/ > /*Error near IL_0047: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ > /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ == /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0048: Invalid branch target*/;
	}

	public static Sprite IHMMAKAJFAA(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Flag, FMEGPAFPPMG);
	}

	public static void LOEDIHNAMBB()
	{
		foreach (KeyValuePair<string, Sprite> item in FNFDBCBHIAL)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		FNFDBCBHIAL.Clear();
		Resources.UnloadUnusedAssets();
	}

	public static Sprite AFDBCCAENOM(string JMEANDNHGMI)
	{
		string key = "Avatar" + JMEANDNHGMI;
		if (FBEBKHMBNNL.TryGetValue(key, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN(JMEANDNHGMI);
		FBEBKHMBNNL.Add(key, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite IONNMOCOPEE(uint JKLEAMNMINH)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(JKLEAMNMINH);
		if (dataById == null)
		{
			return null;
		}
		return IDCLFCHCJHK("Skill", dataById.HJANMMINPGN);
	}

	public static Sprite FKIKPDHCIHC(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/AchievementIcon/" + CLPIBAHMDDP + "_W" + text);
	}

	public static void CMJHGGJAGLG(string NOAHFPNCGBI, Image HOLIGFLIEDK, bool LEMLBJJJKHP, Sprite LPFCFCPOCMH)
	{
		if (!(null == HOLIGFLIEDK) && !string.IsNullOrEmpty(NOAHFPNCGBI))
		{
			string text = (LEMLBJJJKHP ? (NOAHFPNCGBI + "_256") : NOAHFPNCGBI);
			IAMOGLPPFPG(HOLIGFLIEDK, "Assets/_UI/UIRes/Atlas/Icon/Weapon/" + text + ".png", text, EEMALMBJKLG, LPFCFCPOCMH);
		}
	}

	public static Sprite JPPACFHFJLK(string FMEGPAFPPMG)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ControlFight/" + FMEGPAFPPMG + ".png");
	}

	public static Sprite OPMLBOMJKDE(string CLPIBAHMDDP)
	{
		if (PHLBGHLFKFH.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.AHIABDPPLGH(CLPIBAHMDDP);
		PHLBGHLFKFH.Add(CLPIBAHMDDP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite LACOLGMKKAJ(string AFMGAJCPLGL)
	{
		return IDCLFCHCJHK("Avatar", AFMGAJCPLGL);
	}

	public static Sprite OMHIIHAEJCI(string NOAHFPNCGBI)
	{
		string text = NOAHFPNCGBI + "_1024";
		if (EEMALMBJKLG.TryGetValue(text, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.GAAKIGODILO("Weapon", text);
		if (sprite == null)
		{
			return null;
		}
		EEMALMBJKLG.set_Item(text, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite ANAFAGCKAKF(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/DarkzoneMode/" + FMEGPAFPPMG + text);
	}

	public static Sprite JCPOMEBCGKB(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.SimCombat, FMEGPAFPPMG);
	}

	public static Sprite MIOBIINPFNP(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/CampLogo/" + CLPIBAHMDDP + text);
	}

	public static Sprite CEDEKFNOHFJ(string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		if (LHAEMBCKFCL.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(GFHNAHCPKBN, "Whole", CLPIBAHMDDP);
		if (sprite != null)
		{
			LHAEMBCKFCL.Add(CLPIBAHMDDP, sprite);
			OPAPBLEFEPA.Add(sprite);
		}
		return sprite;
	}

	public static Sprite CHNJLLGEHFO(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/DarkzoneExplore/" + LOFOELMBDBM + text);
	}

	public static Sprite CEDEKFNOHFJ(string CLPIBAHMDDP)
	{
		return CEDEKFNOHFJ("Avatar", CLPIBAHMDDP);
	}

	public static Sprite ELMBHNGLMGJ(string CLPIBAHMDDP)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/" + CLPIBAHMDDP + ".png");
	}

	public static Sprite BJPNHDBKMPC(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/PatternData/" + LOFOELMBDBM + text);
	}

	public static Sprite JIKIBDEHGJJ(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/AchievementChallenge/" + CLPIBAHMDDP + text);
	}

	public static Sprite DEAANHECEMI(uint MIGNINMBJFH)
	{
		return DEAANHECEMI(LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(MIGNINMBJFH).HEKAPLDLAML);
	}

	public static Sprite BJDNIBENKLM(int LLHOLOLDGHL)
	{
		return IDCLFCHCJHK("ItemQualityBg", "Img_WeaponQualityBg_" + LLHOLOLDGHL);
	}

	public static Sprite MBKGCOOKHAI(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Darkzone, FMEGPAFPPMG);
	}

	public static Sprite GCPPACFFFFL(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/ES/Main/" + PPLJJKBFGDO + text);
	}

	public static Sprite CJBCCEIKJMB(string PPLJJKBFGDO, uint JOAGHNNAEOK)
	{
		string iJIFPNKFDHP = OHNIPGCNDKK(PPLJJKBFGDO, JOAGHNNAEOK);
		return IDCLFCHCJHK("Skill", iJIFPNKFDHP);
	}

	public static Sprite OBIKBPODOEO(string EIMKPDKJOLN, string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/Barrack/Renovation/" + EIMKPDKJOLN + "/" + FMEGPAFPPMG + text);
	}

	public static Sprite JHNAGPKCIKA(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("BattleIndexBg", FMEGPAFPPMG);
	}

	public static Sprite EIPHBBANMOD(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Guild/Main/" + LOFOELMBDBM + text);
	}

	public static Sprite HEGIACFHLNI(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("ActivityMiniGame/GravityJump", FMEGPAFPPMG);
	}

	public static Sprite DJGMDMENJDO(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/" + PPLJJKBFGDO + text);
	}

	public static Sprite LNACCOBCIAP(string AKNDKFHDPIL)
	{
		return Singleton<JIHMNDGPNMF>.Instance.LNACCOBCIAP(AKNDKFHDPIL);
	}

	public static Sprite JDOODAFMHIC(int DOIGOCDGIPI)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI);
		if (oIJFLKHENML == null)
		{
			LoggerHelper.ErrorFormat("找不到id = {0}的 item 请确认数据的正确性！", DOIGOCDGIPI);
			return null;
		}
		switch ((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB)
		{
		case LGKMAACCKOO.Resource:
		case LGKMAACCKOO.Stamina:
		case LGKMAACCKOO.NormalItem:
		case LGKMAACCKOO.GunCore:
		case LGKMAACCKOO.RemouldingPattern:
			return IDCLFCHCJHK(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.Gun:
			if (oIJFLKHENML.HJANMMINPGN != "")
			{
				return DGNEOIEKCHD(oIJFLKHENML.HJANMMINPGN);
			}
			return DGNEOIEKCHD(HOMJKCMHFCE.JCJLGIDCOMG(oIJFLKHENML.FJOHFBDLKDH[0]).CLPIBAHMDDP);
		case LGKMAACCKOO.GunWeapon:
		case LGKMAACCKOO.WeaponSkin:
		case LGKMAACCKOO.EsWeaponSkin:
		case LGKMAACCKOO.EsWeapon:
		{
			Sprite sprite = DFDJADKKMKI(oIJFLKHENML.HJANMMINPGN);
			OPAPBLEFEPA.Add(sprite);
			return sprite;
		}
		case LGKMAACCKOO.DropPackage:
			return IDCLFCHCJHK("Item", oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.WeaponPart:
		case LGKMAACCKOO.WeaponModSkin:
			return FBMOGCADFJD(oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.DarkzoneEquip:
		case LGKMAACCKOO.DarkzoneCure:
		case LGKMAACCKOO.DarkzoneResource:
			return IDCLFCHCJHK(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.RogueGunPreset:
			return IDCLFCHCJHK("Item", oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.Title:
			return HCNLHOBIPMN(oIJFLKHENML.HJANMMINPGN);
		case LGKMAACCKOO.PlayerAvatar:
			return LACOLGMKKAJ(oIJFLKHENML.HJANMMINPGN);
		default:
			return IDCLFCHCJHK(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN);
		}
	}

	public static Sprite GBFPPEEJKLD(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/Dorm/" + LOFOELMBDBM + text);
	}

	public static Sprite ENIJPOIBCBK(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("StoryChapterBg", FMEGPAFPPMG);
	}

	public static Sprite DFDJADKKMKI(string NOAHFPNCGBI, bool LEMLBJJJKHP = true)
	{
		string text = NOAHFPNCGBI;
		if (LEMLBJJJKHP)
		{
			text += "_256";
		}
		if (EEMALMBJKLG.TryGetValue(text, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.GAAKIGODILO("Weapon", text);
		if (sprite == null)
		{
			return null;
		}
		EEMALMBJKLG.set_Item(text, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite JJGIPFFFDLA(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite PPCPEEAPPKI(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return null;
		}
		return MIDMCBKJPIM(dataById.HJANMMINPGN);
	}

	public static Sprite NBGFBKGKBJN(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("Element", FMEGPAFPPMG);
	}

	public static Sprite PBDECEBAPDE(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/SimCombatGold/" + FMEGPAFPPMG + text);
	}

	public static void LPKMONMKGKJ(string PAPJDGEPNMB, string IJIFPNKFDHP, Image HOLIGFLIEDK, Sprite LPFCFCPOCMH)
	{
		if (!(null == HOLIGFLIEDK) && !string.IsNullOrEmpty(IJIFPNKFDHP))
		{
			string text = DLCGHGPNHNE(PAPJDGEPNMB);
			IAMOGLPPFPG(HOLIGFLIEDK, text + "/" + IJIFPNKFDHP + ".png", PAPJDGEPNMB + "/" + IJIFPNKFDHP, HCNKMJKLDGP, LPFCFCPOCMH);
		}
	}

	public static void LPKMONMKGKJ(string PAPJDGEPNMB, string IJIFPNKFDHP, Image HOLIGFLIEDK)
	{
		EMBFICPIBAA CS_0024_003C_003E8__locals29 = new EMBFICPIBAA();
		CS_0024_003C_003E8__locals29.image = HOLIGFLIEDK;
		if (null == CS_0024_003C_003E8__locals29.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals29.image.enabled = false;
		CS_0024_003C_003E8__locals29.key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(CS_0024_003C_003E8__locals29.key, out CS_0024_003C_003E8__locals29.sprite))
		{
			CS_0024_003C_003E8__locals29.image.sprite = CS_0024_003C_003E8__locals29.sprite;
			CS_0024_003C_003E8__locals29.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals29.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals29.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals29.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals29.image, CS_0024_003C_003E8__locals29.key);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals29.image, CS_0024_003C_003E8__locals29.key);
		}
		string eJNJHOLBNFI = DLCGHGPNHNE(PAPJDGEPNMB);
		Singleton<JIHMNDGPNMF>.Instance.LPKMONMKGKJ(eJNJHOLBNFI, IJIFPNKFDHP, (string s, UnityEngine.Object o, object arg3) =>
		{
			CS_0024_003C_003E8__locals29.sprite = (Sprite)o;
			if (!(CS_0024_003C_003E8__locals29.sprite == null) && !(null == CS_0024_003C_003E8__locals29.image))
			{
				if (!HCNKMJKLDGP.ContainsKey(CS_0024_003C_003E8__locals29.key))
				{
					HCNKMJKLDGP.Add(CS_0024_003C_003E8__locals29.key, CS_0024_003C_003E8__locals29.sprite);
				}
				OPAPBLEFEPA.Add(CS_0024_003C_003E8__locals29.sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals29.image, out var value) && value == CS_0024_003C_003E8__locals29.key)
				{
					CS_0024_003C_003E8__locals29.image.sprite = CS_0024_003C_003E8__locals29.sprite;
					CS_0024_003C_003E8__locals29.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals29.image);
				}
			}
		});
	}

	public static Sprite OEBPLOAOKNJ(string AMAMJPOEIAO, string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/Lobby/Party/" + AMAMJPOEIAO + "/" + FMEGPAFPPMG + text);
	}

	public static Sprite HEHHPECEFMN(string KEPFOCNKMLC)
	{
		return ICELCMNAENC("Avatar_Head_" + KEPFOCNKMLC + "SSR_Spine");
	}

	public static Sprite JDOODAFMHIC(uint DOIGOCDGIPI)
	{
		return JDOODAFMHIC((int)DOIGOCDGIPI);
	}

	public static Sprite LLABCDOFIJG(string CLPIBAHMDDP)
	{
		if (MDKIAMKMOHN.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.FMLJOANAJKF(CLPIBAHMDDP, "Half.png");
		MDKIAMKMOHN.Add(CLPIBAHMDDP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite KIKHIMEIKPF(int LLHOLOLDGHL)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.CommonRes, "Grade_BG_" + LLHOLOLDGHL);
	}

	public static Sprite OOIALDOLBOF(string FLEBLLBDCIA)
	{
		if (HCNKMJKLDGP.TryGetValue(FLEBLLBDCIA, out var value))
		{
			return value;
		}
		value = Singleton<JIHMNDGPNMF>.Instance.CBCCOEEJCOB(FLEBLLBDCIA);
		if (value == null)
		{
			return null;
		}
		HCNKMJKLDGP.Add(FLEBLLBDCIA, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static void OMIJNGJADDG()
	{
		foreach (Sprite item in OPAPBLEFEPA)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		OPAPBLEFEPA.Clear();
		Resources.UnloadUnusedAssets();
	}

	public static Sprite DPCGOJHNAOL(string LOFOELMBDBM)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/] = (int)/*Error near IL_0008: Stack underflow*/;
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 3688711582943163696L;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite CEOIKOACMKE(uint IHCHOJFOAAJ)
	{
		return OPEIOOGNNDD(LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(IHCHOJFOAAJ).FFBPKPEEEEL);
	}

	public static Sprite FAANALJBEBA(string CLPIBAHMDDP)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Chat/" + CLPIBAHMDDP + ".png");
	}

	public static Sprite AADFCAPJPMN(string FMEGPAFPPMG)
	{
		return Singleton<JIHMNDGPNMF>.Instance.PGBDLJBPFFK(string.Concat(MGODIIBOBOL.KittyCafe, "/", FMEGPAFPPMG));
	}

	public static Sprite FMCBMCOLAIJ(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Task, FMEGPAFPPMG);
	}

	public static Sprite CJNGONEAOEM(string PAPJDGEPNMB, string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/" + PAPJDGEPNMB + "/" + PPLJJKBFGDO + text);
	}

	public static void FBEMIFIJIFI(Image HOLIGFLIEDK, string NOAHFPNCGBI, Action<string, UnityEngine.Object, object> JJKNCOLEFOO = null)
	{
		MFDOIDCMHKF CS_0024_003C_003E8__locals22 = new MFDOIDCMHKF();
		CS_0024_003C_003E8__locals22.image = HOLIGFLIEDK;
		CS_0024_003C_003E8__locals22.res_code = NOAHFPNCGBI;
		CS_0024_003C_003E8__locals22.callback = JJKNCOLEFOO;
		if (null == CS_0024_003C_003E8__locals22.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals22.res_code += "_1024";
		if (EEMALMBJKLG.TryGetValue(CS_0024_003C_003E8__locals22.res_code, out var value))
		{
			CS_0024_003C_003E8__locals22.image.sprite = value;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals22.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals22.image);
			}
			CS_0024_003C_003E8__locals22.callback?.Invoke(CS_0024_003C_003E8__locals22.res_code, value, null);
			return;
		}
		FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals22.image, CS_0024_003C_003E8__locals22.res_code);
		Singleton<JIHMNDGPNMF>.Instance.EAEJBHGPCCI("Weapon", CS_0024_003C_003E8__locals22.res_code, (string s, UnityEngine.Object o, object arg3) =>
		{
			if (!(null == CS_0024_003C_003E8__locals22.image))
			{
				Sprite sprite = (Sprite)o;
				if (!(null == sprite))
				{
					if (!EEMALMBJKLG.ContainsKey(CS_0024_003C_003E8__locals22.res_code))
					{
						EEMALMBJKLG.Add(CS_0024_003C_003E8__locals22.res_code, sprite);
					}
					OPAPBLEFEPA.Add(sprite);
					if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals22.image, out var value2) && CS_0024_003C_003E8__locals22.res_code == value2)
					{
						CS_0024_003C_003E8__locals22.image.sprite = sprite;
						FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals22.image);
					}
					CS_0024_003C_003E8__locals22.callback?.Invoke(s, o, arg3);
				}
			}
		});
	}

	public static Sprite DJKAINFHFAD(MGODIIBOBOL PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		Dictionary<string, Sprite> dictionary = ABCAEDEJJDH(PAPJDGEPNMB);
		if (dictionary.TryGetValue(IJIFPNKFDHP, out var value))
		{
			return value;
		}
		value = Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF(OGJLHIJHGIJ[(int)PAPJDGEPNMB], IJIFPNKFDHP);
		if (value == null)
		{
			return null;
		}
		dictionary.Add(IJIFPNKFDHP, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite MNNDLLHFMMD(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Activity/ChrTry/" + CLPIBAHMDDP + text);
	}

	public static Sprite ELFJHCJBGAE(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Lobby/" + PPLJJKBFGDO + text);
	}

	public static Sprite JLLNAJGDEPO(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/Lobby/Visual/" + CLPIBAHMDDP + text);
	}

	public static Sprite BFPDFLJOIIE(string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		string key = GFHNAHCPKBN + CLPIBAHMDDP;
		if (AHOFHKJHABN.TryGetValue(key, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(GFHNAHCPKBN, "Bust", CLPIBAHMDDP);
		AHOFHKJHABN.Add(key, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite CMACJBGFHLE(string IJIFPNKFDHP)
	{
		return IDCLFCHCJHK("ItemIcon", IJIFPNKFDHP);
	}

	public static Sprite MNLFKDGLMLE(string FMEGPAFPPMG)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.CommonRes, FMEGPAFPPMG);
	}

	public static Sprite NJIBPNPDABK(int PAPJDGEPNMB)
	{
		return DJKAINFHFAD(MGODIIBOBOL.EquipmentCategory, "EquipmentCategory_" + PAPJDGEPNMB);
	}

	public static Sprite FMDKIMCMDMB(string DODKGCADFJN)
	{
		if (BLJPAGLMOPO.TryGetValue(DODKGCADFJN, out var value))
		{
			return value;
		}
		value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(DODKGCADFJN);
		if (value != null)
		{
			BLJPAGLMOPO.Add(DODKGCADFJN, value);
			OPAPBLEFEPA.Add(value);
		}
		return value;
	}

	public static Sprite BLPHNDFINGA(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("Lounge", FMEGPAFPPMG);
	}

	public static Sprite KDGEMOJPHDK(string CLPIBAHMDDP)
	{
		_ = "Avatar_Gacha_" + CLPIBAHMDDP;
		if (IBNGEOJGPCB.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH("Avatar", "Gacha", CLPIBAHMDDP);
		IBNGEOJGPCB.Add(CLPIBAHMDDP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static void HGMHPFNCPLK(uint JKLEAMNMINH, Image HOLIGFLIEDK)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(JKLEAMNMINH);
		if (dataById != null)
		{
			LPKMONMKGKJ("Skill", dataById.HJANMMINPGN, HOLIGFLIEDK);
		}
	}

	public static Sprite KCIOBOFPKHP(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Cleanliness/" + CLPIBAHMDDP + text);
	}

	public static Sprite BFCIKDLACFJ(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("MentalNum", FMEGPAFPPMG);
	}

	public static Sprite JOHGMFCNGNO(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/" + PPLJJKBFGDO + text);
	}

	public static Sprite LHBOAKNAHIG(string NOAHFPNCGBI)
	{
		NOAHFPNCGBI += "_1024";
		if (EEMALMBJKLG.TryGetValue(NOAHFPNCGBI, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.GAAKIGODILO("Weapon", NOAHFPNCGBI);
		if (sprite == null)
		{
			return null;
		}
		EEMALMBJKLG.set_Item(NOAHFPNCGBI, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite GKDIMCNFPAA(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.NRTPVP, FMEGPAFPPMG);
	}

	public static void EAEJBHGPCCI(string OICLNGFHCKK, Image HOLIGFLIEDK)
	{
		IDMOAPAJLMN CS_0024_003C_003E8__locals3 = new IDMOAPAJLMN();
		CS_0024_003C_003E8__locals3.image = HOLIGFLIEDK;
		Singleton<JIHMNDGPNMF>.Instance.MPGHFBGKOOD(OICLNGFHCKK, (string path, UnityEngine.Object obj, object userData) =>
		{
			if (obj is Sprite sprite && !(CS_0024_003C_003E8__locals3.image == null))
			{
				CS_0024_003C_003E8__locals3.image.sprite = sprite;
				OPAPBLEFEPA.Add(sprite);
			}
		});
	}

	public static Sprite BKJLALIDEIK(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Activity/" + PPLJJKBFGDO + text);
	}

	public static Sprite FOOOGJCCGKO(string FMEGPAFPPMG)
	{
		return DJKAINFHFAD(MGODIIBOBOL.Camp, FMEGPAFPPMG);
	}

	public static Sprite JPIFFFNJKJE(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/PVPPic/" + FMEGPAFPPMG + text);
	}

	public static Sprite PCCIIJLMPLK(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Room/" + FMEGPAFPPMG + "_L" + text);
	}

	public static Sprite NICJEEFJIAD(int NLICOIEBJDC)
	{
		NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(NLICOIEBJDC);
		if (dataById == null)
		{
			return null;
		}
		return IDCLFCHCJHK("GunTypeIcon", dataById.HJANMMINPGN + "_W");
	}

	public static Sprite OENMNKHANDI(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityCafe/" + FMEGPAFPPMG + text);
	}

	public static Color JGGMBCGFCFH(uint FEEFMPNHIOM)
	{
		Color color = Color.black;
		switch (FEEFMPNHIOM)
		{
		case 1u:
			ColorUtility.TryParseHtmlString("#0dbb57", out color);
			break;
		case 2u:
			ColorUtility.TryParseHtmlString("#f44f13", out color);
			break;
		case 3u:
			ColorUtility.TryParseHtmlString("#3472ef", out color);
			break;
		case 4u:
			ColorUtility.TryParseHtmlString("#8634ff", out color);
			break;
		case 5u:
			ColorUtility.TryParseHtmlString("#ebb702", out color);
			break;
		case 6u:
			ColorUtility.TryParseHtmlString("#ffffff", out color);
			break;
		}
		return color;
	}

	public static Sprite LMOHMCNDHCL(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			return LMOHMCNDHCL(dataById.JLOJGFJFHBM);
		}
		return null;
	}

	public static Sprite KMHEEKBOPPO(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Room/" + FMEGPAFPPMG + text);
	}

	public static Sprite CIDJJDNKEAD(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/InteeIcon/" + FMEGPAFPPMG + text);
	}

	public static Sprite IAMPENGEAFP(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP);
		}
		return ICELCMNAENC("Avatar_Head_" + eOICOPLMKAL.PEFJLLLDJBI);
	}

	public static void OLEOJDEHIMH(string OICLNGFHCKK, Image HOLIGFLIEDK)
	{
		HBKCMMCHDGP CS_0024_003C_003E8__locals3 = new HBKCMMCHDGP();
		CS_0024_003C_003E8__locals3.image = HOLIGFLIEDK;
		Singleton<JIHMNDGPNMF>.Instance.OLEOJDEHIMH(OICLNGFHCKK, (string path, UnityEngine.Object obj, object userData) =>
		{
			if (obj is Sprite sprite && !(CS_0024_003C_003E8__locals3.image == null))
			{
				CS_0024_003C_003E8__locals3.image.sprite = sprite;
				OPAPBLEFEPA.Add(sprite);
			}
		});
	}

	public static Sprite LHADNHFKEGP(string NOAHFPNCGBI)
	{
		if (OBIKDEJJCGL.TryGetValue(NOAHFPNCGBI, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.GAAKIGODILO("GunTypeIcon", NOAHFPNCGBI);
		if (sprite == null)
		{
			return null;
		}
		OBIKDEJJCGL.set_Item(NOAHFPNCGBI, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static void FFPMLODKBIK(Image HOLIGFLIEDK, string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		CDLDGAMOGDF CS_0024_003C_003E8__locals19 = new CDLDGAMOGDF();
		CS_0024_003C_003E8__locals19.image = HOLIGFLIEDK;
		if (null == CS_0024_003C_003E8__locals19.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals19.avatarCode = GFHNAHCPKBN + CLPIBAHMDDP;
		if (FBEBKHMBNNL.TryGetValue(CS_0024_003C_003E8__locals19.avatarCode, out var value))
		{
			CS_0024_003C_003E8__locals19.image.sprite = value;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals19.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals19.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals19.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals19.image, CS_0024_003C_003E8__locals19.avatarCode);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals19.image, CS_0024_003C_003E8__locals19.avatarCode);
		}
		Singleton<JIHMNDGPNMF>.Instance.GHPNMCHAFEO(GFHNAHCPKBN, "Head", CLPIBAHMDDP, (string s, UnityEngine.Object o, object arg3) =>
		{
			Sprite sprite = o as Sprite;
			if (!(null == sprite) && !(null == CS_0024_003C_003E8__locals19.image))
			{
				if (!FBEBKHMBNNL.ContainsKey(CS_0024_003C_003E8__locals19.avatarCode))
				{
					FBEBKHMBNNL.Add(CS_0024_003C_003E8__locals19.avatarCode, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals19.image, out var value2) && !(value2 != CS_0024_003C_003E8__locals19.avatarCode))
				{
					CS_0024_003C_003E8__locals19.image.sprite = sprite;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals19.image);
				}
			}
		});
	}

	public static Sprite MGBKLOIFDPP(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityMiniGame/ItemTargetIcon/" + CLPIBAHMDDP + text);
	}

	private static Dictionary<string, Sprite> OGPLKHOCCGI(DDCAHMKLIME PAPJDGEPNMB)
	{
		if (EOKAAPEHGDK == null)
		{
			EOKAAPEHGDK = new Dictionary<string, Sprite>[5];
			if (NIIFILMAJMD == null)
			{
				NIIFILMAJMD = new string[5];
			}
		}
		int num = (int)PAPJDGEPNMB;
		if (EOKAAPEHGDK[num] == null)
		{
			EOKAAPEHGDK[num] = new Dictionary<string, Sprite>();
			NIIFILMAJMD[num] = "Assets/_UI/" + PAPJDGEPNMB.ToString() + "/Res";
		}
		return EOKAAPEHGDK[num];
	}

	public static Sprite IEBFHBLONCB(string OICLNGFHCKK)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/WeaponBreakNum/" + OICLNGFHCKK + ".png");
	}

	public static Sprite LAOOBNDFENL(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/CommandCenterBgPic/" + FMEGPAFPPMG + text);
	}

	public static Sprite NNNBPOBCLFL(string FMEGPAFPPMG)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.DailyQuest, FMEGPAFPPMG);
	}

	public APCFNMEIDEM()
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

	public static Sprite MGDHICNJGFG(string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		string key = GFHNAHCPKBN + CLPIBAHMDDP;
		if (FBEBKHMBNNL.TryGetValue(key, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(GFHNAHCPKBN, "Head", CLPIBAHMDDP);
		FBEBKHMBNNL.Add(key, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite OBCOFMDHLHD(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Guild/" + LOFOELMBDBM + text);
	}

	public static Sprite EACMBIGCIAC(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/MusicType/" + FMEGPAFPPMG + text);
	}

	public static Sprite MPOGAHFGDDN(int LLHOLOLDGHL)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.CommonRes, "NewCommonResource_Common_Frame_" + LLHOLOLDGHL);
	}

	public static Sprite IBLEOGLNDGN(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("EpiphyllumPic", FMEGPAFPPMG);
	}

	public static void KCDPEBICDPI(int DOIGOCDGIPI, Image HOLIGFLIEDK)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(DOIGOCDGIPI);
		if (oIJFLKHENML == null)
		{
			LoggerHelper.ErrorFormat("找不到id = {0}的 item 请确认数据的正确性！", DOIGOCDGIPI);
			return;
		}
		switch ((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB)
		{
		case LGKMAACCKOO.Resource:
		case LGKMAACCKOO.Stamina:
		case LGKMAACCKOO.NormalItem:
			LPKMONMKGKJ(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		case LGKMAACCKOO.Gun:
		case LGKMAACCKOO.GunCore:
			if (oIJFLKHENML.HJANMMINPGN != "")
			{
				BJECDEJCDCO(oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			}
			else
			{
				BJECDEJCDCO(HOMJKCMHFCE.JCJLGIDCOMG(oIJFLKHENML.FJOHFBDLKDH[0]).CLPIBAHMDDP, HOLIGFLIEDK);
			}
			break;
		case LGKMAACCKOO.GunWeapon:
		case LGKMAACCKOO.WeaponSkin:
		case LGKMAACCKOO.EsWeaponSkin:
		case LGKMAACCKOO.EsWeapon:
			CMJHGGJAGLG(oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		case LGKMAACCKOO.DropPackage:
			LPKMONMKGKJ("Item", oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		case LGKMAACCKOO.WeaponPart:
		case LGKMAACCKOO.WeaponModSkin:
			AIOOLNJOLDO(oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		case LGKMAACCKOO.DarkzoneEquip:
		case LGKMAACCKOO.DarkzoneCure:
		case LGKMAACCKOO.DarkzoneResource:
			LPKMONMKGKJ(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		case LGKMAACCKOO.RogueGunPreset:
			LPKMONMKGKJ("Item", oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		default:
			LPKMONMKGKJ(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK);
			break;
		}
	}

	public static Sprite CANNDLEJBCN(string FMEGPAFPPMG)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.AHPLGKIEBKA("LoadingPic", FMEGPAFPPMG);
		if (sprite == null)
		{
			return null;
		}
		return sprite;
	}

	public static Sprite IDCLFCHCJHK(string PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		string key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(key, out var value))
		{
			return value;
		}
		string eJNJHOLBNFI = DLCGHGPNHNE(PAPJDGEPNMB);
		value = Singleton<JIHMNDGPNMF>.Instance.IDCLFCHCJHK(eJNJHOLBNFI, IJIFPNKFDHP);
		if (value != null)
		{
			HCNKMJKLDGP.Add(key, value);
		}
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite PCCIIJLMPLK(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			return PCCIIJLMPLK(dataById.JLOJGFJFHBM);
		}
		return null;
	}

	public static Sprite HDECKLAFBOP(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("DarkzoneQuest", FMEGPAFPPMG);
	}

	public static Sprite CAANCDOBAJO(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/ChrTalentIcon/" + FMEGPAFPPMG + text);
	}

	public static Sprite NKNPPPJIJLH(uint KOKKEMABOMA)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
		if (oIJFLKHENML != null)
		{
			return IDCLFCHCJHK(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN);
		}
		return null;
	}

	public static Sprite GKAAFCCJKKI(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static string OHNIPGCNDKK(string PPLJJKBFGDO, uint JOAGHNNAEOK)
	{
		PPONOKJECGK.Clear();
		PPONOKJECGK.Append(PPLJJKBFGDO);
		if (JOAGHNNAEOK != 0)
		{
			PPONOKJECGK.Append("_");
			PPONOKJECGK.Append(JOAGHNNAEOK.ToString());
		}
		return PPONOKJECGK.ToString();
	}

	public static Sprite EJMNAMPLIBC(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/CommandCenter/" + CLPIBAHMDDP + text);
	}

	public static Sprite OOANGKAFMKK(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityTheme_A/Anniversary/Jigsaw/" + FMEGPAFPPMG + text);
	}

	private static void IAMOGLPPFPG(Image HOLIGFLIEDK, string AIAFJJENNMK, string PAANDBBCBBM, Dictionary<string, Sprite> MFEGNJHOFCM, Sprite LPFCFCPOCMH)
	{
		JMNDECPAPFL CS_0024_003C_003E8__locals25 = new JMNDECPAPFL();
		CS_0024_003C_003E8__locals25.cache = MFEGNJHOFCM;
		CS_0024_003C_003E8__locals25.cacheKey = PAANDBBCBBM;
		CS_0024_003C_003E8__locals25.image = HOLIGFLIEDK;
		if (null == CS_0024_003C_003E8__locals25.image || string.IsNullOrEmpty(AIAFJJENNMK) || CS_0024_003C_003E8__locals25.cache == null)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals25.cache.TryGetValue(CS_0024_003C_003E8__locals25.cacheKey, out var value) && value != null)
		{
			if ((object)CS_0024_003C_003E8__locals25.image.sprite != value)
			{
				CS_0024_003C_003E8__locals25.image.sprite = value;
			}
			CS_0024_003C_003E8__locals25.image.enabled = true;
			FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals25.image);
			return;
		}
		CS_0024_003C_003E8__locals25.image.sprite = ((LPFCFCPOCMH != null) ? LPFCFCPOCMH : JCMGKPFBECJ);
		CS_0024_003C_003E8__locals25.image.enabled = true;
		FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals25.image, CS_0024_003C_003E8__locals25.cacheKey);
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(AIAFJJENNMK, (string path, UnityEngine.Object obj, object userData) =>
		{
			Sprite sprite = obj as Sprite;
			if (!(null == sprite))
			{
				if (!CS_0024_003C_003E8__locals25.cache.ContainsKey(CS_0024_003C_003E8__locals25.cacheKey))
				{
					CS_0024_003C_003E8__locals25.cache.Add(CS_0024_003C_003E8__locals25.cacheKey, sprite);
					OPAPBLEFEPA.Add(sprite);
				}
				if (!(null == CS_0024_003C_003E8__locals25.image) && FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals25.image, out var value2) && CS_0024_003C_003E8__locals25.cacheKey == value2)
				{
					CS_0024_003C_003E8__locals25.image.sprite = sprite;
					CS_0024_003C_003E8__locals25.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals25.image);
				}
			}
		});
	}

	public static Sprite EBHDBNMGPPG(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Main/" + PPLJJKBFGDO + text);
	}

	public static Sprite MGDHICNJGFG(string CLPIBAHMDDP)
	{
		return MGDHICNJGFG("Avatar", CLPIBAHMDDP);
	}

	public static void NBNDNDEHBBM(string OICLNGFHCKK, Image HOLIGFLIEDK, Sprite LPFCFCPOCMH = null)
	{
		if (!(null == HOLIGFLIEDK) && !string.IsNullOrEmpty(OICLNGFHCKK))
		{
			string text = Regex.Replace(OICLNGFHCKK, "^Assets/_UI/|\\.png$", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			IAMOGLPPFPG(HOLIGFLIEDK, "Assets/_UI/" + text + ".png", text, HCNKMJKLDGP, LPFCFCPOCMH);
		}
	}

	public static Sprite FCINNGCJLKK(string MNGPLOBIJOI, string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/" + MNGPLOBIJOI + "/" + PPLJJKBFGDO + text);
	}

	public static Sprite LGJEJJEGPKH(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Rogue/" + FMEGPAFPPMG + text);
	}

	private static Dictionary<string, Sprite> ABCAEDEJJDH(MGODIIBOBOL PAPJDGEPNMB)
	{
		if (GBKINPBJNPL == null)
		{
			GBKINPBJNPL = new Dictionary<string, Sprite>[34];
			if (OGJLHIJHGIJ == null)
			{
				OGJLHIJHGIJ = new string[34];
			}
		}
		int num = (int)PAPJDGEPNMB;
		if (GBKINPBJNPL[num] == null)
		{
			GBKINPBJNPL[num] = new Dictionary<string, Sprite>();
			OGJLHIJHGIJ[num] = "Assets/_UI/Icon/" + PAPJDGEPNMB;
		}
		return GBKINPBJNPL[num];
	}

	public static Sprite PHPJLEGEDAO(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityTourMap/ActivityTour/" + CLPIBAHMDDP + text);
	}

	public static Sprite EDNEPIAHFOO(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("Buff", FMEGPAFPPMG);
	}

	public static Sprite NIHIJHFCHHM(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Event/" + PPLJJKBFGDO + text);
	}

	public static Sprite LKBEIJALECG(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Dorm/" + CLPIBAHMDDP + text);
	}

	public static Sprite BLPBBEDOMAL(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityTour/" + CLPIBAHMDDP + text);
	}

	public static Sprite NLOBEJNDEHD(int JFDBEBMJNEE, bool JDBNPOCDIAA = false)
	{
		string iJIFPNKFDHP = "Equipment_Num" + JFDBEBMJNEE;
		if (JDBNPOCDIAA)
		{
			iJIFPNKFDHP = "Equipment_Num" + JFDBEBMJNEE + "_S";
		}
		return IDCLFCHCJHK("EquipmentNum", iJIFPNKFDHP);
	}

	public static void PLDEMHHKIGI(Image HOLIGFLIEDK, string GFHNAHCPKBN, uint GLMHFKJLMDP)
	{
		if (null == HOLIGFLIEDK)
		{
			return;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
			if (eOICOPLMKAL == null)
			{
				FFPMLODKBIK(HOLIGFLIEDK, GFHNAHCPKBN, dataById.CLPIBAHMDDP);
			}
			else
			{
				FFPMLODKBIK(HOLIGFLIEDK, GFHNAHCPKBN, eOICOPLMKAL.PEFJLLLDJBI);
			}
		}
	}

	public static Sprite IKJHKHNAGED(string FMEGPAFPPMG)
	{
		return Singleton<JIHMNDGPNMF>.Instance.GAAKIGODILO("BtnFunction", FMEGPAFPPMG);
	}

	public static Sprite FHCLMFPEBAK(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/LobbyMiniGame/" + PPLJJKBFGDO + text);
	}

	public static void CHJAJKKHDHI(string DODKGCADFJN, Image HOLIGFLIEDK)
	{
		NCPEODKOEJC CS_0024_003C_003E8__locals23 = new NCPEODKOEJC();
		CS_0024_003C_003E8__locals23.image = HOLIGFLIEDK;
		CS_0024_003C_003E8__locals23.allPath = DODKGCADFJN;
		if (null == CS_0024_003C_003E8__locals23.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals23.image.enabled = false;
		if (BLJPAGLMOPO.TryGetValue(CS_0024_003C_003E8__locals23.allPath, out var value))
		{
			CS_0024_003C_003E8__locals23.image.sprite = value;
			CS_0024_003C_003E8__locals23.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals23.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals23.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals23.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals23.image, CS_0024_003C_003E8__locals23.allPath);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals23.image, CS_0024_003C_003E8__locals23.allPath);
		}
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Sprite>(CS_0024_003C_003E8__locals23.allPath, (string s, UnityEngine.Object o, object arg3) =>
		{
			Sprite sprite = (Sprite)o;
			if (!(null == sprite) && !(null == CS_0024_003C_003E8__locals23.image))
			{
				if (!BLJPAGLMOPO.ContainsKey(CS_0024_003C_003E8__locals23.allPath))
				{
					BLJPAGLMOPO.Add(CS_0024_003C_003E8__locals23.allPath, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals23.image, out var value2) && value2 == CS_0024_003C_003E8__locals23.allPath)
				{
					CS_0024_003C_003E8__locals23.image.sprite = sprite;
					CS_0024_003C_003E8__locals23.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals23.image);
				}
			}
		});
	}

	public static Sprite GLBNBOMAKCG(string PPLJJKBFGDO)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: stloc 47 (out-of-bounds)*/;
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		}
	}

	public static Sprite GFAIIAHCIEL(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite BHMNBNPBIJL(string FMEGPAFPPMG)
	{
		string text = ".png";
		string text2 = "Assets/_UI/UIRes/Atlas/Icon/BtnDarkzone/" + FMEGPAFPPMG + text;
		Sprite value = null;
		if (HICIHIOINEK.TryGetValue(text2, out value))
		{
			return value;
		}
		value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text2);
		HICIHIOINEK.Add(text2, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite FEPMJEOLPJA(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("CombatSuppressPic", FMEGPAFPPMG);
	}

	public static Sprite INFDKHBCLGO(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Rogue2/" + FMEGPAFPPMG + text);
	}

	public static Sprite GDMELPKDEOD(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/ES/" + PPLJJKBFGDO + text);
	}

	public static void JEIEKOIDMOJ(string NOAHFPNCGBI, Image HOLIGFLIEDK, bool LEMLBJJJKHP = true)
	{
		GDDMNPNNNAO CS_0024_003C_003E8__locals24 = new GDDMNPNNNAO();
		CS_0024_003C_003E8__locals24.image = HOLIGFLIEDK;
		if (null == CS_0024_003C_003E8__locals24.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals24.image.enabled = false;
		CS_0024_003C_003E8__locals24.resCodeName = NOAHFPNCGBI;
		if (LEMLBJJJKHP)
		{
			CS_0024_003C_003E8__locals24.resCodeName += "_1024";
		}
		if (EEMALMBJKLG.TryGetValue(CS_0024_003C_003E8__locals24.resCodeName, out var value))
		{
			CS_0024_003C_003E8__locals24.image.sprite = value;
			CS_0024_003C_003E8__locals24.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals24.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals24.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals24.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals24.image, CS_0024_003C_003E8__locals24.resCodeName);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals24.image, CS_0024_003C_003E8__locals24.resCodeName);
		}
		Singleton<JIHMNDGPNMF>.Instance.EAEJBHGPCCI("Weapon/" + CS_0024_003C_003E8__locals24.resCodeName, (string s, UnityEngine.Object o, object arg3) =>
		{
			Sprite sprite = (Sprite)o;
			if (!(sprite == null) && !(null == CS_0024_003C_003E8__locals24.image))
			{
				if (!EEMALMBJKLG.ContainsKey(CS_0024_003C_003E8__locals24.resCodeName))
				{
					EEMALMBJKLG.Add(CS_0024_003C_003E8__locals24.resCodeName, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals24.image, out var value2) && value2 == CS_0024_003C_003E8__locals24.resCodeName)
				{
					CS_0024_003C_003E8__locals24.image.sprite = sprite;
					CS_0024_003C_003E8__locals24.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals24.image);
				}
			}
		});
	}

	public static Sprite HBDMEKNAELK(string FMEGPAFPPMG)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.Readme, FMEGPAFPPMG);
	}

	public static Sprite FAOMBHHIHNA(uint NAMCNIHPEPF)
	{
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(NAMCNIHPEPF);
		if (dataById == null)
		{
			LoggerHelper.Error($" {NAMCNIHPEPF} LanguageElement Data 找不到    ");
			return null;
		}
		return NBGFBKGKBJN(dataById.HJANMMINPGN);
	}

	public static void CMDNNHGIKIB(Image HOLIGFLIEDK, uint JJDBINEHHEK, bool JDBNPOCDIAA = false)
	{
		string oICLNGFHCKK = string.Format("{0}/ActivityTheme_A/Anniversary/MultiDefense/Icon_MultiDefense_Rated_{1}", "Assets/_UI/UIRes/Atlas", JJDBINEHHEK);
		if (JDBNPOCDIAA)
		{
			oICLNGFHCKK = string.Format("{0}/ActivityTheme_A/Anniversary/MultiDefense/Icon_MultiDefense_Rated_{1}_S", "Assets/_UI/UIRes/Atlas", JJDBINEHHEK);
		}
		OLEOJDEHIMH(oICLNGFHCKK, HOLIGFLIEDK);
	}

	public static Sprite DPGNFDFPKEM(string CLPIBAHMDDP, bool JDBNPOCDIAA = false)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/AchievementIcon/" + CLPIBAHMDDP + (JDBNPOCDIAA ? "_S" : string.Empty) + text);
	}

	public static Color DIEPFFBDJAJ(int LLHOLOLDGHL)
	{
		Color color = Color.white;
		GJJPCOCCAGC dataById = LKPKEOCIFAI.AIMHKGACEAG.GetDataById(LLHOLOLDGHL);
		if (dataById != null)
		{
			ColorUtility.TryParseHtmlString("#" + dataById.FHIAFEIBEND, out color);
		}
		return color;
	}

	public static Sprite ECHFFGEAHJL(string JLLKLMCCEAK)
	{
		return OOIALDOLBOF("Assets/_UI/UIRes/Atlas/CommanderInfo", "Img_CommanderInfo_" + JLLKLMCCEAK);
	}

	public static Sprite JAPCCMLLBPK(uint IHCHOJFOAAJ)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(IHCHOJFOAAJ);
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Avatar/Support_Card_GuildWar_" + dataById.CLPIBAHMDDP + ".png");
	}

	public static Sprite OPEIOOGNNDD(uint IHCHOJFOAAJ)
	{
		return OPEIOOGNNDD(LKPKEOCIFAI.JEDKDPFBHDJ.GetDataById(IHCHOJFOAAJ).HJANMMINPGN);
	}

	public static Sprite DEAANHECEMI(string FMEGPAFPPMG)
	{
		return GAAKIGODILO(string.Concat(MGODIIBOBOL.SimCombatGold, "/", FMEGPAFPPMG));
	}

	public static Sprite NMJKFFBJPBE(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("TabIcon", FMEGPAFPPMG);
	}

	public static Sprite MDBOBNPODFN(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Pattern/" + LOFOELMBDBM + text);
	}

	public static Sprite FBMOGCADFJD(string IJIFPNKFDHP, bool LEMLBJJJKHP = true)
	{
		if (LEMLBJJJKHP)
		{
			return IDCLFCHCJHK("WeaponPart", IJIFPNKFDHP + "_256");
		}
		return IDCLFCHCJHK("WeaponPart", IJIFPNKFDHP);
	}

	public static Sprite HGJMPLEJCPI(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Furniture/" + PPLJJKBFGDO + text);
	}

	public static Sprite GLMMAICNHFJ(string DODKGCADFJN)
	{
		DODKGCADFJN += ".png";
		return FMDKIMCMDMB(DODKGCADFJN);
	}

	public static Sprite CEJALICDPPC(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Activity/Guiding/" + CLPIBAHMDDP + text);
	}

	public static void IFLHJFALGCP(Image HOLIGFLIEDK, string FMEGPAFPPMG)
	{
		MCMGHPFJECJ("BattleIndexBg", FMEGPAFPPMG, HOLIGFLIEDK);
	}

	public static Sprite NOOFAJDEMEI(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite JBILBNGNGIM(string PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		if (FNFDBCBHIAL.TryGetValue(IJIFPNKFDHP, out var value))
		{
			return value;
		}
		string eJNJHOLBNFI = DLCGHGPNHNE(PAPJDGEPNMB);
		value = Singleton<JIHMNDGPNMF>.Instance.IDCLFCHCJHK(eJNJHOLBNFI, IJIFPNKFDHP);
		if (value != null)
		{
			FNFDBCBHIAL.Add(IJIFPNKFDHP, value);
			Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(value, IJIFPNKFDHP);
		}
		return value;
	}

	public static Sprite FLBLCJAKKCJ(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/SimCombatTeaching/" + FMEGPAFPPMG + text);
	}

	public static Sprite AHPLGKIEBKA(string PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		string key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(key, out var value))
		{
			return value;
		}
		value = Singleton<JIHMNDGPNMF>.Instance.AHPLGKIEBKA(PAPJDGEPNMB, IJIFPNKFDHP);
		if (value == null)
		{
			return null;
		}
		HCNKMJKLDGP.Add(key, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite LIPKFGODGMO(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/MythicBuff/" + FMEGPAFPPMG + text);
	}

	public static Sprite CHLEICNMGCA(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Photo/" + CLPIBAHMDDP + text);
	}

	public static void PHILPLBDEFB(Image HOLIGFLIEDK, uint JJDBINEHHEK)
	{
		OLEOJDEHIMH(string.Format("{0}/Icon/ItemIcon/Icon_MultiDefense_Rated{1}", "Assets/_UI/UIRes/Atlas", JJDBINEHHEK), HOLIGFLIEDK);
	}

	public static Sprite HIBECGBMDFN(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("TargetPractice", FMEGPAFPPMG);
	}

	public static Sprite DJADMCGKJPJ(DDCAHMKLIME PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		Dictionary<string, Sprite> dictionary = OGPLKHOCCGI(PAPJDGEPNMB);
		if (dictionary.TryGetValue(IJIFPNKFDHP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF(NIIFILMAJMD[(int)PAPJDGEPNMB], IJIFPNKFDHP);
		if (sprite == null)
		{
			return null;
		}
		dictionary.Add(IJIFPNKFDHP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite KDFHGNJCNMG(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Unite/" + PPLJJKBFGDO + text);
	}

	public static Sprite GNJPECGNGKP(string LOFOELMBDBM)
	{
		return OBCOFMDHLHD("Outside/" + LOFOELMBDBM);
	}

	public static Sprite FNKEFLJIMAK(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Room/" + FMEGPAFPPMG + text);
	}

	public static void DPNKKHIIMPO(string FMEGPAFPPMG, Image HOLIGFLIEDK)
	{
		LPKMONMKGKJ("Element", FMEGPAFPPMG, HOLIGFLIEDK);
	}

	public static void NIJCKENBIHJ()
	{
		HICIHIOINEK.Clear();
		LCLCFJMAKJG.Clear();
		IBNGEOJGPCB.Clear();
		BKJPINOKIAN.Clear();
		MDKIAMKMOHN.Clear();
		HBANDIGEBCO.Clear();
		FBEBKHMBNNL.Clear();
		AHOFHKJHABN.Clear();
		LHAEMBCKFCL.Clear();
		BLJPAGLMOPO.Clear();
		PHLBGHLFKFH.Clear();
		FFHOFPFFGNN.Clear();
		BHEFNJMLEOD();
		DJPLGJOHDHM();
		OMIJNGJADDG();
	}

	public static Sprite HFBKNACNAAJ(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Asmr/" + PPLJJKBFGDO + text);
	}

	public static Sprite AFIPGJBMFPD(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("ArchivesCenter", FMEGPAFPPMG);
	}

	public static void BBHFLMPGNDC(uint MIGNINMBJFH, Image HOLIGFLIEDK)
	{
		AKDIHBJBPAC(LKPKEOCIFAI.MGNMLIPIHDO.GetDataById(MIGNINMBJFH).PLEPNHLPONK, HOLIGFLIEDK);
	}

	public static Sprite EMGCMEFOLIM(string FMEGPAFPPMG)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Item/" + FMEGPAFPPMG + ".png");
	}

	public static Sprite ALFAIHKEIKM(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("ActivityDarkzone", FMEGPAFPPMG);
	}

	public static Sprite LDIPKKEMAFC(string AFMGAJCPLGL)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite OMEKCANJAPG(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/" + CLPIBAHMDDP + text);
	}

	public static void MDIGIOMAHBJ(string CLPIBAHMDDP, Image HOLIGFLIEDK)
	{
		string text = ".png";
		CHJAJKKHDHI("Assets/_UI/UIRes/Atlas/ActivityTour/" + CLPIBAHMDDP + text, HOLIGFLIEDK);
	}

	public static Sprite IJHBKIHEMAO(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("DarkzoneMode", FMEGPAFPPMG);
	}

	public static Sprite EPMBEENHLMD(string IJIFPNKFDHP)
	{
		return IDCLFCHCJHK("TaskCompleteTips", IJIFPNKFDHP);
	}

	public static void HJBDAECNPOG(string FMEGPAFPPMG, Image HOLIGFLIEDK)
	{
		LPKMONMKGKJ("Attribute", FMEGPAFPPMG, HOLIGFLIEDK);
	}

	public static Sprite BEHJJDCOBGI(string JLLKLMCCEAK)
	{
		return OOIALDOLBOF("Assets/_UI/UIRes/Sprites/CommanderInfo/CardPic/" + JLLKLMCCEAK, "Img_CommanderInfo_2");
	}

	public static string EIPPPFIIGAB(KIGIFPPMDJM MHOMGIADNBB)
	{
		if (MHOMGIADNBB != null)
		{
			if (!MHOMGIADNBB.OMBMBNHHFID())
			{
				return "Monster";
			}
			return "Avatar";
		}
		return "Monster";
	}

	public static Sprite FJJMIHIFIEA(string IJIFPNKFDHP)
	{
		return IDCLFCHCJHK("Skill", IJIFPNKFDHP);
	}

	public static Sprite IPFGCIILFIL(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/SimCombatMythicPic/" + FMEGPAFPPMG + text);
	}

	public static Sprite LLABCDOFIJG(string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		if (MDKIAMKMOHN.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(GFHNAHCPKBN, "Half", CLPIBAHMDDP);
		MDKIAMKMOHN.Add(CLPIBAHMDDP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static void NCMKDNJHOKF(uint KOKKEMABOMA, Image HOLIGFLIEDK, Sprite LPFCFCPOCMH = null)
	{
		if (!(null == HOLIGFLIEDK))
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
			if (oIJFLKHENML != null)
			{
				LPKMONMKGKJ(oIJFLKHENML.BOBFHGFNCKJ, oIJFLKHENML.HJANMMINPGN, HOLIGFLIEDK, LPFCFCPOCMH);
			}
		}
	}

	public static Sprite HNCHMAFGHOA(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: stloc 47 (out-of-bounds)*/;
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		}
	}

	public static Sprite HAGGKOBKFEO(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityMiniGame/Shoot/" + PPLJJKBFGDO + text);
	}

	public static void MCMGHPFJECJ(string PAPJDGEPNMB, string IJIFPNKFDHP, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		NMKKMBDMCLG CS_0024_003C_003E8__locals5 = new NMKKMBDMCLG();
		CS_0024_003C_003E8__locals5.key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(CS_0024_003C_003E8__locals5.key, out var value))
		{
			JJKNCOLEFOO?.Invoke(CS_0024_003C_003E8__locals5.key, value, null);
			return;
		}
		JJKNCOLEFOO = (Action<string, UnityEngine.Object, object>)Delegate.Combine(JJKNCOLEFOO, (Action<string, UnityEngine.Object, object>)((string path, UnityEngine.Object loadedObj, object data) =>
		{
			Sprite sprite = loadedObj as Sprite;
			if ((bool)sprite)
			{
				if (!HCNKMJKLDGP.ContainsKey(CS_0024_003C_003E8__locals5.key))
				{
					HCNKMJKLDGP.Add(CS_0024_003C_003E8__locals5.key, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
			}
		}));
		Singleton<JIHMNDGPNMF>.Instance.MCMGHPFJECJ(PAPJDGEPNMB, IJIFPNKFDHP, JJKNCOLEFOO);
	}

	public static Sprite AEHOHHJJIJB(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Quest/" + LOFOELMBDBM + text);
	}

	public static Sprite NHGGKBLHKCC(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: starg 27 (out-of-bounds)*/;
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 3688711582943163696L;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite ABGOPHFCMFL(int LLHOLOLDGHL)
	{
		return DJKAINFHFAD(MGODIIBOBOL.EquipmentRarity, "Rank_" + LLHOLOLDGHL);
	}

	public static Color ONJGAEDNGAH(int LLHOLOLDGHL)
	{
		return HOMJKCMHFCE.BNKHNBLJLLJ(LLHOLOLDGHL);
	}

	public static Sprite MNLDBFDJGFF(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("CharacterIcon", FMEGPAFPPMG);
	}

	public static Sprite ECJNFCKKCHD(string FMEGPAFPPMG)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.CommandCenter, FMEGPAFPPMG);
	}

	public static Sprite NICJEEFJIAD(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("GunTypeIcon", FMEGPAFPPMG + "_W");
	}

	public static Sprite EGIALEOFLPD(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("ActivityMiniGame/Shoot", FMEGPAFPPMG);
	}

	public static Sprite MGGJNHNKJGO(uint GLMHFKJLMDP, string FMEGPAFPPMG)
	{
		string text = ".png";
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		string text2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).KDOFGHLOOCC;
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Skin/" + text2 + "/" + FMEGPAFPPMG + text);
	}

	public static Sprite PCLPIGFBFFL(string PAPJDGEPNMB, string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Letter/" + PAPJDGEPNMB + "/" + PPLJJKBFGDO + text);
	}

	public static Sprite DFIHGPPAGEP(string GFHNAHCPKBN, string BDBCBOEDDIL, uint GLMHFKJLMDP, uint GLMELCHINHI = 0u)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		string text = "";
		Sprite sprite = null;
		string jEDILGLPDCD = GFHNAHCPKBN;
		string text2 = "";
		string text3 = dataById.CLPIBAHMDDP;
		if (GLMELCHINHI != 0)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI, ignoreEmpty: true);
			if (dataById2 != null)
			{
				text3 = dataById2.CLPIBAHMDDP;
			}
		}
		if (BDBCBOEDDIL.Equals("Gacha"))
		{
			text = "Avatar_Gacha_" + text3;
			jEDILGLPDCD = "Avatar";
			text2 = "Gacha";
		}
		else if (BDBCBOEDDIL.Equals("Head"))
		{
			text = text3;
			text2 = "Head";
		}
		else
		{
			text = text3;
			text2 = "Bust";
		}
		if (FNFDBCBHIAL.TryGetValue(text, out var value))
		{
			return value;
		}
		sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(jEDILGLPDCD, text2, text);
		if (sprite == null)
		{
			return null;
		}
		FNFDBCBHIAL.Add(text, sprite);
		Singleton<AHLDGDCHIPA>.Instance.EOAHMMEFCBH(sprite, text);
		return sprite;
	}

	public static Sprite IBMCCIEHJJM(uint DEGGDILNMHF)
	{
		KJJCMBGPOAE dataById = LKPKEOCIFAI.COLIJCEEOLA.GetDataById(DEGGDILNMHF);
		return IDCLFCHCJHK("SupportSystem_S", dataById.AIFNMLOLAGL);
	}

	public static Sprite HCNLHOBIPMN(string FGEANDDHBBM)
	{
		return AHPLGKIEBKA("PlayerTitlePic", FGEANDDHBBM);
	}

	public static void MCMGHPFJECJ(string PAPJDGEPNMB, string IJIFPNKFDHP, Image HOLIGFLIEDK)
	{
		PKOKIBIJHHL CS_0024_003C_003E8__locals22 = new PKOKIBIJHHL();
		CS_0024_003C_003E8__locals22.image = HOLIGFLIEDK;
		if (CS_0024_003C_003E8__locals22.image == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals22.image.enabled = false;
		CS_0024_003C_003E8__locals22.key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(CS_0024_003C_003E8__locals22.key, out var value))
		{
			CS_0024_003C_003E8__locals22.image.sprite = value;
			CS_0024_003C_003E8__locals22.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals22.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals22.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals22.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals22.image, CS_0024_003C_003E8__locals22.key);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals22.image, CS_0024_003C_003E8__locals22.key);
		}
		Singleton<JIHMNDGPNMF>.Instance.MCMGHPFJECJ(PAPJDGEPNMB, IJIFPNKFDHP, (string path, UnityEngine.Object loadedObj, object data) =>
		{
			Sprite sprite = loadedObj as Sprite;
			if (!(null == sprite) && !(null == CS_0024_003C_003E8__locals22.image))
			{
				if (!HCNKMJKLDGP.ContainsKey(CS_0024_003C_003E8__locals22.key))
				{
					HCNKMJKLDGP.Add(CS_0024_003C_003E8__locals22.key, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals22.image, out var value2) && CS_0024_003C_003E8__locals22.key == value2)
				{
					CS_0024_003C_003E8__locals22.image.sprite = sprite;
					CS_0024_003C_003E8__locals22.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals22.image);
				}
			}
		});
	}

	public static Sprite LJLKKMFHMAO(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/ButtGame/" + PPLJJKBFGDO + text);
	}

	public static void DJPLGJOHDHM()
	{
		if (EOKAAPEHGDK == null)
		{
			return;
		}
		for (int i = 0; i < EOKAAPEHGDK.Length; i++)
		{
			if (EOKAAPEHGDK[i] != null)
			{
				EOKAAPEHGDK[i].Clear();
			}
		}
	}

	public static Sprite DDODOADGGHK(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("SimCombatMythic", FMEGPAFPPMG);
	}

	public static void AIOOLNJOLDO(string IJIFPNKFDHP, Image HOLIGFLIEDK, bool LEMLBJJJKHP = true)
	{
		if (LEMLBJJJKHP)
		{
			LPKMONMKGKJ("WeaponPart", IJIFPNKFDHP + "_256", HOLIGFLIEDK);
		}
		else
		{
			LPKMONMKGKJ("WeaponPart", IJIFPNKFDHP, HOLIGFLIEDK);
		}
	}

	public static Sprite FNGBEPHDKOC(string FMEGPAFPPMG)
	{
		string text = ".png";
		string text2 = "Assets/_UI/UIRes/Atlas/Icon/Buff/" + FMEGPAFPPMG + text;
		Sprite value = null;
		if (HICIHIOINEK.TryGetValue(text2, out value))
		{
			return value;
		}
		value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(text2);
		HICIHIOINEK.Add(text2, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public unsafe static Sprite LHHLGGJCKKN(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xF6*/;
	}

	public static Sprite CPEEKPFDOKD(string LOFOELMBDBM)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/Guild/" + LOFOELMBDBM + text);
	}

	public static Sprite EJOJKKDOKFI(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("Repository", FMEGPAFPPMG);
	}

	public static Sprite FPOKBHNFAAG(string FMEGPAFPPMG)
	{
		return IDCLFCHCJHK("ItemQualityBg", FMEGPAFPPMG);
	}

	public static Sprite OOHPNLMMGGH(int PAPJDGEPNMB)
	{
		return DJADMCGKJPJ(DDCAHMKLIME.CommonRes, "CommonResource_Common_Icon_equipType_" + PAPJDGEPNMB);
	}

	public static Sprite OKMCHAGLNJF(string GFHNAHCPKBN, uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return MGDHICNJGFG(GFHNAHCPKBN, dataById.CLPIBAHMDDP);
		}
		return MGDHICNJGFG(GFHNAHCPKBN, eOICOPLMKAL.PEFJLLLDJBI);
	}

	public static Sprite DDEDPMEPMNJ(string CLPIBAHMDDP)
	{
		return MGDHICNJGFG("Summon", CLPIBAHMDDP);
	}

	public static Sprite LEBANBDENFK(string FMEGPAFPPMG, bool LEMLBJJJKHP = true)
	{
		if (LEMLBJJJKHP)
		{
			return IDCLFCHCJHK("WeaponPart", FMEGPAFPPMG + "_512");
		}
		return IDCLFCHCJHK("WeaponPart", FMEGPAFPPMG);
	}

	public static Sprite LMOHMCNDHCL(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Lobby/Room/" + FMEGPAFPPMG + text);
	}

	public static Sprite BILHHAGEHAO(string PPLJJKBFGDO)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Not a type handle*/;
	}

	public static Sprite FLNLDIJBBAP(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			return BFPDFLJOIIE(dataById.CLPIBAHMDDP);
		}
		return BFPDFLJOIIE(eOICOPLMKAL.PEFJLLLDJBI);
	}

	public static Sprite CBCCOEEJCOB(string OICLNGFHCKK)
	{
		string oICLNGFHCKK = Regex.Replace(OICLNGFHCKK, "^Assets/_UI/|\\.png$", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		return Singleton<JIHMNDGPNMF>.Instance.CBCCOEEJCOB(oICLNGFHCKK);
	}

	public static string DLCGHGPNHNE(string IEBCFGDBCFE)
	{
		if (!IEBCFGDBCFE.StartsWith("Assets/_UI/UIRes/Atlas/Icon"))
		{
			IEBCFGDBCFE = "Assets/_UI/UIRes/Atlas/Icon/" + IEBCFGDBCFE;
		}
		IEBCFGDBCFE = IEBCFGDBCFE.Replace("Icon/Icon/", "Icon/");
		return IEBCFGDBCFE;
	}

	public static void CHJAJKKHDHI(string DODKGCADFJN, Image HOLIGFLIEDK, Sprite LPFCFCPOCMH)
	{
		if (!(null == HOLIGFLIEDK) && !string.IsNullOrEmpty(DODKGCADFJN))
		{
			IAMOGLPPFPG(HOLIGFLIEDK, DODKGCADFJN, DODKGCADFJN, BLJPAGLMOPO, LPFCFCPOCMH);
		}
	}

	public static Sprite EMJCDDCPJAH(string CLPIBAHMDDP)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: starg 27 (out-of-bounds)*/;
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 3688711582943163696L;
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite ICELCMNAENC(string CLPIBAHMDDP)
	{
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Avatar/" + CLPIBAHMDDP + ".png");
	}

	public static Sprite LDJINADINII(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Sprites/ActivityMiniGame/Shoot/" + PPLJJKBFGDO + text);
	}

	public unsafe static Sprite CIADIFGOGOE(string OICLNGFHCKK)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(float*)(nint)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xF6*/;
	}

	public static Sprite LJKFCBPIPDA(string FMEGPAFPPMG)
	{
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Sprite HJOOAFGFCGB(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Combat/" + CLPIBAHMDDP + text);
	}

	public static void JONMPCMJAGD(string FMEGPAFPPMG, Image HOLIGFLIEDK, bool LEMLBJJJKHP = true)
	{
		if (LEMLBJJJKHP)
		{
			LPKMONMKGKJ("WeaponPart", FMEGPAFPPMG + "_512", HOLIGFLIEDK);
		}
		else
		{
			LPKMONMKGKJ("WeaponPart", FMEGPAFPPMG, HOLIGFLIEDK);
		}
	}

	public static Sprite IMBNLJAMIFL(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityMiniGame/CandyCatch/" + CLPIBAHMDDP + text);
	}

	public static Sprite DJPIJMGCPPB(string OICLNGFHCKK)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB(OICLNGFHCKK);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite DJPIJMGCPPB(string MNGPLOBIJOI, string OICLNGFHCKK)
	{
		return DJPIJMGCPPB(MNGPLOBIJOI + "/" + OICLNGFHCKK);
	}

	public static void DGKDEOMDLPM(string FGEANDDHBBM, Image HOLIGFLIEDK)
	{
		MCMGHPFJECJ("PlayerTitlePic", FGEANDDHBBM, HOLIGFLIEDK);
	}

	public static Sprite COHKDDICLKA(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/Skillicon/" + PPLJJKBFGDO + text);
	}

	public static Sprite KCFLHMDDAAN(uint IHCHOJFOAAJ)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(IHCHOJFOAAJ);
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/Avatar/Support_Whole_GuildWar_" + dataById.CLPIBAHMDDP + ".png");
	}

	public static Sprite EAMBMCEBDEM(string OICLNGFHCKK)
	{
		string text = ".png";
		string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/BPPic/" + OICLNGFHCKK + text;
		Sprite sprite = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>(lJOKKHADJFE);
		if (sprite == null)
		{
			return null;
		}
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite NPPBJCMDLCL(string FMEGPAFPPMG)
	{
		return AHPLGKIEBKA("EimojiPic", FMEGPAFPPMG);
	}

	public static Sprite HNDNEMKGFFC(string CLPIBAHMDDP, bool HPHEEBFEICL = false)
	{
		return MGDHICNJGFG(HPHEEBFEICL ? "Avatar" : "Monster", CLPIBAHMDDP);
	}

	public static Sprite FMCKMEHPBKA(string LOFOELMBDBM)
	{
		if (LCLCFJMAKJG.TryGetValue(LOFOELMBDBM, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.FOHKDDKLNPB(LOFOELMBDBM);
		LCLCFJMAKJG.Add(LOFOELMBDBM, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite NCNMIHMKHJB(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Map/" + PPLJJKBFGDO + text);
	}

	public static Sprite EGJBNPIIMNB(string CLPIBAHMDDP, bool HPHEEBFEICL = false)
	{
		return BFPDFLJOIIE(HPHEEBFEICL ? "Avatar" : "Monster", CLPIBAHMDDP);
	}

	public static Sprite CGKIGIBEEIB(int LLHOLOLDGHL)
	{
		return IDCLFCHCJHK("ItemQualityBg", "Img_ItemQualityBg_" + LLHOLOLDGHL);
	}

	public static Sprite NNFENNMHJME(string GFHNAHCPKBN, string BDBCBOEDDIL, uint GLMHFKJLMDP, uint GLMELCHINHI = 0u)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		if (GLMELCHINHI != 0)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI, ignoreEmpty: true);
			if (dataById2 != null)
			{
				if (BDBCBOEDDIL.Equals("Gacha"))
				{
					return KDGEMOJPHDK(dataById2.CLPIBAHMDDP);
				}
				if (BDBCBOEDDIL.Equals("Head"))
				{
					return MGDHICNJGFG(GFHNAHCPKBN, dataById2.CLPIBAHMDDP);
				}
				return BFPDFLJOIIE(GFHNAHCPKBN, dataById2.CLPIBAHMDDP);
			}
		}
		if (BDBCBOEDDIL.Equals("Gacha"))
		{
			return KDGEMOJPHDK(dataById.CLPIBAHMDDP);
		}
		if (BDBCBOEDDIL.Equals("Head"))
		{
			return MGDHICNJGFG(GFHNAHCPKBN, dataById.CLPIBAHMDDP);
		}
		return BFPDFLJOIIE(GFHNAHCPKBN, dataById.CLPIBAHMDDP);
	}

	public static Sprite CJLKCPOHAAF(string FMEGPAFPPMG)
	{
		return GAAKIGODILO(string.Concat(MGODIIBOBOL.ItemIcon, "/", FMEGPAFPPMG));
	}

	public static Sprite GAAKIGODILO(string OICLNGFHCKK)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.PEEMLABCGPA(OICLNGFHCKK);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public unsafe static Sprite CPEDCPAKLFB(string FMEGPAFPPMG)
	{
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000e: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_000b: Stack underflow*/))
		{
			if ((int)/*Error near IL_0010: Stack underflow*/ != 3)
			{
				if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0012: Invalid branch target*/;
			}
			if (/*Error near IL_0047: Stack underflow*/ > /*Error near IL_0047: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0049: Stack underflow*/ > /*Error near IL_0049: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_004b: Stack underflow*/ > /*Error near IL_004b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_0048: Stack underflow*/ == /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0048: Invalid branch target*/;
	}

	public static Sprite LPKLHGMNCMM(string FMEGPAFPPMG)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ActivityTheme_A/Anniversary/MultiDefense/" + FMEGPAFPPMG + text);
	}

	public static Sprite CDALNEDOMKA(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return null;
		}
		return ICELCMNAENC("Avatar_Head_" + dataById.CLPIBAHMDDP + "UP");
	}

	public static void BJECDEJCDCO(string CLPIBAHMDDP, Image HOLIGFLIEDK)
	{
		KFKLDIFJLBA CS_0024_003C_003E8__locals23 = new KFKLDIFJLBA();
		CS_0024_003C_003E8__locals23.image = HOLIGFLIEDK;
		CS_0024_003C_003E8__locals23.code = CLPIBAHMDDP;
		if (null == CS_0024_003C_003E8__locals23.image)
		{
			return;
		}
		CS_0024_003C_003E8__locals23.image.enabled = false;
		if (PHLBGHLFKFH.TryGetValue(CS_0024_003C_003E8__locals23.code, out var value))
		{
			CS_0024_003C_003E8__locals23.image.sprite = value;
			CS_0024_003C_003E8__locals23.image.enabled = true;
			if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals23.image))
			{
				FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals23.image);
			}
			return;
		}
		if (FFHOFPFFGNN.ContainsKey(CS_0024_003C_003E8__locals23.image))
		{
			FFHOFPFFGNN.set_Item(CS_0024_003C_003E8__locals23.image, CS_0024_003C_003E8__locals23.code);
		}
		else
		{
			FFHOFPFFGNN.Add(CS_0024_003C_003E8__locals23.image, CS_0024_003C_003E8__locals23.code);
		}
		Singleton<JIHMNDGPNMF>.Instance.ELNFDKEFCJG(CS_0024_003C_003E8__locals23.code, (string s, UnityEngine.Object o, object arg3) =>
		{
			Sprite sprite = o as Sprite;
			if (!(null == sprite) && !(null == CS_0024_003C_003E8__locals23.image))
			{
				if (!PHLBGHLFKFH.ContainsKey(CS_0024_003C_003E8__locals23.code))
				{
					PHLBGHLFKFH.Add(CS_0024_003C_003E8__locals23.code, sprite);
				}
				OPAPBLEFEPA.Add(sprite);
				if (FFHOFPFFGNN.TryGetValue(CS_0024_003C_003E8__locals23.image, out var value2) && CS_0024_003C_003E8__locals23.code == value2)
				{
					CS_0024_003C_003E8__locals23.image.sprite = sprite;
					CS_0024_003C_003E8__locals23.image.enabled = true;
					FFHOFPFFGNN.Remove(CS_0024_003C_003E8__locals23.image);
				}
			}
		});
	}

	public static Sprite ACHCGHOFJCD(string CLPIBAHMDDP)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/ItemIcon/" + CLPIBAHMDDP + text);
	}

	public static Sprite NMECGMDOLDA(string PPLJJKBFGDO)
	{
		string text = ".png";
		return FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/Icon/ES/" + PPLJJKBFGDO + text);
	}

	public static Sprite DGNEOIEKCHD(string CLPIBAHMDDP)
	{
		if (PHLBGHLFKFH.TryGetValue(CLPIBAHMDDP, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.IKOBLPKAEOP(CLPIBAHMDDP);
		PHLBGHLFKFH.Add(CLPIBAHMDDP, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static Sprite OOIALDOLBOF(string PAPJDGEPNMB, string IJIFPNKFDHP)
	{
		string key = PAPJDGEPNMB + "/" + IJIFPNKFDHP;
		if (HCNKMJKLDGP.TryGetValue(key, out var value))
		{
			return value;
		}
		value = Singleton<JIHMNDGPNMF>.Instance.OOIALDOLBOF(PAPJDGEPNMB, IJIFPNKFDHP);
		if (value == null)
		{
			return null;
		}
		HCNKMJKLDGP.Add(key, value);
		OPAPBLEFEPA.Add(value);
		return value;
	}

	public static Sprite AIKEBNBJCPK(string GFHNAHCPKBN, string CLPIBAHMDDP)
	{
		string text = CLPIBAHMDDP + "_Spine";
		string key = GFHNAHCPKBN + text;
		if (FBEBKHMBNNL.TryGetValue(key, out var value))
		{
			return value;
		}
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.JPCAGGHMNCH(GFHNAHCPKBN, "Head", text);
		FBEBKHMBNNL.Add(key, sprite);
		OPAPBLEFEPA.Add(sprite);
		return sprite;
	}

	public static void KCDPEBICDPI(string IJIFPNKFDHP, Image HOLIGFLIEDK)
	{
		LPKMONMKGKJ("ItemIcon", IJIFPNKFDHP, HOLIGFLIEDK);
	}
}

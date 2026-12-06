using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using EditorPlugins.GFAutoBuild;
using LogEngine;
using UnityEngine;

public class JDBOEGLHBBG
{
	private enum KGCGMLKCADM
	{
		None,
		Loading,
		Loaded
	}

	private class BIJILFBFLMF
	{
		public string[] EJIDJMDIPOL;

		public Action<string, UnityEngine.Object, object> MDABBNBMNKI;

		public Action<LevelWalkingSoundData> JBOIJIJMKMO;

		public object CEGOMBCLFEM;

		public BIJILFBFLMF()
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
	private sealed class LJEBANBEMFG
	{
		public BIJILFBFLMF job;

		public List<LevelWalkingSoundData> loadedList;

		public JDBOEGLHBBG _003C_003E4__this;

		public int remaining;

		public LJEBANBEMFG()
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

		internal void MNDMKCHJBJN(string path, UnityEngine.Object obj, object ud)
		{
			job.MDABBNBMNKI?.Invoke(path, obj, ud);
			if (obj is LevelWalkingSoundData levelWalkingSoundData)
			{
				loadedList.Add(levelWalkingSoundData);
				_003C_003E4__this.DBCIJBDGHFN.set_Item(path, levelWalkingSoundData);
				LoggerHelper.Info("[Scene Audio] Aimo LevelWalkingSoundData path: " + path);
			}
			else
			{
				LoggerHelper.Error("[Scene Audio] Path is not exist: " + path);
			}
			remaining--;
			if (remaining > 0)
			{
				return;
			}
			if (loadedList.Count > 0)
			{
				if (_003C_003E4__this.GGPFGOLGONO == null)
				{
					_003C_003E4__this.GGPFGOLGONO = _003C_003E4__this.BNAGAGPCBHE(loadedList.ToArray());
				}
				else
				{
					LevelWalkingSoundData levelWalkingSoundData2 = _003C_003E4__this.GGPFGOLGONO;
					for (int i = 0; i < loadedList.Count; i++)
					{
						levelWalkingSoundData2 = _003C_003E4__this.JCEABCHPANB(levelWalkingSoundData2, loadedList.get_Item(i));
					}
					_003C_003E4__this.GGPFGOLGONO = levelWalkingSoundData2;
				}
			}
			if (_003C_003E4__this.GGPFGOLGONO != null)
			{
				_003C_003E4__this.FDFJIADOKBC = 1f;
				Rect area = _003C_003E4__this.GGPFGOLGONO.area;
				_003C_003E4__this.ACMNLEPJKNH = (int)(area.size.x / _003C_003E4__this.FDFJIADOKBC);
				_003C_003E4__this.AIELACANKCE = (int)(area.size.y / _003C_003E4__this.FDFJIADOKBC);
				_003C_003E4__this.DFMHCHCJIEB = area.min;
			}
			job.JBOIJIJMKMO?.Invoke(_003C_003E4__this.GGPFGOLGONO);
			_003C_003E4__this.ECOMPCNIKEP();
		}
	}

	private KGCGMLKCADM LLPDIBBKNJE;

	private KGCGMLKCADM BDOHPGLDFNK;

	private LevelWalkingSoundData GGPFGOLGONO;

	private DFNLHMLANPI.MDIGICMJLCP LIIJODOJFAH;

	private string LBGLLKAJAGI = string.Empty;

	private LevelEnvironmentAudioCollection CJDENDKPFLP;

	private int ACMNLEPJKNH;

	private int AIELACANKCE;

	private Vector2 DFMHCHCJIEB;

	private List<int> OOHCLLGHANC;

	private List<int> HOOIIJMMFMD;

	private List<int> KACMOHHMIBC;

	private GameObject FGBNHANPAHF;

	private Dictionary<GameObject, int> GOFCOIIAGBA;

	private float FDFJIADOKBC;

	private const float BLBCEBGDOBO = 1.8f;

	private static JDBOEGLHBBG HIBKCGELMJI;

	private bool IBADKCDCPDI;

	private const float GAFOCJHEMIB = 1f;

	private readonly Queue<BIJILFBFLMF> EGFKNPCBIEC = new Queue<BIJILFBFLMF>();

	private bool HDDLFIOAFEP;

	private Dictionary<string, LevelWalkingSoundData> DBCIJBDGHFN = new Dictionary<string, LevelWalkingSoundData>();

	public LevelWalkingSoundData AFAEGCLDJJJ => GGPFGOLGONO;

	public LevelEnvironmentAudioCollection FEIKPOPLNFI => CJDENDKPFLP;

	public static JDBOEGLHBBG IMEHFOJFKKB => HIBKCGELMJI ?? (HIBKCGELMJI = new JDBOEGLHBBG());

	private void JHGCFMBMNPA(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		LoggerHelper.Info("[Scene Audio] LevelEnvironmentAudioCollection loaded. Path:" + LJOKKHADJFE);
		LevelEnvironmentAudioCollection levelEnvironmentAudioCollection = (LevelEnvironmentAudioCollection)BPNAMLNEDMJ;
		CJDENDKPFLP = UnityEngine.Object.Instantiate(levelEnvironmentAudioCollection);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(levelEnvironmentAudioCollection);
		for (int i = 0; i < CJDENDKPFLP.environmentAudioData.Count; i++)
		{
			EnvironmentAudioData environmentAudioData = CJDENDKPFLP.environmentAudioData.get_Item(i);
			if (environmentAudioData.audioId > 0)
			{
				if (FGBNHANPAHF == null)
				{
					FGBNHANPAHF = new GameObject("EnvAudioRoot");
				}
				if (GOFCOIIAGBA == null)
				{
					GOFCOIIAGBA = new Dictionary<GameObject, int>();
				}
				GameObject gameObject = new GameObject("EnvAudio" + i);
				gameObject.transform.SetParent(FGBNHANPAHF.transform);
				gameObject.transform.position = environmentAudioData.position;
				GOFCOIIAGBA.Add(gameObject, environmentAudioData.audioId);
			}
		}
		BDOHPGLDFNK = KGCGMLKCADM.Loaded;
	}

	public LevelWalkingSoundData BNAGAGPCBHE(LevelWalkingSoundData[] DDIKHLJCLBJ)
	{
		if (DDIKHLJCLBJ == null || DDIKHLJCLBJ.Length == 0)
		{
			return null;
		}
		if (DDIKHLJCLBJ.Length == 1)
		{
			return DDIKHLJCLBJ[0];
		}
		bool flag = true;
		RectInt rectInt = default;
		LevelWalkingSoundData[] array = DDIKHLJCLBJ;
		foreach (LevelWalkingSoundData levelWalkingSoundData in array)
		{
			if (levelWalkingSoundData == null)
			{
				continue;
			}
			RectInt rectInt2 = MFINMOGGOOD(levelWalkingSoundData.area);
			if (rectInt2.width > 0 && rectInt2.height > 0)
			{
				if (flag)
				{
					rectInt = rectInt2;
					flag = false;
				}
				else
				{
					rectInt = ENANKOOJJEP(rectInt, rectInt2);
				}
			}
		}
		if (flag)
		{
			return null;
		}
		int width = rectInt.width;
		int height = rectInt.height;
		LevelWalkingSoundData levelWalkingSoundData2 = ScriptableObject.CreateInstance<LevelWalkingSoundData>();
		levelWalkingSoundData2.area = JBALFNHOADH(rectInt);
		levelWalkingSoundData2.placeLabelStructArray = new PlaceLabelStruct[width * height];
		array = DDIKHLJCLBJ;
		for (int i = 0; i < array.Length; i++)
		{
			BBAFIIPFLOC(array[i], levelWalkingSoundData2.placeLabelStructArray, rectInt);
		}
		return levelWalkingSoundData2;
	}

	private static RectInt ENANKOOJJEP(RectInt ACCGGGPIHAM, RectInt FMDHHEJLPML)
	{
		int num = Mathf.Min(ACCGGGPIHAM.xMin, FMDHHEJLPML.xMin);
		int num2 = Mathf.Min(ACCGGGPIHAM.yMin, FMDHHEJLPML.yMin);
		int num3 = Mathf.Max(ACCGGGPIHAM.xMax, FMDHHEJLPML.xMax);
		int num4 = Mathf.Max(ACCGGGPIHAM.yMax, FMDHHEJLPML.yMax);
		return new RectInt(num, num2, num3 - num, num4 - num2);
	}

	public bool NEBBEEDNPEA(Vector3 OPADFCOKLIM, out string HKKNIJAHNPG, out string AGCOPGAODJF)
	{
		HKKNIJAHNPG = string.Empty;
		AGCOPGAODJF = string.Empty;
		bool flag = LIIJODOJFAH != null;
		int num = ABDJDLHCBEC(OPADFCOKLIM);
		if (num > 0)
		{
			bool result = (flag ? EFFPAPHILOK((uint)num, out var PICAFKMOEJH, out var ADJBMBAOFEC) : INGOKHAGKEM((uint)num, out PICAFKMOEJH, out ADJBMBAOFEC));
			HKKNIJAHNPG = PICAFKMOEJH;
			AGCOPGAODJF = ADJBMBAOFEC;
			if ((bool)DebugCenter.Instance)
			{
				DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.AudioDebugEnable);
			}
			return result;
		}
		return false;
	}

	private static void BBAFIIPFLOC(LevelWalkingSoundData IKFIGPANENK, PlaceLabelStruct[] AAFJDMIEJHI, RectInt KGFNLKHKPEN)
	{
		if (IKFIGPANENK == null || IKFIGPANENK.placeLabelStructArray == null)
		{
			return;
		}
		RectInt rectInt = MFINMOGGOOD(IKFIGPANENK.area);
		PlaceLabelStruct[] placeLabelStructArray = IKFIGPANENK.placeLabelStructArray;
		int width = rectInt.width;
		int height = rectInt.height;
		_ = KGFNLKHKPEN.width;
		int height2 = KGFNLKHKPEN.height;
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num = EDKCCDGIJBK(j, i, height);
				if ((uint)num < (uint)placeLabelStructArray.Length)
				{
					int num2 = rectInt.x + j;
					int num3 = rectInt.y + i;
					int mDLJCPCEJCM = num2 - KGFNLKHKPEN.x;
					int jNMGEKPDOCF = num3 - KGFNLKHKPEN.y;
					int num4 = EDKCCDGIJBK(mDLJCPCEJCM, jNMGEKPDOCF, height2);
					if ((uint)num4 < (uint)AAFJDMIEJHI.Length)
					{
						AAFJDMIEJHI[num4] = placeLabelStructArray[num];
					}
				}
			}
		}
	}

	public bool KECJHBFEIAG(int CFOJAGIBLJB)
	{
		NKNEIOMHCII();
		if (OOHCLLGHANC != null)
		{
			return OOHCLLGHANC.Contains(CFOJAGIBLJB);
		}
		return false;
	}

	private static RectInt MFINMOGGOOD(Rect JEOBKKJDPFE)
	{
		int num = Mathf.FloorToInt(JEOBKKJDPFE.xMin / 1f);
		int num2 = Mathf.FloorToInt(JEOBKKJDPFE.yMin / 1f);
		int num3 = Mathf.CeilToInt(JEOBKKJDPFE.xMax / 1f);
		int num4 = Mathf.CeilToInt(JEOBKKJDPFE.yMax / 1f);
		return new RectInt(num, num2, num3 - num, num4 - num2);
	}

	public void MJLCMDNLPHB(string IGCJFEMAFAG)
	{
		if (!string.IsNullOrEmpty(IGCJFEMAFAG) && string.Equals(IGCJFEMAFAG.Trim(), LBGLLKAJAGI, StringComparison.Ordinal))
		{
			NLBLMEDBFCG();
		}
	}

	private void NLBLMEDBFCG()
	{
		if (LIIJODOJFAH != null)
		{
			LIIJODOJFAH.Dispose();
			LIIJODOJFAH = null;
		}
		LBGLLKAJAGI = string.Empty;
	}

	public void LIKNGFBAJAB(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> EHNPDKAOMLN, Action<LevelWalkingSoundData> HNLPNIFPNNG, object LCHDHKPOFMB = null)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			HNLPNIFPNNG?.Invoke(GGPFGOLGONO);
			return;
		}
		LIKNGFBAJAB(new string[1] { LJOKKHADJFE }, EHNPDKAOMLN, HNLPNIFPNNG, LCHDHKPOFMB);
	}

	public void NKNEIOMHCII()
	{
		if (OOHCLLGHANC == null)
		{
			OOHCLLGHANC = LKPKEOCIFAI.MIMNIEJBLCO.PHBLNAOPMGK.ToList();
		}
		if (HOOIIJMMFMD == null)
		{
			HOOIIJMMFMD = LKPKEOCIFAI.MIMNIEJBLCO.GDKAEECEFJI.ToList();
		}
		if (KACMOHHMIBC == null)
		{
			KACMOHHMIBC = LKPKEOCIFAI.MIMNIEJBLCO.CNDIEEOIHCM.ToList();
		}
	}

	public void GOOEOHILBAO()
	{
		if (GOFCOIIAGBA == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, int> item in GOFCOIIAGBA)
		{
			if (item.Key != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(item.Value, item.Key);
			}
		}
	}

	private void CCKGCAGPBKD(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			LoggerHelper.Info("[Scene Audio] LevelWalkingSoundData loaded. Path:" + LJOKKHADJFE);
			LevelWalkingSoundData levelWalkingSoundData = (LevelWalkingSoundData)BPNAMLNEDMJ;
			GGPFGOLGONO = UnityEngine.Object.Instantiate(levelWalkingSoundData);
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(levelWalkingSoundData);
			Rect area = GGPFGOLGONO.area;
			ACMNLEPJKNH = (int)(area.size.x / FDFJIADOKBC);
			AIELACANKCE = (int)(area.size.y / FDFJIADOKBC);
			DFMHCHCJIEB = area.min;
			LLPDIBBKNJE = KGCGMLKCADM.Loaded;
		}
	}

	public NANDOHEDNKC MDLFMMDFCOC()
	{
		DFNLHMLANPI.MDIGICMJLCP lIIJODOJFAH = LIIJODOJFAH;
		return new NANDOHEDNKC
		{
			OBDBPBILDII = (lIIJODOJFAH != null),
			MAGLGNLDEJJ = (lIIJODOJFAH == null && GGPFGOLGONO != null),
			IGCJFEMAFAG = (LBGLLKAJAGI ?? string.Empty),
			CNKOAEJPMDJ = ((lIIJODOJFAH != null) ? FFHMEDHDOCG.NJOIGPOJPNK(LBGLLKAJAGI) : string.Empty),
			FPCBBCBABEO = (lIIJODOJFAH?.AHPKACMFPIE ?? Vector3.zero),
			HDBCABHPAEI = (lIIJODOJFAH?.IBLGOKEDGAF ?? 0f),
			FBJPOBCMIHH = (lIIJODOJFAH?.GLKMHGICKOE ?? 0)
		};
	}

	private static bool HNGMAMEIFDP(RectInt GCDPFPAPGKE, RectInt LNGFPOLKLOJ)
	{
		if (GCDPFPAPGKE.xMin <= LNGFPOLKLOJ.xMin && GCDPFPAPGKE.yMin <= LNGFPOLKLOJ.yMin && GCDPFPAPGKE.xMax >= LNGFPOLKLOJ.xMax)
		{
			return GCDPFPAPGKE.yMax >= LNGFPOLKLOJ.yMax;
		}
		return false;
	}

	public bool INGOKHAGKEM(uint OHIMDGMPGPH, out string PICAFKMOEJH, out string ADJBMBAOFEC)
	{
		PICAFKMOEJH = string.Empty;
		ADJBMBAOFEC = string.Empty;
		AGBGLNNAPMG dataById = LKPKEOCIFAI.CGKKMHICAMN.GetDataById(OHIMDGMPGPH, ignoreEmpty: true);
		if (dataById != null)
		{
			PICAFKMOEJH = dataById.JKHGACPNEMP;
			ADJBMBAOFEC = dataById.ELNHEKLHDIE;
			return true;
		}
		LoggerHelper.Error("地面材质上配置了不支持的材质类型，matId:" + OHIMDGMPGPH);
		return false;
	}

	private bool EFFPAPHILOK(uint OHIMDGMPGPH, out string PICAFKMOEJH, out string ADJBMBAOFEC)
	{
		return EFFPAPHILOK(OHIMDGMPGPH, out PICAFKMOEJH, out ADJBMBAOFEC, FOICCNJNBAA: true);
	}

	public bool BMLKDAKOGAB(string IGCJFEMAFAG)
	{
		NLBLMEDBFCG();
		string text = (string.IsNullOrEmpty(IGCJFEMAFAG) ? string.Empty : IGCJFEMAFAG.Trim());
		string text2 = FFHMEDHDOCG.NJOIGPOJPNK(text);
		if (string.IsNullOrEmpty(text2))
		{
			LoggerHelper.Info("[Scene Audio] DarKov walking SBG is unavailable; using LevelWalkingSoundData. SceneName is empty.");
			return false;
		}
		TextAsset textAsset = null;
		DFNLHMLANPI.MDIGICMJLCP mDIGICMJLCP = null;
		try
		{
			textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(text2);
			if (textAsset == null)
			{
				throw new FileNotFoundException("SBG TextAsset not found.", text2);
			}
			byte[] bytes = textAsset.bytes;
			if (bytes == null || bytes.Length == 0)
			{
				throw new InvalidDataException("SBG TextAsset is empty.");
			}
			using (MemoryStream iLNNHDBMNMF = new MemoryStream(bytes, writable: false))
			{
				mDIGICMJLCP = DFNLHMLANPI.MDIGICMJLCP.GCBMCHOEPFE(iLNNHDBMNMF);
			}
			LIIJODOJFAH = mDIGICMJLCP;
			LBGLLKAJAGI = text;
			mDIGICMJLCP = null;
			LoggerHelper.Info("[Scene Audio] DarKov walking SBG loaded. Scene:" + text + ", " + $"Path:{text2}, VoxelSize:{LIIJODOJFAH.IBLGOKEDGAF}, " + $"LeafSize:{LIIJODOJFAH.GLKMHGICKOE}");
			return true;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[Scene Audio] DarKov walking SBG is unavailable; using LevelWalkingSoundData. Scene:" + text + ", Path:" + text2 + ", Reason:" + ex.Message);
			return false;
		}
		finally
		{
			mDIGICMJLCP?.Dispose();
			if (textAsset != null)
			{
				try
				{
					PBBDCHLHEGL.DEAGFOOGAHP(textAsset);
				}
				catch (Exception ex2)
				{
					LoggerHelper.Error("[Scene Audio] Failed to release DarKov walking SBG TextAsset. Scene:" + text + ", Path:" + text2 + ", Reason:" + ex2.Message);
				}
			}
		}
	}

	public int IFJEICONHDB(Vector3 ANGOFDGKFAF, int GPFLGKJMKHI, int NNCCABNHDEN, List<AMCMIILEIBG> JNPKKNPHAOK, List<DFNLHMLANPI.MDIGICMJLCP.INNAIPOHIIK> DDDPGKEMNLB)
	{
		return NOMFAFIDIHD.EIEHBOFLDHG(LIIJODOJFAH, ANGOFDGKFAF, GPFLGKJMKHI, NNCCABNHDEN, JNPKKNPHAOK, DDDPGKEMNLB);
	}

	public void LIKNGFBAJAB(string[] DPNDBEBCAGB, Action<string, UnityEngine.Object, object> EHNPDKAOMLN, Action<LevelWalkingSoundData> HNLPNIFPNNG, object LCHDHKPOFMB = null)
	{
		if (DPNDBEBCAGB == null || DPNDBEBCAGB.Length == 0)
		{
			HNLPNIFPNNG?.Invoke(GGPFGOLGONO);
			return;
		}
		BIJILFBFLMF item = new BIJILFBFLMF
		{
			EJIDJMDIPOL = DPNDBEBCAGB,
			MDABBNBMNKI = EHNPDKAOMLN,
			JBOIJIJMKMO = HNLPNIFPNNG,
			CEGOMBCLFEM = LCHDHKPOFMB
		};
		EGFKNPCBIEC.Enqueue(item);
		if (!HDDLFIOAFEP)
		{
			ECOMPCNIKEP();
		}
	}

	public bool HIEIIECAMLP(Vector3 OPADFCOKLIM, out JBNBLBIFJKK DCMKMAKLBDF)
	{
		DCMKMAKLBDF = new JBNBLBIFJKK
		{
			OPADFCOKLIM = OPADFCOKLIM,
			JKHGACPNEMP = string.Empty,
			ELNHEKLHDIE = string.Empty
		};
		if (LIIJODOJFAH == null)
		{
			return false;
		}
		DCMKMAKLBDF.GHAONLKPBGJ = LIIJODOJFAH.BLPHMPLFDJN(OPADFCOKLIM);
		if (DCMKMAKLBDF.GHAONLKPBGJ <= 0)
		{
			return true;
		}
		DCMKMAKLBDF.INMJHAMDKBH = EFFPAPHILOK((uint)DCMKMAKLBDF.GHAONLKPBGJ, out DCMKMAKLBDF.JKHGACPNEMP, out DCMKMAKLBDF.ELNHEKLHDIE, FOICCNJNBAA: false);
		return true;
	}

	public LevelWalkingSoundData JCEABCHPANB(LevelWalkingSoundData FDIBKEINALK, LevelWalkingSoundData AMLAFEIGHGK)
	{
		if (AMLAFEIGHGK == null)
		{
			return FDIBKEINALK;
		}
		if (FDIBKEINALK == null || FDIBKEINALK.placeLabelStructArray == null || FDIBKEINALK.placeLabelStructArray.Length == 0 || FDIBKEINALK.area.width <= 0f || FDIBKEINALK.area.height <= 0f)
		{
			return AMLAFEIGHGK;
		}
		RectInt rectInt = MFINMOGGOOD(FDIBKEINALK.area);
		RectInt rectInt2 = MFINMOGGOOD(AMLAFEIGHGK.area);
		if (HNGMAMEIFDP(rectInt, rectInt2))
		{
			BBAFIIPFLOC(AMLAFEIGHGK, FDIBKEINALK.placeLabelStructArray, rectInt);
			return FDIBKEINALK;
		}
		RectInt rectInt3 = ENANKOOJJEP(rectInt, rectInt2);
		int width = rectInt3.width;
		int height = rectInt3.height;
		LevelWalkingSoundData levelWalkingSoundData = ScriptableObject.CreateInstance<LevelWalkingSoundData>();
		levelWalkingSoundData.area = JBALFNHOADH(rectInt3);
		levelWalkingSoundData.placeLabelStructArray = new PlaceLabelStruct[width * height];
		ENKFDBCMKNO(FDIBKEINALK.placeLabelStructArray, rectInt, levelWalkingSoundData.placeLabelStructArray, rectInt3);
		BBAFIIPFLOC(AMLAFEIGHGK, levelWalkingSoundData.placeLabelStructArray, rectInt3);
		return levelWalkingSoundData;
	}

	private static Rect JBALFNHOADH(RectInt JLFPBEAAJPL)
	{
		return new Rect((float)JLFPBEAAJPL.x * 1f, (float)JLFPBEAAJPL.y * 1f, (float)JLFPBEAAJPL.width * 1f, (float)JLFPBEAAJPL.height * 1f);
	}

	public bool GCOHKHLAKNF(int CFOJAGIBLJB)
	{
		NKNEIOMHCII();
		if (HOOIIJMMFMD != null)
		{
			return HOOIIJMMFMD.Contains(CFOJAGIBLJB);
		}
		return false;
	}

	public bool DDIGMPPCNLG(int CFOJAGIBLJB)
	{
		NKNEIOMHCII();
		if (KACMOHHMIBC != null)
		{
			return KACMOHHMIBC.Contains(CFOJAGIBLJB);
		}
		return false;
	}

	private bool EFFPAPHILOK(uint OHIMDGMPGPH, out string PICAFKMOEJH, out string ADJBMBAOFEC, bool FOICCNJNBAA)
	{
		PICAFKMOEJH = string.Empty;
		ADJBMBAOFEC = string.Empty;
		PKCNNECNDJB dataById = LKPKEOCIFAI.PKELGAAHMLA.GetDataById(OHIMDGMPGPH, ignoreEmpty: true);
		if (dataById != null)
		{
			PICAFKMOEJH = dataById.JKHGACPNEMP;
			ADJBMBAOFEC = dataById.ELNHEKLHDIE;
			return true;
		}
		if (FOICCNJNBAA)
		{
			LoggerHelper.Error("[Scene Audio] DarkovEnvConfigData 中不存在 DarKov SBG Ground ID。 Scene:" + LBGLLKAJAGI + ", GroundId:" + OHIMDGMPGPH);
		}
		return false;
	}

	private void ECOMPCNIKEP()
	{
		LJEBANBEMFG CS_0024_003C_003E8__locals36 = new LJEBANBEMFG();
		CS_0024_003C_003E8__locals36._003C_003E4__this = this;
		if (EGFKNPCBIEC.Count == 0)
		{
			HDDLFIOAFEP = false;
			return;
		}
		HDDLFIOAFEP = true;
		CS_0024_003C_003E8__locals36.job = EGFKNPCBIEC.Dequeue();
		CS_0024_003C_003E8__locals36.remaining = CS_0024_003C_003E8__locals36.job.EJIDJMDIPOL.Length;
		CS_0024_003C_003E8__locals36.loadedList = new List<LevelWalkingSoundData>(CS_0024_003C_003E8__locals36.remaining);
		string[] eJIDJMDIPOL = CS_0024_003C_003E8__locals36.job.EJIDJMDIPOL;
		foreach (string text in eJIDJMDIPOL)
		{
			if (DBCIJBDGHFN.TryGetValue(text, out var value) && value != null)
			{
				CS_0024_003C_003E8__locals36.MNDMKCHJBJN(text, value, CS_0024_003C_003E8__locals36.job.CEGOMBCLFEM);
				continue;
			}
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<LevelWalkingSoundData>(text, (string path, UnityEngine.Object obj, object ud) =>
			{
				CS_0024_003C_003E8__locals36.job.MDABBNBMNKI?.Invoke(path, obj, ud);
				if (obj is LevelWalkingSoundData levelWalkingSoundData)
				{
					CS_0024_003C_003E8__locals36.loadedList.Add(levelWalkingSoundData);
					CS_0024_003C_003E8__locals36._003C_003E4__this.DBCIJBDGHFN.set_Item(path, levelWalkingSoundData);
					LoggerHelper.Info("[Scene Audio] Aimo LevelWalkingSoundData path: " + path);
				}
				else
				{
					LoggerHelper.Error("[Scene Audio] Path is not exist: " + path);
				}
				CS_0024_003C_003E8__locals36.remaining--;
				if (CS_0024_003C_003E8__locals36.remaining <= 0)
				{
					if (CS_0024_003C_003E8__locals36.loadedList.Count > 0)
					{
						if (CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO == null)
						{
							CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO = CS_0024_003C_003E8__locals36._003C_003E4__this.BNAGAGPCBHE(CS_0024_003C_003E8__locals36.loadedList.ToArray());
						}
						else
						{
							LevelWalkingSoundData levelWalkingSoundData2 = CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO;
							for (int j = 0; j < CS_0024_003C_003E8__locals36.loadedList.Count; j++)
							{
								levelWalkingSoundData2 = CS_0024_003C_003E8__locals36._003C_003E4__this.JCEABCHPANB(levelWalkingSoundData2, CS_0024_003C_003E8__locals36.loadedList.get_Item(j));
							}
							CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO = levelWalkingSoundData2;
						}
					}
					if (CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO != null)
					{
						CS_0024_003C_003E8__locals36._003C_003E4__this.FDFJIADOKBC = 1f;
						Rect area = CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO.area;
						CS_0024_003C_003E8__locals36._003C_003E4__this.ACMNLEPJKNH = (int)(area.size.x / CS_0024_003C_003E8__locals36._003C_003E4__this.FDFJIADOKBC);
						CS_0024_003C_003E8__locals36._003C_003E4__this.AIELACANKCE = (int)(area.size.y / CS_0024_003C_003E8__locals36._003C_003E4__this.FDFJIADOKBC);
						CS_0024_003C_003E8__locals36._003C_003E4__this.DFMHCHCJIEB = area.min;
					}
					CS_0024_003C_003E8__locals36.job.JBOIJIJMKMO?.Invoke(CS_0024_003C_003E8__locals36._003C_003E4__this.GGPFGOLGONO);
					CS_0024_003C_003E8__locals36._003C_003E4__this.ECOMPCNIKEP();
				}
			}, CS_0024_003C_003E8__locals36.job.CEGOMBCLFEM);
		}
	}

	public void PBBOFIGLEDD(uint DHIALHLNLFH, bool KAHGBIEJCBI = true)
	{
		if (LLPDIBBKNJE != KGCGMLKCADM.Loading || KAHGBIEJCBI)
		{
			if (GGPFGOLGONO != null)
			{
				UnityEngine.Object.Destroy(GGPFGOLGONO);
				GGPFGOLGONO = null;
			}
			string text = $"Assets/ConfigPrefab/Darkzone/LevelWalkSoundData/{DHIALHLNLFH}.asset".Replace("\\", "/");
			LLPDIBBKNJE = KGCGMLKCADM.Loading;
			if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
			{
				LoggerHelper.Info("[Scene Audio] LevelWalkingSoundData asset not exists:" + text);
				return;
			}
			FDFJIADOKBC = 1.8f;
			LevelWalkingSoundData bPNAMLNEDMJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LevelWalkingSoundData>(text);
			CCKGCAGPBKD(text, bPNAMLNEDMJ, null);
			IBADKCDCPDI = false;
		}
	}

	public void FPCKGGHPBLC(uint DHIALHLNLFH, bool KAHGBIEJCBI = true)
	{
		if (BDOHPGLDFNK != KGCGMLKCADM.Loading || KAHGBIEJCBI)
		{
			if (CJDENDKPFLP != null)
			{
				UnityEngine.Object.Destroy(CJDENDKPFLP);
				CJDENDKPFLP = null;
			}
			string text = $"Assets/ConfigPrefab/Darkzone/LevelWalkSoundData/{DHIALHLNLFH}_env_audio.asset".Replace("\\", "/");
			BDOHPGLDFNK = KGCGMLKCADM.Loading;
			if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
			{
				LoggerHelper.Info("[Scene Audio] LevelEnvironmentAudioCollection asset not exists:" + text);
				return;
			}
			LevelEnvironmentAudioCollection bPNAMLNEDMJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LevelEnvironmentAudioCollection>(text);
			JHGCFMBMNPA(text, bPNAMLNEDMJ, null);
			IBADKCDCPDI = false;
		}
	}

	public void BDCENMHBNCM(HNOIJIAPLAD PLIAKPIMEOB, bool KAHGBIEJCBI = true)
	{
		NLBLMEDBFCG();
		if (LLPDIBBKNJE != KGCGMLKCADM.Loading || KAHGBIEJCBI)
		{
			if (GGPFGOLGONO != null)
			{
				UnityEngine.Object.Destroy(GGPFGOLGONO);
				GGPFGOLGONO = null;
			}
			string text = PLIAKPIMEOB.DMMMCJNEBOB;
			string text2 = $"{PLIAKPIMEOB.IPAAIIGIIAF}_{PLIAKPIMEOB.KJBBMPMNNEI}".ToLower();
			string text3 = ("Assets/ConfigPrefab/SLG/LevelWalkSoundData/" + text + "_" + text2 + ".asset").Replace("\\", "/");
			LLPDIBBKNJE = KGCGMLKCADM.Loading;
			if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text3))
			{
				LoggerHelper.Info("[Scene Audio] LevelWalkingSoundData asset not exists:" + text3);
				return;
			}
			FDFJIADOKBC = 1.8f;
			LevelWalkingSoundData bPNAMLNEDMJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LevelWalkingSoundData>(text3);
			CCKGCAGPBKD(text3, bPNAMLNEDMJ, null);
			IBADKCDCPDI = true;
		}
	}

	public bool BEOFIFDHEOJ(uint OHIMDGMPGPH, out string NAEIFEEIEJA, out string ENBDLNIMJOO)
	{
		NAEIFEEIEJA = string.Empty;
		ENBDLNIMJOO = string.Empty;
		HMIGFBMFPCN dataById = LKPKEOCIFAI.EOHIKMJJGEA.GetDataById(OHIMDGMPGPH, ignoreEmpty: true);
		if (dataById != null)
		{
			NAEIFEEIEJA = dataById.JKHGACPNEMP;
			ENBDLNIMJOO = dataById.ELNHEKLHDIE;
			return true;
		}
		return false;
	}

	private static int EDKCCDGIJBK(int MDLJCPCEJCM, int JNMGEKPDOCF, int KLCPEBDGJAM)
	{
		return MDLJCPCEJCM * KLCPEBDGJAM + JNMGEKPDOCF;
	}

	public void GCOIBHGFMOC(bool NOALJIHLIII = false)
	{
		if (NOALJIHLIII && !IBADKCDCPDI)
		{
			return;
		}
		NLBLMEDBFCG();
		if (GGPFGOLGONO != null)
		{
			UnityEngine.Object.Destroy(GGPFGOLGONO);
			GGPFGOLGONO = null;
		}
		if (CJDENDKPFLP != null)
		{
			UnityEngine.Object.Destroy(CJDENDKPFLP);
			CJDENDKPFLP = null;
		}
		if (FGBNHANPAHF != null)
		{
			UnityEngine.Object.Destroy(FGBNHANPAHF);
		}
		if (GOFCOIIAGBA != null)
		{
			foreach (KeyValuePair<GameObject, int> item in GOFCOIIAGBA)
			{
				UnityEngine.Object.Destroy(item.Key);
			}
			GOFCOIIAGBA = null;
		}
		Dictionary<string, LevelWalkingSoundData> dBCIJBDGHFN = DBCIJBDGHFN;
		if (dBCIJBDGHFN != null && dBCIJBDGHFN.Count > 0)
		{
			foreach (LevelWalkingSoundData value in DBCIJBDGHFN.Values)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value);
			}
			DBCIJBDGHFN.Clear();
		}
		ACMNLEPJKNH = 0;
		AIELACANKCE = 0;
		DFMHCHCJIEB = Vector2.zero;
		LLPDIBBKNJE = KGCGMLKCADM.None;
		BDOHPGLDFNK = KGCGMLKCADM.None;
	}

	public void CCBOFKCDEOD(HNOIJIAPLAD PLIAKPIMEOB, bool KAHGBIEJCBI = true)
	{
		if (BDOHPGLDFNK != KGCGMLKCADM.Loading || KAHGBIEJCBI)
		{
			if (CJDENDKPFLP != null)
			{
				UnityEngine.Object.Destroy(CJDENDKPFLP);
				CJDENDKPFLP = null;
			}
			string text = PLIAKPIMEOB.DMMMCJNEBOB;
			string text2 = $"{PLIAKPIMEOB.IPAAIIGIIAF}_{PLIAKPIMEOB.KJBBMPMNNEI}".ToLower();
			string text3 = ("Assets/ConfigPrefab/SLG/LevelWalkSoundData/" + text + "_" + text2 + "_env_audio.asset").Replace("\\", "/");
			BDOHPGLDFNK = KGCGMLKCADM.Loading;
			if (!Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text3))
			{
				LoggerHelper.Info("[Scene Audio] LevelEnvironmentAudioCollection asset not exists:" + text3);
				return;
			}
			LevelEnvironmentAudioCollection bPNAMLNEDMJ = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LevelEnvironmentAudioCollection>(text3);
			JHGCFMBMNPA(text3, bPNAMLNEDMJ, null);
			IBADKCDCPDI = true;
		}
	}

	public int ABDJDLHCBEC(Vector3 OPADFCOKLIM)
	{
		if (LIIJODOJFAH != null)
		{
			return LIIJODOJFAH.BLPHMPLFDJN(OPADFCOKLIM);
		}
		if (GGPFGOLGONO != null)
		{
			Vector2 vector = new Vector2(OPADFCOKLIM.x, OPADFCOKLIM.z) - DFMHCHCJIEB;
			int num = (int)(vector.x / FDFJIADOKBC);
			int num2 = (int)(vector.y / FDFJIADOKBC);
			if (num >= 0 && num < ACMNLEPJKNH && num2 >= 0 && num2 < AIELACANKCE)
			{
				int num3 = num * AIELACANKCE + num2;
				PlaceLabelStruct[] placeLabelStructArray = GGPFGOLGONO.placeLabelStructArray;
				if (placeLabelStructArray != null && num3 < placeLabelStructArray.Length)
				{
					PlaceLabelStruct placeLabelStruct = placeLabelStructArray[num3];
					if (placeLabelStruct != null)
					{
						return placeLabelStruct.matId;
					}
				}
			}
		}
		return 0;
	}

	private static void ENKFDBCMKNO(PlaceLabelStruct[] OHNBFEAAGII, RectInt MKKNCHBOJBB, PlaceLabelStruct[] AAFJDMIEJHI, RectInt KGFNLKHKPEN)
	{
		if (OHNBFEAAGII == null)
		{
			return;
		}
		int width = MKKNCHBOJBB.width;
		int height = MKKNCHBOJBB.height;
		_ = KGFNLKHKPEN.width;
		int height2 = KGFNLKHKPEN.height;
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				int num = EDKCCDGIJBK(j, i, height);
				if ((uint)num < (uint)OHNBFEAAGII.Length)
				{
					int num2 = MKKNCHBOJBB.x + j;
					int num3 = MKKNCHBOJBB.y + i;
					int mDLJCPCEJCM = num2 - KGFNLKHKPEN.x;
					int jNMGEKPDOCF = num3 - KGFNLKHKPEN.y;
					int num4 = EDKCCDGIJBK(mDLJCPCEJCM, jNMGEKPDOCF, height2);
					if ((uint)num4 < (uint)AAFJDMIEJHI.Length)
					{
						AAFJDMIEJHI[num4] = OHNBFEAAGII[num];
					}
				}
			}
		}
	}
}

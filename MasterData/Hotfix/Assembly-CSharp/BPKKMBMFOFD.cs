using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;

public class BPKKMBMFOFD : global::MMAJNENNFBA<BPKKMBMFOFD>, ODNDGNACLCE, AANBDOODFMI
{
	private class CKLCDBDKJHM
	{
		[CompilerGenerated]
		private GameObject LPBEFDHALHJ__BackingField;

		[CompilerGenerated]
		private int PMEICBMKDHG__BackingField;

		private Action<GameObject> LCHMKHBNEGH;

		public GameObject BPNAMLNEDMJ
		{
			[CompilerGenerated]
			get
			{
				return LPBEFDHALHJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LPBEFDHALHJ__BackingField = value;
			}
		}

		public int PEBJCFIFJJH
		{
			[CompilerGenerated]
			get
			{
				return PMEICBMKDHG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PMEICBMKDHG__BackingField = value;
			}
		}

		public void MPAHDBDCAMC(GameObject BPNAMLNEDMJ)
		{
			if (this.BPNAMLNEDMJ != null)
			{
				Debug.LogError("错误的设置大招演出Timeline资源，已经存在资源了");
			}
			this.BPNAMLNEDMJ = BPNAMLNEDMJ;
		}

		public void ICMHKGOBPFI(GameObject BPNAMLNEDMJ)
		{
			LCHMKHBNEGH?.Invoke(BPNAMLNEDMJ);
			LCHMKHBNEGH = null;
		}

		public void MHEEICBDOEE()
		{
			LCHMKHBNEGH = null;
		}

		public void JFPJPPOHCPE()
		{
			PEBJCFIFJJH++;
		}

		public CKLCDBDKJHM()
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

		public bool GCOIBHGFMOC()
		{
			if (PEBJCFIFJJH > 0)
			{
				PEBJCFIFJJH--;
				return PEBJCFIFJJH == 0;
			}
			Debug.LogError("错误的释放资产调用！");
			return false;
		}

		public void AAJAKPIHOGM(Action<GameObject> JJKNCOLEFOO)
		{
			if (JJKNCOLEFOO != null)
			{
				LCHMKHBNEGH = (Action<GameObject>)Delegate.Combine(LCHMKHBNEGH, JJKNCOLEFOO);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HONBJOIKJBC
	{
		public bool hasLoadFailed;

		public GameObject casterTimeline;

		public int pendingCount;

		public Action<GameObject> onPreloadCallback;

		public Action<GameObject> _003C_003E9__2;

		internal void JFPJMADIBNC(GameObject timelineObj)
		{
			DEMIFAENIAP(timelineObj, isCaster: false);
		}

		public HONBJOIKJBC()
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

		internal void DAMJCBBEPDH(GameObject timelineObj)
		{
			DEMIFAENIAP(timelineObj, isCaster: true);
		}

		internal void DEMIFAENIAP(GameObject timelineObj, bool isCaster)
		{
			if (timelineObj == null)
			{
				hasLoadFailed = true;
			}
			else if (isCaster)
			{
				casterTimeline = timelineObj;
			}
			pendingCount--;
			if (pendingCount == 0)
			{
				onPreloadCallback?.Invoke(hasLoadFailed ? null : casterTimeline);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MCBNALEBFCD
	{
		public object[] data;

		public GameObject timelineObj;

		public MCBNALEBFCD()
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

		internal void CBDCEKPLLAP()
		{
			if (data[2] != null)
			{
				((Action<GameObject>)data[2])?.Invoke(timelineObj);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OLIOJEFMABM
	{
		public object[] data;

		public string assetName;

		public GameObject timelineObj;

		internal void CHCLPOPECCO()
		{
			if (data[1] != null)
			{
				((Action<string, GameObject>)data[1])(assetName, timelineObj);
			}
		}

		public OLIOJEFMABM()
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

	private const string MBIEIFAPIHE = "_Roll";

	private const string MMPLLKJCCCE = "_Volley";

	private Dictionary<string, int> DMIGEENLGMG = new Dictionary<string, int>();

	private List<string> MOBKAPBGLDC = new List<string>();

	private Dictionary<string, int> ILFAOFFIFDP = new Dictionary<string, int>();

	private Dictionary<string, List<SkillTimelineBehaviour>> GBNNFGNDGAN = new Dictionary<string, List<SkillTimelineBehaviour>>();

	private Dictionary<PHNFFBCCGPH, CKLCDBDKJHM> KIEDBPMHBBL = new Dictionary<PHNFFBCCGPH, CKLCDBDKJHM>();

	public const int OMHLMHGMOFE = 10000;

	[CompilerGenerated]
	private DPKOBKNGIFK JMCJMDKCLOF__BackingField;

	[CompilerGenerated]
	private DPKOBKNGIFK GBGJMCHNEFL__BackingField;

	[CompilerGenerated]
	private DPKOBKNGIFK HOHFLNCLEIP__BackingField;

	private GameObject OKHHHPHKCCN;

	private GameObject BHIHBIJABAH;

	[CompilerGenerated]
	private bool MALHHGNALFP__BackingField;

	public const string BAPEMOOFJGE = "UltraSkillBeforeTimeline";

	public const string DOOBIJKFOPL = "UltraSkillAfterTimeline";

	public const string CJMIHJJNGGP = "UltraSkillMaskTimeline";

	public DPKOBKNGIFK CFPCMMBCFND
	{
		[CompilerGenerated]
		get
		{
			return JMCJMDKCLOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMCJMDKCLOF__BackingField = value;
		}
	}

	public DPKOBKNGIFK NFJPKDAIJOA
	{
		[CompilerGenerated]
		get
		{
			return GBGJMCHNEFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GBGJMCHNEFL__BackingField = value;
		}
	}

	public DPKOBKNGIFK BFMJLHNJBFD
	{
		[CompilerGenerated]
		get
		{
			return HOHFLNCLEIP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HOHFLNCLEIP__BackingField = value;
		}
	}

	public bool GBKJHIOLFOH
	{
		[CompilerGenerated]
		get
		{
			return MALHHGNALFP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MALHHGNALFP__BackingField = value;
		}
	}

	private PHNFFBCCGPH ANAKNDFOIHP(uint OLHGAOFJEKA)
	{
		return new PHNFFBCCGPH(FFCKJDNJJJE: false, OLHGAOFJEKA, HIMBFEGPKDJ: false, COKOAADKOLF: true, PIPOEJLOHME: false, 0L);
	}

	private void GDEEHNBBEJC(string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object LCHDHKPOFMB)
	{
		OLIOJEFMABM CS_0024_003C_003E8__locals17 = new OLIOJEFMABM();
		if (GBKJHIOLFOH)
		{
			LoggerHelper.Error("战斗已经退出 依旧预加载了timeline资源！！path:" + LJOKKHADJFE);
			if (GHKCAHCNLMK is GameObject bJNGHCLFJAL)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
			}
			return;
		}
		CS_0024_003C_003E8__locals17.timelineObj = GHKCAHCNLMK as GameObject;
		if (CS_0024_003C_003E8__locals17.timelineObj == null)
		{
			CS_0024_003C_003E8__locals17.timelineObj = Singleton<JIHMNDGPNMF>.Instance.LLFCEAMCMLE(10000.ToString());
		}
		SkillTimelineBehaviour component = CS_0024_003C_003E8__locals17.timelineObj.GetComponent<SkillTimelineBehaviour>();
		component.FCHGPGONDMM(KGLHBNLBMMA: false);
		component.transform.SetParent(BHIHBIJABAH.transform);
		component.IsUsed = false;
		CS_0024_003C_003E8__locals17.data = (object[])LCHDHKPOFMB;
		CS_0024_003C_003E8__locals17.assetName = (string)CS_0024_003C_003E8__locals17.data[0];
		DDKMEIPCKIA eNFKLCDPDNE = (DDKMEIPCKIA)CS_0024_003C_003E8__locals17.data[3];
		PlayableAsset playableAsset = component.EPMGGJIIBHF?.playableAsset;
		LoggerHelper.Info("[诊断] 预加载完成Timeline " + CS_0024_003C_003E8__locals17.assetName + " obj=" + CS_0024_003C_003E8__locals17.timelineObj.name + ") Director.playableAsset=" + ((playableAsset != null) ? playableAsset.name : "null") + " ");
		if (GBNNFGNDGAN.TryGetValue(CS_0024_003C_003E8__locals17.assetName, out var value))
		{
			value.Add(component);
		}
		else
		{
			GBNNFGNDGAN.Add(CS_0024_003C_003E8__locals17.assetName, new List<SkillTimelineBehaviour> { component });
		}
		MOHJBMECEFA(component.EPMGGJIIBHF, () =>
		{
			if (CS_0024_003C_003E8__locals17.data[1] != null)
			{
				((Action<string, GameObject>)CS_0024_003C_003E8__locals17.data[1])(CS_0024_003C_003E8__locals17.assetName, CS_0024_003C_003E8__locals17.timelineObj);
			}
		}, eNFKLCDPDNE, "技能Timeline:" + CS_0024_003C_003E8__locals17.assetName);
	}

	[CompilerGenerated]
	private void FGPCLPOJJDA(string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL)
	{
		GameObject gameObject = GHKCAHCNLMK as GameObject;
		if (gameObject != null)
		{
			PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
			NFJPKDAIJOA = new LHJGFCDLCFA(component);
			NFJPKDAIJOA.FPNPPHIPMGF(NMBFAHLNFFF: false);
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
			}
		}
	}

	public void MDCPOHNCABJ(HOOKCBGHHLC APADPFIPPMM, DDKMEIPCKIA ENFKLCDPDNE, Action<string, GameObject> MDJBEKFMJPK, Dictionary<string, bool> FKGOKFGEPLB, List<int> HLFONGBPJAN, bool IGHIHMCDIFE = false, int EHJDLFBMGFM = 1)
	{
		if (GBKJHIOLFOH)
		{
			LoggerHelper.Error($"战斗已经退出 依然预加载了timeline资源！！skillID:{APADPFIPPMM.IHCHOJFOAAJ}");
			return;
		}
		DMIGEENLGMG.Clear();
		ILFAOFFIFDP.Clear();
		if (APADPFIPPMM.NDGCIJLPDHM == 0)
		{
			Debug.LogError($"请相关策划检查BattleSkill表Id为{APADPFIPPMM.BJHIGAPDGBP}配置的字段 AnimctrlId 值为 0");
		}
		uint nLCJHAFHLMG = ENFKLCDPDNE.NLCJHAFHLMG;
		string key = GIKODDHJCEH(APADPFIPPMM.NDGCIJLPDHM, IGHIHMCDIFE, nLCJHAFHLMG, APADPFIPPMM.CGKADJFCMNF);
		HLFONGBPJAN.Add(APADPFIPPMM.NDGCIJLPDHM);
		if (DMIGEENLGMG.ContainsKey(key))
		{
			DMIGEENLGMG.get_Item(key)++;
		}
		else
		{
			DMIGEENLGMG.Add(key, 1);
		}
		if (APADPFIPPMM.LNLMNCEIODF != null)
		{
			MOBKAPBGLDC.Clear();
			foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item2 in APADPFIPPMM.LNLMNCEIODF)
			{
				HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item2.Key);
				string item = GIKODDHJCEH(dataById.NDGCIJLPDHM, IGHIHMCDIFE, nLCJHAFHLMG, dataById.CGKADJFCMNF);
				MOBKAPBGLDC.Add(item);
				HLFONGBPJAN.Add(dataById.NDGCIJLPDHM);
			}
			for (int i = 0; i < MOBKAPBGLDC.Count; i++)
			{
				if (DMIGEENLGMG.ContainsKey(MOBKAPBGLDC.get_Item(i)))
				{
					DMIGEENLGMG.get_Item(MOBKAPBGLDC.get_Item(i))++;
				}
				else
				{
					DMIGEENLGMG.Add(MOBKAPBGLDC.get_Item(i), 1);
				}
			}
		}
		if (APADPFIPPMM.IJIKJPIEEGG == BNHJPKNHGOC.VolleyFire)
		{
			DDBEFLAGKGI(APADPFIPPMM, nLCJHAFHLMG, EHJDLFBMGFM);
			if (APADPFIPPMM.LNLMNCEIODF != null)
			{
				foreach (KeyValuePair<uint, HOOKCBGHHLC.NEJIHNOMHJB> item3 in APADPFIPPMM.LNLMNCEIODF)
				{
					HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item3.Key);
					if (dataById2 != null && !dataById2.NCJLPKGJHED)
					{
						DDBEFLAGKGI(dataById2, nLCJHAFHLMG, EHJDLFBMGFM);
					}
				}
			}
		}
		foreach (KeyValuePair<string, List<SkillTimelineBehaviour>> item4 in GBNNFGNDGAN)
		{
			foreach (SkillTimelineBehaviour item5 in item4.Value)
			{
				if (!item5.GCKEKIHDCJN)
				{
					if (ILFAOFFIFDP.ContainsKey(item4.Key))
					{
						ILFAOFFIFDP.get_Item(item4.Key)++;
					}
					else
					{
						ILFAOFFIFDP.Add(item4.Key, 1);
					}
				}
			}
		}
		foreach (KeyValuePair<string, int> item6 in ILFAOFFIFDP)
		{
			if (DMIGEENLGMG.ContainsKey(item6.Key))
			{
				DMIGEENLGMG.get_Item(item6.Key) -= item6.Value;
			}
		}
		foreach (KeyValuePair<string, int> item7 in DMIGEENLGMG)
		{
			if (item7.Value <= 0)
			{
				continue;
			}
			for (int j = 0; j < item7.Value; j++)
			{
				if (BHIHBIJABAH == null)
				{
					BHIHBIJABAH = new GameObject("TimelineCacheRoot");
					BHIHBIJABAH.transform.position = Vector3.zero;
					BHIHBIJABAH.transform.rotation = Quaternion.identity;
				}
				if (FKGOKFGEPLB != null && !FKGOKFGEPLB.ContainsKey(item7.Key))
				{
					FKGOKFGEPLB.Add(item7.Key, value: true);
				}
				Singleton<JIHMNDGPNMF>.Instance.OEDGIPJPNLI(item7.Key.ToString(), GDEEHNBBEJC, new object[4] { item7.Key, MDJBEKFMJPK, APADPFIPPMM.MIGCFPLDOCP, ENFKLCDPDNE });
			}
		}
	}

	private void MOHJBMECEFA(PlayableDirector GJLMNAGABCP, Action JJKNCOLEFOO, DDKMEIPCKIA ENFKLCDPDNE, string IMJEPJKHLDA)
	{
		if (GJLMNAGABCP == null)
		{
			LoggerHelper.Error(IMJEPJKHLDA + "缺少PlayableDirector，跳过动态Clip加载并继续流程，" + $"costumeId:{ENFKLCDPDNE.NLCJHAFHLMG}，modelCode:{ENFKLCDPDNE.PPGCGCIKIIF}，gunStcId:{ENFKLCDPDNE.KLJHMGFHEJD}");
			JJKNCOLEFOO?.Invoke();
			return;
		}
		FEBFGMODJPK.ICHNEEJOAPC(GJLMNAGABCP, ENFKLCDPDNE.MFEDIPDEJIO);
		string text = JJIHCAPFEHO.GMIIOPPJHPB(ENFKLCDPDNE.NLCJHAFHLMG, ENFKLCDPDNE.PPGCGCIKIIF);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error(IMJEPJKHLDA + "未获取到动画角色名，跳过动态Clip加载并继续流程，" + $"costumeId:{ENFKLCDPDNE.NLCJHAFHLMG}，modelCode:{ENFKLCDPDNE.PPGCGCIKIIF}，gunStcId:{ENFKLCDPDNE.KLJHMGFHEJD}");
			JJKNCOLEFOO?.Invoke();
		}
		else
		{
			FEBFGMODJPK.PIENFOLEJNE(GJLMNAGABCP, JJKNCOLEFOO, text, ENFKLCDPDNE.BNAHFCALABP, ENFKLCDPDNE.KLJHMGFHEJD, ENFKLCDPDNE.BBEIIMDHGGC);
		}
	}

	public void BLEGNBKGDFL()
	{
		if (BHIHBIJABAH == null)
		{
			BHIHBIJABAH = new GameObject("TimelineCacheRoot");
			BHIHBIJABAH.transform.position = Vector3.zero;
			BHIHBIJABAH.transform.rotation = Quaternion.identity;
		}
	}

	public GameObject FMIIAEFOBBB(HAFCFMEDFKB FJOHFBDLKDH, bool FFCKJDNJJJE, long ENJBOOIEDNL = 0L)
	{
		bool flag = FFCKJDNJJJE && FJOHFBDLKDH.PIPOEJLOHME;
		PHNFFBCCGPH key = ACKGAFIFKFL(FFCKJDNJJJE, FJOHFBDLKDH.NLCJHAFHLMG, FJOHFBDLKDH.MGOJBDPJPNK, flag, flag ? ENJBOOIEDNL : 0);
		if (KIEDBPMHBBL.TryGetValue(key, out var value))
		{
			return value.BPNAMLNEDMJ;
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.OBNCHEPPIOE(FJOHFBDLKDH, FFCKJDNJJJE);
		if (gameObject != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
		}
		if (FJOHFBDLKDH.KNIHJDIOJLA == 0)
		{
			FJOHFBDLKDH.KNIHJDIOJLA = Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(FJOHFBDLKDH.NLCJHAFHLMG, 2u);
		}
		BMMDFPOMILL.EAFKFOIONPD(gameObject, FJOHFBDLKDH.NLCJHAFHLMG, FJOHFBDLKDH.KNIHJDIOJLA);
		return gameObject;
	}

	private string GIKODDHJCEH(int JEOKPCNNIPI, bool IGHIHMCDIFE, uint NLCJHAFHLMG = 0u, bool FDOAPFCCIDH = false, bool PIPOEJLOHME = false)
	{
		return JEOKPCNNIPI + OKEACKHGIBP(JEOKPCNNIPI, IGHIHMCDIFE, NLCJHAFHLMG, FDOAPFCCIDH, PIPOEJLOHME);
	}

	public void KJJNPCBNFNB(DDKMEIPCKIA ENFKLCDPDNE, IReadOnlyList<GGIAAFEAFKI> KPNNJHPPGMJ, Action<GameObject> MBIAOCLCEGO)
	{
		HONBJOIKJBC CS_0024_003C_003E8__locals6 = new HONBJOIKJBC();
		CS_0024_003C_003E8__locals6.onPreloadCallback = MBIAOCLCEGO;
		bool flag = JJIHCAPFEHO.BKEPKKNAGPO(ENFKLCDPDNE.BNAHFCALABP, ENFKLCDPDNE.KLJHMGFHEJD);
		HashSet<long> hashSet = new HashSet<long>();
		if (flag && KPNNJHPPGMJ != null)
		{
			foreach (GGIAAFEAFKI item in KPNNJHPPGMJ)
			{
				if (item != null)
				{
					hashSet.Add(item.GPNEDNDNELJ);
				}
			}
		}
		CS_0024_003C_003E8__locals6.pendingCount = 1 + hashSet.Count;
		CS_0024_003C_003E8__locals6.hasLoadFailed = false;
		CS_0024_003C_003E8__locals6.casterTimeline = null;
		OPJFDFJCGGK(ENFKLCDPDNE, flag, PIPOEJLOHME: false, 0L, (GameObject timelineObj) =>
		{
			CS_0024_003C_003E8__locals6.DEMIFAENIAP(timelineObj, isCaster: true);
		});
		foreach (long item2 in hashSet)
		{
			OPJFDFJCGGK(ENFKLCDPDNE, flag, PIPOEJLOHME: true, item2, (GameObject timelineObj) =>
			{
				CS_0024_003C_003E8__locals6.DEMIFAENIAP(timelineObj, isCaster: false);
			});
		}
	}

	private void OHHELKADNHA(GameObject IGGGAMCABOJ, DDKMEIPCKIA ENFKLCDPDNE, Action JJKNCOLEFOO)
	{
		PlayableDirector component = IGGGAMCABOJ.GetComponent<PlayableDirector>();
		BMMDFPOMILL.EAFKFOIONPD(IGGGAMCABOJ, ENFKLCDPDNE.NLCJHAFHLMG, ENFKLCDPDNE.KNIHJDIOJLA);
		MOHJBMECEFA(component, JJKNCOLEFOO, ENFKLCDPDNE, "大招Timeline");
	}

	[CompilerGenerated]
	private void OJCHMPCDODJ(string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL)
	{
		GameObject gameObject = GHKCAHCNLMK as GameObject;
		if (gameObject != null)
		{
			PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
			BFMJLHNJBFD = new LHJGFCDLCFA(component);
			BFMJLHNJBFD.FPNPPHIPMGF(NMBFAHLNFFF: false);
			gameObject.GGIKAPJFCNL<GFGamepadUltraSkillMaskTimeline>();
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
			}
		}
	}

	public GameObject KGLEPKDHEJE(uint NLCJHAFHLMG, string JBDJOANEGBO)
	{
		PHNFFBCCGPH key = ANAKNDFOIHP(NLCJHAFHLMG);
		if (KIEDBPMHBBL.TryGetValue(key, out var value))
		{
			return value.BPNAMLNEDMJ;
		}
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = NLCJHAFHLMG
		};
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.DCDJCMFEBIA(fJOHFBDLKDH, JBDJOANEGBO);
		if (gameObject != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
		}
		return gameObject;
	}

	public void AGOCBNJKFCJ()
	{
		if (!OKHHHPHKCCN)
		{
			OKHHHPHKCCN = new GameObject("TimelineRebuildCacheRoot");
		}
		foreach (KeyValuePair<string, List<SkillTimelineBehaviour>> item in GBNNFGNDGAN)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (SkillTimelineBehaviour item2 in item.Value)
			{
				if (item2 != null && item2.transform != null)
				{
					item2.transform.SetParent(OKHHHPHKCCN.transform);
				}
			}
		}
	}

	private void JAKGMLMNHBE(string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object LCHDHKPOFMB)
	{
		MCBNALEBFCD CS_0024_003C_003E8__locals14 = new MCBNALEBFCD();
		CS_0024_003C_003E8__locals14.data = (object[])LCHDHKPOFMB;
		PHNFFBCCGPH key = (PHNFFBCCGPH)CS_0024_003C_003E8__locals14.data[0];
		DDKMEIPCKIA eNFKLCDPDNE = (DDKMEIPCKIA)CS_0024_003C_003E8__locals14.data[1];
		CS_0024_003C_003E8__locals14.timelineObj = GHKCAHCNLMK as GameObject;
		Action action = () =>
		{
			if (CS_0024_003C_003E8__locals14.data[2] != null)
			{
				((Action<GameObject>)CS_0024_003C_003E8__locals14.data[2])?.Invoke(CS_0024_003C_003E8__locals14.timelineObj);
			}
		};
		if (CS_0024_003C_003E8__locals14.timelineObj == null)
		{
			Debug.LogError("找不到对应的大招演出Timeline资源！！ path = " + LJOKKHADJFE);
			action();
			return;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
		{
			CS_0024_003C_003E8__locals14.timelineObj.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
		}
		if (KIEDBPMHBBL.TryGetValue(key, out var value) && value != null)
		{
			value.MPAHDBDCAMC(CS_0024_003C_003E8__locals14.timelineObj);
			value.JFPJPPOHCPE();
		}
		else
		{
			Debug.LogError("错误加载大招演出Timeline资源 path = " + LJOKKHADJFE);
		}
		CS_0024_003C_003E8__locals14.timelineObj.SetActive(value: false);
		if (CS_0024_003C_003E8__locals14.timelineObj.transform != null && BHIHBIJABAH != null)
		{
			CS_0024_003C_003E8__locals14.timelineObj.transform.SetParent(BHIHBIJABAH.transform);
		}
		else
		{
			Debug.LogError("缓存timelineObj 有错 path = " + LJOKKHADJFE);
		}
		OHHELKADNHA(CS_0024_003C_003E8__locals14.timelineObj, eNFKLCDPDNE, action);
	}

	public void KOLGOMADMEO()
	{
		NFJPKDAIJOA?.FPNPPHIPMGF(NMBFAHLNFFF: false);
		CFPCMMBCFND?.FPNPPHIPMGF(NMBFAHLNFFF: false);
		BFMJLHNJBFD?.FPNPPHIPMGF(NMBFAHLNFFF: false);
	}

	[CompilerGenerated]
	private void JIDHKEGEBOA(string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL)
	{
		GameObject gameObject = GHKCAHCNLMK as GameObject;
		if (gameObject != null)
		{
			PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
			CFPCMMBCFND = new LHJGFCDLCFA(component);
			CFPCMMBCFND.FPNPPHIPMGF(NMBFAHLNFFF: false);
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
			}
		}
	}

	public void NPLJHENCKBG(GameObject LLJMDMEOLKJ)
	{
		PHNFFBCCGPH key = default;
		foreach (KeyValuePair<PHNFFBCCGPH, CKLCDBDKJHM> item in KIEDBPMHBBL)
		{
			if (item.Value.BPNAMLNEDMJ == LLJMDMEOLKJ)
			{
				key = item.Key;
				break;
			}
		}
		if (!KIEDBPMHBBL.TryGetValue(key, out var value) || value.GCOIBHGFMOC())
		{
			KIEDBPMHBBL.Remove(key);
			PlayableDirector componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<PlayableDirector>(includeInactive: true);
			if (componentInChildren != null)
			{
				FEBFGMODJPK.CBBIOKLAKDP(componentInChildren);
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LLJMDMEOLKJ);
		}
	}

	public void GJHMPMOHEGO()
	{
		Singleton<JIHMNDGPNMF>.Instance.OEDGIPJPNLI("UltraSkillBeforeTimeline", (string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL) =>
		{
			GameObject gameObject = GHKCAHCNLMK as GameObject;
			if (gameObject != null)
			{
				PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
				CFPCMMBCFND = new LHJGFCDLCFA(component);
				CFPCMMBCFND.FPNPPHIPMGF(NMBFAHLNFFF: false);
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
				{
					gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
				}
			}
		});
		Singleton<JIHMNDGPNMF>.Instance.OEDGIPJPNLI("UltraSkillAfterTimeline", (string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL) =>
		{
			GameObject gameObject = GHKCAHCNLMK as GameObject;
			if (gameObject != null)
			{
				PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
				NFJPKDAIJOA = new LHJGFCDLCFA(component);
				NFJPKDAIJOA.FPNPPHIPMGF(NMBFAHLNFFF: false);
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
				{
					gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
				}
			}
		});
		Singleton<JIHMNDGPNMF>.Instance.OEDGIPJPNLI("UltraSkillMaskTimeline", (string LJOKKHADJFE, UnityEngine.Object GHKCAHCNLMK, object DMLAAAJAFLL) =>
		{
			GameObject gameObject = GHKCAHCNLMK as GameObject;
			if (gameObject != null)
			{
				PlayableDirector component = gameObject.GetComponent<PlayableDirector>();
				BFMJLHNJBFD = new LHJGFCDLCFA(component);
				BFMJLHNJBFD.FPNPPHIPMGF(NMBFAHLNFFF: false);
				gameObject.GGIKAPJFCNL<GFGamepadUltraSkillMaskTimeline>();
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
				{
					gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
				}
			}
		});
	}

	public void DKFOMOFLIGH(DDKMEIPCKIA ENFKLCDPDNE, string ANACBECHHMI, Action<GameObject> MBIAOCLCEGO)
	{
		PHNFFBCCGPH pHNFFBCCGPH = ANAKNDFOIHP(ENFKLCDPDNE.NLCJHAFHLMG);
		if (KIEDBPMHBBL.TryGetValue(pHNFFBCCGPH, out var value))
		{
			value.JFPJPPOHCPE();
			if (value.BPNAMLNEDMJ != null)
			{
				MBIAOCLCEGO?.Invoke(value.BPNAMLNEDMJ);
			}
			else
			{
				value.AAJAKPIHOGM(MBIAOCLCEGO);
			}
			return;
		}
		KIEDBPMHBBL.set_Item(pHNFFBCCGPH, new CKLCDBDKJHM());
		KIEDBPMHBBL.get_Item(pHNFFBCCGPH).AAJAKPIHOGM(MBIAOCLCEGO);
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = ENFKLCDPDNE.NLCJHAFHLMG,
			KNIHJDIOJLA = ENFKLCDPDNE.KNIHJDIOJLA
		};
		Singleton<JIHMNDGPNMF>.Instance.LNMLBNMGHGM(fJOHFBDLKDH, ANACBECHHMI, JAKGMLMNHBE, new object[3]
		{
			pHNFFBCCGPH,
			ENFKLCDPDNE,
			new Action<GameObject>(KIEDBPMHBBL.get_Item(pHNFFBCCGPH).ICMHKGOBPFI)
		});
	}

	public SkillTimelineBehaviour LEODLCHKCAH(uint NLCJHAFHLMG, int IHCHOJFOAAJ, bool IGHIHMCDIFE = false, bool FDOAPFCCIDH = false, bool PIPOEJLOHME = false)
	{
		string text = GIKODDHJCEH(IHCHOJFOAAJ, IGHIHMCDIFE, NLCJHAFHLMG, FDOAPFCCIDH, PIPOEJLOHME);
		if (GBNNFGNDGAN.ContainsKey(text))
		{
			List<SkillTimelineBehaviour> list = GBNNFGNDGAN.get_Item(text);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list.get_Item(num) == null)
				{
					list.Remove(list.get_Item(num));
				}
				else if (list.get_Item(num).EPMGGJIIBHF?.playableAsset == null)
				{
					LoggerHelper.Error("[诊断] 缓存Timeline " + text + " 的PlayableAsset已被卸载，销毁重建 obj=" + list.get_Item(num).gameObject.name + ") ");
					list.Remove(list.get_Item(num));
				}
			}
			foreach (SkillTimelineBehaviour item in list)
			{
				if (!item.GCKEKIHDCJN && !item.IIIIEDEGGIB && !item.IsUsed)
				{
					item.IsUsed = true;
					PlayableAsset playableAsset = item.EPMGGJIIBHF?.playableAsset;
					LoggerHelper.Info("[诊断] 从缓存取出Timeline " + text + " obj=" + item.gameObject.name + ") Director.playableAsset=" + ((playableAsset != null) ? playableAsset.name : "null") + " ");
					return item;
				}
			}
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.LLFCEAMCMLE(text);
		if (gameObject == null)
		{
			LoggerHelper.Error("[SkillTimeline] failed to load timeline: " + text);
			return null;
		}
		SkillTimelineBehaviour component = gameObject.GetComponent<SkillTimelineBehaviour>();
		if (component == null || component.EPMGGJIIBHF == null || component.EPMGGJIIBHF.playableAsset == null)
		{
			string text2;
			if (component == null)
			{
				text2 = "SkillTimelineBehaviour";
			}
			else
			{
				text2 = ((component.EPMGGJIIBHF == null) ? "PlayableDirector" : "PlayableAsset");
			}
			LoggerHelper.Error("[SkillTimeline] invalid timeline prefab: " + text + "; missing " + text2);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return null;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
		{
			gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
		}
		component.FCHGPGONDMM(KGLHBNLBMMA: false);
		component.IsUsed = true;
		if (GBNNFGNDGAN.ContainsKey(text))
		{
			GBNNFGNDGAN.get_Item(text).Add(component);
		}
		else
		{
			GBNNFGNDGAN.Add(text, new List<SkillTimelineBehaviour> { component });
		}
		PlayableAsset playableAsset2 = component.EPMGGJIIBHF?.playableAsset;
		LoggerHelper.Info("[诊断] 新加载Timeline " + text + " obj=" + component.gameObject.name + ") Director.playableAsset=" + ((playableAsset2 != null) ? playableAsset2.name : "null") + " ");
		return component;
	}

	public void FPAIJIGDPAO(SkillTimelineBehaviour DCJDEOBBGBC)
	{
		if (!IFONOONFFFM.DHJHGPKPPKI() && !DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode))
		{
			return;
		}
		foreach (KeyValuePair<string, List<SkillTimelineBehaviour>> item in GBNNFGNDGAN)
		{
			if (item.Value.Contains(DCJDEOBBGBC))
			{
				item.Value.Remove(DCJDEOBBGBC);
				break;
			}
		}
		if (DCJDEOBBGBC != null && DCJDEOBBGBC.gameObject != null)
		{
			FEBFGMODJPK.CBBIOKLAKDP(DCJDEOBBGBC.EPMGGJIIBHF, PLIFPIJGMFO: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DCJDEOBBGBC.gameObject);
		}
	}

	private string OKEACKHGIBP(int JEOKPCNNIPI, bool IGHIHMCDIFE, uint NLCJHAFHLMG, bool FDOAPFCCIDH, bool PIPOEJLOHME = false)
	{
		string text = string.Empty;
		if (PIPOEJLOHME)
		{
			text = "_Volley";
		}
		else if (IGHIHMCDIFE)
		{
			text = "_Roll";
		}
		if (NLCJHAFHLMG != 0 && JEOKPCNNIPI != 10000 && !FDOAPFCCIDH)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG);
			if (dataById != null && !string.IsNullOrEmpty(dataById.HFGJJDPCBBC))
			{
				return dataById.HFGJJDPCBBC + text;
			}
		}
		if (JEOKPCNNIPI == 10000)
		{
			return string.Empty;
		}
		return text;
	}

	public void GCOIBHGFMOC()
	{
		LoggerHelper.Info($"[诊断] SkillTimelineAssetsManager.Release frame={Time.frameCount}");
		foreach (KeyValuePair<string, List<SkillTimelineBehaviour>> item in GBNNFGNDGAN)
		{
			if (item.Value == null)
			{
				continue;
			}
			foreach (SkillTimelineBehaviour item2 in item.Value)
			{
				if (!(item2 == null))
				{
					FEBFGMODJPK.CBBIOKLAKDP(item2.EPMGGJIIBHF, PLIFPIJGMFO: false);
					item2.GCOIBHGFMOC();
					if ((bool)item2.gameObject)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.gameObject);
					}
					else
					{
						NKPCJIMOOLG.HCACLDKOOCC("SkillTimelineBehaviour.GameObject 已经不存在，但任然销毁他");
					}
				}
			}
		}
		GBNNFGNDGAN.Clear();
		foreach (KeyValuePair<PHNFFBCCGPH, CKLCDBDKJHM> item3 in KIEDBPMHBBL)
		{
			item3.Value.MHEEICBDOEE();
			if (!(item3.Value.BPNAMLNEDMJ == null))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3.Value.BPNAMLNEDMJ);
			}
		}
		KIEDBPMHBBL.Clear();
		NFJPKDAIJOA?.GCOIBHGFMOC();
		CFPCMMBCFND?.GCOIBHGFMOC();
		BFMJLHNJBFD?.GCOIBHGFMOC();
		GBKJHIOLFOH = true;
	}

	private PHNFFBCCGPH ACKGAFIFKFL(bool FFCKJDNJJJE, uint OLHGAOFJEKA, bool NDEIALFOPJI, bool PIPOEJLOHME = false, long ENJBOOIEDNL = 0L)
	{
		return new PHNFFBCCGPH(FFCKJDNJJJE, OLHGAOFJEKA, NDEIALFOPJI, COKOAADKOLF: false, PIPOEJLOHME, ENJBOOIEDNL);
	}

	private void DDBEFLAGKGI(HOOKCBGHHLC LKALAAJENMF, uint NLCJHAFHLMG, int KFALLMFGKIG)
	{
		string key = GIKODDHJCEH(LKALAAJENMF.NDGCIJLPDHM, IGHIHMCDIFE: false, NLCJHAFHLMG, LKALAAJENMF.CGKADJFCMNF, PIPOEJLOHME: true);
		int num = Math.Max(0, KFALLMFGKIG);
		if (DMIGEENLGMG.ContainsKey(key))
		{
			DMIGEENLGMG.get_Item(key) += num;
		}
		else
		{
			DMIGEENLGMG.Add(key, num);
		}
	}

	private void OPJFDFJCGGK(DDKMEIPCKIA ENFKLCDPDNE, bool IGFDKGHPMNP, bool PIPOEJLOHME, long ENJBOOIEDNL, Action<GameObject> MBIAOCLCEGO)
	{
		PHNFFBCCGPH pHNFFBCCGPH = ACKGAFIFKFL(IGFDKGHPMNP, ENFKLCDPDNE.NLCJHAFHLMG, ENFKLCDPDNE.MGOJBDPJPNK, PIPOEJLOHME, ENJBOOIEDNL);
		if (KIEDBPMHBBL.TryGetValue(pHNFFBCCGPH, out var value))
		{
			value.JFPJPPOHCPE();
			if (value.BPNAMLNEDMJ != null)
			{
				MBIAOCLCEGO?.Invoke(value.BPNAMLNEDMJ);
			}
			else
			{
				value.AAJAKPIHOGM(MBIAOCLCEGO);
			}
			return;
		}
		KIEDBPMHBBL.set_Item(pHNFFBCCGPH, new CKLCDBDKJHM());
		KIEDBPMHBBL.get_Item(pHNFFBCCGPH).AAJAKPIHOGM(MBIAOCLCEGO);
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = ENFKLCDPDNE.NLCJHAFHLMG,
			MGOJBDPJPNK = ENFKLCDPDNE.MGOJBDPJPNK,
			KNIHJDIOJLA = ENFKLCDPDNE.KNIHJDIOJLA,
			PIPOEJLOHME = PIPOEJLOHME
		};
		Singleton<JIHMNDGPNMF>.Instance.EIBLKELKLLG(fJOHFBDLKDH, IGFDKGHPMNP, JAKGMLMNHBE, new object[3]
		{
			pHNFFBCCGPH,
			ENFKLCDPDNE,
			new Action<GameObject>(KIEDBPMHBBL.get_Item(pHNFFBCCGPH).ICMHKGOBPFI)
		});
	}
}

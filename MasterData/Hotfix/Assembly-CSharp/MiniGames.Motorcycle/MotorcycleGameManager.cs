using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleGameManager : MonoSingleton<MotorcycleGameManager>
{
	[CompilerGenerated]
	private sealed class FMCEBFJKCPH
	{
		public uint leftTime;

		public FMCEBFJKCPH()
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

		internal bool CPLGNMNJPIC(KBPHMKPFLDE data)
		{
			return leftTime >= data.NMMKKJCOGGB;
		}
	}

	[CompilerGenerated]
	private sealed class AKICCNMGLIC
	{
		public float curPlayerPosZ;

		public AKICCNMGLIC()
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

		internal bool DOIKMNDCKOG(KBPHMKPFLDE data)
		{
			return curPlayerPosZ >= (float)data.JKGKBGCPPDN;
		}
	}

	public Transform roadRoot;

	[HideInInspector]
	public Player player;

	public static uint entranceId;

	public static uint levelId;

	public static uint gunId;

	public uint trackGroupId;

	public IFHGDIKDEGJ baseData;

	public PLJKGHBCCNC missionData;

	public ANNJDADDKMH gunData;

	public static uint moduleId = 24001u;

	public KBCMGMGMCFG enemySpawner;

	public BFDJKEOOMLC gameState;

	public IIFPPDIEINH gameModel = IIFPPDIEINH.Normal;

	public float curGameTime;

	public float curUnscaleGameTime;

	public float extraTime;

	public float timeScale = 1f;

	public uint collectedTokenNum;

	public uint collectedTokenScore;

	public uint killEnemyNum;

	public uint killEnemyScore;

	public float resetOffset = 50000f;

	public int resetNum;

	public Dictionary<uint, uint> killEnemyNumDic = new Dictionary<uint, uint>();

	public Dictionary<uint, uint> collectItemDic = new Dictionary<uint, uint>();

	public AEECHBBONGO trackGeneration;

	private Dictionary<string, uint> AOAGDIOBAFO = new Dictionary<string, uint>();

	private Dictionary<uint, Stack<Enemy>> OJCLHDBEDAO = new Dictionary<uint, Stack<Enemy>>();

	private GameObject MOMCILBHENK;

	public List<KBPHMKPFLDE> scoreDatas;

	private GUIStyle PKKELKGGPJA;

	public bool isShowInfoPanel;

	public bool isFirePowerFull;

	public bool isPlayerMaxAtk;

	private FMEEDCGJOEF OENHPMBDGMN;

	public FMEEDCGJOEF KPKAJIIDBMD
	{
		get
		{
			if (OENHPMBDGMN == null)
			{
				OENHPMBDGMN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FMEEDCGJOEF>(LODPNJFOIBN.UIMotorcycleGameMainPanel);
			}
			return OENHPMBDGMN;
		}
	}

	public void JNGEEGEOFCI()
	{
		if (gameState == BFDJKEOOMLC.Pause)
		{
			gameState = BFDJKEOOMLC.Playing;
			KPKAJIIDBMD.DMEDNFJOOPF(JMIBAFKJDJF: true);
			ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play(withChildren: true);
			}
		}
	}

	public void FOEBANLEGGM()
	{
		if (gameState != BFDJKEOOMLC.Finish)
		{
			LoggerHelper.Info("游戏结束");
			gameState = BFDJKEOOMLC.Finish;
			MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.OFIGMOEGCJC();
			OENHPMBDGMN.DMEDNFJOOPF(JMIBAFKJDJF: false);
			CGBMGEDJEOK.HOJGFFBKCPA(1020623);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleSettlementDialog);
			Singleton<MessageSystemEx>.Instance.SendMessage(DCEIPOEGDNK.OnGameFinish, null, this);
		}
	}

	public void FDKIFBOMNDA()
	{
		KPKAJIIDBMD.FDKIFBOMNDA();
		MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.FDKIFBOMNDA();
		gameState = BFDJKEOOMLC.Playing;
	}

	public int FLJKMNDIFFJ(uint KAIDCFNIKCG)
	{
		int result = -1;
		OMNMNIKIIMC dataById = LKPKEOCIFAI.CKOPOBJMFNH.GetDataById(missionData.GMBGEJMOFAI);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num = dataById.BJHIGAPDGBP[dataById.BJHIGAPDGBP.Count - 1 - i];
			if (LKPKEOCIFAI.GILPDNJAIMM.GetDataById(num).HHJBAGHDJII <= KAIDCFNIKCG)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public Enemy LGCGNBNGMAL(uint MHNEDBJJAJC, Vector3 HIBJHKBGELE)
	{
		if (OJCLHDBEDAO.TryGetValue(MHNEDBJJAJC, out var value) && value.Count > 0)
		{
			Enemy enemy = value.Pop();
			enemy.KJKHOEOBEPE(JLDANEKNAAH: true);
			return enemy;
		}
		DFPNJIOCKCC dataById = LKPKEOCIFAI.NICLKEJEHMD.GetDataById(MHNEDBJJAJC);
		if (dataById == null)
		{
			Debug.LogError("不存在 " + MHNEDBJJAJC + " 的敌人数据！");
			return null;
		}
		string text = dataById.ENEDIDFBPLL;
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text);
		if (gameObject == null)
		{
			Debug.LogError("不存在 " + text + " 的模型！");
			return null;
		}
		string text2 = dataById.FPGEFLMBLHH;
		if (!text2.EndsWith(".prefab"))
		{
			text2 += ".prefab";
		}
		GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(text2);
		if (gameObject2 == null)
		{
			Debug.LogError("不存在 " + text2 + " 的模型！");
			return null;
		}
		gameObject.transform.MDCAEBBOIKK();
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.EKCHDEJJGGA);
		LODCustomGroup component = gameObject.GetComponent<LODCustomGroup>();
		if (component != null)
		{
			component.FMIGCLBEFLP(2, BOGLNCMNGGG: false);
			component.FOILKELLMPC(2);
		}
		gameObject2.transform.SetParent(gameObject.transform);
		gameObject2.transform.MDCAEBBOIKK();
		Enemy enemy2 = gameObject.AddComponent<Enemy>();
		enemy2.CHLKFPPHCLO(gameObject2);
		return enemy2;
	}

	public void HGPMFMNKGBG(uint LHEJKNAMILE, uint OOKAEHBPLPN)
	{
		if (gameState != BFDJKEOOMLC.Finish)
		{
			collectedTokenNum += OOKAEHBPLPN;
			collectedTokenScore += OOKAEHBPLPN * (baseData?.MCPDFAIGCJO ?? 10);
			if (collectItemDic.ContainsKey(LHEJKNAMILE))
			{
				collectItemDic.get_Item(LHEJKNAMILE)++;
			}
			else
			{
				collectItemDic.Add(LHEJKNAMILE, 1u);
			}
		}
	}

	public uint ENFOHBCDFIB(string AOPOLNGHEMK)
	{
		AOAGDIOBAFO.TryGetValue(AOPOLNGHEMK, out var value);
		return value;
	}

	private void EDKKFGOPADF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint[] array = (uint[])DKMPBDOFJNA.NGKDJOAJPGD;
		_ = array[0];
		uint num = array[1];
		if (num != 0 && num == 24001)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
	}

	public KBPHMKPFLDE GEMICOJLODN()
	{
		if (scoreDatas == null)
		{
			return null;
		}
		if (gameModel == IIFPPDIEINH.Normal)
		{
			FMCEBFJKCPH CS_0024_003C_003E8__locals4 = new FMCEBFJKCPH();
			CS_0024_003C_003E8__locals4.leftTime = (uint)DPNHHMCGAOC();
			int index = scoreDatas.FindLastIndex((KBPHMKPFLDE data) => CS_0024_003C_003E8__locals4.leftTime >= data.NMMKKJCOGGB);
			return scoreDatas.get_Item(index);
		}
		AKICCNMGLIC CS_0024_003C_003E8__locals5 = new AKICCNMGLIC();
		CS_0024_003C_003E8__locals5.curPlayerPosZ = GPDEHJNMBHH();
		int index2 = scoreDatas.FindLastIndex((KBPHMKPFLDE data) => CS_0024_003C_003E8__locals5.curPlayerPosZ >= (float)data.JKGKBGCPPDN);
		return scoreDatas.get_Item(index2);
	}

	private void CCJFIIEBFDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<FBMILMFLJFI>.Instance.FGNEMFCCPED(entranceId, levelId, gunId);
	}

	private Player DJCLNKKIABM()
	{
		GameObject gameObject = Singleton<LAKHDDIDGLI>.Instance.IDKPBBHIFJM(gunId);
		GameObject gameObject2 = Singleton<LAKHDDIDGLI>.Instance.MGHBIHNFAHG(gunId, IJEPFFNGJLP: true);
		if (gameObject != null && gameObject2 == null)
		{
			return null;
		}
		player = gameObject.AddComponent<Player>();
		player.CHLKFPPHCLO(gameObject2);
		GameObject gameObject3 = Singleton<LAKHDDIDGLI>.Instance.JKDHAPKJJKP(gunId);
		if (gameObject3 != null)
		{
			player.OLIFPPDKIFD(gameObject3);
		}
		player.LPGHBBNLIFA();
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_Motorcycle/Scene/MNgame_motorcycle01/Scene_Motor_01/Common/Perfab/s_Moto_ReflectionPlane.prefab";
			MOMCILBHENK = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (MOMCILBHENK != null)
			{
				MOMCILBHENK.transform.SetParent(player.transform);
				MOMCILBHENK.transform.localPosition = new Vector3(0f, 0.02f, 0f);
				MOMCILBHENK.transform.localScale = Vector3.one;
			}
		}
		return player;
	}

	public void EKJGLLEMJIA()
	{
	}

	public void Update()
	{
		if (trackGeneration == null || trackGeneration.ILJLENLMHEA || gameState == BFDJKEOOMLC.Pause)
		{
			return;
		}
		curGameTime += Time.deltaTime * timeScale;
		curUnscaleGameTime += Time.deltaTime;
		trackGeneration?.Update();
		MKLIOMMDGHM();
		if (gameState == BFDJKEOOMLC.Playing)
		{
			enemySpawner.Update();
			if (DPNHHMCGAOC() <= 0f)
			{
				FOEBANLEGGM();
			}
		}
	}

	public void PLJHBJOPOOD(float LMPKNNDBFFF)
	{
		extraTime += LMPKNNDBFFF;
		OENHPMBDGMN.NJEHKMLKKHG(LMPKNNDBFFF);
	}

	public Bullet LJNFNOJDBAO(LPDBNHAGLGO FGOBOFOCAMJ, MotorcycleObstacle OHIJEKBNFEO)
	{
		if (FGOBOFOCAMJ == null)
		{
			return null;
		}
		string aIAFJJENNMK = FGOBOFOCAMJ.FNOLDBDNOAB.aircraftConfig.KAFHEPNCPKM;
		Bullet bullet = Singleton<DPONOAHHMCK>.Instance.LGFCGMDCJPN(aIAFJJENNMK);
		bullet.LPGHBBNLIFA(FGOBOFOCAMJ, OHIJEKBNFEO);
		return bullet;
	}

	private void LGOMEBINKCO()
	{
		foreach (KeyValuePair<uint, Stack<Enemy>> item in OJCLHDBEDAO)
		{
			foreach (Enemy item2 in item.Value)
			{
				item2.GENJAPLEAPK();
			}
		}
		OJCLHDBEDAO.Clear();
	}

	public void IGBGOMIIAGD(Enemy LMCLLHKLKJH)
	{
		LMCLLHKLKJH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!OJCLHDBEDAO.ContainsKey(LMCLLHKLKJH.enemyId))
		{
			OJCLHDBEDAO.Add(LMCLLHKLKJH.enemyId, new Stack<Enemy>());
		}
		OJCLHDBEDAO.get_Item(LMCLLHKLKJH.enemyId).Push(LMCLLHKLKJH);
	}

	public void JGEEAABONON(uint MHNEDBJJAJC)
	{
		if (gameState != BFDJKEOOMLC.Finish)
		{
			killEnemyNum++;
			if (killEnemyNumDic.ContainsKey(MHNEDBJJAJC))
			{
				killEnemyNumDic.get_Item(MHNEDBJJAJC)++;
			}
			else
			{
				killEnemyNumDic.Add(MHNEDBJJAJC, 1u);
			}
		}
	}

	private void OnGUI()
	{
		if (isShowInfoPanel)
		{
			if (PKKELKGGPJA == null)
			{
				PKKELKGGPJA = new GUIStyle();
				PKKELKGGPJA.fontSize = 30;
				PKKELKGGPJA.normal.textColor = Color.green;
				PKKELKGGPJA.alignment = TextAnchor.UpperRight;
			}
			float num = Screen.width - 10;
			float num2 = 10f;
			GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "当前所在赛道信息：", PKKELKGGPJA);
			MotorcycleRoad motorcycleRoad = trackGeneration.BHBIOIKDEHA();
			if (motorcycleRoad != null && motorcycleRoad.trackData != null)
			{
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "TrackId：" + motorcycleRoad.trackData.IHCHOJFOAAJ, PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "PointGroup：" + motorcycleRoad.trackData.LIHMGAABBDM, PKKELKGGPJA);
			}
		}
	}

	public Bullet LJNFNOJDBAO(LPDBNHAGLGO FGOBOFOCAMJ, Character JPPNLLAHIOL)
	{
		if (FGOBOFOCAMJ == null)
		{
			return null;
		}
		string aIAFJJENNMK = FGOBOFOCAMJ.FNOLDBDNOAB.aircraftConfig.KAFHEPNCPKM;
		Bullet bullet = Singleton<DPONOAHHMCK>.Instance.LGFCGMDCJPN(aIAFJJENNMK);
		bullet.LPGHBBNLIFA(FGOBOFOCAMJ, JPPNLLAHIOL);
		return bullet;
	}

	private void MKLIOMMDGHM()
	{
	}

	public float DPNHHMCGAOC()
	{
		return (float)missionData.BCFIOEGALMB + extraTime - curGameTime;
	}

	public void BLLAEPDHAAF(uint INBEPFFJIJG)
	{
		if (gameState != BFDJKEOOMLC.Finish)
		{
			killEnemyScore += INBEPFFJIJG;
		}
	}

	public void PAHFECDCDHK(Enemy LMCLLHKLKJH)
	{
		if (player != null && LMCLLHKLKJH.enemyData.FMGNELHOLNN != 0)
		{
			player.MPKKGIDBGLK(LMCLLHKLKJH.enemyData.FMGNELHOLNN);
		}
		IGBGOMIIAGD(LMCLLHKLKJH);
		enemySpawner.PAHFECDCDHK(LMCLLHKLKJH);
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(DCEIPOEGDNK.OnReceiveMotorcycleStart, CCJFIIEBFDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		enemySpawner.MHEEICBDOEE();
		trackGeneration.MHEEICBDOEE();
		ALCDPIDMDFE();
		LGOMEBINKCO();
		Singleton<DPONOAHHMCK>.Instance.MHMNPHINGLN();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MOMCILBHENK);
	}

	private void ALCDPIDMDFE()
	{
		player.GENJAPLEAPK();
		player = null;
	}

	[CompilerGenerated]
	private bool GHLGFNDFDFD(KBPHMKPFLDE LMOJOLOLOCJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public string JMFGPJIIGAC(float EEIKNMOMHDJ)
	{
		return (EEIKNMOMHDJ * (float)LKPKEOCIFAI.EHHLMFOMGHO.CMJEHFIJOPO).ToString("F1");
	}

	public float GPDEHJNMBHH()
	{
		if (player == null)
		{
			return 0f;
		}
		float b = player.transform.position.z - AEECHBBONGO.FJNPJKFPAAG + resetOffset * (float)resetNum;
		return Mathf.Max(0f, b);
	}

	public float BCCCINBLGGG()
	{
		if (player == null)
		{
			return 0f;
		}
		if (trackGeneration.NEEADPPGEAF > 0f)
		{
			return GPDEHJNMBHH() / trackGeneration.NEEADPPGEAF;
		}
		return 0f;
	}

	public void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(DCEIPOEGDNK.OnReceiveMotorcycleStart, CCJFIIEBFDP);
		Singleton<MessageSystemEx>.Instance.AddListener(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		if (roadRoot == null)
		{
			roadRoot = new GameObject("Road").transform;
		}
		foreach (uint item in LKPKEOCIFAI.CIOPNFLMDFL.GetDataById(1L).BJHIGAPDGBP)
		{
			IPBLKOIOJKI dataById = LKPKEOCIFAI.BNCDHKMFDHN.GetDataById(item);
			if (!AOAGDIOBAFO.ContainsKey(dataById.OFPNKNNLKLM))
			{
				AOAGDIOBAFO.Add(dataById.OFPNKNNLKLM, item);
			}
		}
		if (entranceId != 0)
		{
			KCGABDGICPG dataById2 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(entranceId);
			MFNFLIEADHP dataById3 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById2.FNFIJGALEAC);
			uint num = 0u;
			foreach (KeyValuePair<uint, uint> item2 in dataById3.IHKPHLFBMKJ)
			{
				if (item2.Key == moduleId)
				{
					num = item2.Value;
					break;
				}
			}
			if (num != 0)
			{
				baseData = LKPKEOCIFAI.KBLFLAJMEKK.GetDataById(num);
			}
		}
		missionData = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(levelId);
		trackGroupId = missionData.IJPIMDLKPEH;
		gameModel = (IIFPPDIEINH)missionData.PAPJDGEPNMB;
		if (baseData != null)
		{
			if (gameModel == IIFPPDIEINH.Normal)
			{
				scoreDatas = (from data in LKPKEOCIFAI.HGFCDKPABBO.GetList().Where((KBPHMKPFLDE LMOJOLOLOCJ) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xBB*/;
					})
					orderby data.NMMKKJCOGGB
					select data).ToList();
			}
			else
			{
				scoreDatas = (from data in LKPKEOCIFAI.HGFCDKPABBO.GetList().Where((KBPHMKPFLDE LMOJOLOLOCJ) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xBB*/;
					})
					orderby data.JKGKBGCPPDN
					select data).ToList();
			}
		}
		Singleton<DPONOAHHMCK>.Instance.FAGHHFMMNLH();
		Singleton<LGFPJBAJONI>.Instance.FAGHHFMMNLH();
		enemySpawner = new KBCMGMGMCFG();
		enemySpawner.LPGHBBNLIFA();
		gunData = LKPKEOCIFAI.KIFGLCLNHPN.GetDataById(gunId);
		DJCLNKKIABM();
		MonoSingleton<MotorcycleCameraController>.IMEHFOJFKKB.FAGHHFMMNLH(player);
		trackGeneration = new AEECHBBONGO();
		trackGeneration.LPGHBBNLIFA(trackGroupId);
		gameState = BFDJKEOOMLC.Playing;
	}

	public void GPNEALMCAMH()
	{
		uint mKLGCENPBKL = (uint)curGameTime;
		uint pDEGNBPGNMB = (uint)DPNHHMCGAOC();
		uint cFPDINLKEEA = MICECJKMNDO();
		uint pLDNADKNAIA = ((gameState == BFDJKEOOMLC.Finish) ? 1u : 2u);
		uint jKGKBGCPPDN = (uint)GPDEHJNMBHH();
		Singleton<GAIMAAJAEGN>.Instance.HBDIFHCAPMC(entranceId, levelId, mKLGCENPBKL, pDEGNBPGNMB, cFPDINLKEEA, pLDNADKNAIA, jKGKBGCPPDN, killEnemyNumDic, collectItemDic);
	}

	public static void FKMANEOGAOF(uint DNFIFPEJNHB, uint HNGJKJBCFFE, uint AJOLKBDEEKI)
	{
		entranceId = DNFIFPEJNHB;
		levelId = HNGJKJBCFFE;
		gunId = AJOLKBDEEKI;
		PLJKGHBCCNC dataById = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(levelId);
		string eHPLDGOLFJJ = ((GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.Mobile) ? (dataById.NKLOIHCAJOG + "_GFPC.unity") : (dataById.NKLOIHCAJOG + "_GFMB.unity"));
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<NKFEKKLMNEE>(OPAIOHOAACK.MiniGameMotorcycle, eHPLDGOLFJJ);
	}

	[CompilerGenerated]
	private bool LFIDNBDNAPI(KBPHMKPFLDE LMOJOLOLOCJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBB*/;
	}

	public static void HBGHGKJEBNF(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<GAIMAAJAEGN>.Instance.JHGJNLEJNJJ(LOJAADGAMAF.KDABBICNPDJ, levelId, gunId, JJKNCOLEFOO);
	}

	public uint MICECJKMNDO()
	{
		return GEMICOJLODN().CFPDINLKEEA + killEnemyScore + collectedTokenScore;
	}

	public void HEAHGBMBIPL()
	{
		if (gameState == BFDJKEOOMLC.Playing)
		{
			gameState = BFDJKEOOMLC.Pause;
			KPKAJIIDBMD.DMEDNFJOOPF(JMIBAFKJDJF: false);
			ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Pause(withChildren: true);
			}
		}
	}
}

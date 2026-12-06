using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class TpsShootGameManager : MonoSingleton<TpsShootGameManager>
{
	public class CEHFADKBCBK
	{
		public float LDDKADDHLNC;

		public uint IHCHOJFOAAJ;

		public Enemy AGFOOEIJDHF;

		public CEHFADKBCBK()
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
	private sealed class JBDJODBMLPG
	{
		public float curDefenseHpProgress;

		public JBDJODBMLPG()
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

		internal bool HLHIEENAPPE(LCEEHEILKCH data)
		{
			return curDefenseHpProgress >= (float)data.GCPJKAMBJDJ;
		}
	}

	public NPCAIJMKFKF enemySpawner;

	public KBGBKNKMMLE buffManager;

	public Player player;

	private float BILAIJGNGMJ;

	private FIIHKPPPKLA HODCKBLKPNL;

	private bool FFKFONAMEED;

	private Dictionary<uint, Stack<Enemy>> OJCLHDBEDAO = new Dictionary<uint, Stack<Enemy>>();

	public static uint moduleId = 21001u;

	public DJAKJIGMLPP gameModel;

	public OOEMDLNBMFK battleType;

	public PDHODOACMJP gameState;

	public static uint entranceId;

	public static uint levelId = 101001u;

	public static uint charId = 1u;

	public static uint gunId = 1u;

	public float curGameTime;

	public float curUnscaleGameTime;

	public int waveIndex;

	public int waveCount;

	public List<uint> waveList = new List<uint>();

	public ECBFEHIABAI curMissionData;

	public AIDKCKHFICG curWaveData;

	public BEMGCGEFLBP charData;

	public HIEJIPNLGIL gunData;

	public float enemyTimeScale = 1f;

	public int curFirePower;

	public int maxFirePower;

	public int exAddFirePower;

	public int curDefenseHp;

	public int maxDefenseHp;

	public uint totalDamagePlayerToEnemy;

	public BDLEHLFJDAA missionSkillData;

	public static uint missionSkillId;

	public float missionSkillLastCastTime;

	public uint missionSkillChargeNum;

	public float missionSkillNextChargeTime;

	public PIDNCFFGPAH charSkillData;

	public bool isFirePowerFull;

	public bool isShowInfoPanel;

	private GUIStyle PKKELKGGPJA;

	public List<LCEEHEILKCH> tpsshootEvaluationDatas;

	private List<KPCANHPENPG> OJKKIOLBDHJ;

	private List<Shelter> HDCPKKCCPDA = new List<Shelter>();

	public List<NutWall> nutWalls = new List<NutWall>();

	public Defense defense;

	private JADFKFJJPEG OENHPMBDGMN;

	private GameObject DBGICPJPLNF;

	private GameObject PJICHKGLJOP;

	private GameObject DOCBGOJEOHD;

	[CompilerGenerated]
	private uint JDBOFMHHKDK__BackingField;

	private global::IEPNIGCHIGN<Bullet> GIGPNKPDLCF;

	private global::IEPNIGCHIGN<HitFx> MBNJGPCPFEO;

	private global::IEPNIGCHIGN<EffectFx> JFEHJPAMIKH;

	private FJLLGMIJKHI FKFEOLEBIGO;

	private global::IEPNIGCHIGN<Missile> HNFPGDFHGKD;

	private Transform KLNIIANBKIE;

	private GameObject CDDEOIGMAHE;

	private GameObject DCHAKOLLBJP;

	private GameObject AMAHFPHOLJB;

	public List<CEHFADKBCBK> results = new List<CEHFADKBCBK>();

	public static PNDMODLPAKP FJBIJPPMPLK => (PNDMODLPAKP)Singleton<JEJFJPOIEMN>.Instance.NNAEFHOJEJJ;

	public static GPPCCCCPLMJ JHBLBOOLAJD => (GPPCCCCPLMJ)Singleton<JEJFJPOIEMN>.Instance.JGHOKAJKIJA;

	public static MEJCKPFBHIL BAPGFLCAHDL => (MEJCKPFBHIL)Singleton<JEJFJPOIEMN>.Instance.AFPHFKPJJGH;

	public static bool KNELMBIGANO
	{
		get
		{
			if (Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM == 0 && !GFInput.GetMouseButton(0))
			{
				return !GFInput.GetMouseButton(1);
			}
			return false;
		}
	}

	public JADFKFJJPEG KPKAJIIDBMD
	{
		get
		{
			if (OENHPMBDGMN == null)
			{
				OENHPMBDGMN = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<JADFKFJJPEG>(LODPNJFOIBN.UITpsShootMainPanel);
			}
			return OENHPMBDGMN;
		}
	}

	public uint OAHCNFKCEAL
	{
		[CompilerGenerated]
		get
		{
			return JDBOFMHHKDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDBOFMHHKDK__BackingField = value;
		}
	}

	public int JIJGMBOJGGH()
	{
		return Mathf.Min(curDefenseHp, maxDefenseHp);
	}

	public void MECNJPNOPAF()
	{
		for (int num = results.Count - 1; num >= 0; num--)
		{
			CEHFADKBCBK cEHFADKBCBK = results.get_Item(num);
			if (cEHFADKBCBK.LDDKADDHLNC <= MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime)
			{
				FNNMJEHOMDN(cEHFADKBCBK.AGFOOEIJDHF, cEHFADKBCBK.IHCHOJFOAAJ);
				results.RemoveAt(num);
			}
		}
	}

	public void NLMGOFPBELF(int LOKMLJIFKIO)
	{
		curDefenseHp -= LOKMLJIFKIO;
		curDefenseHp = Mathf.Clamp(curDefenseHp, 0, maxDefenseHp);
		defense?.BEOJMBBFPAO(LOKMLJIFKIO);
		OENHPMBDGMN.NLMGOFPBELF(LOKMLJIFKIO);
		if (curDefenseHp <= 0)
		{
			if (gameModel == DJAKJIGMLPP.Endless)
			{
				LDPFKIMEGBI();
			}
			else
			{
				KNDCJJBIPHM();
			}
		}
	}

	public EffectFx IFNOGMCLLNE(string AIAFJJENNMK)
	{
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return JFEHJPAMIKH.FFIDBACBGBP(AIAFJJENNMK);
	}

	private void HPOCBFNOMMP()
	{
		GIGPNKPDLCF = new global::IEPNIGCHIGN<Bullet>(new GameObject("Bullet").transform);
		MBNJGPCPFEO = new global::IEPNIGCHIGN<HitFx>(new GameObject("HitFx").transform);
		JFEHJPAMIKH = new global::IEPNIGCHIGN<EffectFx>(new GameObject("EffectFx").transform);
		FKFEOLEBIGO = new FJLLGMIJKHI(new GameObject("EffectRoot").transform);
		HNFPGDFHGKD = new global::IEPNIGCHIGN<Missile>(new GameObject("Missile").transform);
		KLNIIANBKIE = new GameObject("OtherEffectRoot").transform;
	}

	private void NBHMHMBKFDF()
	{
		if (curMissionData.LNJDKNAAIAJ == 0)
		{
			return;
		}
		DPPCEEFOKPG dataById = LKPKEOCIFAI.HOMCOAOACPP.GetDataById(curMissionData.LNJDKNAAIAJ);
		if (dataById != null && dataById.OALBLBHCHJH.Length > 0)
		{
			PBFHMIAFLMF dataById2 = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.OALBLBHCHJH[0]);
			if (dataById2 != null)
			{
				CGBMGEDJEOK.PEFGABHKBJH(dataById2.OALBLBHCHJH, (int)dataById.OFEAMDIDEMG, dataById.JKHGACPNEMP, dataById.ELNHEKLHDIE);
			}
		}
	}

	public HitFx JBBEAJKPKMH()
	{
		string text = buffManager.MADNJMAPIHA().FCFGBGMLMBO;
		foreach (KeyValuePair<uint, MILOOLGACKD> item in buffManager.EJPEBFLLLEB)
		{
			if (!string.IsNullOrEmpty(item.Value.EAPDALGAFOH.FCFGBGMLMBO))
			{
				text = item.Value.EAPDALGAFOH.FCFGBGMLMBO;
			}
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		return MBNJGPCPFEO.FFIDBACBGBP(text);
	}

	private void Update()
	{
		if (Time.time - BILAIJGNGMJ >= 1f)
		{
			BILAIJGNGMJ = Time.time;
		}
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC || Application.isEditor)
		{
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF2 = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.Watermark);
			if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == KPKAJIIDBMD && (mCCHHLJGDBF == null || !(mCCHHLJGDBF.MLLNNPOCEDM != null) || !mCCHHLJGDBF.MLLNNPOCEDM.activeSelf) && (mCCHHLJGDBF2 == null || !(mCCHHLJGDBF2.MLLNNPOCEDM != null) || !mCCHHLJGDBF2.MLLNNPOCEDM.activeSelf) && gameState == PDHODOACMJP.Playing && !Input.GetKey(KeyCode.LeftAlt) && !Input.GetKey(KeyCode.RightAlt))
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			else
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}
		else
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
		if (gameState == PDHODOACMJP.Playing)
		{
			curGameTime += Time.deltaTime * enemyTimeScale;
			curUnscaleGameTime += Time.deltaTime;
			enemySpawner.COPDHIACDBJ(Time.deltaTime);
			buffManager.Update();
			player.COPDHIACDBJ(Time.deltaTime);
			MECNJPNOPAF();
			if (missionSkillNextChargeTime <= curGameTime && missionSkillChargeNum < missionSkillData.IHDHNGABEDC)
			{
				missionSkillChargeNum++;
				missionSkillNextChargeTime = (float)missionSkillData.LIOGPAIGCND / 1000f + missionSkillNextChargeTime;
			}
			if (PLFFMPBPBJJ() && BAPGFLCAHDL == MEJCKPFBHIL.AutoFire)
			{
				LGHHAJCCLMA();
			}
			if (missionSkillChargeNum != 0 && JHBLBOOLAJD == GPPCCCCPLMJ.AutoFire)
			{
				NELILKLIHMF();
			}
		}
	}

	public GameObject FDMMNBCFAOE()
	{
		if (AMAHFPHOLJB == null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_activity/Tpsshoot/Effect_Shoot_Bloom.prefab";
			AMAHFPHOLJB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, KLNIIANBKIE);
		}
		return AMAHFPHOLJB;
	}

	public void BFMKFGEFFAL(int DMPPOHIHHBJ)
	{
		if (!(player == null))
		{
			curFirePower += DMPPOHIHHBJ;
			curFirePower = Mathf.Clamp(curFirePower, 0, maxFirePower);
		}
	}

	[CompilerGenerated]
	private void EDKOLHFBBJI(object ACCGGGPIHAM)
	{
		if (player.playerState == FDIMOPHBINN.Attack)
		{
			buffManager.JIOJFHNMHLF(104001u);
		}
	}

	public void HIGJEMBMIAO(GameObject LIHLOMBEIKN)
	{
		ABMBEAOGANE(LIHLOMBEIKN);
	}

	public float NEFNAJJKNHK()
	{
		if (isFirePowerFull)
		{
			return 1f;
		}
		return (float)curFirePower / (float)maxFirePower;
	}

	private void LGOMEBINKCO()
	{
		foreach (KeyValuePair<uint, Stack<Enemy>> item in OJCLHDBEDAO)
		{
			foreach (Enemy item2 in item.Value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2.gameObject);
			}
		}
		OJCLHDBEDAO.Clear();
	}

	public GameObject MKILCGFNCDI()
	{
		if (DCHAKOLLBJP == null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_activity/Tpsshoot/Effect_Shoot_Gun.prefab";
			DCHAKOLLBJP = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, KLNIIANBKIE);
		}
		return DCHAKOLLBJP;
	}

	private Player DJCLNKKIABM()
	{
		GameObject gameObject = Singleton<MHAMHHNKGJL>.Instance.OLCAIJACNBB(charId, gunId);
		if (gameObject == null)
		{
			return null;
		}
		KKFHLPDAEHF(gameObject);
		player = gameObject.AddComponent<Player>();
		player.LPGHBBNLIFA(charId, gunId);
		return player;
	}

	public void HEAHGBMBIPL()
	{
		if (gameState == PDHODOACMJP.Playing)
		{
			gameState = PDHODOACMJP.Pause;
			ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Pause(withChildren: true);
			}
			enemySpawner.HEAHGBMBIPL();
			player.HEAHGBMBIPL();
		}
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

	public void KKFHLPDAEHF(GameObject LJMIIGNOPLL)
	{
		Animator component = LJMIIGNOPLL.GetComponent<Animator>();
		string text = charData.OINGEAGOEFI;
		if (!text.EndsWith(".controller"))
		{
			text += ".controller";
		}
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		if (runtimeAnimatorController != null)
		{
			component.runtimeAnimatorController = runtimeAnimatorController;
		}
	}

	public Bullet LGFCGMDCJPN(string AIAFJJENNMK)
	{
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		Bullet bullet = GIGPNKPDLCF.FFIDBACBGBP(AIAFJJENNMK);
		if (bullet == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的子弹！");
			AIAFJJENNMK = buffManager.MADNJMAPIHA().KAFHEPNCPKM;
			if (!AIAFJJENNMK.EndsWith(".prefab"))
			{
				AIAFJJENNMK += ".prefab";
			}
			bullet = GIGPNKPDLCF.FFIDBACBGBP(AIAFJJENNMK);
		}
		return bullet;
	}

	public void LIMIAENPJNA(Enemy LMCLLHKLKJH, uint IHCHOJFOAAJ)
	{
		LoggerHelper.Info("实体添加结果：" + (LMCLLHKLKJH?.guid ?? 0) + " " + IHCHOJFOAAJ);
		ANDDMNPOEIG dataById = LKPKEOCIFAI.LBEFPFMPAFI.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			results.Add(new CEHFADKBCBK
			{
				AGFOOEIJDHF = LMCLLHKLKJH,
				IHCHOJFOAAJ = IHCHOJFOAAJ,
				LDDKADDHLNC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime + (float)dataById.FNFLKLCEFGA
			});
		}
	}

	private void ALCDPIDMDFE()
	{
		Singleton<GLMEJIBLAKL>.Instance.GENJAPLEAPK(player.gameObject);
		player = null;
	}

	private string DHHKMHNMFJK(bool IIHFNBFIEOO)
	{
		if (IIHFNBFIEOO)
		{
			foreach (KeyValuePair<uint, MILOOLGACKD> item in buffManager.EJPEBFLLLEB)
			{
				if (!string.IsNullOrEmpty(item.Value.EAPDALGAFOH.NNHFAFCJOHA))
				{
					return item.Value.EAPDALGAFOH.NNHFAFCJOHA;
				}
			}
			return buffManager.MADNJMAPIHA().NNHFAFCJOHA;
		}
		foreach (KeyValuePair<uint, MILOOLGACKD> item2 in buffManager.EJPEBFLLLEB)
		{
			if (!string.IsNullOrEmpty(item2.Value.EAPDALGAFOH.KAFHEPNCPKM))
			{
				return item2.Value.EAPDALGAFOH.KAFHEPNCPKM;
			}
		}
		return buffManager.MADNJMAPIHA().KAFHEPNCPKM;
	}

	private void KEBGBDJEGAA()
	{
		if (HODCKBLKPNL == null)
		{
			return;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < HODCKBLKPNL.EFEEKGFGNAF() || num >= HODCKBLKPNL.COCEFBFAFOA())
		{
			HEAHGBMBIPL();
			if (!FFKFONAMEED)
			{
				FFKFONAMEED = true;
				Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
			}
		}
	}

	public void CFDGEBCHHAC(bool OMLFDMBPECE)
	{
		LCEEHEILKCH lCEEHEILKCH = DHEDBNHHBBA(out var _);
		uint lLHOLOLDGHL = 0u;
		if (lCEEHEILKCH != null)
		{
			lLHOLOLDGHL = lCEEHEILKCH.LLHOLOLDGHL;
		}
		uint lEEPAILGEFG = 0u;
		if (battleType == OOEMDLNBMFK.Defense)
		{
			lEEPAILGEFG = (uint)((curMissionData.FABLLFFFNCE != 1) ? JIJGMBOJGGH() : HMAGKDKDAEM());
		}
		Singleton<JEJFJPOIEMN>.Instance.CFDGEBCHHAC(entranceId, levelId, (uint)curGameTime, lLHOLOLDGHL, lEEPAILGEFG, OAHCNFKCEAL, OMLFDMBPECE);
		Singleton<JEJFJPOIEMN>.Instance.CDIEOMKPJKJ(OMLFDMBPECE);
	}

	public void NCMINCLCPNL(uint AONJIOIEOGI)
	{
		OAHCNFKCEAL += AONJIOIEOGI;
		OENHPMBDGMN.EJOPEHOMFMD(AONJIOIEOGI);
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
			if (player != null)
			{
				GUI.Label(new Rect(num - 100f, num2, 100f, 30f), "当前血量:" + player.hp + "/" + player.maxHp, PKKELKGGPJA);
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "当前护盾:" + player.shield + "/" + player.maxShield, PKKELKGGPJA);
			}
			GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "当前奥义值:" + curFirePower + "/" + maxFirePower, PKKELKGGPJA);
			if (battleType == OOEMDLNBMFK.Defense)
			{
				GUI.Label(new Rect(num - 100f, num2 += 40f, 100f, 30f), "当前防线血量:" + curDefenseHp + "/" + maxDefenseHp, PKKELKGGPJA);
			}
		}
	}

	public bool NELILKLIHMF()
	{
		if (buffManager.MHFOJBEMEEA())
		{
			return false;
		}
		if (missionSkillChargeNum != 0 && missionSkillLastCastTime + (float)missionSkillData.DJDIEELCCBG / 1000f < curGameTime)
		{
			if (missionSkillChargeNum >= missionSkillData.IHDHNGABEDC)
			{
				missionSkillNextChargeTime = curGameTime + (float)missionSkillData.LIOGPAIGCND / 1000f;
			}
			missionSkillChargeNum--;
			foreach (uint item in missionSkillData.PLDNADKNAIA)
			{
				LIMIAENPJNA(null, item);
			}
			if (DBGICPJPLNF == null)
			{
				DBGICPJPLNF = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(missionSkillData.CLAGLPLMDJD + ".prefab");
				if (DBGICPJPLNF != null)
				{
					DBGICPJPLNF.transform.parent = player.transform;
					DBGICPJPLNF.transform.MDCAEBBOIKK();
				}
			}
			if (PJICHKGLJOP == null)
			{
				PJICHKGLJOP = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(missionSkillData.KIDBNGFCIPG + ".prefab");
				if (PJICHKGLJOP != null)
				{
					PJICHKGLJOP.transform.parent = Camera.main.transform;
					PJICHKGLJOP.transform.MDCAEBBOIKK();
				}
			}
			if (DOCBGOJEOHD == null)
			{
				DOCBGOJEOHD = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IDOCLMMMDFD(missionSkillData.LKNGEHDBLJB + ".prefab");
				if (DOCBGOJEOHD != null)
				{
					DOCBGOJEOHD.transform.parent = null;
					DOCBGOJEOHD.transform.MDCAEBBOIKK();
				}
			}
			DBGICPJPLNF.KJKHOEOBEPE(JLDANEKNAAH: false);
			PJICHKGLJOP.KJKHOEOBEPE(JLDANEKNAAH: false);
			DOCBGOJEOHD.KJKHOEOBEPE(JLDANEKNAAH: false);
			DBGICPJPLNF.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJICHKGLJOP.KJKHOEOBEPE(JLDANEKNAAH: true);
			DOCBGOJEOHD.KJKHOEOBEPE(JLDANEKNAAH: true);
			OENHPMBDGMN.PGJADCCEKKB();
			player.ALKPHMHCNPG();
			return true;
		}
		return false;
	}

	public int HMAGKDKDAEM()
	{
		return Mathf.CeilToInt(FHKLHBDOMJM() * 100f);
	}

	private void DGEKHIKDNMC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<FBMILMFLJFI>.Instance.NDECJIJCGEB(entranceId, levelId, charId, gunId, missionSkillId);
	}

	public GameObject IDOCLMMMDFD(string AIAFJJENNMK)
	{
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		return FKFEOLEBIGO.FFIDBACBGBP(AIAFJJENNMK);
	}

	public bool PLFFMPBPBJJ()
	{
		if (curFirePower < maxFirePower)
		{
			return isFirePowerFull;
		}
		return true;
	}

	public int MDLCHPNDAOD()
	{
		if (gameModel == DJAKJIGMLPP.Normal)
		{
			return waveCount - (int)curWaveData.EJPFKIGEEMB;
		}
		return (int)(curWaveData.EJPFKIGEEMB + 1);
	}

	public void OIHBACHDFDB()
	{
		if (waveIndex + 1 < waveList.Count || gameModel == DJAKJIGMLPP.Endless)
		{
			JCPLLPCEBAL(waveIndex + 1);
		}
	}

	public static void FKMANEOGAOF(uint DNFIFPEJNHB, uint HNGJKJBCFFE, uint OPGLJGFDBMI, uint AJOLKBDEEKI, uint NLMLNFJLBBK)
	{
		entranceId = DNFIFPEJNHB;
		levelId = HNGJKJBCFFE;
		charId = OPGLJGFDBMI;
		gunId = AJOLKBDEEKI;
		missionSkillId = NLMLNFJLBBK;
		ECBFEHIABAI dataById = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(levelId);
		string eHPLDGOLFJJ = "Assets/ArtsResource/MNgame/MNgame_tpsshoot/Scene/" + dataById.NKLOIHCAJOG + ".unity";
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<KCDGACIAOHC>(OPAIOHOAACK.MiniGameTpsShoot, eHPLDGOLFJJ);
	}

	public GameObject FJHBOPGOIKG()
	{
		if (CDDEOIGMAHE == null)
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_activity/Tpsshoot/Effect_Hit_Screen.prefab";
			CDDEOIGMAHE = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.transform);
			CDDEOIGMAHE.transform.MDCAEBBOIKK();
			KBEBLHEANKM.CKHENGIOEJI(CDDEOIGMAHE.transform, KBEBLHEANKM.AKMOFLDCHOE);
		}
		return CDDEOIGMAHE;
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(POIPEEKKLBO.OnReceiveTpsShootStart, DGEKHIKDNMC);
		HDCPKKCCPDA.Clear();
		enemySpawner.MHEEICBDOEE();
		ALCDPIDMDFE();
		LGOMEBINKCO();
		MHMNPHINGLN();
	}

	private void FNNMJEHOMDN(Enemy LMCLLHKLKJH, uint IHCHOJFOAAJ)
	{
		LoggerHelper.Info("实体触发结果：" + (LMCLLHKLKJH?.guid ?? 0) + " " + IHCHOJFOAAJ);
		ANDDMNPOEIG dataById = LKPKEOCIFAI.LBEFPFMPAFI.GetDataById(IHCHOJFOAAJ);
		if (dataById.AOILIMPLLND != 0)
		{
			LMCLLHKLKJH?.AEDFHHMOFEA<PJOKHBJKBIC>().KPCBIGPMEIM(dataById.AOILIMPLLND, EPACDACPCHF: true);
		}
		BMMHCJFGJAJ bMMHCJFGJAJ = (BMMHCJFGJAJ)dataById.PAPJDGEPNMB;
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.AddBuff)
		{
			string[] array = dataById.BGHNGDJOPPC.Split(',');
			if (array.Length >= 2)
			{
				LMCLLHKLKJH.AEDFHHMOFEA<JOLFIDMDLOH>().MGENFCLAJHM(uint.Parse(array[0]), float.Parse(array[1]));
			}
			else
			{
				LoggerHelper.Error("result添加buff需要两个参数 " + IHCHOJFOAAJ);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.Summon)
		{
			string[] array2 = dataById.BGHNGDJOPPC.Split(';');
			int num = int.Parse(array2[2]);
			string[] array3 = array2[1].Split(',');
			string[] array4 = array2[0].Split(',');
			IGPFNNLGMIN.GLKMFILFADO.Clear();
			string[] array5 = array3;
			foreach (string s in array5)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(uint.Parse(s));
			}
			int num2 = IGPFNNLGMIN.GLKMFILFADO.Count - num;
			for (uint num3 = 0u; num3 < num2; num3++)
			{
				int index = Random.Range(0, IGPFNNLGMIN.GLKMFILFADO.Count);
				IGPFNNLGMIN.GLKMFILFADO.RemoveAt(index);
			}
			foreach (uint item in IGPFNNLGMIN.GLKMFILFADO)
			{
				uint mHNEDBJJAJC = uint.Parse(array4[Random.Range(0, array4.Length)]);
				enemySpawner.EDCBACEEMBB(mHNEDBJJAJC, item);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.Missle)
		{
			Transform aAKDAINNPBB = MonoSingleton<ScencePoint>.IMEHFOJFKKB.FKLCDNHKDDA();
			aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)LKPKEOCIFAI.ANBAOBPFKMD.NHOAIKGNILB / 1000f, (object ACCGGGPIHAM) =>
			{
				if (player.playerState == FDIMOPHBINN.Attack)
				{
					buffManager.JIOJFHNMHLF(104001u);
				}
			});
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.DelBuff)
		{
			LMCLLHKLKJH.AEDFHHMOFEA<JOLFIDMDLOH>().DAGLDBPNGFP(uint.Parse(dataById.BGHNGDJOPPC));
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.Attract && LMCLLHKLKJH.enemyType != ADMJFBJEAGF.Boss)
		{
			string[] array6 = dataById.BGHNGDJOPPC.Split(',');
			float num4 = float.Parse(array6[0]);
			float num5 = float.Parse(array6[1]);
			float num6 = float.Parse(array6[2]);
			float a = float.Parse(array6[3]);
			foreach (Enemy item2 in enemySpawner.PBJKKAAOABA())
			{
				if (LMCLLHKLKJH.enemyType != ADMJFBJEAGF.Boss && Mathf.Abs(item2.transform.position.x - LMCLLHKLKJH.transform.position.x) <= num4 && Mathf.Abs(item2.transform.position.y - LMCLLHKLKJH.transform.position.y) <= num5 && Mathf.Abs(item2.transform.position.z - LMCLLHKLKJH.transform.position.z) <= num6 && item2 != LMCLLHKLKJH)
				{
					float num7 = Mathf.Min(a, Mathf.Abs(item2.transform.position.x - LMCLLHKLKJH.transform.position.x));
					num7 = ((LMCLLHKLKJH.transform.position.x >= item2.transform.position.x) ? num7 : (0f - num7));
					item2.transform.position += new Vector3(num7, 0f, 0f);
				}
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.Damage)
		{
			string[] array7 = dataById.BGHNGDJOPPC.Split(',');
			uint dGPICDJFGHJ = uint.Parse(array7[0]);
			uint lOKMLJIFKIO = uint.Parse(array7[1]);
			foreach (Enemy item3 in enemySpawner.PBJKKAAOABA())
			{
				item3.BEOJMBBFPAO(null, (int)lOKMLJIFKIO, null, item3.transform.position, JHAPPHGCCFJ: false, (JIBHGPEMHLB)dGPICDJFGHJ);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.SummonShelter)
		{
			uint num8 = uint.Parse(dataById.BGHNGDJOPPC);
			IGPFNNLGMIN.GLKMFILFADO.Clear();
			for (uint num9 = 0u; num9 < HDCPKKCCPDA.Count; num9++)
			{
				IGPFNNLGMIN.GLKMFILFADO.Add(num9);
			}
			for (uint num10 = 0u; num10 < HDCPKKCCPDA.Count - num8; num10++)
			{
				IGPFNNLGMIN.GLKMFILFADO.RemoveAt(Random.Range(0, IGPFNNLGMIN.GLKMFILFADO.Count));
			}
			foreach (uint item4 in IGPFNNLGMIN.GLKMFILFADO)
			{
				HDCPKKCCPDA.get_Item((int)item4).PEOCDCELPHN();
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.AddGlobalBuff)
		{
			string[] array5 = dataById.BGHNGDJOPPC.Split(',');
			for (int i = 0; i < array5.Length; i++)
			{
				uint jDIOPLGDMBD = uint.Parse(array5[i]);
				buffManager.JIOJFHNMHLF(jDIOPLGDMBD);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.AddNutShield)
		{
			foreach (NutWall nutWall in nutWalls)
			{
				string[] array8 = dataById.BGHNGDJOPPC.Split(',');
				nutWall.shield = int.Parse(array8[0]) + nutWall.shield;
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.ClearEnemyShield)
		{
			string[] array9 = dataById.BGHNGDJOPPC.Split(',');
			foreach (Enemy item5 in enemySpawner.PBJKKAAOABA())
			{
				item5.shield = (int)((float)(item5.shield * int.Parse(array9[0])) / 100f);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.Suicide)
		{
			LMCLLHKLKJH.suicide = true;
			LMCLLHKLKJH.IGGPAILHDAB(DEDEPKJMNDP.OnDie);
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.RangeDamageSheild)
		{
			string[] array10 = dataById.BGHNGDJOPPC.Split(',');
			float x = float.Parse(array10[0]);
			float y = float.Parse(array10[1]);
			float z = float.Parse(array10[2]);
			foreach (NutWall nutWall2 in nutWalls)
			{
				if (nutWall2.collider.bounds.Intersects(new Bounds(LMCLLHKLKJH.transform.position, new Vector3(x, y, z))))
				{
					nutWall2.PFNMINLLJFD(int.Parse(array10[3]), LMCLLHKLKJH);
				}
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.RangeDamageEnemy)
		{
			string[] array11 = dataById.BGHNGDJOPPC.Split(',');
			float num11 = float.Parse(array11[0]);
			float num12 = float.Parse(array11[1]);
			float num13 = float.Parse(array11[2]);
			foreach (Enemy item6 in enemySpawner.PBJKKAAOABA())
			{
				if (Mathf.Abs(item6.transform.position.x - LMCLLHKLKJH.transform.position.x) <= num11 && Mathf.Abs(item6.transform.position.y - LMCLLHKLKJH.transform.position.y) <= num12 && Mathf.Abs(item6.transform.position.z - LMCLLHKLKJH.transform.position.z) <= num13 && item6 != LMCLLHKLKJH)
				{
					item6.BEOJMBBFPAO(null, int.Parse(array11[3]), null, LMCLLHKLKJH.transform.position);
				}
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.AddBuffAllEnemy)
		{
			string[] array12 = dataById.BGHNGDJOPPC.Split(',');
			foreach (Enemy item7 in enemySpawner.PBJKKAAOABA())
			{
				if (array12.Length >= 2)
				{
					item7.AEDFHHMOFEA<JOLFIDMDLOH>().MGENFCLAJHM(uint.Parse(array12[0]), float.Parse(array12[1]));
				}
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.AddShieldAllEnemy)
		{
			uint num14 = uint.Parse(dataById.BGHNGDJOPPC);
			foreach (Enemy item8 in enemySpawner.PBJKKAAOABA())
			{
				item8.shield = (int)(num14 + LMCLLHKLKJH.shield);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.RemoveGlobalBuff)
		{
			string[] array5 = dataById.BGHNGDJOPPC.Split(',');
			for (int i = 0; i < array5.Length; i++)
			{
				uint jDIOPLGDMBD2 = uint.Parse(array5[i]);
				buffManager.LLKMDLBHLIO(jDIOPLGDMBD2);
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.RemoveBuffAllEnemy)
		{
			string[] array13 = dataById.BGHNGDJOPPC.Split(',');
			foreach (Enemy item9 in enemySpawner.PBJKKAAOABA())
			{
				if (array13.Length >= 2)
				{
					item9.AEDFHHMOFEA<JOLFIDMDLOH>().DAGLDBPNGFP(uint.Parse(array13[0]));
				}
			}
		}
		if (bMMHCJFGJAJ == BMMHCJFGJAJ.MutiResult)
		{
			string[] array5 = dataById.BGHNGDJOPPC.Split(',');
			foreach (string s2 in array5)
			{
				LIMIAENPJNA(LMCLLHKLKJH, uint.Parse(s2));
			}
		}
	}

	public void LDPFKIMEGBI()
	{
		LoggerHelper.Info("游戏胜利");
		gameState = PDHODOACMJP.Win;
		KPKAJIIDBMD.GAPAODDLENO();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DOFIBALGNGI>(LODPNJFOIBN.UITpsShootPauseDialog) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITpsShootPauseDialog);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootWinDialog);
		});
	}

	public void LNHIPODDPND()
	{
		if (waveIndex + 1 >= waveList.Count && gameModel == DJAKJIGMLPP.Normal)
		{
			LDPFKIMEGBI();
		}
		else
		{
			JCPLLPCEBAL(waveIndex + 1);
		}
	}

	public void BHAGIKFJOMN(uint LOKMLJIFKIO)
	{
		if (totalDamagePlayerToEnemy > (uint)(-1 - (int)LOKMLJIFKIO))
		{
			totalDamagePlayerToEnemy = uint.MaxValue;
		}
		else
		{
			totalDamagePlayerToEnemy += LOKMLJIFKIO;
		}
	}

	public void MLMCLCIFFBP(Bullet HHBFCFFGAPI)
	{
		GIGPNKPDLCF.BCBFIPBDBGO(HHBFCFFGAPI);
	}

	public float FHKLHBDOMJM()
	{
		return (float)curDefenseHp / (float)maxDefenseHp;
	}

	public static void HBGHGKJEBNF()
	{
		Singleton<JEJFJPOIEMN>.Instance.IINMACEKNAC(entranceId, levelId, charId, gunId, MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.missionSkillData.IHCHOJFOAAJ);
	}

	public void JCPLLPCEBAL(int FIPPPBONDON)
	{
		if (FIPPPBONDON < waveList.Count || gameModel != DJAKJIGMLPP.Normal)
		{
			int index = FIPPPBONDON % waveList.Count;
			uint num = waveList.get_Item(index);
			AIDKCKHFICG dataById = LKPKEOCIFAI.EDLBDDOIAIN.GetDataById(num);
			if (dataById == null)
			{
				LoggerHelper.Error($"{num} 波次ID的配置不存在");
				return;
			}
			LoggerHelper.Info("设置波次：" + FIPPPBONDON);
			waveIndex = FIPPPBONDON;
			curWaveData = dataById;
			enemySpawner.OLKDHOBIABH();
			KPKAJIIDBMD.KEHHHEIEMAO(MDLCHPNDAOD());
		}
	}

	public bool LGHHAJCCLMA()
	{
		if (charSkillData == null || buffManager.MHFOJBEMEEA())
		{
			return false;
		}
		if (PLFFMPBPBJJ())
		{
			curFirePower = 0;
			foreach (uint item in charSkillData.OCHPJOOGPJG)
			{
				buffManager.JIOJFHNMHLF(item);
			}
			OENHPMBDGMN.LGHHAJCCLMA();
			return true;
		}
		return false;
	}

	public void OPGGKOBCOFD(Missile AIOFKLDEAEJ)
	{
		HNFPGDFHGKD.BCBFIPBDBGO(AIOFKLDEAEJ);
	}

	public GameObject BGEOCLCLCCG()
	{
		string text;
		if (!player.isSkilling)
		{
			text = buffManager.MADNJMAPIHA().BLLIHLPKDIG;
			foreach (KeyValuePair<uint, MILOOLGACKD> item in buffManager.EJPEBFLLLEB)
			{
				if (!string.IsNullOrEmpty(item.Value.EAPDALGAFOH.BLLIHLPKDIG))
				{
					text = item.Value.EAPDALGAFOH.BLLIHLPKDIG;
				}
			}
		}
		else
		{
			text = "";
		}
		if (!text.EndsWith(".prefab"))
		{
			text += ".prefab";
		}
		return IDOCLMMMDFD(text);
	}

	[CompilerGenerated]
	private bool PJKLPENPALH(LCEEHEILKCH LMOJOLOLOCJ)
	{
		return LMOJOLOLOCJ.KCIPJFKDOHH == curMissionData.BELBBODPENA;
	}

	public Missile IPNBFCMFDCC(string AIAFJJENNMK)
	{
		if (!AIAFJJENNMK.EndsWith(".prefab"))
		{
			AIAFJJENNMK += ".prefab";
		}
		Missile missile = HNFPGDFHGKD.FFIDBACBGBP(AIAFJJENNMK);
		if (missile == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的导弹！");
		}
		return missile;
	}

	public void KNDCJJBIPHM()
	{
		LoggerHelper.Info("游戏失败");
		gameState = PDHODOACMJP.Lose;
		KPKAJIIDBMD.GAPAODDLENO();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<DOFIBALGNGI>(LODPNJFOIBN.UITpsShootPauseDialog) != null)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITpsShootPauseDialog);
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootFailDialog);
		});
	}

	public void JNGEEGEOFCI()
	{
		if (gameState == PDHODOACMJP.Pause)
		{
			gameState = PDHODOACMJP.Playing;
			ParticleSystem[] array = Object.FindObjectsOfType<ParticleSystem>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play(withChildren: true);
			}
			enemySpawner.JNGEEGEOFCI();
			player.JNGEEGEOFCI();
		}
	}

	public void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(POIPEEKKLBO.OnReceiveTpsShootStart, DGEKHIKDNMC);
		LKPKEOCIFAI.IAKLKIMEBHD.ForcePreLoadAll();
		OJKKIOLBDHJ = (from data in LKPKEOCIFAI.IAKLKIMEBHD.GetList()
			orderby data.MIBCGNGAJNJ
			select data).ToList();
		curMissionData = LKPKEOCIFAI.DJGPGMNNKOB.GetDataById(levelId);
		gameModel = ((curMissionData.PAPJDGEPNMB != 1) ? DJAKJIGMLPP.Endless : DJAKJIGMLPP.Normal);
		battleType = ((curMissionData.LEIAGFOPDHJ != 1) ? ((curMissionData.LEIAGFOPDHJ == 2) ? OOEMDLNBMFK.Defense : OOEMDLNBMFK.Score) : OOEMDLNBMFK.Battle);
		waveList = curMissionData.NKNBAJFDPFG.Where((uint wave) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		waveCount = (int)curMissionData.IEIJBHOEDBH;
		charData = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(charId);
		gunData = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(gunId);
		maxDefenseHp = (int)curMissionData.FGPCPGCFAFD;
		curDefenseHp = maxDefenseHp;
		totalDamagePlayerToEnemy = 0u;
		missionSkillData = LKPKEOCIFAI.PBEKBBCINNP.GetDataById(missionSkillId);
		missionSkillNextChargeTime = curGameTime + (float)missionSkillData.LIOGPAIGCND / 1000f;
		missionSkillChargeNum = 0u;
		missionSkillLastCastTime = 0f;
		charSkillData = LKPKEOCIFAI.ECKJMIPHPKB.GetDataById(charData.PAICNDDONKG);
		if (charSkillData != null)
		{
			maxFirePower = (int)charSkillData.HJIEKEMOAPE;
		}
		curFirePower = 0;
		HPOCBFNOMMP();
		enemySpawner = new NPCAIJMKFKF();
		buffManager = new KBGBKNKMMLE();
		gameState = PDHODOACMJP.Initing;
		enemySpawner.LPGHBBNLIFA();
		buffManager.LPGHBBNLIFA();
		JCPLLPCEBAL(0);
		DJCLNKKIABM();
		tpsshootEvaluationDatas = (from data in LKPKEOCIFAI.NFAOEKGKGCA.GetList()
			where data.KCIPJFKDOHH == curMissionData.BELBBODPENA
			orderby data.GCPJKAMBJDJ
			select data).ToList();
		HDCPKKCCPDA.Clear();
		GameObject gameObject = GameObject.Find("Shelter");
		if (gameObject != null)
		{
			for (int num = 0; num < gameObject.transform.childCount; num++)
			{
				Shelter component = gameObject.transform.GetChild(num).GetComponent<Shelter>();
				if (component != null)
				{
					component.LPGHBBNLIFA();
					HDCPKKCCPDA.Add(component);
				}
			}
		}
		HDCPKKCCPDA.Clear();
		GameObject gameObject2 = GameObject.Find("NutWall");
		if (gameObject2 != null)
		{
			for (int num2 = 0; num2 < gameObject2.transform.childCount; num2++)
			{
				NutWall component2 = gameObject2.transform.GetChild(num2).GetComponent<NutWall>();
				if (component2 != null)
				{
					component2.LPGHBBNLIFA();
					nutWalls.Add(component2);
				}
			}
		}
		defense = Object.FindObjectOfType<Defense>();
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(entranceId);
		if (dataById != null)
		{
			MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
			if (dataById2 != null)
			{
				HODCKBLKPNL = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.HOADMGEFGNP[moduleId]);
			}
		}
		FFKFONAMEED = false;
		OAHCNFKCEAL = 0u;
	}

	public void CPPFJGLGLKE()
	{
		if (!(player == null))
		{
			int num = 0;
			num = (int)player.charData.MMHDPNJNAKP;
			num += exAddFirePower;
			BFMKFGEFFAL(num);
		}
	}

	public void MHMNPHINGLN()
	{
		GIGPNKPDLCF.GCOIBHGFMOC();
		MBNJGPCPFEO.GCOIBHGFMOC();
		JFEHJPAMIKH.GCOIBHGFMOC();
		FKFEOLEBIGO.GCOIBHGFMOC();
		HNFPGDFHGKD.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CDDEOIGMAHE);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DCHAKOLLBJP);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AMAHFPHOLJB);
	}

	public void EMJCCHEBJFC(EffectFx BPNAMLNEDMJ)
	{
		JFEHJPAMIKH.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	[CompilerGenerated]
	private bool MEGPLPMBBPE(KPCANHPENPG DMLAAAJAFLL)
	{
		return curGameTime <= (float)DMLAAAJAFLL.MIBCGNGAJNJ;
	}

	public Bullet LJNFNOJDBAO(Character MBPEFNNNPMB, int LOKMLJIFKIO, Transform MDCCFNMLKHI, Vector3 HJLOLBKCMOJ, bool IIHFNBFIEOO)
	{
		string aIAFJJENNMK = null;
		if (MBPEFNNNPMB.characterType == NCKABGIEEJD.Player)
		{
			aIAFJJENNMK = DHHKMHNMFJK(IIHFNBFIEOO);
		}
		else
		{
			_ = MBPEFNNNPMB.characterType;
			_ = 1;
		}
		Bullet bullet = LGFCGMDCJPN(aIAFJJENNMK);
		bullet.LPGHBBNLIFA(MBPEFNNNPMB, LOKMLJIFKIO, MDCCFNMLKHI, HJLOLBKCMOJ, IIHFNBFIEOO);
		return bullet;
	}

	public void FDKIFBOMNDA()
	{
		KPKAJIIDBMD.FDKIFBOMNDA();
		MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.FDKIFBOMNDA();
		NBHMHMBKFDF();
		gameState = PDHODOACMJP.Playing;
	}

	public void ABMBEAOGANE(GameObject BPNAMLNEDMJ)
	{
		FKFEOLEBIGO.BCBFIPBDBGO(BPNAMLNEDMJ);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
	}

	public KPCANHPENPG JDLCFGMMPFG()
	{
		return OJKKIOLBDHJ.FirstOrDefault((KPCANHPENPG DMLAAAJAFLL) => curGameTime <= (float)DMLAAAJAFLL.MIBCGNGAJNJ) ?? OJKKIOLBDHJ.Last();
	}

	public float NIAKLFMAMNG()
	{
		if (missionSkillChargeNum >= missionSkillData.IHDHNGABEDC)
		{
			return 1f;
		}
		uint num = missionSkillChargeNum;
		float num2 = (missionSkillNextChargeTime - curGameTime) / (float)missionSkillData.LIOGPAIGCND * 1000f;
		return (1f - num2 + (float)num) / (float)missionSkillData.IHDHNGABEDC;
	}

	public LCEEHEILKCH DHEDBNHHBBA(out float HEKKEIAPPEP)
	{
		JBDJODBMLPG CS_0024_003C_003E8__locals4 = new JBDJODBMLPG();
		HEKKEIAPPEP = 0f;
		if (tpsshootEvaluationDatas == null)
		{
			return null;
		}
		CS_0024_003C_003E8__locals4.curDefenseHpProgress = FHKLHBDOMJM() * 100f;
		int num = tpsshootEvaluationDatas.FindLastIndex((LCEEHEILKCH data) => CS_0024_003C_003E8__locals4.curDefenseHpProgress >= (float)data.GCPJKAMBJDJ);
		LCEEHEILKCH lCEEHEILKCH = tpsshootEvaluationDatas.get_Item(num);
		if (num < tpsshootEvaluationDatas.Count - 1)
		{
			LCEEHEILKCH lCEEHEILKCH2 = tpsshootEvaluationDatas.get_Item(num + 1);
			HEKKEIAPPEP = (CS_0024_003C_003E8__locals4.curDefenseHpProgress - (float)lCEEHEILKCH.GCPJKAMBJDJ) / (float)(lCEEHEILKCH2.GCPJKAMBJDJ - lCEEHEILKCH.GCPJKAMBJDJ);
		}
		else
		{
			HEKKEIAPPEP = (CS_0024_003C_003E8__locals4.curDefenseHpProgress - (float)lCEEHEILKCH.GCPJKAMBJDJ) / (float)(100 - lCEEHEILKCH.GCPJKAMBJDJ);
		}
		return lCEEHEILKCH;
	}

	public void EKJGLLEMJIA()
	{
		if (gameModel == DJAKJIGMLPP.Endless)
		{
			LDPFKIMEGBI();
		}
		else
		{
			KNDCJJBIPHM();
		}
	}

	public Enemy LGCGNBNGMAL(uint MHNEDBJJAJC)
	{
		if (OJCLHDBEDAO.TryGetValue(MHNEDBJJAJC, out var value) && value.Count > 0)
		{
			Enemy enemy = value.Pop();
			enemy.KJKHOEOBEPE(JLDANEKNAAH: true);
			return enemy;
		}
		NHELLOFIBCL dataById = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(MHNEDBJJAJC);
		string text = dataById.FPGEFLMBLHH;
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
		gameObject.name = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		gameObject.transform.MDCAEBBOIKK();
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.EKCHDEJJGGA);
		LODCustomGroup component = gameObject.GetComponent<LODCustomGroup>();
		if (component != null)
		{
			component.FMIGCLBEFLP(2, BOGLNCMNGGG: false);
			component.FOILKELLMPC(2);
		}
		Enemy result = null;
		if (dataById.PAPJDGEPNMB == 1)
		{
			result = gameObject.AddComponent<Enemy>();
		}
		else if (dataById.PAPJDGEPNMB == 2)
		{
			result = gameObject.AddComponent<Enemy>();
		}
		else if (dataById.PAPJDGEPNMB == 4)
		{
			result = gameObject.AddComponent<BuffEnemy>();
		}
		else if (dataById.PAPJDGEPNMB == 3)
		{
			result = gameObject.AddComponent<SummonedEnemy>();
		}
		return result;
	}

	public void IOLEOBBADCE(HitFx BPNAMLNEDMJ)
	{
		MBNJGPCPFEO.BCBFIPBDBGO(BPNAMLNEDMJ);
	}
}

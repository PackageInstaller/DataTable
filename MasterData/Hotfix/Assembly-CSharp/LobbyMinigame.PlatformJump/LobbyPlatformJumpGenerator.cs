using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpGenerator : MonoSingleton<LobbyPlatformJumpGenerator>
{
	public Sprite[] itemSprite;

	public LobbyPlatformJumpPlatform platformBase;

	public LobbyPlatformJumpItem itemBase;

	public LobbyPlatformJumpEnemy[] enemyBases;

	public LobbyPlatformJumpBullet bulletBase;

	public GameObject explodeEffect;

	public Transform platformParent;

	public Transform BossParent;

	private LobbyPlatformJumpObjBase EDFAKJLNBCB;

	private ONKDMFNPBJA ILLOMBHGPAJ = new ONKDMFNPBJA();

	private int CCFNJIAIHMB;

	public LobbyPlatformJumpLevelData data;

	private float DDHHHGAFCJN = -5f;

	private float PAJBDOAGNLG = 5f;

	private float EGPCNDNLPNI = 3f;

	private const int DAMPJDNOFCI = 20;

	private const int CFIMDBEDLPP = 10101;

	private Dictionary<int, int> IKOGBFDEELJ;

	private Dictionary<int, PlatformJumpPlatformGenerateData> LAHKJIPNIDE;

	private Dictionary<int, LobbyPlatformJumpItemData> OFBCMNKCFKF;

	private Dictionary<int, LobbyPlatformJumpEnemyData> LAFKIEDHIDE;

	private Dictionary<int, PlatformJumpPlatformData> MOBGNKCNNGM;

	private List<int> MHOHKDAHMEH;

	private Dictionary<int, int> MCFDPPEAMOB;

	private int LKFOHDLPJIK;

	private int JPNPPPJIJEG;

	private int BMEADMMMJFK;

	private int LDEHDNJLFFM;

	private int ALFLHHNCJJH;

	private float BDEKIEHAGEC;

	private int JDADBOKOJFM = 22;

	private string[] JOGPJFNHPIO = new string[4] { "swap", "atkswap", "boss", "atkboss" };

	private LobbyPlatformJumpGameController KAJNJMNGCPN;

	public List<LobbyPlatformJumpPlatform> bossLevelPlatforms;

	public List<LobbyPlatformJumpEnemy> bossLevelEnemys;

	private LobbyPlatformJumpPlatform PCJOMADJMIP(LobbyPlatformJumpEnemy LMCLLHKLKJH)
	{
		Vector3 vector = Vector3.down * 0.2f * LMCLLHKLKJH.enemyData.size;
		LobbyPlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<LobbyPlatformJumpPlatform>();
		int key = 10101;
		if (MOBGNKCNNGM.ContainsKey(key))
		{
			component.EGKMEFNCLEK(LMCLLHKLKJH.OKHEJJMLHFA + vector, MOBGNKCNNGM.get_Item(key), FNENPMIHDKH: true);
			if (LMCLLHKLKJH.isMove)
			{
				component.COHNCCDFMHO(LMCLLHKLKJH.enemyData.moveSpeed, data.platformMoveRange);
			}
		}
		return component;
	}

	private LobbyPlatformJumpItem JIBJJELJPCO(LobbyPlatformJumpPlatform FOMFAONJJPG, int IHCHOJFOAAJ)
	{
		LobbyPlatformJumpItem component = ILLOMBHGPAJ.EEHDNOKMDPB("item").GetComponent<LobbyPlatformJumpItem>();
		LobbyPlatformJumpItemData oEDJAIAEONJ = OFBCMNKCFKF.get_Item(IHCHOJFOAAJ);
		component.AGBIEHDPONB(FOMFAONJJPG, oEDJAIAEONJ);
		return component;
	}

	private PlatformJumpItemGenerateData LELHKLEIGKG()
	{
		JPNPPPJIJEG = 0;
		PlatformJumpItemGenerateData[] array = new PlatformJumpItemGenerateData[data.itemIDList.Count];
		int[] array2 = new int[data.itemIDList.Count];
		if (data != null && data.itemIDList != null)
		{
			int num = 0;
			for (int i = 0; i < data.itemIDList.Count; i++)
			{
				int id = data.itemIDList.get_Item(i).id;
				if (!MCFDPPEAMOB.ContainsKey(id) || KAJNJMNGCPN.currentHeight - MCFDPPEAMOB.get_Item(id) >= data.itemGenerateDuplicateProtect)
				{
					JPNPPPJIJEG += data.itemIDList.get_Item(i).weight;
					array[num] = data.itemIDList.get_Item(i);
					array2[num++] = JPNPPPJIJEG;
				}
			}
		}
		if (JPNPPPJIJEG == 0)
		{
			return null;
		}
		int num2 = Random.Range(0, JPNPPPJIJEG + 1);
		int num3 = 0;
		for (int j = 0; j < array2.Length; j++)
		{
			if (num2 <= array2[j])
			{
				num3 = j;
				break;
			}
		}
		return array[num3];
	}

	private bool ADLKKFFAGDL()
	{
		if (!KAOLPBHJDFF())
		{
			return false;
		}
		if (data.enemyGenerateChance > 0 && Random.Range(0f, 1f) <= (float)data.enemyGenerateChance / 100f)
		{
			return true;
		}
		if (data.enemyGenerateMinHeight > 0 && KAJNJMNGCPN.currentHeight - ALFLHHNCJJH > data.enemyGenerateMinHeight)
		{
			return true;
		}
		return false;
	}

	private Vector3 CAHPCJHPMAH(Vector3 HIBJHKBGELE)
	{
		float num = (BDEKIEHAGEC = Random.Range(data.platformGapMin, data.platformGapMax));
		return new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y + num, HIBJHKBGELE.z);
	}

	private bool KAOLPBHJDFF()
	{
		foreach (PlatformJumpEnemyGenerateData enemyID in data.enemyIDList)
		{
			if (KAJNJMNGCPN.dictEnemyCount.ContainsKey(enemyID.id))
			{
				if (KAJNJMNGCPN.dictEnemyCount.get_Item(enemyID.id) < enemyID.maxCount)
				{
					return true;
				}
			}
			else if (enemyID.maxCount > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void NEBPBKDEKIM(LobbyPlatformJumpLevelData DMLAAAJAFLL)
	{
		data = DMLAAAJAFLL;
		KAJNJMNGCPN.高度得分 = DMLAAAJAFLL.baseScore;
		KAJNJMNGCPN.player.jumpHeight = DMLAAAJAFLL.playerJumpHeight;
		if (DMLAAAJAFLL.isBossPhase)
		{
			float oJODIONBPNM = 0f;
			if (EDFAKJLNBCB != null)
			{
				oJODIONBPNM = EDFAKJLNBCB.OKHEJJMLHFA.y;
			}
			GJFMOGBKNIN(oJODIONBPNM, NEKAPAAJJKG(DMLAAAJAFLL.boss_level_string));
		}
		else
		{
			KKDADKIEADA();
		}
		KAJNJMNGCPN.backgroundController.KHCNCFCDEDE(DMLAAAJAFLL.backGroundNum);
		NMIEOHNBMIA(DMLAAAJAFLL);
	}

	public override void OnDestroy()
	{
		IKOGBFDEELJ.Clear();
		LAHKJIPNIDE.Clear();
		MHOHKDAHMEH.Clear();
		base.OnDestroy();
	}

	public int OOOOIFOACIP()
	{
		if (LAHKJIPNIDE == null || LAHKJIPNIDE.Count == 0)
		{
			return 10101;
		}
		int[] array = new int[MHOHKDAHMEH.Count];
		int[] array2 = new int[MHOHKDAHMEH.Count];
		int num = 0;
		LKFOHDLPJIK = 0;
		foreach (int item in MHOHKDAHMEH)
		{
			if (LAHKJIPNIDE.get_Item(item).maxCount != 0 && (!IKOGBFDEELJ.ContainsKey(item) || IKOGBFDEELJ.get_Item(item) < LAHKJIPNIDE.get_Item(item).maxCount))
			{
				LKFOHDLPJIK += LAHKJIPNIDE.get_Item(item).weight;
				array2[num] = item;
				array[num++] = LKFOHDLPJIK;
			}
		}
		int num2 = Random.Range(0, LKFOHDLPJIK) + 1;
		for (int i = 0; i < num; i++)
		{
			if (num2 <= array[i])
			{
				return array2[i];
			}
		}
		return 10101;
	}

	private void HPPLKIJHNCK(Vector3 HIBJHKBGELE)
	{
		PlatformJumpEnemyGenerateData platformJumpEnemyGenerateData = FJFFGBPINAC();
		if (platformJumpEnemyGenerateData != null)
		{
			LobbyPlatformJumpEnemyData lobbyPlatformJumpEnemyData = LAFKIEDHIDE.get_Item(platformJumpEnemyGenerateData.id);
			LobbyPlatformJumpEnemy component = ILLOMBHGPAJ.EEHDNOKMDPB(lobbyPlatformJumpEnemyData.NFOHNMBCPAM()).GetComponent<LobbyPlatformJumpEnemy>();
			ALFLHHNCJJH = KAJNJMNGCPN.currentHeight;
			component.MPCNKJNKGOL(HIBJHKBGELE, lobbyPlatformJumpEnemyData);
			EDFAKJLNBCB = component;
			if (data.enemyMoveChance > 0 && Random.Range(0f, 1f) <= (float)data.enemyMoveChance / 100f)
			{
				component.EIADGGCAKNE(data.enemyMoveRange);
			}
			if (lobbyPlatformJumpEnemyData.bindToPlatform)
			{
				PCJOMADJMIP(component);
			}
		}
	}

	public LobbyPlatformJumpItemData AINIABHIFIP(List<uint> HFEFEINFMKI)
	{
		JPNPPPJIJEG = 0;
		int[] array = new int[data.itemIDList.Count];
		if (data != null && data.itemIDList != null)
		{
			int num = 0;
			for (int i = 0; i < data.itemIDList.Count; i++)
			{
				int id = data.itemIDList.get_Item(i).id;
				FFFGOAJNOJM dataById = LKPKEOCIFAI.HLGAEGEKNPF.GetDataById(id);
				if (!HFEFEINFMKI.Contains(dataById.JECALPKCGAH))
				{
					JPNPPPJIJEG += data.itemIDList.get_Item(i).weight;
					array[num++] = JPNPPPJIJEG;
				}
			}
		}
		if (JPNPPPJIJEG == 0)
		{
			return null;
		}
		int num2 = Random.Range(0, JPNPPPJIJEG + 1);
		int index = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (num2 <= array[j])
			{
				index = j;
				break;
			}
		}
		return OFBCMNKCFKF.get_Item(data.itemIDList.get_Item(index).id);
	}

	public Vector3 INHFJGFIPAP(Vector3 HIBJHKBGELE)
	{
		if (data.platformOffsetWeight.Count - 1 > data.platformOffsetWeight.Count)
		{
			LoggerHelper.Error(" AdjustPosHorizontal data.platformOffsetWeight.Count - 1 > data.platformOffsetWeight.Count");
			return Vector3.one;
		}
		int num = data.platformOffsetWeight.get_Item(data.platformOffsetWeight.Count - 1);
		int num2 = Random.Range(0, num + 1);
		int num3 = 0;
		float num4 = 0f;
		if (data.platformOffsetWeight.Count >= data.platformOffsetMax - data.platformOffsetMin + 1)
		{
			for (int i = data.platformOffsetMin; i < data.platformOffsetMax; i++)
			{
				if (num2 <= data.platformOffsetWeight.get_Item(num3++))
				{
					num4 = Random.Range((float)i, (float)(i + 1));
					break;
				}
			}
		}
		if (num4 == 0f)
		{
			num4 = Random.Range((float)data.platformOffsetMin, (float)data.platformOffsetMax);
		}
		if (HIBJHKBGELE.x + num4 > PAJBDOAGNLG - EGPCNDNLPNI)
		{
			if (HIBJHKBGELE.x - num4 < DDHHHGAFCJN + EGPCNDNLPNI)
			{
				return new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z);
			}
			return new Vector3(HIBJHKBGELE.x - num4, HIBJHKBGELE.y, HIBJHKBGELE.z);
		}
		if (HIBJHKBGELE.x - num4 < DDHHHGAFCJN + EGPCNDNLPNI)
		{
			if (HIBJHKBGELE.x + num4 > PAJBDOAGNLG - EGPCNDNLPNI)
			{
				return new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z);
			}
			return new Vector3(HIBJHKBGELE.x + num4, HIBJHKBGELE.y, HIBJHKBGELE.z);
		}
		if (Random.Range(1, 3) == 1)
		{
			return new Vector3(HIBJHKBGELE.x - num4, HIBJHKBGELE.y, HIBJHKBGELE.z);
		}
		return new Vector3(HIBJHKBGELE.x + num4, HIBJHKBGELE.y, HIBJHKBGELE.z);
	}

	public void NJNHDKOAACI(LobbyPlatformJumpPlatform FOMFAONJJPG)
	{
		if (IKOGBFDEELJ.ContainsKey(FOMFAONJJPG.type))
		{
			IKOGBFDEELJ.get_Item(FOMFAONJJPG.type)--;
			if (IKOGBFDEELJ.get_Item(FOMFAONJJPG.type) <= 0)
			{
				IKOGBFDEELJ.Remove(FOMFAONJJPG.type);
			}
		}
		FOMFAONJJPG.EANFJGHKCNK();
		ILLOMBHGPAJ.EDLJJHODPGI("platform", FOMFAONJJPG.gameObject);
	}

	private LobbyPlatformJumpPlatform NGJGPHIINMK(Vector3 HIBJHKBGELE, bool DHMAPHBIDBM)
	{
		LobbyPlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<LobbyPlatformJumpPlatform>();
		int key = OOOOIFOACIP();
		if (DHMAPHBIDBM)
		{
			key = 10101;
		}
		if (MOBGNKCNNGM.ContainsKey(key))
		{
			component.EGKMEFNCLEK(HIBJHKBGELE, MOBGNKCNNGM.get_Item(key));
			if (IKOGBFDEELJ.ContainsKey(component.type))
			{
				IKOGBFDEELJ.get_Item(component.type)++;
			}
			else
			{
				IKOGBFDEELJ.Add(component.type, 1);
			}
		}
		EDFAKJLNBCB = component;
		bool flag = false;
		if (data.platformMoveChance > 0 && Random.Range(0f, 1f) <= (float)data.platformMoveChance / 100f)
		{
			flag = true;
		}
		if (!flag && data.platformMoveMinHeight > 0 && KAJNJMNGCPN.currentHeight - BMEADMMMJFK >= data.platformMoveMinHeight)
		{
			flag = true;
		}
		if (DHMAPHBIDBM)
		{
			flag = false;
		}
		if (flag)
		{
			BMEADMMMJFK = KAJNJMNGCPN.currentHeight;
			component.COHNCCDFMHO(data.platformMoveSpeed, data.platformMoveRange);
		}
		return component;
	}

	public void HCNOEAJFMHO()
	{
		foreach (LobbyPlatformJumpPlatform bossLevelPlatform in bossLevelPlatforms)
		{
			if (bossLevelPlatform != null)
			{
				bossLevelPlatform.GEGMMJHKJMP(KOIOGLNOFPH: true);
			}
		}
		foreach (LobbyPlatformJumpEnemy bossLevelEnemy in bossLevelEnemys)
		{
			if (bossLevelEnemy != null)
			{
				bossLevelEnemy.ICNEAHCIBDP();
			}
		}
		bossLevelPlatforms.Clear();
		bossLevelEnemys.Clear();
	}

	internal LobbyPlatformJumpBullet CPCJGCGJNAI()
	{
		GameObject gameObject = ILLOMBHGPAJ.EEHDNOKMDPB("bullet");
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<LobbyPlatformJumpBullet>();
	}

	private LobbyPlatformJumpItem CHBAIBBNNHP(LobbyPlatformJumpPlatform FOMFAONJJPG)
	{
		PlatformJumpItemGenerateData bKMAMMAFPCF = LELHKLEIGKG();
		return HHMKFKOOGKE(FOMFAONJJPG, bKMAMMAFPCF);
	}

	private LobbyPlatformJumpItem HHMKFKOOGKE(LobbyPlatformJumpPlatform FOMFAONJJPG, PlatformJumpItemGenerateData BKMAMMAFPCF)
	{
		if (BKMAMMAFPCF == null)
		{
			return null;
		}
		if (!OFBCMNKCFKF.ContainsKey(BKMAMMAFPCF.id))
		{
			return null;
		}
		LobbyPlatformJumpItem component = ILLOMBHGPAJ.EEHDNOKMDPB("item").GetComponent<LobbyPlatformJumpItem>();
		if (MCFDPPEAMOB.ContainsKey(BKMAMMAFPCF.id))
		{
			MCFDPPEAMOB.set_Item(BKMAMMAFPCF.id, KAJNJMNGCPN.currentHeight);
		}
		else
		{
			MCFDPPEAMOB.Add(BKMAMMAFPCF.id, KAJNJMNGCPN.currentHeight);
		}
		LobbyPlatformJumpItemData lobbyPlatformJumpItemData = OFBCMNKCFKF.get_Item(BKMAMMAFPCF.id);
		if (lobbyPlatformJumpItemData != null)
		{
			component.AGBIEHDPONB(FOMFAONJJPG, lobbyPlatformJumpItemData);
		}
		return component;
	}

	public void NMIEOHNBMIA(LobbyPlatformJumpLevelData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.level_environment != 0)
		{
			HBIBIEPGOHM dataById = LKPKEOCIFAI.EBJDLCAGOCB.GetDataById(DMLAAAJAFLL.level_environment);
			if (dataById != null && dataById.BJHIGAPDGBP == 1)
			{
				KAJNJMNGCPN.player.HMNDEKEHPBD(LobbyPlatformJumpPlayerController.AAIHMMKFLOF.fog);
			}
			else
			{
				KAJNJMNGCPN.player.HMNDEKEHPBD(LobbyPlatformJumpPlayerController.AAIHMMKFLOF.None);
			}
		}
		else
		{
			KAJNJMNGCPN.player.HMNDEKEHPBD(LobbyPlatformJumpPlayerController.AAIHMMKFLOF.None);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleLevelEnvironment, DMLAAAJAFLL.level_environment, null);
	}

	private void KKDADKIEADA()
	{
		if (LAHKJIPNIDE == null)
		{
			LAHKJIPNIDE = new Dictionary<int, PlatformJumpPlatformGenerateData>();
			OFBCMNKCFKF = new Dictionary<int, LobbyPlatformJumpItemData>();
			LAFKIEDHIDE = new Dictionary<int, LobbyPlatformJumpEnemyData>();
			MOBGNKCNNGM = new Dictionary<int, PlatformJumpPlatformData>();
			MHOHKDAHMEH = new List<int>();
			MCFDPPEAMOB = new Dictionary<int, int>();
		}
		else
		{
			LAHKJIPNIDE.Clear();
			MHOHKDAHMEH.Clear();
		}
		LKFOHDLPJIK = 0;
		JPNPPPJIJEG = 0;
		if (data != null && data.platformIDList != null)
		{
			for (int i = 0; i < data.platformIDList.Count; i++)
			{
				LAHKJIPNIDE.Add(data.platformIDList.get_Item(i).id, data.platformIDList.get_Item(i));
				LKFOHDLPJIK += data.platformIDList.get_Item(i).weight;
				MHOHKDAHMEH.Add(data.platformIDList.get_Item(i).id);
			}
		}
		if (OFBCMNKCFKF.Count == 0)
		{
			for (int j = 0; j < KAJNJMNGCPN.FCKAPEBPDPN.Count; j++)
			{
				OFBCMNKCFKF.Add(KAJNJMNGCPN.FCKAPEBPDPN.get_Item(j).id, KAJNJMNGCPN.FCKAPEBPDPN.get_Item(j));
			}
		}
		if (LAFKIEDHIDE.Count == 0)
		{
			for (int k = 0; k < KAJNJMNGCPN.AINOPPLJECJ.Count; k++)
			{
				LAFKIEDHIDE.Add(KAJNJMNGCPN.AINOPPLJECJ.get_Item(k).id, KAJNJMNGCPN.AINOPPLJECJ.get_Item(k));
			}
		}
		if (MOBGNKCNNGM.Count == 0)
		{
			for (int l = 0; l < KAJNJMNGCPN.JALNGFKPLBL.Count; l++)
			{
				MOBGNKCNNGM.Add(KAJNJMNGCPN.JALNGFKPLBL.get_Item(l).id, KAJNJMNGCPN.JALNGFKPLBL.get_Item(l));
			}
		}
	}

	private void GJFMOGBKNIN(float OJODIONBPNM, LobbyPlatformJumpBossLevelInfo CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return;
		}
		if (bossLevelPlatforms == null)
		{
			bossLevelPlatforms = new List<LobbyPlatformJumpPlatform>();
		}
		if (bossLevelEnemys == null)
		{
			bossLevelEnemys = new List<LobbyPlatformJumpEnemy>();
		}
		OJODIONBPNM = OJODIONBPNM - CBJNHMPKKCN.bottomObj.transform.localPosition.y + BDEKIEHAGEC;
		for (int i = 0; i < CBJNHMPKKCN.platforms.listArray.Count; i++)
		{
			LobbyPlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<LobbyPlatformJumpPlatform>();
			int id = CBJNHMPKKCN.platforms.listArray.get_Item(i).id;
			if (MOBGNKCNNGM.ContainsKey(id))
			{
				component.EGKMEFNCLEK(CBJNHMPKKCN.platforms.listArray.get_Item(i).obj.transform.localPosition + new Vector3(0f, OJODIONBPNM, 0f), MOBGNKCNNGM.get_Item(id), FNENPMIHDKH: false, MGNILGCBLJM: true);
			}
			else
			{
				component.EGKMEFNCLEK(CBJNHMPKKCN.platforms.listArray.get_Item(i).obj.transform.localPosition + new Vector3(0f, OJODIONBPNM, 0f), MOBGNKCNNGM.get_Item(10101), FNENPMIHDKH: false, MGNILGCBLJM: true);
			}
			bossLevelPlatforms.Add(component);
			if (CBJNHMPKKCN.platforms.listArray.get_Item(i).bindItemid > 0)
			{
				LobbyPlatformJumpItem oIAPNLFMIFI = JIBJJELJPCO(component, CBJNHMPKKCN.platforms.listArray.get_Item(i).bindItemid);
				component.PNNEKGCJJBJ(oIAPNLFMIFI);
			}
		}
		for (int j = 0; j < CBJNHMPKKCN.enemys.listArray.Count; j++)
		{
			int id2 = CBJNHMPKKCN.enemys.listArray.get_Item(j).id;
			LobbyPlatformJumpEnemyData lobbyPlatformJumpEnemyData = LAFKIEDHIDE.get_Item(id2);
			LobbyPlatformJumpEnemy component2 = ILLOMBHGPAJ.EEHDNOKMDPB(lobbyPlatformJumpEnemyData.NFOHNMBCPAM()).GetComponent<LobbyPlatformJumpEnemy>();
			component2.MPCNKJNKGOL(CBJNHMPKKCN.enemys.listArray.get_Item(j).obj.transform.localPosition + new Vector3(0f, OJODIONBPNM, 0f), lobbyPlatformJumpEnemyData, MGNILGCBLJM: true);
			bossLevelEnemys.Add(component2);
			if (lobbyPlatformJumpEnemyData.isBoss)
			{
				KAJNJMNGCPN.NDKDKNPIMDO(component2);
			}
		}
		KAJNJMNGCPN.bossScreenClampTop = OJODIONBPNM + CBJNHMPKKCN.topObj.transform.localPosition.y;
		KAJNJMNGCPN.bossScreenClampBottom = OJODIONBPNM;
	}

	private void DJFNJHIPCGL(LobbyPlatformJumpPlatform FOMFAONJJPG)
	{
		bool flag = false;
		if (!FOMFAONJJPG.data.canPutItem)
		{
			return;
		}
		if (data.itemGenerateChance > 0 && Random.Range(0f, 1f) <= (float)data.itemGenerateChance / 100f)
		{
			flag = true;
		}
		if (!flag && data.itemGenerateMinHeight > 0 && KAJNJMNGCPN.currentHeight - LDEHDNJLFFM >= data.itemGenerateMinHeight)
		{
			flag = true;
		}
		if (flag)
		{
			LobbyPlatformJumpItem lobbyPlatformJumpItem = CHBAIBBNNHP(FOMFAONJJPG);
			if (lobbyPlatformJumpItem != null)
			{
				LDEHDNJLFFM = KAJNJMNGCPN.currentHeight;
				FOMFAONJJPG.PNNEKGCJJBJ(lobbyPlatformJumpItem);
			}
		}
	}

	private LobbyPlatformJumpBossLevelInfo NEKAPAAJJKG(string LOFOELMBDBM)
	{
		Transform transform;
		if ((transform = BossParent.Find(LOFOELMBDBM)) != null)
		{
			return transform.GetComponent<LobbyPlatformJumpBossLevelInfo>();
		}
		return null;
	}

	public void CENIAMCNLJM()
	{
		for (int i = 0; i < KAJNJMNGCPN.初始生成跳板数量; i++)
		{
			GNEPCPGMMEH(i == 0, i <= 5);
		}
	}

	private PlatformJumpEnemyGenerateData FJFFGBPINAC()
	{
		int num = 0;
		PlatformJumpEnemyGenerateData[] array = new PlatformJumpEnemyGenerateData[data.enemyIDList.Count];
		int[] array2 = new int[data.enemyIDList.Count];
		if (data != null && data.enemyIDList != null)
		{
			int num2 = 0;
			for (int i = 0; i < data.enemyIDList.Count; i++)
			{
				int id = data.enemyIDList.get_Item(i).id;
				if (data.enemyIDList.get_Item(i).maxCount != 0 && (!KAJNJMNGCPN.dictEnemyCount.ContainsKey(id) || KAJNJMNGCPN.dictEnemyCount.get_Item(id) < data.enemyIDList.get_Item(i).maxCount))
				{
					num += data.enemyIDList.get_Item(i).weight;
					array[num2] = data.enemyIDList.get_Item(i);
					array2[num2++] = num;
				}
			}
		}
		if (num == 0)
		{
			return null;
		}
		int num3 = Random.Range(0, num + 1);
		int num4 = 0;
		for (int j = 0; j < array2.Length; j++)
		{
			if (num3 <= array2[j])
			{
				num4 = j;
				break;
			}
		}
		return array[num4];
	}

	public void LPGHBBNLIFA(LobbyPlatformJumpLevelData DMLAAAJAFLL)
	{
		data = DMLAAAJAFLL;
		KAJNJMNGCPN = MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB;
		DDHHHGAFCJN = KAJNJMNGCPN.左侧边界;
		PAJBDOAGNLG = KAJNJMNGCPN.右侧边界;
		EGPCNDNLPNI = KAJNJMNGCPN.跳板宽度;
		for (int i = 0; i < KAJNJMNGCPN.初始生成跳板数量 * 3; i++)
		{
			LobbyPlatformJumpPlatform lobbyPlatformJumpPlatform = Object.Instantiate(platformBase, platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("platform", lobbyPlatformJumpPlatform.gameObject);
		}
		for (int j = 0; j < 20; j++)
		{
			GameObject bPNAMLNEDMJ = Object.Instantiate(explodeEffect, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("explode", bPNAMLNEDMJ);
		}
		for (int k = 0; k < KAJNJMNGCPN.初始生成跳板数量; k++)
		{
			LobbyPlatformJumpItem lobbyPlatformJumpItem = Object.Instantiate(itemBase, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("item", lobbyPlatformJumpItem.gameObject);
		}
		for (int l = 0; l < JDADBOKOJFM; l++)
		{
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy = Object.Instantiate(enemyBases[0], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[0], lobbyPlatformJumpEnemy.gameObject);
		}
		for (int m = 0; m < JDADBOKOJFM; m++)
		{
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy2 = Object.Instantiate(enemyBases[1], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[1], lobbyPlatformJumpEnemy2.gameObject);
		}
		for (int n = 0; n < JDADBOKOJFM; n++)
		{
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy3 = Object.Instantiate(enemyBases[2], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[2], lobbyPlatformJumpEnemy3.gameObject);
		}
		for (int num = 0; num < JDADBOKOJFM; num++)
		{
			LobbyPlatformJumpEnemy lobbyPlatformJumpEnemy4 = Object.Instantiate(enemyBases[3], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[3], lobbyPlatformJumpEnemy4.gameObject);
		}
		for (int num2 = 0; num2 < 30; num2++)
		{
			LobbyPlatformJumpBullet lobbyPlatformJumpBullet = Object.Instantiate(bulletBase, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("bullet", lobbyPlatformJumpBullet.gameObject);
		}
		IKOGBFDEELJ = new Dictionary<int, int>();
		KAJNJMNGCPN.高度得分 = DMLAAAJAFLL.baseScore;
		KAJNJMNGCPN.player.jumpHeight = DMLAAAJAFLL.playerJumpHeight;
		KAJNJMNGCPN.backgroundController.KHCNCFCDEDE(DMLAAAJAFLL.backGroundNum);
		KKDADKIEADA();
	}

	public void OMLLFHLKPIF(Vector3 AMPIPOKGFDG, float KKLLNAOJDIL, int LOKMLJIFKIO)
	{
		if (Vector3.Distance(KAJNJMNGCPN.player.transform.position, AMPIPOKGFDG) <= KKLLNAOJDIL)
		{
			KAJNJMNGCPN.player.GBFAPAPNLGG(LOKMLJIFKIO);
		}
	}

	public void GNEPCPGMMEH(bool DHMAPHBIDBM = false, bool IMKIKIPHMNA = false)
	{
		if (!data.isBossPhase)
		{
			Vector3 zero = Vector3.zero;
			if (EDFAKJLNBCB == null)
			{
				zero = new Vector3(-0.13f, -2.61f, 0f) + new Vector3(0f, KAJNJMNGCPN.startingHeight, 0f);
			}
			else
			{
				zero = EDFAKJLNBCB.OKHEJJMLHFA;
				zero = CAHPCJHPMAH(zero);
				zero = INHFJGFIPAP(zero);
			}
			if (DHMAPHBIDBM && KAJNJMNGCPN.player != null)
			{
				zero = new Vector3(-0.13f, -2.61f, 0f) + new Vector3(0f, KAJNJMNGCPN.player.transform.position.y - 2f, 0f);
			}
			if (!DHMAPHBIDBM && !IMKIKIPHMNA && ADLKKFFAGDL())
			{
				HPPLKIJHNCK(zero);
				return;
			}
			LobbyPlatformJumpPlatform fOMFAONJJPG = NGJGPHIINMK(zero, DHMAPHBIDBM);
			DJFNJHIPCGL(fOMFAONJJPG);
		}
	}

	public void BCBFIPBDBGO(string LOFOELMBDBM, GameObject PJIBLJBPEAO)
	{
		ILLOMBHGPAJ.EDLJJHODPGI(LOFOELMBDBM, PJIBLJBPEAO);
	}

	public void HLBLKNNOKOO(Vector3 AMPIPOKGFDG, int PAPJDGEPNMB, float MICLJJNHJEA, Transform OJEBGDAMEPG = null)
	{
		GameObject gameObject = ILLOMBHGPAJ.EEHDNOKMDPB("explode");
		if (gameObject == null)
		{
			return;
		}
		LobbyPlatformJumpExplodeEffect component = gameObject.GetComponent<LobbyPlatformJumpExplodeEffect>();
		if (!(component == null))
		{
			if (OJEBGDAMEPG != null)
			{
				component.transform.parent = OJEBGDAMEPG;
			}
			else
			{
				component.transform.position = AMPIPOKGFDG;
			}
			component.LPGHBBNLIFA(PAPJDGEPNMB);
		}
	}
}

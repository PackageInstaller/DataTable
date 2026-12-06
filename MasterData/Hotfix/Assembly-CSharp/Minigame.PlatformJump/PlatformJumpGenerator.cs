using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace Minigame.PlatformJump;

public class PlatformJumpGenerator : MonoSingleton<PlatformJumpGenerator>
{
	public Sprite[] itemSprite;

	public PlatformJumpPlatform platformBase;

	public PlatformJumpItem itemBase;

	public PlatformJumpEnemy[] enemyBases;

	public PlatformJumpBullet bulletBase;

	public GameObject explodeEffect;

	public Transform platformParent;

	public Transform BossParent;

	private PlatformJumpObjBase EDFAKJLNBCB;

	private ONKDMFNPBJA ILLOMBHGPAJ = new ONKDMFNPBJA();

	private int CCFNJIAIHMB;

	public PlatformJumpLevelData data;

	private float DDHHHGAFCJN = -5f;

	private float PAJBDOAGNLG = 5f;

	private float EGPCNDNLPNI = 3f;

	private const int DAMPJDNOFCI = 20;

	private const int CFIMDBEDLPP = 10101;

	private Dictionary<int, int> IKOGBFDEELJ;

	private Dictionary<int, PlatformJumpPlatformGenerateData> LAHKJIPNIDE;

	private Dictionary<int, PlatformJumpItemData> OFBCMNKCFKF;

	private Dictionary<int, PlatformJumpEnemyData> LAFKIEDHIDE;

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

	private PlatformJumpGameController KAJNJMNGCPN;

	public List<PlatformJumpPlatform> bossLevelPlatforms;

	public List<PlatformJumpEnemy> bossLevelEnemys;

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

	public void NEBPBKDEKIM(PlatformJumpLevelData DMLAAAJAFLL)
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

	private Vector3 CAHPCJHPMAH(Vector3 HIBJHKBGELE)
	{
		float num = (BDEKIEHAGEC = Random.Range(data.platformGapMin, data.platformGapMax));
		return new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y + num, HIBJHKBGELE.z);
	}

	private PlatformJumpItem JIBJJELJPCO(PlatformJumpPlatform FOMFAONJJPG, int IHCHOJFOAAJ)
	{
		PlatformJumpItem component = ILLOMBHGPAJ.EEHDNOKMDPB("item").GetComponent<PlatformJumpItem>();
		PlatformJumpItemData oEDJAIAEONJ = OFBCMNKCFKF.get_Item(IHCHOJFOAAJ);
		component.AGBIEHDPONB(FOMFAONJJPG, oEDJAIAEONJ);
		return component;
	}

	private PlatformJumpPlatform NGJGPHIINMK(Vector3 HIBJHKBGELE, bool DHMAPHBIDBM)
	{
		PlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<PlatformJumpPlatform>();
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

	public void LPGHBBNLIFA(PlatformJumpLevelData DMLAAAJAFLL)
	{
		data = DMLAAAJAFLL;
		KAJNJMNGCPN = MonoSingleton<PlatformJumpGameController>.IMEHFOJFKKB;
		DDHHHGAFCJN = KAJNJMNGCPN.左侧边界;
		PAJBDOAGNLG = KAJNJMNGCPN.右侧边界;
		EGPCNDNLPNI = KAJNJMNGCPN.跳板宽度;
		for (int i = 0; i < KAJNJMNGCPN.初始生成跳板数量 * 3; i++)
		{
			PlatformJumpPlatform platformJumpPlatform = Object.Instantiate(platformBase, platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("platform", platformJumpPlatform.gameObject);
		}
		for (int j = 0; j < 20; j++)
		{
			GameObject bPNAMLNEDMJ = Object.Instantiate(explodeEffect, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("explode", bPNAMLNEDMJ);
		}
		for (int k = 0; k < KAJNJMNGCPN.初始生成跳板数量; k++)
		{
			PlatformJumpItem platformJumpItem = Object.Instantiate(itemBase, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("item", platformJumpItem.gameObject);
		}
		for (int l = 0; l < JDADBOKOJFM; l++)
		{
			PlatformJumpEnemy platformJumpEnemy = Object.Instantiate(enemyBases[0], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[0], platformJumpEnemy.gameObject);
		}
		for (int m = 0; m < JDADBOKOJFM; m++)
		{
			PlatformJumpEnemy platformJumpEnemy2 = Object.Instantiate(enemyBases[1], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[1], platformJumpEnemy2.gameObject);
		}
		for (int n = 0; n < JDADBOKOJFM; n++)
		{
			PlatformJumpEnemy platformJumpEnemy3 = Object.Instantiate(enemyBases[2], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[2], platformJumpEnemy3.gameObject);
		}
		for (int num = 0; num < JDADBOKOJFM; num++)
		{
			PlatformJumpEnemy platformJumpEnemy4 = Object.Instantiate(enemyBases[3], platformParent, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI(JOGPJFNHPIO[3], platformJumpEnemy4.gameObject);
		}
		for (int num2 = 0; num2 < 30; num2++)
		{
			PlatformJumpBullet platformJumpBullet = Object.Instantiate(bulletBase, transform, worldPositionStays: false);
			ILLOMBHGPAJ.EDLJJHODPGI("bullet", platformJumpBullet.gameObject);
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

	private void GJFMOGBKNIN(float OJODIONBPNM, PlatformJumpBossLevelInfo CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN == null)
		{
			return;
		}
		if (bossLevelPlatforms == null)
		{
			bossLevelPlatforms = new List<PlatformJumpPlatform>();
		}
		if (bossLevelEnemys == null)
		{
			bossLevelEnemys = new List<PlatformJumpEnemy>();
		}
		OJODIONBPNM = OJODIONBPNM - CBJNHMPKKCN.bottomObj.transform.localPosition.y + BDEKIEHAGEC;
		for (int i = 0; i < CBJNHMPKKCN.platforms.listArray.Count; i++)
		{
			PlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<PlatformJumpPlatform>();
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
				PlatformJumpItem oIAPNLFMIFI = JIBJJELJPCO(component, CBJNHMPKKCN.platforms.listArray.get_Item(i).bindItemid);
				component.PNNEKGCJJBJ(oIAPNLFMIFI);
			}
		}
		for (int j = 0; j < CBJNHMPKKCN.enemys.listArray.Count; j++)
		{
			int id2 = CBJNHMPKKCN.enemys.listArray.get_Item(j).id;
			PlatformJumpEnemyData platformJumpEnemyData = LAFKIEDHIDE.get_Item(id2);
			PlatformJumpEnemy component2 = ILLOMBHGPAJ.EEHDNOKMDPB(platformJumpEnemyData.NFOHNMBCPAM()).GetComponent<PlatformJumpEnemy>();
			component2.MPCNKJNKGOL(CBJNHMPKKCN.enemys.listArray.get_Item(j).obj.transform.localPosition + new Vector3(0f, OJODIONBPNM, 0f), platformJumpEnemyData, MGNILGCBLJM: true);
			bossLevelEnemys.Add(component2);
			if (platformJumpEnemyData.isBoss)
			{
				KAJNJMNGCPN.NDKDKNPIMDO(component2);
			}
		}
		KAJNJMNGCPN.bossScreenClampTop = OJODIONBPNM + CBJNHMPKKCN.topObj.transform.localPosition.y;
		KAJNJMNGCPN.bossScreenClampBottom = OJODIONBPNM;
	}

	private PlatformJumpPlatform PCJOMADJMIP(PlatformJumpEnemy LMCLLHKLKJH)
	{
		Vector3 vector = Vector3.down * 0.2f * LMCLLHKLKJH.enemyData.size;
		PlatformJumpPlatform component = ILLOMBHGPAJ.EEHDNOKMDPB("platform").GetComponent<PlatformJumpPlatform>();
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

	public override void OnDestroy()
	{
		IKOGBFDEELJ.Clear();
		LAHKJIPNIDE.Clear();
		MHOHKDAHMEH.Clear();
		base.OnDestroy();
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
			PlatformJumpPlatform fOMFAONJJPG = NGJGPHIINMK(zero, DHMAPHBIDBM);
			DJFNJHIPCGL(fOMFAONJJPG);
		}
	}

	private void DJFNJHIPCGL(PlatformJumpPlatform FOMFAONJJPG)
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
			PlatformJumpItem platformJumpItem = CHBAIBBNNHP(FOMFAONJJPG);
			if (platformJumpItem != null)
			{
				LDEHDNJLFFM = KAJNJMNGCPN.currentHeight;
				FOMFAONJJPG.PNNEKGCJJBJ(platformJumpItem);
			}
		}
	}

	public void CENIAMCNLJM()
	{
		for (int i = 0; i < KAJNJMNGCPN.初始生成跳板数量; i++)
		{
			GNEPCPGMMEH(i == 0, i <= 5);
		}
	}

	public void NJNHDKOAACI(PlatformJumpPlatform FOMFAONJJPG)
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

	internal PlatformJumpBullet CPCJGCGJNAI()
	{
		GameObject gameObject = ILLOMBHGPAJ.EEHDNOKMDPB("bullet");
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<PlatformJumpBullet>();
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

	private void KKDADKIEADA()
	{
		if (LAHKJIPNIDE == null)
		{
			LAHKJIPNIDE = new Dictionary<int, PlatformJumpPlatformGenerateData>();
			OFBCMNKCFKF = new Dictionary<int, PlatformJumpItemData>();
			LAFKIEDHIDE = new Dictionary<int, PlatformJumpEnemyData>();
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

	public void NMIEOHNBMIA(PlatformJumpLevelData DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.level_environment != 0)
		{
			IJLHNFNNGMB dataById = LKPKEOCIFAI.CFFJOKEMMPA.GetDataById(DMLAAAJAFLL.level_environment);
			if (dataById != null && dataById.BJHIGAPDGBP == 1)
			{
				KAJNJMNGCPN.player.HMNDEKEHPBD(PlatformJumpPlayerController.FBLDIOOAEJJ.fog);
			}
			else
			{
				KAJNJMNGCPN.player.HMNDEKEHPBD(PlatformJumpPlayerController.FBLDIOOAEJJ.None);
			}
		}
		else
		{
			KAJNJMNGCPN.player.HMNDEKEHPBD(PlatformJumpPlayerController.FBLDIOOAEJJ.None);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleLevelEnvironment, DMLAAAJAFLL.level_environment, null);
	}

	public void BCBFIPBDBGO(string LOFOELMBDBM, GameObject PJIBLJBPEAO)
	{
		ILLOMBHGPAJ.EDLJJHODPGI(LOFOELMBDBM, PJIBLJBPEAO);
	}

	public void HCNOEAJFMHO()
	{
		foreach (PlatformJumpPlatform bossLevelPlatform in bossLevelPlatforms)
		{
			if (bossLevelPlatform != null)
			{
				bossLevelPlatform.GEGMMJHKJMP(KOIOGLNOFPH: true);
			}
		}
		foreach (PlatformJumpEnemy bossLevelEnemy in bossLevelEnemys)
		{
			if (bossLevelEnemy != null)
			{
				bossLevelEnemy.ICNEAHCIBDP();
			}
		}
		bossLevelPlatforms.Clear();
		bossLevelEnemys.Clear();
	}

	public void HLBLKNNOKOO(Vector3 AMPIPOKGFDG, int PAPJDGEPNMB, float MICLJJNHJEA, Transform OJEBGDAMEPG = null)
	{
		GameObject gameObject = ILLOMBHGPAJ.EEHDNOKMDPB("explode");
		if (gameObject == null)
		{
			return;
		}
		PlatformJumpExplodeEffect component = gameObject.GetComponent<PlatformJumpExplodeEffect>();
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

	private PlatformJumpBossLevelInfo NEKAPAAJJKG(string LOFOELMBDBM)
	{
		Transform transform;
		if ((transform = BossParent.Find(LOFOELMBDBM)) != null)
		{
			return transform.GetComponent<PlatformJumpBossLevelInfo>();
		}
		return null;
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
			PlatformJumpEnemyData platformJumpEnemyData = LAFKIEDHIDE.get_Item(platformJumpEnemyGenerateData.id);
			PlatformJumpEnemy component = ILLOMBHGPAJ.EEHDNOKMDPB(platformJumpEnemyData.NFOHNMBCPAM()).GetComponent<PlatformJumpEnemy>();
			ALFLHHNCJJH = KAJNJMNGCPN.currentHeight;
			component.MPCNKJNKGOL(HIBJHKBGELE, platformJumpEnemyData);
			EDFAKJLNBCB = component;
			if (data.enemyMoveChance > 0 && Random.Range(0f, 1f) <= (float)data.enemyMoveChance / 100f)
			{
				component.EIADGGCAKNE(data.enemyMoveRange);
			}
			if (platformJumpEnemyData.bindToPlatform)
			{
				PCJOMADJMIP(component);
			}
		}
	}

	public PlatformJumpItemData AINIABHIFIP(List<uint> HFEFEINFMKI)
	{
		JPNPPPJIJEG = 0;
		int[] array = new int[data.itemIDList.Count];
		if (data != null && data.itemIDList != null)
		{
			int num = 0;
			for (int i = 0; i < data.itemIDList.Count; i++)
			{
				int id = data.itemIDList.get_Item(i).id;
				FEBJFBJDNHE dataById = LKPKEOCIFAI.LCLIHIBLPDC.GetDataById(id);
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

	private PlatformJumpItem CHBAIBBNNHP(PlatformJumpPlatform FOMFAONJJPG)
	{
		PlatformJumpItemGenerateData bKMAMMAFPCF = LELHKLEIGKG();
		return HHMKFKOOGKE(FOMFAONJJPG, bKMAMMAFPCF);
	}

	private PlatformJumpItem HHMKFKOOGKE(PlatformJumpPlatform FOMFAONJJPG, PlatformJumpItemGenerateData BKMAMMAFPCF)
	{
		if (BKMAMMAFPCF == null)
		{
			return null;
		}
		if (!OFBCMNKCFKF.ContainsKey(BKMAMMAFPCF.id))
		{
			return null;
		}
		PlatformJumpItem component = ILLOMBHGPAJ.EEHDNOKMDPB("item").GetComponent<PlatformJumpItem>();
		if (MCFDPPEAMOB.ContainsKey(BKMAMMAFPCF.id))
		{
			MCFDPPEAMOB.set_Item(BKMAMMAFPCF.id, KAJNJMNGCPN.currentHeight);
		}
		else
		{
			MCFDPPEAMOB.Add(BKMAMMAFPCF.id, KAJNJMNGCPN.currentHeight);
		}
		PlatformJumpItemData platformJumpItemData = OFBCMNKCFKF.get_Item(BKMAMMAFPCF.id);
		if (platformJumpItemData != null)
		{
			component.AGBIEHDPONB(FOMFAONJJPG, platformJumpItemData);
		}
		return component;
	}
}

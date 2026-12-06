using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Hocold;
using TarodevController;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class HocoldGameManager : MonoSingleton<HocoldGameManager>
{
	[CompilerGenerated]
	private sealed class ACMABBBNEDG : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HocoldGameManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public ACMABBBNEDG(int _003C_003E1__state)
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
			HocoldGameManager hocoldGameManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				hocoldGameManager.CDKKHNPDMDM();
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

	public string levelName = "Level1";

	public Vector2 mapStartingPos = new Vector2(-18.3f, -11.6f);

	public Transform nodeHolder;

	public bool isReverse;

	public static int levelID = 1;

	public bool isGameFinish;

	private List<HocoldSceneObjBase> KBEJMAGFJOK = new List<HocoldSceneObjBase>();

	public Volume volume;

	private int ENINKEINAOD = 15;

	private int OMHPCHFGAEC;

	private int KIHAIBAJJDJ = 2;

	private float KLMFIKHCLHL;

	public int currentLevelMapCol = 13;

	public int currentLevelMapRow = 3;

	private string PGJLPOKKNHB;

	private Vector2Int HGPJDIAPPIH = new Vector2Int(999, 999);

	[HideInInspector]
	public HocoldPlayerController player;

	private bool LIGNEHLDCCF;

	private bool POAJABDGCJN;

	private int BHCLPAOLNGP = 60;

	public bool isPause;

	public Dictionary<Vector2Int, HocoldLevelRes> loadedPrefabs;

	private Dictionary<int, UnityEngine.Object> HPCDFIBEKAO;

	private List<Vector2Int> ODMJAMNPOKF = new List<Vector2Int>();

	private float PHHKFCIGJLD => Singleton<JIMGANIOJPP>.Instance.PHHKFCIGJLD;

	private void IBOOFFGGPIM(int IHCHOJFOAAJ)
	{
		if (HPCDFIBEKAO.ContainsKey(IHCHOJFOAAJ))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HPCDFIBEKAO.get_Item(IHCHOJFOAAJ));
			HPCDFIBEKAO.Remove(IHCHOJFOAAJ);
		}
	}

	public void CMMGBJLJMID()
	{
		Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(NCJABDGBLHN(KMNAAPGGCOG()), LoadSceneMode.Single, null, null, (object o) =>
		{
		});
	}

	public static void HCPJMFNDCPO(int LBOHEPAFEBM)
	{
		levelID = LBOHEPAFEBM;
		switch (LBOHEPAFEBM)
		{
		case 1:
			Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<OBDEKFFEHOH>(OPAIOHOAACK.MiniGameHocold, NCJABDGBLHN(1));
			break;
		case 2:
			Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<OBDEKFFEHOH>(OPAIOHOAACK.MiniGameHocold, NCJABDGBLHN(2));
			break;
		case 3:
			Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<OBDEKFFEHOH>(OPAIOHOAACK.MiniGameHocold, NCJABDGBLHN(3));
			break;
		}
	}

	private void INPKMHJFCHO(Vector2Int HIBJHKBGELE)
	{
		if (!ODMJAMNPOKF.Contains(HIBJHKBGELE))
		{
			ODMJAMNPOKF.Add(HIBJHKBGELE);
		}
		loadedPrefabs.get_Item(HIBJHKBGELE).occupationCount++;
	}

	public void LJMGFBHBKLG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		player.ICNEAHCIBDP(OKLAGMDNAGO: true);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		CustomGrabPassFeature.SetNeedAddEffectPasses = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldFinishLevel, BIMOJHEAPMP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, IBDCOHPBJEK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldPause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(GMFEMMMMMKG.hocoldRebirth, LJMGFBHBKLG);
		Singleton<PDKHHKAIFPJ>.Instance.HHDHEEPJKHB();
		if (HPCDFIBEKAO != null)
		{
			foreach (UnityEngine.Object value in HPCDFIBEKAO.Values)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value);
			}
			HPCDFIBEKAO.Clear();
		}
		HPCDFIBEKAO = null;
		if (loadedPrefabs != null)
		{
			loadedPrefabs.Clear();
		}
		ODMJAMNPOKF.Clear();
	}

	public void GGAGBIPKDPB(HocoldSceneObjBase BPNAMLNEDMJ)
	{
		KBEJMAGFJOK.Add(BPNAMLNEDMJ);
	}

	private int KMNAAPGGCOG()
	{
		if (levelID >= 1 && levelID <= 3)
		{
			return levelID;
		}
		return 1;
	}

	private Vector2Int MMIBILDNDDC(Vector3 MJKKFAGFKPA)
	{
		int x = 0;
		int y = 0;
		for (int i = 0; i < currentLevelMapCol + 2; i++)
		{
			float num = mapStartingPos.x + KLMFIKHCLHL * (float)i;
			if (MJKKFAGFKPA.x < num)
			{
				x = i;
				break;
			}
		}
		for (int j = 0; j < currentLevelMapRow + 1; j++)
		{
			float num2 = mapStartingPos.y + KLMFIKHCLHL * (float)j;
			if (MJKKFAGFKPA.y < num2)
			{
				y = j;
				break;
			}
		}
		return new Vector2Int(x, y);
	}

	public void LPEIPNPHDDO()
	{
		CustomGrabPassFeature.SetNeedAddEffectPasses = false;
		EBCJIPKAPGO.CDBMPCFCPOC(EBCJIPKAPGO.FKLBLEGNADL.eHigh);
	}

	private void GOOMJBJECGM()
	{
		if (!(volume != null))
		{
			return;
		}
		for (int i = 0; i < volume.profile.components.Count; i++)
		{
			if (volume.profile.components.get_Item(i).GetType() == typeof(TemporalAntiAliasing) && volume.profile.components.get_Item(i).active)
			{
				volume.profile.components.get_Item(i).active = false;
				LIGNEHLDCCF = true;
			}
		}
	}

	private int IKGLCCPIDLH(Vector2Int HIBJHKBGELE)
	{
		return HIBJHKBGELE.x + HIBJHKBGELE.y * currentLevelMapCol;
	}

	private HocoldLevelRes KCJMJHEODBF(int IHCHOJFOAAJ)
	{
		Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.MPBGKBLILJK("MNgame_hocold/HocoldPackedRes/Scenne_Map/" + levelName + "/" + levelName + "_" + IHCHOJFOAAJ);
		if (sprite == null)
		{
			return null;
		}
		GameObject original = (GameObject)Singleton<JIHMNDGPNMF>.Instance.AGAKFHCPBKP("MNgame_hocold/HocoldPackedRes/Scenne_Map/base");
		if (!HPCDFIBEKAO.ContainsKey(IHCHOJFOAAJ))
		{
			HPCDFIBEKAO.Add(IHCHOJFOAAJ, sprite);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(original, nodeHolder);
		gameObject.GetComponent<SpriteRenderer>().sprite = sprite;
		return gameObject.GetComponent<HocoldLevelRes>();
	}

	private void IBDCOHPBJEK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<DKLFMKBIOFE>.Instance.NMMFDNLAALK(Singleton<DKLFMKBIOFE>.Instance.IGBHLKKABBM().IHCHOJFOAAJ);
	}

	private static string NCJABDGBLHN(int EEGAOJNOOBJ)
	{
		return EEGAOJNOOBJ switch
		{
			1 => "Assets/ArtsResource/MNgame/MNgame_hocold/HocoldPackedRes/Scenes_Hocold/Level1.unity", 
			2 => "Assets/ArtsResource/MNgame/MNgame_hocold/HocoldPackedRes/Scenes_Hocold/Level2.unity", 
			3 => "Assets/ArtsResource/MNgame/MNgame_hocold/HocoldPackedRes/Scenes_Hocold/Level3.unity", 
			_ => "Assets/ArtsResource/MNgame/MNgame_hocold/HocoldPackedRes/Scenes_Hocold/Level1.unity", 
		};
	}

	public void DHDBKGLOPBB(out int GNBNPIEHJCC, out int CHBGFJICCJB)
	{
		float oLMHBGDACFE = Singleton<JIMGANIOJPP>.Instance.FHHFMHNMCJK.CJKLBOBIHGA[levelID - 1].OLMHBGDACFE;
		GNBNPIEHJCC = Mathf.FloorToInt(oLMHBGDACFE);
		CHBGFJICCJB = Mathf.FloorToInt((oLMHBGDACFE - (float)GNBNPIEHJCC) * 100f);
	}

	[IteratorStateMachine(typeof(ACMABBBNEDG))]
	private IEnumerator OJNCCPMIAFN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ACMABBBNEDG(0)
		{
			_003C_003E4__this = this
		};
	}

	private void GFMOFMIMFFC()
	{
		Vector3 position = player.transform.position;
		Vector2Int vector2Int = MMIBILDNDDC(position);
		if (!(HGPJDIAPPIH == vector2Int))
		{
			PCNFGBBBDEJ(HGPJDIAPPIH, vector2Int);
			HGPJDIAPPIH = vector2Int;
		}
	}

	public void OADHCIKPGID(out int GNBNPIEHJCC, out int CHBGFJICCJB)
	{
		GNBNPIEHJCC = Mathf.FloorToInt(PHHKFCIGJLD);
		CHBGFJICCJB = Mathf.FloorToInt((PHHKFCIGJLD - (float)GNBNPIEHJCC) * 100f);
	}

	private void Start()
	{
		StartCoroutine(OJNCCPMIAFN());
	}

	public void BIMOJHEAPMP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!isGameFinish)
		{
			isGameFinish = true;
			player.isPaused = true;
			player.FKBEHNIDJED();
			if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				Singleton<JIMGANIOJPP>.Instance.GEKPDIKGOCN(PHHKFCIGJLD);
			}
			else
			{
				Singleton<JIMGANIOJPP>.Instance.GEKPDIKGOCN(PHHKFCIGJLD, OMLFDMBPECE: false);
			}
			KBEJMAGFJOK.Clear();
			CustomGrabPassFeature.SetNeedAddEffectPasses = false;
			EBCJIPKAPGO.CDBMPCFCPOC(HBCILHOPEGE());
			Application.targetFrameRate = EBCJIPKAPGO.OIGNLOMJACA();
		}
	}

	private void PCNFGBBBDEJ(Vector2Int NHLLDNKMFMG, Vector2Int JFDBEBMJNEE)
	{
		List<Vector2Int> list = new List<Vector2Int>();
		for (int i = -KIHAIBAJJDJ; i <= KIHAIBAJJDJ; i++)
		{
			for (int j = -KIHAIBAJJDJ; j <= KIHAIBAJJDJ; j++)
			{
				Vector2Int item = NHLLDNKMFMG + new Vector2Int(i, j);
				if (item.x >= 0 && item.y >= 0 && item.x <= currentLevelMapCol && item.y <= currentLevelMapCol)
				{
					list.Add(item);
				}
			}
		}
		for (int k = -KIHAIBAJJDJ; k <= KIHAIBAJJDJ; k++)
		{
			for (int l = -KIHAIBAJJDJ; l <= KIHAIBAJJDJ; l++)
			{
				Vector2Int vector2Int = JFDBEBMJNEE + new Vector2Int(k, l);
				if (vector2Int.x < 0 || vector2Int.y < 0 || vector2Int.x > currentLevelMapCol || vector2Int.y > currentLevelMapCol)
				{
					continue;
				}
				if (list.Contains(vector2Int))
				{
					list.Remove(vector2Int);
				}
				if (loadedPrefabs.ContainsKey(vector2Int))
				{
					if (loadedPrefabs.get_Item(vector2Int).occupationCount > 0)
					{
						loadedPrefabs.get_Item(vector2Int).occupationCount = 0;
					}
					continue;
				}
				int iHCHOJFOAAJ = IKGLCCPIDLH(vector2Int);
				HocoldLevelRes hocoldLevelRes = KCJMJHEODBF(iHCHOJFOAAJ);
				if (hocoldLevelRes != null)
				{
					hocoldLevelRes.transform.localPosition = new Vector3((float)vector2Int.x * 10.24f, (float)vector2Int.y * 10.24f, 0f);
					loadedPrefabs.set_Item(vector2Int, hocoldLevelRes);
				}
			}
		}
		for (int m = 0; m < ODMJAMNPOKF.Count; m++)
		{
			ODNLJGKDFBD(ODMJAMNPOKF.get_Item(m));
		}
		for (int n = 0; n < list.Count; n++)
		{
			if (loadedPrefabs.ContainsKey(list.get_Item(n)))
			{
				INPKMHJFCHO(list.get_Item(n));
			}
		}
	}

	public override void Awake()
	{
		base.Awake();
		loadedPrefabs = new Dictionary<Vector2Int, HocoldLevelRes>();
		HPCDFIBEKAO = new Dictionary<int, UnityEngine.Object>();
		Time.timeScale = 1f;
		if (player == null)
		{
			player = UnityEngine.Object.FindObjectOfType<HocoldPlayerController>();
		}
		if (volume == null)
		{
			volume = UnityEngine.Object.FindObjectOfType<Volume>();
		}
		Singleton<PDKHHKAIFPJ>.Instance.LPGHBBNLIFA();
		Singleton<JIMGANIOJPP>.Instance.CGHPFELKMFI(KMNAAPGGCOG());
		Singleton<BIBCPMMNDLB>.Instance.NBHMHMBKFDF("whatever");
		CustomGrabPassFeature.SetNeedAddEffectPasses = true;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(81);
		KCOBGBCGLMG kCOBGBCGLMG = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KCOBGBCGLMG>(LODPNJFOIBN.UIGravityJumpMainPanel);
		if (kCOBGBCGLMG == null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(81);
		}
		else
		{
			kCOBGBCGLMG.IBCNELFNJCB();
		}
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldPause, HJKBGIBHMPG);
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldRebirth, LJMGFBHBKLG);
		Singleton<MessageSystemEx>.Instance.AddListener(GMFEMMMMMKG.hocoldFinishLevel, BIMOJHEAPMP);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, IBDCOHPBJEK);
		KLMFIKHCLHL = 10.24f * nodeHolder.localScale.x;
		isGameFinish = false;
		GFMOFMIMFFC();
	}

	private EBCJIPKAPGO.FKLBLEGNADL HBCILHOPEGE()
	{
		return BHCLPAOLNGP switch
		{
			25 => EBCJIPKAPGO.FKLBLEGNADL.eTwentyFive, 
			30 => EBCJIPKAPGO.FKLBLEGNADL.eLow, 
			45 => EBCJIPKAPGO.FKLBLEGNADL.eFortyFive, 
			60 => EBCJIPKAPGO.FKLBLEGNADL.eHigh, 
			90 => EBCJIPKAPGO.FKLBLEGNADL.eNinety, 
			120 => EBCJIPKAPGO.FKLBLEGNADL.eOneHundredAndTwenty, 
			_ => EBCJIPKAPGO.FKLBLEGNADL.eLow, 
		};
	}

	public void BMDCAAENLAH()
	{
		foreach (HocoldSceneObjBase item in KBEJMAGFJOK)
		{
			if (item != null && item.gameObject != null)
			{
				item.HCMCIOCOFJI();
			}
		}
		player.IAKAPKJFOJJ();
		GFMOFMIMFFC();
	}

	private void CDKKHNPDMDM()
	{
		if (!POAJABDGCJN)
		{
			BHCLPAOLNGP = EBCJIPKAPGO.OIGNLOMJACA();
			if (Application.targetFrameRate > 60)
			{
				EBCJIPKAPGO.CDBMPCFCPOC(EBCJIPKAPGO.FKLBLEGNADL.eHigh, ACJEJGGOAJF: true);
				Application.targetFrameRate = EBCJIPKAPGO.OIGNLOMJACA();
			}
			POAJABDGCJN = true;
		}
	}

	private void Update()
	{
		if (!isGameFinish && !isPause)
		{
			if (player != null && !player.isDead)
			{
				Singleton<JIMGANIOJPP>.Instance.PHHKFCIGJLD += Time.deltaTime;
			}
			if (!LIGNEHLDCCF)
			{
				GOOMJBJECGM();
			}
			OMHPCHFGAEC++;
			if (OMHPCHFGAEC >= ENINKEINAOD)
			{
				GFMOFMIMFFC();
				OMHPCHFGAEC = 0;
			}
		}
	}

	private void ODNLJGKDFBD(Vector2Int HIBJHKBGELE)
	{
		ODMJAMNPOKF.Remove(HIBJHKBGELE);
		if (loadedPrefabs.get_Item(HIBJHKBGELE).occupationCount > 0)
		{
			UnityEngine.Object.Destroy(loadedPrefabs.get_Item(HIBJHKBGELE).gameObject);
			loadedPrefabs.Remove(HIBJHKBGELE);
			int iHCHOJFOAAJ = IKGLCCPIDLH(HIBJHKBGELE);
			IBOOFFGGPIM(iHCHOJFOAAJ);
		}
	}

	public void HJKBGIBHMPG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			isPause = true;
			if (player != null)
			{
				player.isPaused = true;
			}
		}
		else
		{
			isPause = false;
			if (player != null)
			{
				player.isPaused = false;
			}
		}
	}
}

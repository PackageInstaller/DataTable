using System;
using System.Collections.Generic;
using IWanna;
using UnityEngine;

public class MBBBKJALPHC
{
	public static MBBBKJALPHC IMEHFOJFKKB;

	public static Dictionary<JCBJLMJPPFG, string> PEJKOHBLJEI = new Dictionary<JCBJLMJPPFG, string>
	{
		{
			JCBJLMJPPFG.IWannaPlayer,
			"Assets/ConfigPrefab/IWanna/Actor/Player.prefab"
		},
		{
			JCBJLMJPPFG.IWannaWalker,
			"Assets/ConfigPrefab/IWanna/Actor/Walker.prefab"
		},
		{
			JCBJLMJPPFG.IWannaPortal,
			"Assets/ConfigPrefab/IWanna/Actor/Portal.prefab"
		},
		{
			JCBJLMJPPFG.IWannaSavePoint,
			"Assets/ConfigPrefab/IWanna/Actor/SavePoint.prefab"
		},
		{
			JCBJLMJPPFG.IWannaStartPoint,
			"Assets/ConfigPrefab/IWanna/Actor/StartPoint.prefab"
		},
		{
			JCBJLMJPPFG.IWannaMapTile,
			"Assets/ConfigPrefab/IWanna/Actor/MapTile_1.prefab"
		},
		{
			JCBJLMJPPFG.IWannaGold,
			"Assets/ConfigPrefab/IWanna/Actor/Gold.prefab"
		},
		{
			JCBJLMJPPFG.IWannaSpring,
			"Assets/ConfigPrefab/IWanna/Actor/Spring.prefab"
		},
		{
			JCBJLMJPPFG.IWannaSpikes,
			"Assets/ConfigPrefab/IWanna/Actor/Spikes.prefab"
		},
		{
			JCBJLMJPPFG.IWannaSignExit,
			"Assets/ConfigPrefab/IWanna/Actor/SignExit.prefab"
		},
		{
			JCBJLMJPPFG.IWannaTrigger,
			"Assets/ConfigPrefab/IWanna/Actor/TriggerActor.prefab"
		},
		{
			JCBJLMJPPFG.IWannaBomb,
			"Assets/ConfigPrefab/IWanna/Actor/Bomb.prefab"
		},
		{
			JCBJLMJPPFG.IWannaBullet,
			"Assets/ConfigPrefab/IWanna/Actor/Bullet.prefab"
		},
		{
			JCBJLMJPPFG.IWannaBulletBounce,
			"Assets/ConfigPrefab/IWanna/Actor/BulletBounce.prefab"
		},
		{
			JCBJLMJPPFG.IWannaTargetDummy,
			"Assets/ConfigPrefab/IWanna/Actor/TargetDummy.prefab"
		},
		{
			JCBJLMJPPFG.IWannaPlayerCamera,
			"Assets/ConfigPrefab/IWanna/Actor/PlayerCamera.prefab"
		},
		{
			JCBJLMJPPFG.IWannaStagePortal,
			"Assets/ConfigPrefab/IWanna/Actor/StagePortal.prefab"
		},
		{
			JCBJLMJPPFG.IWannaFakeMapTile,
			"Assets/ConfigPrefab/IWanna/Actor/FakeMapTile.prefab"
		},
		{
			JCBJLMJPPFG.IWannaArrow,
			"Assets/ConfigPrefab/IWanna/Actor/Arrow.prefab"
		},
		{
			JCBJLMJPPFG.IWannaVine,
			"Assets/ConfigPrefab/IWanna/Actor/Vine.prefab"
		},
		{
			JCBJLMJPPFG.IWannaEnv,
			"Assets/ConfigPrefab/IWanna/Actor/Env.prefab"
		},
		{
			JCBJLMJPPFG.IWannaConveyorBelt,
			"Assets/ConfigPrefab/IWanna/Actor/ConveyorBelt.prefab"
		},
		{
			JCBJLMJPPFG.IWannaLazer,
			"Assets/ConfigPrefab/IWanna/Actor/Lazer.prefab"
		}
	};

	private bool PKMOINEKCNC;

	private Dictionary<ulong, Actor> IBDJCFGGPEJ = new Dictionary<ulong, Actor>();

	private Dictionary<int, Actor> GILDFENEOFN = new Dictionary<int, Actor>();

	private Dictionary<JCBJLMJPPFG, HashSet<Actor>> EHBEPDIFOPH = new Dictionary<JCBJLMJPPFG, HashSet<Actor>>();

	private List<Actor> EOLOEBHNPHG = new List<Actor>();

	private bool MPPODPFAKAE;

	public ulong HAFBHPDPIPK;

	public bool BJOCDONIKOC
	{
		get
		{
			if (!MPPODPFAKAE && !IWannaPauseMask.GHPELHCOMMC)
			{
				return HHOCJFLHOLM.CMKHHKKCLCF();
			}
			return true;
		}
	}

	public void BPPPLLEIOLJ(Actor HLENOEFFOKD)
	{
		if (!EHBEPDIFOPH.ContainsKey(HLENOEFFOKD.DNHJLDIDFHK()))
		{
			EHBEPDIFOPH.Add(HLENOEFFOKD.DNHJLDIDFHK(), new HashSet<Actor>());
		}
		EHBEPDIFOPH.get_Item(HLENOEFFOKD.DNHJLDIDFHK()).Remove(HLENOEFFOKD);
		IBDJCFGGPEJ.Remove(HLENOEFFOKD.AMOIHKOCEAL());
		if (HLENOEFFOKD.FIPMGJMEIAC() != -1)
		{
			GILDFENEOFN.Remove(HLENOEFFOKD.FIPMGJMEIAC());
		}
	}

	public void FANBMNGPLKC(bool KCILNKKMMAA)
	{
		MPPODPFAKAE = KCILNKKMMAA;
	}

	public void BECDHHLDAPL()
	{
		if (!PKMOINEKCNC || BJOCDONIKOC)
		{
			return;
		}
		EOLOEBHNPHG.Clear();
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item in EHBEPDIFOPH)
		{
			foreach (Actor item2 in item.Value)
			{
				try
				{
					item2.BBNDBIJFBEP();
				}
				catch (Exception arg)
				{
					Debug.LogError($"Error: {arg}");
				}
			}
		}
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item3 in EHBEPDIFOPH)
		{
			foreach (Actor item4 in item3.Value)
			{
				item4.LIDAOPJEMCN().AKFPCPCLCHE();
				if (item4.LIDAOPJEMCN().ANJFLEAKJGD())
				{
					EOLOEBHNPHG.Add(item4);
				}
			}
		}
		foreach (Actor item5 in EOLOEBHNPHG)
		{
			JNIKCEBGAHE(item5.AMOIHKOCEAL());
		}
		EOLOEBHNPHG.Clear();
	}

	public Actor IOOEPIHMDFP(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, object LCHDHKPOFMB = null)
	{
		Actor component = FNOAEGPOJKD.GHHMGPGKEBD(PEJKOHBLJEI.get_Item(MOOIAKONNFG)).GetComponent<Actor>();
		component.NPDMGKJOMDO(HAFBHPDPIPK++, IMMJDDPMPDO, LCHDHKPOFMB);
		component.JONHPMCDECM();
		HBADCEFODGB(component);
		return component;
	}

	public static T JCOAMEFCCJG<T>(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, Transform NMMILDIJDLE, Vector3 OPADFCOKLIM, Vector3 NLEPJEHDPIN, Quaternion LLKOLAIIBDB, object LCHDHKPOFMB = null, bool KAKPGKPKHFL = false) where T : Actor
	{
		if (KAKPGKPKHFL)
		{
			return OGGIOACMLBM<T>(MOOIAKONNFG, IMMJDDPMPDO, NMMILDIJDLE, OPADFCOKLIM, NLEPJEHDPIN, LLKOLAIIBDB, LCHDHKPOFMB);
		}
		T val = IMEHFOJFKKB.IOOEPIHMDFP<T>(MOOIAKONNFG, IMMJDDPMPDO, LCHDHKPOFMB);
		if (val == null)
		{
			return null;
		}
		val.transform.parent = NMMILDIJDLE;
		val.transform.localPosition = OPADFCOKLIM;
		val.transform.localRotation = LLKOLAIIBDB;
		val.transform.localScale = NLEPJEHDPIN;
		return val;
	}

	public void FKBEHNIDJED()
	{
		PKMOINEKCNC = false;
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item in EHBEPDIFOPH)
		{
			item.Value.Clear();
		}
		EHBEPDIFOPH.Clear();
	}

	public void LPGHBBNLIFA()
	{
		PKMOINEKCNC = true;
	}

	public T IOOEPIHMDFP<T>(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, object LCHDHKPOFMB = null) where T : Actor
	{
		return IOOEPIHMDFP(MOOIAKONNFG, IMMJDDPMPDO, LCHDHKPOFMB) as T;
	}

	public void HBADCEFODGB(Actor HLENOEFFOKD)
	{
		if (!EHBEPDIFOPH.ContainsKey(HLENOEFFOKD.DNHJLDIDFHK()))
		{
			EHBEPDIFOPH.Add(HLENOEFFOKD.DNHJLDIDFHK(), new HashSet<Actor>());
		}
		EHBEPDIFOPH.get_Item(HLENOEFFOKD.DNHJLDIDFHK()).Add(HLENOEFFOKD);
		IBDJCFGGPEJ.Add(HLENOEFFOKD.AMOIHKOCEAL(), HLENOEFFOKD);
		if (HLENOEFFOKD.FIPMGJMEIAC() != -1)
		{
			GILDFENEOFN.Add(HLENOEFFOKD.FIPMGJMEIAC(), HLENOEFFOKD);
		}
	}

	public void OBGCFJLCNPG()
	{
		HashSet<Actor> hashSet = new HashSet<Actor>();
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item in EHBEPDIFOPH)
		{
			foreach (Actor item2 in item.Value)
			{
				hashSet.Add(item2);
			}
		}
		foreach (Actor item3 in hashSet)
		{
			JNIKCEBGAHE(item3.AMOIHKOCEAL());
		}
		hashSet.Clear();
		EHBEPDIFOPH.Clear();
		IBDJCFGGPEJ.Clear();
		GILDFENEOFN.Clear();
		HAFBHPDPIPK = 0uL;
	}

	public MBBBKJALPHC()
	{
		HAFBHPDPIPK = 0uL;
		IMEHFOJFKKB = this;
		LPGHBBNLIFA();
	}

	public T IHLMGPCNGDN<T>(int PNNMKIICJPD) where T : Actor
	{
		if (GILDFENEOFN.TryGetValue(PNNMKIICJPD, out var value))
		{
			return value as T;
		}
		return null;
	}

	public static T OGGIOACMLBM<T>(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, Transform NMMILDIJDLE, Vector3 OPADFCOKLIM, Vector3 NLEPJEHDPIN, Quaternion LLKOLAIIBDB, object LCHDHKPOFMB = null) where T : Actor
	{
		GameObject gameObject = FNOAEGPOJKD.GHHMGPGKEBD(PEJKOHBLJEI.get_Item(MOOIAKONNFG));
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.parent = NMMILDIJDLE;
		gameObject.transform.localPosition = OPADFCOKLIM;
		gameObject.transform.localRotation = LLKOLAIIBDB;
		gameObject.transform.localScale = NLEPJEHDPIN;
		return gameObject.GetComponent<T>();
	}

	public void JNIKCEBGAHE(ulong HAFBHPDPIPK)
	{
		Actor actor = IBDJCFGGPEJ.get_Item(HAFBHPDPIPK);
		BPPPLLEIOLJ(actor);
		actor.BMGOEFGHKCE();
		if (actor != null && actor.gameObject != null)
		{
			FNOAEGPOJKD.GCCMABMJBBD(actor.gameObject);
			UnityEngine.Object.Destroy(actor.gameObject);
		}
	}

	public T JCOAMEFCCJG<T>(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, Transform NMMILDIJDLE) where T : Actor
	{
		return JCOAMEFCCJG<T>(MOOIAKONNFG, IMMJDDPMPDO, NMMILDIJDLE, Vector3.zero, Vector3.one, Quaternion.identity);
	}

	public void CCBJPKCINHA()
	{
		if (!PKMOINEKCNC || BJOCDONIKOC)
		{
			return;
		}
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item in EHBEPDIFOPH)
		{
			foreach (Actor item2 in item.Value)
			{
				item2.EFILJIGOAIJ();
			}
		}
	}

	public HashSet<Actor> HHLOKJNMMKA(JCBJLMJPPFG MOOIAKONNFG)
	{
		if (EHBEPDIFOPH.TryGetValue(MOOIAKONNFG, out var value))
		{
			return value;
		}
		return null;
	}

	public Actor JCOAMEFCCJG(JCBJLMJPPFG MOOIAKONNFG, int IMMJDDPMPDO, Transform NMMILDIJDLE)
	{
		return JCOAMEFCCJG<Actor>(MOOIAKONNFG, IMMJDDPMPDO, NMMILDIJDLE, Vector3.zero, Vector3.one, Quaternion.identity);
	}

	public void OKLKJLAPMGP()
	{
		if (!PKMOINEKCNC || BJOCDONIKOC)
		{
			return;
		}
		EOLOEBHNPHG.Clear();
		foreach (KeyValuePair<JCBJLMJPPFG, HashSet<Actor>> item in EHBEPDIFOPH)
		{
			foreach (Actor item2 in item.Value)
			{
				EOLOEBHNPHG.Add(item2);
			}
		}
		foreach (Actor item3 in EOLOEBHNPHG)
		{
			try
			{
				item3?.EFNHGIIINCJ();
			}
			catch (Exception arg)
			{
				Debug.LogError($"Error: {arg}");
			}
		}
		EOLOEBHNPHG.Clear();
	}

	public T NFKMNGKIGNM<T>(ulong CIKJEHLNBCI) where T : Actor
	{
		if (IBDJCFGGPEJ.TryGetValue(CIKJEHLNBCI, out var value))
		{
			return value as T;
		}
		return null;
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Animancer;
using GF.DarKov;
using UnityEngine;

public class EOLMNLCODGP
{
	[SerializeField]
	private AnimancerComponent _animancer;

	[SerializeField]
	private List<LPENNPKINHK> _layers = new List<LPENNPKINHK>();

	private AnimancerClipsConfig FDGBHODJFFB;

	[CompilerGenerated]
	private int MBHLFODNBBE__BackingField = 3;

	public AnimancerComponent ILJANAJFKFK => _animancer;

	private bool JHPBPHNNDNB => _animancer != null;

	public AnimancerClipsConfig LCDCAKOGPLK => FDGBHODJFFB;

	public int MGGMMAJABIG
	{
		[CompilerGenerated]
		get
		{
			return MBHLFODNBBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MBHLFODNBBE__BackingField = value;
		}
	}

	public float EPKAICDLDAG(string LPDCEFFGEMM, string MBBGBFIJHPA, int DBCJOJGIAGB)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return 0f;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.EPKAICDLDAG(LPDCEFFGEMM, MBBGBFIJHPA) ?? 0f;
	}

	public void NPDMGKJOMDO(AnimancerComponent GCJJPBOHKPP, StateMachineData DHGIJNLENEO, AnimancerClipsConfig EDHCHPHENFC)
	{
		_animancer = GCJJPBOHKPP;
		FDGBHODJFFB = EDHCHPHENFC;
		if (GCJJPBOHKPP == null)
		{
			Debug.LogError("AnimancerComponent is NULL!");
			return;
		}
		if (DHGIJNLENEO == null)
		{
			LPENNPKINHK lPENNPKINHK = new LPENNPKINHK();
			_layers.Add(lPENNPKINHK);
			LayerData lJMABNJLPNL = new LayerData
			{
				layerIndex = 0,
				layerName = "Base Layer",
				defaultWeight = 1f,
				iKPass = false,
				avtarMask = null
			};
			lPENNPKINHK.NPDMGKJOMDO(_animancer, lJMABNJLPNL, EDHCHPHENFC);
			MGGMMAJABIG = LFEIGGAJONO("Play On Stand Layer", 0f, NBCNGFKBMFJ: false);
			return;
		}
		for (int i = 0; i < DHGIJNLENEO.layers.Count; i++)
		{
			LayerData layerData = DHGIJNLENEO.layers.get_Item(i);
			if (layerData != null)
			{
				LPENNPKINHK lPENNPKINHK2 = new LPENNPKINHK();
				_layers.Add(lPENNPKINHK2);
				lPENNPKINHK2.NPDMGKJOMDO(_animancer, layerData, EDHCHPHENFC);
			}
		}
		MGGMMAJABIG = LFEIGGAJONO("Play On Stand Layer", 0f, NBCNGFKBMFJ: false);
	}

	public void KIEMPIFANIN(int DBCJOJGIAGB, float HKBKMKOIBMD)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < _layers.Count)
		{
			_layers.get_Item(DBCJOJGIAGB)?.KIEMPIFANIN(HKBKMKOIBMD);
		}
	}

	public void PADJHECFOCO(string LOFOELMBDBM, int DBCJOJGIAGB, float IKALFBEIPAJ)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < _layers.Count)
		{
			_layers.get_Item(DBCJOJGIAGB)?.PADJHECFOCO(LOFOELMBDBM, IKALFBEIPAJ);
		}
	}

	public bool LMOAPHHMOAK(string LCHEENAAGGA, out TransitionAudioData KFLOCINDAAA)
	{
		if (FDGBHODJFFB != null)
		{
			return FDGBHODJFFB.NIDOADCNDKH(LCHEENAAGGA, out KFLOCINDAAA);
		}
		KFLOCINDAAA = null;
		return false;
	}

	public AnimancerState PADJHECFOCO(AnimancerState DCNCKLOKFJM, int DBCJOJGIAGB, float IKALFBEIPAJ)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return null;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.PADJHECFOCO(DCNCKLOKFJM, IKALFBEIPAJ);
	}

	public AnimancerState EFLNMFNCJEM(string LCHEENAAGGA, int DBCJOJGIAGB)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return null;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.EFLNMFNCJEM(LCHEENAAGGA);
	}

	public bool LAFFGEEDPEJ(string BJJOMCGHLOM, int DBCJOJGIAGB = 0)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return false;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.LAFFGEEDPEJ(BJJOMCGHLOM) ?? false;
	}

	public float BGEGKEHMHHO()
	{
		if (!(FDGBHODJFFB != null))
		{
			return 90f;
		}
		return FDGBHODJFFB.RotateAngle;
	}

	public bool MJHNAKGINED(string BJJOMCGHLOM, int DBCJOJGIAGB = 0)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return false;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.MJHNAKGINED(BJJOMCGHLOM) ?? false;
	}

	public float AMBHEKNMBLJ(string LOFOELMBDBM)
	{
		FDGBHODJFFB.HBILGNGBCIP(LOFOELMBDBM, out var PLDNADKNAIA);
		return PLDNADKNAIA?.MaximumDuration ?? 0f;
	}

	private int LFEIGGAJONO(string ILCCKGIIDBC, float AHHLPGBHKKH, bool NBCNGFKBMFJ)
	{
		if (_animancer == null)
		{
			return 3;
		}
		int count = _layers.Count;
		LPENNPKINHK lPENNPKINHK = new LPENNPKINHK();
		_layers.Add(lPENNPKINHK);
		lPENNPKINHK.NPDMGKJOMDO(_animancer, new LayerData
		{
			layerIndex = count,
			layerName = ILCCKGIIDBC,
			defaultWeight = AHHLPGBHKKH,
			iKPass = NBCNGFKBMFJ,
			avtarMask = null
		}, FDGBHODJFFB);
		KIEMPIFANIN(count, AHHLPGBHKKH);
		return count;
	}

	public void LHCOHJCEEJJ(int DBCJOJGIAGB, float HKBKMKOIBMD, float IKALFBEIPAJ)
	{
		if (DBCJOJGIAGB >= 0 && DBCJOJGIAGB < _layers.Count)
		{
			_layers.get_Item(DBCJOJGIAGB)?.LHCOHJCEEJJ(HKBKMKOIBMD, IKALFBEIPAJ);
		}
	}

	public float NJDDNGHAEDH(string LOFOELMBDBM)
	{
		return FDGBHODJFFB.KPHLGPELAPL(LOFOELMBDBM);
	}

	public void NOLOHKKKDAO(float PHLIBECGKMO)
	{
		_animancer.Evaluate(PHLIBECGKMO);
	}

	public bool OIGOFJGGCIM(int DBCJOJGIAGB = 0)
	{
		if (DBCJOJGIAGB < 0 || DBCJOJGIAGB >= _layers.Count)
		{
			return false;
		}
		return _layers.get_Item(DBCJOJGIAGB)?.OIGOFJGGCIM() ?? false;
	}
}

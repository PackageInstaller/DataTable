using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public class MDMCLGIIBFA
{
	[CompilerGenerated]
	private int KFKEFDHDNNB__BackingField;

	[CompilerGenerated]
	private string NDEICANDKON__BackingField;

	[CompilerGenerated]
	private UnityEngine.Object KAAIOCKNDFL__BackingField;

	public long OCIPEFDNGOB;

	private bool AHHJBKKHFJA = true;

	private bool DKBOOGPPDCO;

	private Task DIABMEGNBOI;

	private Action<MDMCLGIIBFA> KMDLCFMCDFJ;

	[CompilerGenerated]
	private int IBPGGEDCNIM__BackingField;

	public int DECAHODEMEC
	{
		[CompilerGenerated]
		get
		{
			return KFKEFDHDNNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKEFDHDNNB__BackingField = value;
		}
	}

	public string BELCOBHJFPH
	{
		[CompilerGenerated]
		get
		{
			return NDEICANDKON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NDEICANDKON__BackingField = value;
		}
	}

	public UnityEngine.Object AMIMLJBHABN
	{
		[CompilerGenerated]
		get
		{
			return KAAIOCKNDFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KAAIOCKNDFL__BackingField = value;
		}
	}

	public int CJFFAAECAPD
	{
		[CompilerGenerated]
		get
		{
			return IBPGGEDCNIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IBPGGEDCNIM__BackingField = value;
		}
	}

	public T EOOJPPCBNLE<T>() where T : UnityEngine.Object
	{
		CJFFAAECAPD++;
		AHHJBKKHFJA = true;
		if (EFPIIBJIGCB())
		{
			return (T)AMIMLJBHABN;
		}
		AMIMLJBHABN = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(BELCOBHJFPH);
		if (AMIMLJBHABN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("未能加载资源{0}", BELCOBHJFPH);
		}
		else
		{
			DECAHODEMEC = AMIMLJBHABN.GetInstanceID();
		}
		KMDLCFMCDFJ?.Invoke(this);
		return (T)AMIMLJBHABN;
	}

	public void DEAGFOOGAHP(bool MOOOGAHAPCN = false)
	{
		if (!MOOOGAHAPCN)
		{
			CJFFAAECAPD--;
			if (CJFFAAECAPD > 0)
			{
				return;
			}
		}
		CJFFAAECAPD = 0;
		AHHJBKKHFJA = false;
		DIABMEGNBOI = null;
		DKBOOGPPDCO = false;
		if (!(null == AMIMLJBHABN))
		{
			if (AMIMLJBHABN is RuntimeAnimatorController || AMIMLJBHABN is Mesh)
			{
				Debug.LogWarning("UnloadAsset:" + BELCOBHJFPH);
			}
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AMIMLJBHABN);
			AMIMLJBHABN = null;
		}
	}

	public MDMCLGIIBFA(string LJOKKHADJFE, Action<MDMCLGIIBFA> MKHDLMMIPJG = null)
	{
		BELCOBHJFPH = LJOKKHADJFE;
		KMDLCFMCDFJ = MKHDLMMIPJG;
		AMIMLJBHABN = null;
	}

	public async Task<T> GAJCAICABIB<T>() where T : UnityEngine.Object
	{
		CJFFAAECAPD++;
		AHHJBKKHFJA = true;
		if (EFPIIBJIGCB())
		{
			return (T)AMIMLJBHABN;
		}
		if (DIABMEGNBOI == null)
		{
			DIABMEGNBOI = global::LINPNEHOGID<T>.HKLHANAMGJN().HOHODDAMJKK(BELCOBHJFPH);
		}
		DKBOOGPPDCO = true;
		T val = await (Task<T>)DIABMEGNBOI;
		if (EFPIIBJIGCB())
		{
			if (val != AMIMLJBHABN)
			{
				ICGIBJMKKJL.JDBICMFCDPD("同步加载和异步加载同时执行 抛弃异步加载部分资源 AssetPath = " + BELCOBHJFPH);
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(val);
			}
		}
		else
		{
			AMIMLJBHABN = val;
		}
		DKBOOGPPDCO = false;
		DIABMEGNBOI = null;
		if (!AHHJBKKHFJA)
		{
			DEAGFOOGAHP();
			return null;
		}
		if (AMIMLJBHABN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("未能加载资源(async){0} refCount={1} available={2}", BELCOBHJFPH, CJFFAAECAPD, AHHJBKKHFJA);
		}
		else
		{
			DECAHODEMEC = AMIMLJBHABN.GetInstanceID();
		}
		KMDLCFMCDFJ?.Invoke(this);
		return (T)AMIMLJBHABN;
	}

	public bool EFPIIBJIGCB()
	{
		return null != AMIMLJBHABN;
	}
}

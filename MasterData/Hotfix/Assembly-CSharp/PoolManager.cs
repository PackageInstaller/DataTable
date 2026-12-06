using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CFBEDNELHAL
	{
		public PoolManager _003C_003E4__this;

		public PoolObject po;

		internal void IAGELELDIGA(object o)
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_000a: Invalid branch target*/;
		}

		public CFBEDNELHAL()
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

		internal void DKGJOFPEFEF(object o)
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_000a: Invalid branch target*/;
		}

		internal void CEEPAIMAFGD(object o)
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_000a: Invalid branch target*/;
		}

		internal void KKNLEFGOGLI(object o)
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
			/*Error near IL_000a: Invalid branch target*/;
		}
	}

	private static PoolManager BJNGHCLFJAL;

	private Dictionary<GMMGCJNJEAI, AANJPBIGDPM> NEMFIDANIPO = new Dictionary<GMMGCJNJEAI, AANJPBIGDPM>();

	[Header("[对象池信息，(运行时修改无效)]")]
	public PoolInfo[] poolInfo;

	private List<PoolObject> LGECKEPAHOJ = new List<PoolObject>();

	public static PoolManager IMEHFOJFKKB
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = new PoolManager();
			}
			return BJNGHCLFJAL;
		}
	}

	public Dictionary<GMMGCJNJEAI, AANJPBIGDPM> GDDOAJPJGFJ
	{
		get
		{
			return NEMFIDANIPO;
		}
		set
		{
			NEMFIDANIPO = value;
		}
	}

	private PoolManager()
	{
		BJNGHCLFJAL = this;
	}

	public void EGMMHOEHKJD(PoolObject IIMJMBHHALK)
	{
		if (!(IIMJMBHHALK == null))
		{
			switch (IIMJMBHHALK.PoolName)
			{
			case GMMGCJNJEAI.Poisoning:
				IIMJMBHHALK.GetComponent<EffectFade>()?.CCLCEKDNPIB();
				break;
			case GMMGCJNJEAI.PoisonEffect:
				IIMJMBHHALK.GetComponent<EffectFade>()?.CCLCEKDNPIB();
				break;
			case GMMGCJNJEAI.PalsyEffect:
				IIMJMBHHALK.GetComponent<EffectFade>()?.CCLCEKDNPIB();
				break;
			case GMMGCJNJEAI.WeakZone:
				IIMJMBHHALK.GetComponent<EffectFade>()?.CCLCEKDNPIB();
				break;
			case GMMGCJNJEAI.BoomEffect:
			case GMMGCJNJEAI.BoomSign:
				break;
			}
		}
	}

	public void EPEICKLAEAJ(PoolObject IIMJMBHHALK)
	{
		if (!(IIMJMBHHALK == null) && NEMFIDANIPO.ContainsKey(IIMJMBHHALK.PoolName))
		{
			AANJPBIGDPM aANJPBIGDPM = NEMFIDANIPO.get_Item(IIMJMBHHALK.PoolName);
			_ = IIMJMBHHALK == null;
			aANJPBIGDPM.JFICENFDKPJ(IIMJMBHHALK);
			LGECKEPAHOJ.Remove(IIMJMBHHALK);
		}
	}

	private void GHKHMOMJGGM()
	{
		for (int i = 0; i < poolInfo.Length; i++)
		{
			GMMGCJNJEAI poolName = poolInfo[i].poolName;
			if (poolName == GMMGCJNJEAI.None)
			{
				Debug.LogError($"Pool {i} does not have a name!");
			}
			for (int j = i + 1; j < poolInfo.Length; j++)
			{
				if (poolName.Equals(poolInfo[j].poolName))
				{
					Debug.LogError($"Pool {i} & {j} have the same name. Assign different names.");
				}
			}
		}
	}

	private void ENHAGOOINNB()
	{
		PoolInfo[] array = this.poolInfo;
		foreach (PoolInfo poolInfo in array)
		{
			AANJPBIGDPM value = new AANJPBIGDPM(poolInfo.poolName, poolInfo.prefab, poolInfo.poolSize, poolInfo.fixedSize);
			NEMFIDANIPO.set_Item(poolInfo.poolName, value);
		}
	}

	public void HAJMDLEBEEF()
	{
		for (int num = LGECKEPAHOJ.Count - 1; num >= 0; num--)
		{
			EPEICKLAEAJ(LGECKEPAHOJ.get_Item(num));
		}
	}

	private void HAHPNKPHLIB(GMMGCJNJEAI CJOLBDBFKHN)
	{
		if (CJOLBDBFKHN == GMMGCJNJEAI.None)
		{
			Debug.LogError($"Pool {CJOLBDBFKHN} does not have a name!");
		}
		for (int i = 0; i < poolInfo.Length; i++)
		{
			if (CJOLBDBFKHN.Equals(poolInfo[i].poolName))
			{
				Debug.LogError($"Pool {CJOLBDBFKHN} & {i} have the same name. Assign different names.");
			}
		}
	}

	public void LFODNPFGMBD()
	{
		LPGHBBNLIFA();
	}

	public void MNEFENCHGPA(PoolInfo IMCLMMBDHKF)
	{
		HAHPNKPHLIB(IMCLMMBDHKF.poolName);
		AANJPBIGDPM value = new AANJPBIGDPM(IMCLMMBDHKF.poolName, IMCLMMBDHKF.prefab, IMCLMMBDHKF.poolSize, IMCLMMBDHKF.fixedSize);
		NEMFIDANIPO.set_Item(IMCLMMBDHKF.poolName, value);
	}

	public PoolObject ENAJMIKHLCG(GMMGCJNJEAI CJOLBDBFKHN, Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		PoolObject poolObject = null;
		if (NEMFIDANIPO.ContainsKey(CJOLBDBFKHN))
		{
			poolObject = NEMFIDANIPO.get_Item(CJOLBDBFKHN).KOFBCFIJLFF(OPADFCOKLIM, LLKOLAIIBDB);
			if (!(poolObject == null))
			{
				LGECKEPAHOJ.Add(poolObject);
			}
		}
		else
		{
			Debug.LogError("Invalid pool name specified: " + CJOLBDBFKHN);
		}
		EGMMHOEHKJD(poolObject);
		return poolObject;
	}

	public void JFICENFDKPJ(PoolObject IIMJMBHHALK)
	{
		CFBEDNELHAL CS_0024_003C_003E8__locals8 = new CFBEDNELHAL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.po = IIMJMBHHALK;
		switch (CS_0024_003C_003E8__locals8.po.PoolName)
		{
		case GMMGCJNJEAI.Poisoning:
			CS_0024_003C_003E8__locals8.po.GetComponent<EffectFade>()?.KMMMELPMOIP((object o) =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
				/*Error near IL_000a: Invalid branch target*/;
			});
			break;
		case GMMGCJNJEAI.PoisonEffect:
			CS_0024_003C_003E8__locals8.po.GetComponent<EffectFade>()?.KMMMELPMOIP((object o) =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
				/*Error near IL_000a: Invalid branch target*/;
			});
			break;
		case GMMGCJNJEAI.PalsyEffect:
			CS_0024_003C_003E8__locals8.po.GetComponent<EffectFade>()?.KMMMELPMOIP((object o) =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
				/*Error near IL_000a: Invalid branch target*/;
			});
			break;
		case GMMGCJNJEAI.WeakZone:
			CS_0024_003C_003E8__locals8.po.GetComponent<EffectFade>()?.KMMMELPMOIP((object o) =>
			{
				//IL_0002: Unsupported input type for neg.
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				//IL_0009: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0004: Stack underflow*// (0 - /*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_000a: Stack underflow*/* (short)/*Error near IL_0009: Stack underflow*/;
				/*Error near IL_000a: Invalid branch target*/;
			});
			break;
		default:
			EPEICKLAEAJ(CS_0024_003C_003E8__locals8.po);
			break;
		}
	}

	public void LPGHBBNLIFA()
	{
		GHKHMOMJGGM();
		ENHAGOOINNB();
	}
}

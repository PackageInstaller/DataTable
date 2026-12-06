using System;
using System.Runtime.CompilerServices;
using DarkSpace;
using Framework.Model;
using GF2.Physics;
using LogEngine;
using UnityEngine;

public abstract class PHGABEONBPO
{
	public sealed class FDGKDNOLEMA
	{
		[CompilerGenerated]
		private bool FAHHDKNFNED__BackingField;

		public global::CPFGEBAMIBM<JHBBJCFBLBE, bool> MBJIFOLKHLB = new global::CPFGEBAMIBM<JHBBJCFBLBE, bool>();

		private PEOIFPFDCOL HNCCPIBLFHK;

		private readonly PHGABEONBPO[] EIADMLFDBIG = new PHGABEONBPO[4];

		public bool KKPDJFFLNOA
		{
			[CompilerGenerated]
			get
			{
				return FAHHDKNFNED__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FAHHDKNFNED__BackingField = value;
			}
		}

		public T GNMNDAMBMKB<T>(OJBOOLFJPHN DKAEPOJLGIC) where T : PHGABEONBPO
		{
			if (EIADMLFDBIG[(int)DKAEPOJLGIC] is T val && !val.KKPDJFFLNOA)
			{
				val.ACOFHICLMCP();
			}
			return EIADMLFDBIG[(int)DKAEPOJLGIC] as T;
		}

		public T HELNIJFBFBL<T>(bool GFAMPEJGMOO = false) where T : UnityEngine.Object
		{
			return HNCCPIBLFHK.HFDJAMHIMAA<T>(GFAMPEJGMOO);
		}

		private void MAGKHCLOIFE<T, TInterface, TArgs0>(T[] BFCOAEMHEOG, Action<TInterface, TArgs0> EKKHGACDHMG, TArgs0 FJOHFBDLKDH) where T : PHGABEONBPO
		{
			//Discarded unreachable code: IL_001a, IL_001f, IL_0036, IL_0039, IL_003b, IL_005e
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Invalid comparison between Unknown and I8
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_001f*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_0039*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xBE*/;
		}

		public void CCKPEHNMJFL()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (PHGABEONBPO element) =>
				{
					element?.CCKPEHNMJFL();
				});
			}
		}

		public void MFHMFNGOOHD<T>() where T : PHGABEONBPO, new()
		{
			if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OJBOOLFJPHN DADOPOJBBPO))
			{
				LoggerHelper.Error("组件注册失败 无法找到 DzMonoCompDefine 类型 = " + typeof(T).Name);
			}
			else
			{
				NFNHMOPHAJM<T>(DADOPOJBBPO);
			}
		}

		public void NPDMGKJOMDO(string LCHEENAAGGA)
		{
			if (!KKPDJFFLNOA)
			{
				PKHOAFBMKJM(LCHEENAAGGA);
				CDDMBCHHCNJ<KKKOHFJJMHL, ModelLgpBehaviour>();
				CDDMBCHHCNJ<JOFMHNMIHKO, Animator>();
				CDDMBCHHCNJ<OMBGDGCFJPF, Animator>();
				CDDMBCHHCNJ<HGGFJMJPJKF, RagdollMonitor>();
				KKPDJFFLNOA = true;
			}
		}

		public T IECHMPAGIGL<T>() where T : PHGABEONBPO, new()
		{
			if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OJBOOLFJPHN DADOPOJBBPO))
			{
				LoggerHelper.Error("组件注册失败 无法找到 DzMonoCompDefine 类型 = " + typeof(T).Name);
				return null;
			}
			int num = Convert.ToInt32(DADOPOJBBPO);
			if (EIADMLFDBIG[num] != null)
			{
				return EIADMLFDBIG[num] as T;
			}
			T val = new T();
			EIADMLFDBIG[num] = val;
			return val;
		}

		public void AAMLCIDCDHK(JHBBJCFBLBE BECKALBDEEP)
		{
			MBJIFOLKHLB?.KPOBJBNKLJP(BECKALBDEEP, NFHLFNJAIIO: false);
		}

		public void JJENGFGKMEE()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (PHGABEONBPO element) =>
				{
					element?.JJENGFGKMEE();
				});
			}
		}

		public void PKHOAFBMKJM(string LCHEENAAGGA)
		{
			HNCCPIBLFHK.PKHOAFBMKJM(LCHEENAAGGA);
		}

		public void ACOFHICLMCP()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (PHGABEONBPO element) =>
				{
					element?.ACOFHICLMCP();
				});
			}
		}

		public void CDDMBCHHCNJ<T, TMustType>() where T : PHGABEONBPO, new() where TMustType : UnityEngine.Object
		{
			if (HNCCPIBLFHK.CIDMEPDFGNC<TMustType>(out var _))
			{
				if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out OJBOOLFJPHN DADOPOJBBPO))
				{
					LoggerHelper.Error("组件注册失败 无法找到 DzMonoCompDefine 类型 = " + typeof(T).Name);
				}
				else
				{
					NFNHMOPHAJM<T>(DADOPOJBBPO);
				}
			}
		}

		private void MAGKHCLOIFE<T, TInterface>(T[] BFCOAEMHEOG, Action<TInterface> EKKHGACDHMG) where T : PHGABEONBPO
		{
			//Discarded unreachable code: IL_001a, IL_001f, IL_003b
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_001f*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Could not find block for branch target IL_003b*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xBB*/;
		}

		public FDGKDNOLEMA(DzEntityMono PPHCLIAOENL)
		{
			HNCCPIBLFHK = new PEOIFPFDCOL(PPHCLIAOENL);
		}

		public bool FAFIHCMNGNK<T>(out T EAPNOODLPDG) where T : UnityEngine.Object
		{
			return HNCCPIBLFHK.CIDMEPDFGNC<T>(out EAPNOODLPDG);
		}

		public T NFNHMOPHAJM<T>(OJBOOLFJPHN DKAEPOJLGIC) where T : PHGABEONBPO, new()
		{
			if (EIADMLFDBIG[(int)DKAEPOJLGIC] == null)
			{
				T val = IECHMPAGIGL<T>();
				val.NPDMGKJOMDO(HNCCPIBLFHK);
				val.ACOFHICLMCP();
				return val;
			}
			return EIADMLFDBIG[(int)DKAEPOJLGIC] as T;
		}
	}

	[CompilerGenerated]
	private bool FAHHDKNFNED__BackingField;

	protected PEOIFPFDCOL NMMOCLDOLIG;

	public bool KKPDJFFLNOA
	{
		[CompilerGenerated]
		get
		{
			return FAHHDKNFNED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAHHDKNFNED__BackingField = value;
		}
	}

	public bool LNCKFMKJHIK<T, TArgs0, TArgs1>(TArgs0 DGACDGAGGHE, TArgs1 JAEAJPOPOIN, Action<T, TArgs0, TArgs1> AMLKMOOBGGB) where T : UnityEngine.Object
	{
		if (!FDLOOLHKLAK())
		{
			return false;
		}
		if (!NMMOCLDOLIG.CIDMEPDFGNC<T>(out var EAPNOODLPDG))
		{
			ICGIBJMKKJL.HCACLDKOOCC("方法执行失败 无法在对象 Name = {0}中 找到 Type = {1} 的对象，请确认目标方法是否正确", NMMOCLDOLIG.MOLMKCBPIAH, typeof(T));
			return false;
		}
		AMLKMOOBGGB?.Invoke(EAPNOODLPDG, DGACDGAGGHE, JAEAJPOPOIN);
		return true;
	}

	public bool LNCKFMKJHIK<T, TArgs0, TArgs1, TArgs2>(TArgs0 DGACDGAGGHE, TArgs1 JAEAJPOPOIN, TArgs2 MIPEEHACPHH, Action<T, TArgs0, TArgs1, TArgs2> AMLKMOOBGGB) where T : UnityEngine.Object
	{
		if (!FDLOOLHKLAK())
		{
			return false;
		}
		if (!NMMOCLDOLIG.CIDMEPDFGNC<T>(out var EAPNOODLPDG))
		{
			ICGIBJMKKJL.HCACLDKOOCC("方法执行失败 无法在对象 Name = {0}中 找到 Type = {1} 的对象，请确认目标方法是否正确", NMMOCLDOLIG.MOLMKCBPIAH, typeof(T));
			return false;
		}
		AMLKMOOBGGB?.Invoke(EAPNOODLPDG, DGACDGAGGHE, JAEAJPOPOIN, MIPEEHACPHH);
		return true;
	}

	public bool FDLOOLHKLAK()
	{
		if (!KKPDJFFLNOA)
		{
			LoggerHelper.Error($"组件 = {GetType()} 还没有准备好");
			return false;
		}
		return true;
	}

	private bool ACOFHICLMCP()
	{
		KKPDJFFLNOA = ENJOHBDDLGM();
		return KKPDJFFLNOA;
	}

	private void NPDMGKJOMDO(PEOIFPFDCOL HNCCPIBLFHK)
	{
		NMMOCLDOLIG = HNCCPIBLFHK;
	}

	private void JJENGFGKMEE()
	{
		PMMCMFCDMEI();
	}

	protected virtual void PMMCMFCDMEI()
	{
	}

	protected virtual bool ENJOHBDDLGM()
	{
		return true;
	}

	protected PHGABEONBPO()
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

	protected virtual void FHCEJPHMDIK()
	{
	}

	private void CCKPEHNMJFL()
	{
		FHCEJPHMDIK();
	}

	public bool LNCKFMKJHIK<T, TArgs0>(TArgs0 DGACDGAGGHE, Action<T, TArgs0> AMLKMOOBGGB) where T : UnityEngine.Object
	{
		if (!FDLOOLHKLAK())
		{
			return false;
		}
		if (!NMMOCLDOLIG.CIDMEPDFGNC<T>(out var EAPNOODLPDG))
		{
			ICGIBJMKKJL.HCACLDKOOCC("方法执行失败 无法在对象 Name = {0}中 找到 Type = {1} 的对象，请确认目标方法是否正确", NMMOCLDOLIG.MOLMKCBPIAH, typeof(T));
			return false;
		}
		AMLKMOOBGGB?.Invoke(EAPNOODLPDG, DGACDGAGGHE);
		return true;
	}
}

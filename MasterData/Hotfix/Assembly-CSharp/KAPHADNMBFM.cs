using System;
using System.Runtime.CompilerServices;
using Animancer;
using Framework.Model;
using GF.DarKov.ECS;
using GF2.Physics;
using LogEngine;
using UnityEngine;
using UnityEngine.AI;

public abstract class KAPHADNMBFM
{
	public sealed class IMELKADGDBF
	{
		[CompilerGenerated]
		private bool FAHHDKNFNED__BackingField;

		public global::CPFGEBAMIBM<JHBBJCFBLBE, bool> MBJIFOLKHLB = new global::CPFGEBAMIBM<JHBBJCFBLBE, bool>();

		private PFGHDBEGFPM HNCCPIBLFHK;

		private readonly KAPHADNMBFM[] EIADMLFDBIG = new KAPHADNMBFM[4];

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

		public void CDDMBCHHCNJ<T, TMustType>() where T : KAPHADNMBFM, new() where TMustType : UnityEngine.Object
		{
			if (HNCCPIBLFHK.CIDMEPDFGNC<TMustType>(out var _))
			{
				if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out EFJLNFIEACH DADOPOJBBPO))
				{
					LoggerHelper.Error("组件注册失败 无法找到 DarKovMonoCompDefine 类型 = " + typeof(T).Name);
				}
				else
				{
					NFNHMOPHAJM<T>(DADOPOJBBPO);
				}
			}
		}

		public T GNMNDAMBMKB<T>(EFJLNFIEACH DKAEPOJLGIC) where T : KAPHADNMBFM
		{
			if (EIADMLFDBIG[(int)DKAEPOJLGIC] is T val && !val.KKPDJFFLNOA)
			{
				val.ACOFHICLMCP();
			}
			return EIADMLFDBIG[(int)DKAEPOJLGIC] as T;
		}

		public void ACOFHICLMCP()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (KAPHADNMBFM element) =>
				{
					element?.ACOFHICLMCP();
				});
			}
		}

		private void MAGKHCLOIFE<T, TInterface>(T[] BFCOAEMHEOG, Action<TInterface> EKKHGACDHMG) where T : KAPHADNMBFM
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

		public IMELKADGDBF(DarKovEntityMono PPHCLIAOENL)
		{
			HNCCPIBLFHK = new PFGHDBEGFPM(PPHCLIAOENL);
		}

		public T IECHMPAGIGL<T>() where T : KAPHADNMBFM, new()
		{
			if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out EFJLNFIEACH DADOPOJBBPO))
			{
				LoggerHelper.Error("组件注册失败 无法找到 DarKovMonoCompDefine 类型 = " + typeof(T).Name);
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

		public void NPDMGKJOMDO(ONLHGOEEJGA MHIOGFFOLIM)
		{
			if (!KKPDJFFLNOA)
			{
				NLACPMCGIJD(MHIOGFFOLIM);
				CDDMBCHHCNJ<GBNGPAHJFBK, ModelLgpBehaviour>();
				CDDMBCHHCNJ<EEPFACLAADJ, NavMeshAgent>();
				CDDMBCHHCNJ<BAGDELDIAIK, AnimancerComponent>();
				CDDMBCHHCNJ<EDHKKBONHBB, RagdollMonitor>();
				KKPDJFFLNOA = true;
			}
		}

		public T OOILMIGAKAN<T>(bool GFAMPEJGMOO = false) where T : UnityEngine.Object
		{
			return HNCCPIBLFHK.HFDJAMHIMAA<T>(GFAMPEJGMOO);
		}

		private void MAGKHCLOIFE<T, TInterface, TArgs0>(T[] BFCOAEMHEOG, Action<TInterface, TArgs0> EKKHGACDHMG, TArgs0 FJOHFBDLKDH) where T : KAPHADNMBFM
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

		public T NFNHMOPHAJM<T>(EFJLNFIEACH DKAEPOJLGIC) where T : KAPHADNMBFM, new()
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

		public void NLACPMCGIJD(ONLHGOEEJGA MHIOGFFOLIM)
		{
			HNCCPIBLFHK.KDNGOJBGBPC(MHIOGFFOLIM);
		}

		public void AAMLCIDCDHK(JHBBJCFBLBE BECKALBDEEP)
		{
			MBJIFOLKHLB?.KPOBJBNKLJP(BECKALBDEEP, NFHLFNJAIIO: false);
		}

		public void CCKPEHNMJFL()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (KAPHADNMBFM element) =>
				{
					element?.CCKPEHNMJFL();
				});
			}
		}

		public void JJENGFGKMEE()
		{
			if (EIADMLFDBIG != null)
			{
				MAGKHCLOIFE(EIADMLFDBIG, (KAPHADNMBFM element) =>
				{
					element?.JJENGFGKMEE();
				});
			}
		}

		public bool LOMCKNMCJFI<T>(out T EAPNOODLPDG) where T : UnityEngine.Object
		{
			return HNCCPIBLFHK.CIDMEPDFGNC<T>(out EAPNOODLPDG);
		}

		public void MFHMFNGOOHD<T>() where T : KAPHADNMBFM, new()
		{
			if (!DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out EFJLNFIEACH DADOPOJBBPO))
			{
				LoggerHelper.Error("组件注册失败 无法找到 DarKovMonoCompDefine 类型 = " + typeof(T).Name);
			}
			else
			{
				NFNHMOPHAJM<T>(DADOPOJBBPO);
			}
		}
	}

	[CompilerGenerated]
	private bool FAHHDKNFNED__BackingField;

	protected PFGHDBEGFPM NMMOCLDOLIG;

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

	protected KAPHADNMBFM()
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

	protected virtual bool ENJOHBDDLGM()
	{
		return true;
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

	protected virtual void PMMCMFCDMEI()
	{
	}

	private void NPDMGKJOMDO(PFGHDBEGFPM HNCCPIBLFHK)
	{
		NMMOCLDOLIG = HNCCPIBLFHK;
	}

	private bool ACOFHICLMCP()
	{
		KKPDJFFLNOA = ENJOHBDDLGM();
		return KKPDJFFLNOA;
	}

	protected virtual void FHCEJPHMDIK()
	{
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

	private void JJENGFGKMEE()
	{
		PMMCMFCDMEI();
	}

	private void CCKPEHNMJFL()
	{
		FHCEJPHMDIK();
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
}

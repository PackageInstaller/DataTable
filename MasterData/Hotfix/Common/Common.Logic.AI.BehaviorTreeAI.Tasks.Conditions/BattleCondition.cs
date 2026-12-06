using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;
using GF2.Data;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Conditions;

internal abstract class BattleCondition : Conditional
{
	private SharedBattleContext m_SharedBattleContext;

	private SharedBattleContext mChangedLogicContext;

	private SharedBattleRole m_SharedBattleRole;

	protected SharedBattleRole m_SubstituteOwner;

	private SharedAIDecideStaticCache m_SharedAIDecideStaticCache;

	protected MHDJPFEIAKO m_Context => mChangedLogicContext.Value ?? m_SharedBattleContext.Value;

	protected KPMGCBPIFBH m_BattleRole => m_SharedBattleRole.Value;

	protected KPMGCBPIFBH m_BattleOwner => m_SubstituteOwner.Value ?? m_BattleRole;

	protected GPOEOGAFKCK m_AIDecideStaticCache => m_SharedAIDecideStaticCache.Value;

	protected JHIPCCLDIPC mBattleField => (JHIPCCLDIPC)m_Context.EDAKGPGPHHA;

	public override void OnBehaviorRestart()
	{
		base.OnBehaviorRestart();
		m_SharedBattleContext = GetSharedValue<SharedBattleContext>("c_SharedBattleContext");
		m_SharedBattleRole = GetSharedValue<SharedBattleRole>("c_SharedBattleRole");
		m_SubstituteOwner = GetSharedValue<SharedBattleRole>("c_SharedBattleOwner");
		m_SharedAIDecideStaticCache = GetSharedValue<SharedAIDecideStaticCache>("c_SharedAIDecideStaticCache");
		mChangedLogicContext = GetSharedValue<SharedBattleContext>("c_sharedUseLogicContext");
	}

	protected unsafe T GetSharedValue<T>(string key) where T : SharedVariable
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	protected unsafe int GetRolePropertyValue(KPMGCBPIFBH roleInternal, DevelopProperty property1, DevelopProperty property2)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0013: Invalid comparison between Unknown and I8
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between I4 and Unknown
		//IL_0026: Invalid comparison between Unknown and I8
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c->IL002c: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ <= (int)checked((sbyte)/*Error near IL_0005: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0015: Stack underflow*/ > 4040376886897227294L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0017: Stack underflow*/ != /*Error near IL_0017: Stack underflow*/)
			{
				((sbyte[])/*Error near IL_0031: Stack underflow*/)[/*Error near IL_0031: Stack underflow*/] = (sbyte)/*Error near IL_0031: Stack underflow*/;
				if (/*Error near IL_0033: Stack underflow*/ <= /*Error near IL_0033: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0038: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003f: Stack underflow*/ > /*Error near IL_003f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0045: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0045: Read out of bounds.*/;
			}
			if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_001c: Stack underflow*/ < 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)(*(sbyte*)(nint)(/*Error near IL_001e: Stack underflow*/ / /*Error near IL_001e: Stack underflow*/)) >= (int)/*Error near IL_001f: ldloca 54 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ != /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0028: Stack underflow*/ < (long)(ulong)/*Error near IL_0026: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002a: Stack underflow*/ < /*Error near IL_002a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_002c: Stack underflow*/+ 5;
		}
		if ((int)/*Error near IL_0031: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0033: Stack underflow*/ <= /*Error near IL_0033: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0038: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_003d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_003f: Stack underflow*/ > /*Error near IL_003f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0044: Stack underflow*/ <= /*Error near IL_0044: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0045: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0045: Read out of bounds.*/;
	}

	protected KPMGCBPIFBH GetBattleObject(Unique uid)
	{
		return m_Context.JEMNLBHCIAK.IDHPIPJFOED.DNBBMBFIJIP(uid);
	}
}

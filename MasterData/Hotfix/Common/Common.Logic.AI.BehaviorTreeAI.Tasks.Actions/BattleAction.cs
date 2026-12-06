using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Common.Logic.AI.BehaviorTreeAI.Tasks.Variables;
using GF2.Battle.Meta;

namespace Common.Logic.AI.BehaviorTreeAI.Tasks.Actions;

internal abstract class BattleAction : Action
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

	protected KPMGCBPIFBH GetBattleObject(Unique uid)
	{
		return mBattleField.IDHPIPJFOED.DNBBMBFIJIP(uid);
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
}

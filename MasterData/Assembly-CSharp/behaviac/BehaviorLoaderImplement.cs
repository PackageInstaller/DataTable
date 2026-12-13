using System.Collections;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using ProjectU.BT;

namespace behaviac;

public class BehaviorLoaderImplement : BehaviorLoader
{
	private class CMethod_behaviac_Agent_VectorAdd : CAgentMethodVoidBase
	{
		private IInstanceMember _0024a;

		private IInstanceMember _0024A;

		public CMethod_behaviac_Agent_VectorAdd()
		{
		}

		public CMethod_behaviac_Agent_VectorAdd(CMethod_behaviac_Agent_VectorAdd _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_behaviac_Agent_VectorAdd(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024a = AgentMeta._0024UB<IList>(_1[0]);
			_0024A = AgentMeta._0024UB<object>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			Agent.VectorAdd((IList)_0024a._0024RTc(_1), _0024A._0024RTc(_1));
		}
	}

	private class CMethod_behaviac_Agent_VectorClear : CAgentMethodVoidBase
	{
		private IInstanceMember _0024b;

		public CMethod_behaviac_Agent_VectorClear()
		{
		}

		public CMethod_behaviac_Agent_VectorClear(CMethod_behaviac_Agent_VectorClear _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_behaviac_Agent_VectorClear(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024b = AgentMeta._0024UB<IList>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			Agent.VectorClear((IList)_0024b._0024RTc(_1));
		}
	}

	private class CMethod_behaviac_Agent_VectorContains : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024B;

		private IInstanceMember _0024c;

		public CMethod_behaviac_Agent_VectorContains()
		{
		}

		public CMethod_behaviac_Agent_VectorContains(CMethod_behaviac_Agent_VectorContains _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_behaviac_Agent_VectorContains(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024B = AgentMeta._0024UB<IList>(_1[0]);
			_0024c = AgentMeta._0024UB<object>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			Agent.VectorContains((IList)_0024B._0024RTc(_1), _0024c._0024RTc(_1));
		}

		public override bool _0024nTc(Agent _1)
		{
			return Agent.VectorContains((IList)_0024B._0024RTc(_1), _0024c._0024RTc(_1));
		}
	}

	private class CMethod_behaviac_Agent_VectorLength : CAgentMethodBase<int>
	{
		private IInstanceMember _0024C;

		public CMethod_behaviac_Agent_VectorLength()
		{
		}

		public CMethod_behaviac_Agent_VectorLength(CMethod_behaviac_Agent_VectorLength _1)
			: base((CAgentMethodBase<int>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_behaviac_Agent_VectorLength(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024C = AgentMeta._0024UB<IList>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			Agent.VectorLength((IList)_0024C._0024RTc(_1));
		}

		public override int _0024nTc(Agent _1)
		{
			return Agent.VectorLength((IList)_0024C._0024RTc(_1));
		}
	}

	private class CMethod_behaviac_Agent_VectorRemove : CAgentMethodVoidBase
	{
		private IInstanceMember _0024d;

		private IInstanceMember _0024D;

		public CMethod_behaviac_Agent_VectorRemove()
		{
		}

		public CMethod_behaviac_Agent_VectorRemove(CMethod_behaviac_Agent_VectorRemove _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_behaviac_Agent_VectorRemove(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024d = AgentMeta._0024UB<IList>(_1[0]);
			_0024D = AgentMeta._0024UB<object>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			Agent.VectorRemove((IList)_0024d._0024RTc(_1), _0024D._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024e;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024e = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024e._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorHealthPercentLowest(ref _2);
			_0024e._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024E;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024E = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024E._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByHealthPercentHighest(ref _2);
			_0024E._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024f;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024f = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024f._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(ref _2);
			_0024f._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024F;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024F = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024F._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref _2);
			_0024F._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024g;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024g = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024g._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref _2);
			_0024g._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024G;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024G = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024G._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsCountMax(ref _2);
			_0024G._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<int> _0024h;

		private CInstanceMember<List<SkillCastPreview>> _0024H;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024h = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024H = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024H._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(_0024h._0024XTc(_1), ref _2);
			_0024H._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024i;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024i = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024i._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref _2);
			_0024i._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024I;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024I = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024I._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsCountMin(ref _2);
			_0024I._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024j;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024j = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024j._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorHpValueMin(ref _2);
			_0024j._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024J;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024J = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024J._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorHpValueMax(ref _2);
			_0024J._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024k;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024k = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024k._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorSpiritAttackHighest(ref _2);
			_0024k._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024K;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024K = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024K._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorArmorLowest(ref _2);
			_0024K._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024l;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024l = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024l._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorArmorHighest(ref _2);
			_0024l._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024L;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024L = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024L._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorAttackHighest(ref _2);
			_0024L._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024m;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024m = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024m._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorDistanceShortest(ref _2);
			_0024m._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024M;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024M = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024M._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorDistanceLongest(ref _2);
			_0024M._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024n;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024n = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024n._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorPhysicAttackHighest(ref _2);
			_0024n._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024N;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024N = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024N._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorDebuffCountMax(ref _2);
			_0024N._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024o;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024o = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024o._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorBuffCountMax(ref _2);
			_0024o._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024O;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024O = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024O._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorRestraint(ref _2);
			_0024O._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024p;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024p = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024p._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsNotSelf(ref _2);
			_0024p._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024P;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024P = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024P._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref _2);
			_0024P._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024q;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024q = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024q._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByExceptSelf(ref _2);
			_0024q._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024Q;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024Q = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024Q._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySpecialRestraint(ref _2);
			_0024Q._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024r;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024r = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024r._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref _2);
			_0024r._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024R;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024R = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024R._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref _2);
			_0024R._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie : CAgentMethodVoidBase
	{
		private CInstanceMember<int> _0024s;

		private CInstanceMember<List<SkillCastPreview>> _0024S;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024s = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024S = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024S._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridExistsFacilitie(_0024s._0024XTc(_1), ref _2);
			_0024S._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024t;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024t = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024t._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref _2);
			_0024t._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024T;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024T = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024T._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref _2);
			_0024T._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024u;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024u = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024u._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref _2);
			_0024u._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024U;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024U = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024U._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref _2);
			_0024U._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024v;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024v = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024v._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref _2);
			_0024v._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024V;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024V = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024V._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref _2);
			_0024V._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024w;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024w = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024w._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByNonFightBack(ref _2);
			_0024w._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024W;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024W = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024W._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByNonActorRestraint(ref _2);
			_0024W._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor : CAgentMethodVoidBase
	{
		private CInstanceMember<List<SkillCastPreview>> _0024x;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024x = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024x._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref _2);
			_0024x._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor : CAgentMethodBase<bool>
	{
		private CInstanceMember<List<SkillCastPreview>> _0024X;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024X = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024X._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref _2);
			_0024X._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024X._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref _2);
			_0024X._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor : CAgentMethodBase<bool>
	{
		private CInstanceMember<List<SkillCastPreview>> _0024y;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024y = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024y._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref _2);
			_0024y._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024y._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref _2);
			_0024y._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes : CAgentMethodVoidBase
	{
		private CInstanceMember<List<CareerType>> _0024Y;

		private CInstanceMember<List<SkillCastPreview>> _0024z;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024Y = (CInstanceMember<List<CareerType>>)AgentMeta._0024UB<List<CareerType>>(_1[0]);
			_0024z = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024z._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByCareerTypes(_0024Y._0024XTc(_1), ref _2);
			_0024z._0024sTc(_1, _2);
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId : CAgentMethodBase<int>
	{
		private IInstanceMember _0024Z;

		public CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId(CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId _1)
			: base((CAgentMethodBase<int>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024Z = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).GetSkillId((ActorSkillBase)_0024Z._0024RTc(_1));
		}

		public override int _0024nTc(Agent _1)
		{
			return ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).GetSkillId((ActorSkillBase)_0024Z._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag : CAgentMethodBase<AITargetFlag>
	{
		private IInstanceMember _0024aA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag(CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag _1)
			: base((CAgentMethodBase<AITargetFlag>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024aA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).GetSkillAITargetFlag((ActorSkillBase)_0024aA._0024RTc(_1));
		}

		public override AITargetFlag _0024nTc(Agent _1)
		{
			return ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).GetSkillAITargetFlag((ActorSkillBase)_0024aA._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor : CAgentMethodBase<bool>
	{
		private CInstanceMember<bool> _0024AA;

		private CInstanceMember<List<SkillCastPreview>> _0024bA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024AA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[0]);
			_0024bA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024bA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByKillActor(_0024AA._0024XTc(_1), ref _2);
			_0024bA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024bA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByKillActor(_0024AA._0024XTc(_1), ref _2);
			_0024bA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill : CAgentMethodBase<bool>
	{
		private CInstanceMember<bool> _0024BA;

		private CInstanceMember<List<SkillCastPreview>> _0024cA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024BA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[0]);
			_0024cA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024cA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsCoolDownSkill(_0024BA._0024XTc(_1), ref _2);
			_0024cA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024cA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsCoolDownSkill(_0024BA._0024XTc(_1), ref _2);
			_0024cA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff : CAgentMethodBase<bool>
	{
		private CInstanceMember<bool> _0024CA;

		private CInstanceMember<List<SkillCastPreview>> _0024dA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024CA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[0]);
			_0024dA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024dA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsDebuff(_0024CA._0024XTc(_1), ref _2);
			_0024dA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024dA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsDebuff(_0024CA._0024XTc(_1), ref _2);
			_0024dA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff : CAgentMethodBase<bool>
	{
		private CInstanceMember<bool> _0024DA;

		private CInstanceMember<List<SkillCastPreview>> _0024eA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024DA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[0]);
			_0024eA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024eA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsBuff(_0024DA._0024XTc(_1), ref _2);
			_0024eA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024eA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorExistsBuff(_0024DA._0024XTc(_1), ref _2);
			_0024eA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024EA;

		private CInstanceMember<bool> _0024fA;

		private CInstanceMember<List<SkillCastPreview>> _0024FA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024EA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024fA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024FA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024FA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(_0024EA._0024XTc(_1), _0024fA._0024XTc(_1), ref _2);
			_0024FA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024FA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(_0024EA._0024XTc(_1), _0024fA._0024XTc(_1), ref _2);
			_0024FA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024gA;

		private CInstanceMember<bool> _0024GA;

		private CInstanceMember<List<SkillCastPreview>> _0024hA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024gA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024GA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024hA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024hA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorCountGreaterThan(_0024gA._0024XTc(_1), _0024GA._0024XTc(_1), ref _2);
			_0024hA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024hA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorCountGreaterThan(_0024gA._0024XTc(_1), _0024GA._0024XTc(_1), ref _2);
			_0024hA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024HA;

		private CInstanceMember<bool> _0024iA;

		private CInstanceMember<List<SkillCastPreview>> _0024IA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024HA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024iA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024IA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024IA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(_0024HA._0024XTc(_1), _0024iA._0024XTc(_1), ref _2);
			_0024IA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024IA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(_0024HA._0024XTc(_1), _0024iA._0024XTc(_1), ref _2);
			_0024IA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024jA;

		private CInstanceMember<bool> _0024JA;

		private CInstanceMember<List<SkillCastPreview>> _0024kA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024jA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024JA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024kA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024kA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(_0024jA._0024XTc(_1), _0024JA._0024XTc(_1), ref _2);
			_0024kA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024kA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(_0024jA._0024XTc(_1), _0024JA._0024XTc(_1), ref _2);
			_0024kA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024KA;

		private CInstanceMember<bool> _0024lA;

		private CInstanceMember<List<SkillCastPreview>> _0024LA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024KA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024lA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024LA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024LA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(_0024KA._0024XTc(_1), _0024lA._0024XTc(_1), ref _2);
			_0024LA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024LA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(_0024KA._0024XTc(_1), _0024lA._0024XTc(_1), ref _2);
			_0024LA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess : CAgentMethodBase<bool>
	{
		private CInstanceMember<bool> _0024mA;

		private CInstanceMember<int> _0024MA;

		private CInstanceMember<List<SkillCastPreview>> _0024nA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024mA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[0]);
			_0024MA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[1]);
			_0024nA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024nA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsCountLess(_0024mA._0024XTc(_1), _0024MA._0024XTc(_1), ref _2);
			_0024nA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024nA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorsCountLess(_0024mA._0024XTc(_1), _0024MA._0024XTc(_1), ref _2);
			_0024nA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024NA;

		private CInstanceMember<SkillGroup> _0024oA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup(CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024NA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
			_0024oA = (CInstanceMember<SkillGroup>)AgentMeta._0024UB<SkillGroup>(_1[1]);
		}

		public override void _0024MTc(Agent _1)
		{
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).IsSkillGroup((ActorSkillBase)_0024NA._0024RTc(_1), _0024oA._0024XTc(_1));
		}

		public override bool _0024nTc(Agent _1)
		{
			return ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).IsSkillGroup((ActorSkillBase)_0024NA._0024RTc(_1), _0024oA._0024XTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024OA;

		private CInstanceMember<int> _0024pA;

		private CInstanceMember<bool> _0024PA;

		private CInstanceMember<List<SkillCastPreview>> _0024qA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024OA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024pA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[1]);
			_0024PA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[2]);
			_0024qA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[3]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024qA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(_0024OA._0024XTc(_1), _0024pA._0024XTc(_1), _0024PA._0024XTc(_1), ref _2);
			_0024qA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024qA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(_0024OA._0024XTc(_1), _0024pA._0024XTc(_1), _0024PA._0024XTc(_1), ref _2);
			_0024qA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess : CAgentMethodBase<bool>
	{
		private CInstanceMember<int> _0024QA;

		private CInstanceMember<bool> _0024rA;

		private CInstanceMember<List<SkillCastPreview>> _0024RA;

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess()
		{
		}

		public CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess(CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024QA = (CInstanceMember<int>)AgentMeta._0024UB<int>(_1[0]);
			_0024rA = (CInstanceMember<bool>)AgentMeta._0024UB<bool>(_1[1]);
			_0024RA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024RA._0024XTc(_1);
			((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorHealthPercentLess(_0024QA._0024XTc(_1), _0024rA._0024XTc(_1), ref _2);
			_0024RA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024RA._0024XTc(_1);
			bool result = ((CastSkillAIAgent)Utils._0024eC(_1, _instance)).FilterSkillCastPreviewsByActorHealthPercentLess(_0024QA._0024XTc(_1), _0024rA._0024XTc(_1), ref _2);
			_0024RA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024sA;

		public CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra(CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024sA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024sA._0024RTc(_1);
			((AIAgent)Utils._0024eC(_1, _instance)).GetNextSkillByExtra(ref _2);
			_0024sA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024sA._0024RTc(_1);
			bool nextSkillByExtra = ((AIAgent)Utils._0024eC(_1, _instance)).GetNextSkillByExtra(ref _2);
			_0024sA._0024sTc(_1, _2);
			return nextSkillByExtra;
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024SA;

		public CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll(CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024SA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024SA._0024RTc(_1);
			((AIAgent)Utils._0024eC(_1, _instance)).GetNextSkillByAll(ref _2);
			_0024SA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024SA._0024RTc(_1);
			bool nextSkillByAll = ((AIAgent)Utils._0024eC(_1, _instance)).GetNextSkillByAll(ref _2);
			_0024SA._0024sTc(_1, _2);
			return nextSkillByAll;
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd : CAgentMethodVoidBase
	{
		private IInstanceMember _0024tA;

		public CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd(CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd _1)
			: base(_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024tA = AgentMeta._0024UB<BattleGrid>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((AIAgent)Utils._0024eC(_1, _instance)).GenerateWaitCmd((BattleGrid)_0024tA._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_CanCastSkill : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024TA;

		private IInstanceMember _0024uA;

		private IInstanceMember _0024UA;

		private CInstanceMember<List<BattleActorChar>> _0024vA;

		private CInstanceMember<List<SkillCastPreview>> _0024VA;

		public CMethod_ProjectU_BT_AIAgent_CanCastSkill()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_CanCastSkill(CMethod_ProjectU_BT_AIAgent_CanCastSkill _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_CanCastSkill(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024TA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
			_0024uA = AgentMeta._0024UB<BattleGrid>(_1[1]);
			_0024UA = AgentMeta._0024UB<BattleActorChar>(_1[2]);
			_0024vA = (CInstanceMember<List<BattleActorChar>>)AgentMeta._0024UB<List<BattleActorChar>>(_1[3]);
			_0024VA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[4]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024VA._0024XTc(_1);
			((AIAgent)Utils._0024eC(_1, _instance)).CanCastSkill((ActorSkillBase)_0024TA._0024RTc(_1), (BattleGrid)_0024uA._0024RTc(_1), (BattleActorChar)_0024UA._0024RTc(_1), _0024vA._0024XTc(_1), ref _2);
			_0024VA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024VA._0024XTc(_1);
			bool result = ((AIAgent)Utils._0024eC(_1, _instance)).CanCastSkill((ActorSkillBase)_0024TA._0024RTc(_1), (BattleGrid)_0024uA._0024RTc(_1), (BattleActorChar)_0024UA._0024RTc(_1), _0024vA._0024XTc(_1), ref _2);
			_0024VA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_Move2DestActor : CAgentMethodBase<BattleGrid>
	{
		private IInstanceMember _0024wA;

		public CMethod_ProjectU_BT_AIAgent_Move2DestActor()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_Move2DestActor(CMethod_ProjectU_BT_AIAgent_Move2DestActor _1)
			: base((CAgentMethodBase<BattleGrid>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_Move2DestActor(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024wA = AgentMeta._0024UB<BattleActorChar>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((AIAgent)Utils._0024eC(_1, _instance)).Move2DestActor((BattleActorChar)_0024wA._0024RTc(_1));
		}

		public override BattleGrid _0024nTc(Agent _1)
		{
			return ((AIAgent)Utils._0024eC(_1, _instance)).Move2DestActor((BattleActorChar)_0024wA._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_AIAgent_Move2DestGrid : CAgentMethodBase<BattleGrid>
	{
		private IInstanceMember _0024WA;

		public CMethod_ProjectU_BT_AIAgent_Move2DestGrid()
		{
		}

		public CMethod_ProjectU_BT_AIAgent_Move2DestGrid(CMethod_ProjectU_BT_AIAgent_Move2DestGrid _1)
			: base((CAgentMethodBase<BattleGrid>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_AIAgent_Move2DestGrid(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024WA = AgentMeta._0024UB<BattleGrid>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((AIAgent)Utils._0024eC(_1, _instance)).Move2DestGrid((BattleGrid)_0024WA._0024RTc(_1));
		}

		public override BattleGrid _0024nTc(Agent _1)
		{
			return ((AIAgent)Utils._0024eC(_1, _instance)).Move2DestGrid((BattleGrid)_0024WA._0024RTc(_1));
		}
	}

	private class CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024xA;

		public CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll()
		{
		}

		public CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll(CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024xA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024xA._0024RTc(_1);
			((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).GetNextSkillFromNextTurnByAll(ref _2);
			_0024xA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			ActorSkillBase _2 = (ActorSkillBase)_0024xA._0024RTc(_1);
			bool nextSkillFromNextTurnByAll = ((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).GetNextSkillFromNextTurnByAll(ref _2);
			_0024xA._0024sTc(_1, _2);
			return nextSkillFromNextTurnByAll;
		}
	}

	private class CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024XA;

		private IInstanceMember _0024yA;

		private CInstanceMember<List<SkillCastPreview>> _0024YA;

		public CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill()
		{
		}

		public CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill(CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024XA = AgentMeta._0024UB<BattleGrid>(_1[0]);
			_0024yA = AgentMeta._0024UB<ActorSkillBase>(_1[1]);
			_0024YA = (CInstanceMember<List<SkillCastPreview>>)AgentMeta._0024UB<List<SkillCastPreview>>(_1[2]);
		}

		public override void _0024MTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024YA._0024XTc(_1);
			((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).CanCastNextTurnSkill((BattleGrid)_0024XA._0024RTc(_1), (ActorSkillBase)_0024yA._0024RTc(_1), ref _2);
			_0024YA._0024sTc(_1, _2);
		}

		public override bool _0024nTc(Agent _1)
		{
			List<SkillCastPreview> _2 = _0024YA._0024XTc(_1);
			bool result = ((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).CanCastNextTurnSkill((BattleGrid)_0024XA._0024RTc(_1), (ActorSkillBase)_0024yA._0024RTc(_1), ref _2);
			_0024YA._0024sTc(_1, _2);
			return result;
		}
	}

	private class CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill : CAgentMethodBase<bool>
	{
		private IInstanceMember _0024zA;

		public CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill()
		{
		}

		public CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill(CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill _1)
			: base((CAgentMethodBase<bool>)_1)
		{
		}

		public override IMethod _0024LTc()
		{
			return new CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill(this);
		}

		public override void _0024mTc(string _1, string[] _1)
		{
			_instance = _1;
			_0024zA = AgentMeta._0024UB<ActorSkillBase>(_1[0]);
		}

		public override void _0024MTc(Agent _1)
		{
			((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).IsPredictSkill((ActorSkillBase)_0024zA._0024RTc(_1));
		}

		public override bool _0024nTc(Agent _1)
		{
			return ((PredictSkillAIAgent)Utils._0024eC(_1, _instance)).IsPredictSkill((ActorSkillBase)_0024zA._0024RTc(_1));
		}
	}

	public override bool _0024KTc()
	{
		AgentMeta.TotalSignature = 1809684574u;
		AgentMeta agentMeta = new AgentMeta(24743406u);
		AgentMeta._AgentMetas_.set_Item(2436498804u, agentMeta);
		agentMeta._0024IB(1045109914u, new CAgentStaticMethodVoid<string>((string text) =>
		{
			Agent.LogMessage(text);
		}));
		agentMeta._0024IB(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta._0024IB(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta._0024IB(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta._0024IB(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta._0024IB(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta = new AgentMeta(592511979u);
		AgentMeta._AgentMetas_.set_Item(4058814770u, agentMeta);
		agentMeta._0024hB(926223956u, new CMemberProperty<ActorSkillBase>("m_skill", (Agent agent, ActorSkillBase actorSkillBase) =>
		{
			((CastSkillAIAgent)agent)._set_m_skill(actorSkillBase);
		}, (Agent agent) => ((CastSkillAIAgent)agent)._get_m_skill()));
		agentMeta._0024hB(775567726u, new CMemberProperty<List<SkillCastPreview>>("m_skillCastPreviews", (Agent agent, List<SkillCastPreview> list) =>
		{
			((CastSkillAIAgent)agent)._set_m_skillCastPreviews(list);
		}, (Agent agent) => ((CastSkillAIAgent)agent)._get_m_skillCastPreviews()));
		agentMeta._0024hB(3090873233u, new CMemberArrayItemProperty<SkillCastPreview>("m_skillCastPreviews[]", (Agent agent, SkillCastPreview value, int index) =>
		{
			((CastSkillAIAgent)agent)._get_m_skillCastPreviews().set_Item(index, value);
		}, (Agent agent, int index) => ((CastSkillAIAgent)agent)._get_m_skillCastPreviews().get_Item(index)));
		agentMeta._0024hB(207259982u, new CMemberProperty<BattleActorChar>("m_selectActor", (Agent agent, BattleActorChar battleActorChar) =>
		{
			((CastSkillAIAgent)agent)._set_m_selectActor(battleActorChar);
		}, (Agent agent) => ((CastSkillAIAgent)agent)._get_m_selectActor()));
		agentMeta._0024IB(1045109914u, new CAgentStaticMethodVoid<string>((string text) =>
		{
			Agent.LogMessage(text);
		}));
		agentMeta._0024IB(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta._0024IB(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta._0024IB(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta._0024IB(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta._0024IB(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta._0024IB(2042799763u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest());
		agentMeta._0024IB(22170813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest());
		agentMeta._0024IB(4254162491u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax());
		agentMeta._0024IB(3130796046u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax());
		agentMeta._0024IB(3437576636u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax());
		agentMeta._0024IB(86969028u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax());
		agentMeta._0024IB(3393531693u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax());
		agentMeta._0024IB(602459163u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax());
		agentMeta._0024IB(396684971u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin());
		agentMeta._0024IB(2065143667u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin());
		agentMeta._0024IB(1771860764u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax());
		agentMeta._0024IB(177274030u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest());
		agentMeta._0024IB(1077367658u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest());
		agentMeta._0024IB(359184118u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest());
		agentMeta._0024IB(3496325172u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest());
		agentMeta._0024IB(2044380394u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest());
		agentMeta._0024IB(2833516758u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest());
		agentMeta._0024IB(3384578277u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest());
		agentMeta._0024IB(3774787853u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax());
		agentMeta._0024IB(1023886037u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax());
		agentMeta._0024IB(3625620518u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint());
		agentMeta._0024IB(1451641805u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf());
		agentMeta._0024IB(189494259u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy());
		agentMeta._0024IB(293415422u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf());
		agentMeta._0024IB(2039901190u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint());
		agentMeta._0024IB(3967328413u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy());
		agentMeta._0024IB(4108565433u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly());
		agentMeta._0024IB(1020353474u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie());
		agentMeta._0024IB(1050909282u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax());
		agentMeta._0024IB(2926112701u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor());
		agentMeta._0024IB(2239377129u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor());
		agentMeta._0024IB(2357800801u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor());
		agentMeta._0024IB(3801817512u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor());
		agentMeta._0024IB(1253124944u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor());
		agentMeta._0024IB(4130515813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack());
		agentMeta._0024IB(3294522744u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint());
		agentMeta._0024IB(4171753379u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor());
		agentMeta._0024IB(3110456069u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor());
		agentMeta._0024IB(2292582914u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor());
		agentMeta._0024IB(3646011647u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes());
		agentMeta._0024IB(2583269651u, new CAgentMethod<string>((Agent agent) => ((CastSkillAIAgent)agent).GetCurrentBtName()));
		agentMeta._0024IB(455873978u, new CAgentMethod<int>((Agent agent) => ((CastSkillAIAgent)agent).GetCurrHealthPercent()));
		agentMeta._0024IB(1062506047u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId());
		agentMeta._0024IB(3794713028u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag());
		agentMeta._0024IB(3803865515u, new CAgentMethod<TeamAIType>((Agent agent) => ((CastSkillAIAgent)agent).GetTeamAIType()));
		agentMeta._0024IB(746356272u, new CAgentMethod<TeamMemberAIType>((Agent agent) => ((CastSkillAIAgent)agent).GetTeamMemberAIType()));
		agentMeta._0024IB(495756443u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor());
		agentMeta._0024IB(4269505625u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill());
		agentMeta._0024IB(2181216101u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff());
		agentMeta._0024IB(1808890894u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff());
		agentMeta._0024IB(3336611585u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan());
		agentMeta._0024IB(1711936311u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan());
		agentMeta._0024IB(2596237815u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan());
		agentMeta._0024IB(3900532826u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan());
		agentMeta._0024IB(1508439013u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan());
		agentMeta._0024IB(683869346u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess());
		agentMeta._0024IB(369830880u, new CAgentMethod<bool, List<SkillCastPreview>>((Agent agent, List<SkillCastPreview> list) => ((CastSkillAIAgent)agent).GenerateSkillCastCmd(list)));
		agentMeta._0024IB(3963052106u, new CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup());
		agentMeta._0024IB(3415733825u, new CAgentMethodVoid<CastSkillStayGridSelectType, bool, int, int, bool>(delegate
		{
		}));
		agentMeta._0024IB(3176149295u, new CAgentMethodVoid<CastSkillStayGridSelectType>(delegate
		{
		}));
		agentMeta._0024IB(98525980u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan());
		agentMeta._0024IB(154447958u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess());
		agentMeta._0024IB(125700491u, new CAgentMethodVoid((Agent agent) =>
		{
			((CastSkillAIAgent)agent).ResetSkillForEach();
		}));
		agentMeta = new AgentMeta(2550091487u);
		AgentMeta._AgentMetas_.set_Item(1361617007u, agentMeta);
		agentMeta._0024hB(926223956u, new CMemberProperty<ActorSkillBase>("m_skill", (Agent agent, ActorSkillBase actorSkillBase) =>
		{
			((AIAgent)agent)._set_m_skill(actorSkillBase);
		}, (Agent agent) => ((AIAgent)agent)._get_m_skill()));
		agentMeta._0024hB(775567726u, new CMemberProperty<List<SkillCastPreview>>("m_skillCastPreviews", (Agent agent, List<SkillCastPreview> list) =>
		{
			((AIAgent)agent)._set_m_skillCastPreviews(list);
		}, (Agent agent) => ((AIAgent)agent)._get_m_skillCastPreviews()));
		agentMeta._0024hB(3090873233u, new CMemberArrayItemProperty<SkillCastPreview>("m_skillCastPreviews[]", (Agent agent, SkillCastPreview value, int index) =>
		{
			((AIAgent)agent)._get_m_skillCastPreviews().set_Item(index, value);
		}, (Agent agent, int index) => ((AIAgent)agent)._get_m_skillCastPreviews().get_Item(index)));
		agentMeta._0024hB(610628763u, new CMemberProperty<List<BattleActorChar>>("m_skillSelectActors", (Agent agent, List<BattleActorChar> list) =>
		{
			((AIAgent)agent)._set_m_skillSelectActors(list);
		}, (Agent agent) => ((AIAgent)agent)._get_m_skillSelectActors()));
		agentMeta._0024hB(3650935067u, new CMemberArrayItemProperty<BattleActorChar>("m_skillSelectActors[]", (Agent agent, BattleActorChar value, int index) =>
		{
			((AIAgent)agent)._get_m_skillSelectActors().set_Item(index, value);
		}, (Agent agent, int index) => ((AIAgent)agent)._get_m_skillSelectActors().get_Item(index)));
		agentMeta._0024hB(2971064753u, new CMemberProperty<List<BattleGrid>>("m_targetZoneGrids", (Agent agent, List<BattleGrid> list) =>
		{
			((AIAgent)agent)._set_m_targetZoneGrids(list);
		}, (Agent agent) => ((AIAgent)agent)._get_m_targetZoneGrids()));
		agentMeta._0024hB(4101451342u, new CMemberArrayItemProperty<BattleGrid>("m_targetZoneGrids[]", (Agent agent, BattleGrid value, int index) =>
		{
			((AIAgent)agent)._get_m_targetZoneGrids().set_Item(index, value);
		}, (Agent agent, int index) => ((AIAgent)agent)._get_m_targetZoneGrids().get_Item(index)));
		agentMeta._0024hB(2934380562u, new CMemberProperty<BattleGrid>("m_targetGrid", (Agent agent, BattleGrid battleGrid) =>
		{
			((AIAgent)agent)._set_m_targetGrid(battleGrid);
		}, (Agent agent) => ((AIAgent)agent)._get_m_targetGrid()));
		agentMeta._0024hB(710437015u, new CMemberProperty<BattleGrid>("m_stayGrid", (Agent agent, BattleGrid battleGrid) =>
		{
			((AIAgent)agent)._set_m_stayGrid(battleGrid);
		}, (Agent agent) => ((AIAgent)agent)._get_m_stayGrid()));
		agentMeta._0024hB(207259982u, new CMemberProperty<BattleActorChar>("m_selectActor", (Agent agent, BattleActorChar battleActorChar) =>
		{
			((AIAgent)agent)._set_m_selectActor(battleActorChar);
		}, (Agent agent) => ((AIAgent)agent)._get_m_selectActor()));
		agentMeta._0024hB(2939714471u, new CMemberProperty<BattleTeamType>("m_dependentTeam", (Agent agent, BattleTeamType battleTeamType) =>
		{
			((AIAgent)agent)._set_m_dependentTeam(battleTeamType);
		}, (Agent agent) => ((AIAgent)agent)._get_m_dependentTeam()));
		agentMeta._0024IB(1045109914u, new CAgentStaticMethodVoid<string>((string text) =>
		{
			Agent.LogMessage(text);
		}));
		agentMeta._0024IB(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta._0024IB(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta._0024IB(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta._0024IB(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta._0024IB(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta._0024IB(401234479u, new CAgentMethod<BattleActorChar, List<BattleActorChar>>((Agent agent, List<BattleActorChar> list) => ((AIAgent)agent).FindNearestActor(list)));
		agentMeta._0024IB(1072741851u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).GetRandomBattleGridFromMaxCostBattleGrids()));
		agentMeta._0024IB(3981401350u, new CAgentMethodVoid((Agent agent) =>
		{
			((AIAgent)agent).UpdateTargetActors();
		}));
		agentMeta._0024IB(3841736999u, new CAgentMethodVoid((Agent agent) =>
		{
			((AIAgent)agent).UpdateTeamHatredActors();
		}));
		agentMeta._0024IB(2042799763u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest());
		agentMeta._0024IB(22170813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest());
		agentMeta._0024IB(4254162491u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax());
		agentMeta._0024IB(3130796046u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax());
		agentMeta._0024IB(3437576636u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax());
		agentMeta._0024IB(86969028u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax());
		agentMeta._0024IB(3393531693u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax());
		agentMeta._0024IB(602459163u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax());
		agentMeta._0024IB(396684971u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin());
		agentMeta._0024IB(2065143667u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin());
		agentMeta._0024IB(1771860764u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax());
		agentMeta._0024IB(177274030u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest());
		agentMeta._0024IB(1077367658u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest());
		agentMeta._0024IB(359184118u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest());
		agentMeta._0024IB(3496325172u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest());
		agentMeta._0024IB(2044380394u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest());
		agentMeta._0024IB(2833516758u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest());
		agentMeta._0024IB(3384578277u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest());
		agentMeta._0024IB(3774787853u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax());
		agentMeta._0024IB(1023886037u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax());
		agentMeta._0024IB(3625620518u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint());
		agentMeta._0024IB(1451641805u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf());
		agentMeta._0024IB(189494259u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy());
		agentMeta._0024IB(293415422u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf());
		agentMeta._0024IB(2039901190u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint());
		agentMeta._0024IB(3967328413u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy());
		agentMeta._0024IB(4108565433u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly());
		agentMeta._0024IB(1020353474u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie());
		agentMeta._0024IB(1050909282u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax());
		agentMeta._0024IB(2926112701u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor());
		agentMeta._0024IB(2239377129u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor());
		agentMeta._0024IB(2357800801u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor());
		agentMeta._0024IB(3801817512u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor());
		agentMeta._0024IB(1253124944u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor());
		agentMeta._0024IB(4130515813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack());
		agentMeta._0024IB(3294522744u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint());
		agentMeta._0024IB(4171753379u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor());
		agentMeta._0024IB(3110456069u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor());
		agentMeta._0024IB(2292582914u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor());
		agentMeta._0024IB(3646011647u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes());
		agentMeta._0024IB(1665845953u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).Get3By3Grid()));
		agentMeta._0024IB(59844893u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).GetSafeGrid()));
		agentMeta._0024IB(1240693779u, new CAgentMethod<int>((Agent agent) => ((AIAgent)agent).GetDependentHealthPercentByTeamMember()));
		agentMeta._0024IB(2103138328u, new CAgentMethod<BattleTeamType>((Agent agent) => ((AIAgent)agent).GetDependentBattleTeamTypeByTeamMember()));
		agentMeta._0024IB(2858733231u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetTeamMemberFollowActor()));
		agentMeta._0024IB(4152658257u, new CAgentMethod<List<BattleGrid>>((Agent agent) => ((AIAgent)agent).GetDestZoneGridsByTeamMember()));
		agentMeta._0024IB(3672301123u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).GetCurrGrid()));
		agentMeta._0024IB(2583269651u, new CAgentMethod<string>((Agent agent) => ((AIAgent)agent).GetCurrentBtName()));
		agentMeta._0024IB(455873978u, new CAgentMethod<int>((Agent agent) => ((AIAgent)agent).GetCurrHealthPercent()));
		agentMeta._0024IB(4208158756u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetRushActor()));
		agentMeta._0024IB(1062506047u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId());
		agentMeta._0024IB(3794713028u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag());
		agentMeta._0024IB(2553961638u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).GetGuardGrid()));
		agentMeta._0024IB(1396016848u, new CAgentMethod<List<BattleActorChar>>((Agent agent) => ((AIAgent)agent).GetTargetActors()));
		agentMeta._0024IB(713133856u, new CAgentMethod<int>((Agent agent) => ((AIAgent)agent).GetEscapeHealthPercent()));
		agentMeta._0024IB(2930150535u, new CMethod_ProjectU_BT_AIAgent_GetNextSkillByExtra());
		agentMeta._0024IB(588273952u, new CMethod_ProjectU_BT_AIAgent_GetNextSkillByAll());
		agentMeta._0024IB(3803865515u, new CAgentMethod<TeamAIType>((Agent agent) => ((AIAgent)agent).GetTeamAIType()));
		agentMeta._0024IB(746356272u, new CAgentMethod<TeamMemberAIType>((Agent agent) => ((AIAgent)agent).GetTeamMemberAIType()));
		agentMeta._0024IB(1997329912u, new CAgentMethod<List<BattleActorChar>>((Agent agent) => ((AIAgent)agent).GetTeamHatredActors()));
		agentMeta._0024IB(3876858264u, new CAgentMethod<int>((Agent agent) => ((AIAgent)agent).GetDependentBufIdByTeam()));
		agentMeta._0024IB(3654324148u, new CAgentMethod<BattleTeamType>((Agent agent) => ((AIAgent)agent).GetDependentBufBattleTeamTypeByTeam()));
		agentMeta._0024IB(2770055215u, new CAgentMethod<BattleTeamType>((Agent agent) => ((AIAgent)agent).GetDependentBattleTeamTypeByTeam()));
		agentMeta._0024IB(496633248u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetTeamFollowActor()));
		agentMeta._0024IB(378557169u, new CAgentMethod<List<BattleGrid>>((Agent agent) => ((AIAgent)agent).GetDestZoneGridsByTeam()));
		agentMeta._0024IB(101380482u, new CAgentMethod<int>((Agent agent) => ((AIAgent)agent).GetDependentHealthPercentByTeam()));
		agentMeta._0024IB(349412316u, new CAgentMethod<List<BattleActorChar>>((Agent agent) => ((AIAgent)agent).GetTeamFirstAttackActors()));
		agentMeta._0024IB(352670182u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetDependentBufByTeamActor()));
		agentMeta._0024IB(1971936594u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetNearestEnemyActor()));
		agentMeta._0024IB(720266688u, new CAgentMethod<BattleActorChar>((Agent agent) => ((AIAgent)agent).GetNearestFriendlyActor()));
		agentMeta._0024IB(1189863046u, new CAgentMethod<BattleActorChar, BattleTeamType>((Agent agent, BattleTeamType battleTeamType) => ((AIAgent)agent).GetNearestActorByTeam(battleTeamType)));
		agentMeta._0024IB(495756443u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor());
		agentMeta._0024IB(4269505625u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill());
		agentMeta._0024IB(2181216101u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff());
		agentMeta._0024IB(1808890894u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff());
		agentMeta._0024IB(3336611585u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan());
		agentMeta._0024IB(1711936311u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan());
		agentMeta._0024IB(2596237815u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan());
		agentMeta._0024IB(3900532826u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan());
		agentMeta._0024IB(1508439013u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan());
		agentMeta._0024IB(683869346u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess());
		agentMeta._0024IB(1553398962u, new CMethod_ProjectU_BT_AIAgent_GenerateWaitCmd());
		agentMeta._0024IB(369830880u, new CAgentMethod<bool, List<SkillCastPreview>>((Agent agent, List<SkillCastPreview> list) => ((AIAgent)agent).GenerateSkillCastCmd(list)));
		agentMeta._0024IB(1232284653u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).ExistsEnemyActor()));
		agentMeta._0024IB(336177021u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).ExistsTeammateActor()));
		agentMeta._0024IB(1223576301u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).ExistsFriendlyActor()));
		agentMeta._0024IB(1680844493u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsFollowFirst()));
		agentMeta._0024IB(2799535010u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsFreedomFireWhenFollow()));
		agentMeta._0024IB(2944911731u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsAttackFirst()));
		agentMeta._0024IB(3594018427u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsFreedomFireWhenRush()));
		agentMeta._0024IB(2913024923u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsEnterAlterRange()));
		agentMeta._0024IB(3859893254u, new CMethod_ProjectU_BT_AIAgent_CanCastSkill());
		agentMeta._0024IB(3963052106u, new CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup());
		agentMeta._0024IB(321691162u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsMoveFirst()));
		agentMeta._0024IB(3091813749u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsFreedomFireWhenMove()));
		agentMeta._0024IB(2226166530u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).HasSelectedActor()));
		agentMeta._0024IB(1651520706u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).HasDependentBufByTeam()));
		agentMeta._0024IB(4052715160u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsExtraMove()));
		agentMeta._0024IB(2740562166u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsFreedomFire()));
		agentMeta._0024IB(3415733825u, new CAgentMethodVoid<CastSkillStayGridSelectType, bool, int, int, bool>(delegate
		{
		}));
		agentMeta._0024IB(3176149295u, new CAgentMethodVoid<CastSkillStayGridSelectType>(delegate
		{
		}));
		agentMeta._0024IB(1964447177u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).IsAttackInEscape()));
		agentMeta._0024IB(98525980u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan());
		agentMeta._0024IB(154447958u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess());
		agentMeta._0024IB(2810753826u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).Move2EnemyActor()));
		agentMeta._0024IB(61343903u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).Move2MostFriendlyActor()));
		agentMeta._0024IB(3805994145u, new CMethod_ProjectU_BT_AIAgent_Move2DestActor());
		agentMeta._0024IB(346295917u, new CAgentMethod<BattleGrid, List<BattleGrid>>((Agent agent, List<BattleGrid> list) => ((AIAgent)agent).Move2DestZone(list)));
		agentMeta._0024IB(854848984u, new CMethod_ProjectU_BT_AIAgent_Move2DestGrid());
		agentMeta._0024IB(1651518007u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).Move2TeammateActor()));
		agentMeta._0024IB(1050134439u, new CAgentMethod<BattleGrid>((Agent agent) => ((AIAgent)agent).Move2FriendlyActor()));
		agentMeta._0024IB(3940940998u, new CAgentMethod<bool>((Agent agent) => ((AIAgent)agent).HasAttackActorInTeamNormalAttackRange()));
		agentMeta._0024IB(125700491u, new CAgentMethodVoid((Agent agent) =>
		{
			((AIAgent)agent).ResetSkillForEach();
		}));
		agentMeta = new AgentMeta(2859447455u);
		AgentMeta._AgentMetas_.set_Item(1003502344u, agentMeta);
		agentMeta._0024hB(926223956u, new CMemberProperty<ActorSkillBase>("m_skill", (Agent agent, ActorSkillBase actorSkillBase) =>
		{
			((PredictSkillAIAgent)agent)._set_m_skill(actorSkillBase);
		}, (Agent agent) => ((PredictSkillAIAgent)agent)._get_m_skill()));
		agentMeta._0024hB(775567726u, new CMemberProperty<List<SkillCastPreview>>("m_skillCastPreviews", (Agent agent, List<SkillCastPreview> list) =>
		{
			((PredictSkillAIAgent)agent)._set_m_skillCastPreviews(list);
		}, (Agent agent) => ((PredictSkillAIAgent)agent)._get_m_skillCastPreviews()));
		agentMeta._0024hB(3090873233u, new CMemberArrayItemProperty<SkillCastPreview>("m_skillCastPreviews[]", (Agent agent, SkillCastPreview value, int index) =>
		{
			((PredictSkillAIAgent)agent)._get_m_skillCastPreviews().set_Item(index, value);
		}, (Agent agent, int index) => ((PredictSkillAIAgent)agent)._get_m_skillCastPreviews().get_Item(index)));
		agentMeta._0024hB(207259982u, new CMemberProperty<BattleActorChar>("m_selectActor", (Agent agent, BattleActorChar battleActorChar) =>
		{
			((PredictSkillAIAgent)agent)._set_m_selectActor(battleActorChar);
		}, (Agent agent) => ((PredictSkillAIAgent)agent)._get_m_selectActor()));
		agentMeta._0024hB(3418359375u, new CMemberProperty<BattleGrid>("m_selectGrid", (Agent agent, BattleGrid battleGrid) =>
		{
			((PredictSkillAIAgent)agent)._set_m_selectGrid(battleGrid);
		}, (Agent agent) => ((PredictSkillAIAgent)agent)._get_m_selectGrid()));
		agentMeta._0024IB(1045109914u, new CAgentStaticMethodVoid<string>((string text) =>
		{
			Agent.LogMessage(text);
		}));
		agentMeta._0024IB(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta._0024IB(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta._0024IB(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta._0024IB(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta._0024IB(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta._0024IB(2042799763u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLowest());
		agentMeta._0024IB(22170813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByHealthPercentHighest());
		agentMeta._0024IB(4254162491u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax());
		agentMeta._0024IB(3130796046u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax());
		agentMeta._0024IB(3437576636u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax());
		agentMeta._0024IB(86969028u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMax());
		agentMeta._0024IB(3393531693u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax());
		agentMeta._0024IB(602459163u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax());
		agentMeta._0024IB(396684971u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountMin());
		agentMeta._0024IB(2065143667u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMin());
		agentMeta._0024IB(1771860764u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHpValueMax());
		agentMeta._0024IB(177274030u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorSpiritAttackHighest());
		agentMeta._0024IB(1077367658u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorLowest());
		agentMeta._0024IB(359184118u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorArmorHighest());
		agentMeta._0024IB(3496325172u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorAttackHighest());
		agentMeta._0024IB(2044380394u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceShortest());
		agentMeta._0024IB(2833516758u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDistanceLongest());
		agentMeta._0024IB(3384578277u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorPhysicAttackHighest());
		agentMeta._0024IB(3774787853u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorDebuffCountMax());
		agentMeta._0024IB(1023886037u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorBuffCountMax());
		agentMeta._0024IB(3625620518u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorRestraint());
		agentMeta._0024IB(1451641805u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsNotSelf());
		agentMeta._0024IB(189494259u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy());
		agentMeta._0024IB(293415422u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByExceptSelf());
		agentMeta._0024IB(2039901190u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySpecialRestraint());
		agentMeta._0024IB(3967328413u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy());
		agentMeta._0024IB(4108565433u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly());
		agentMeta._0024IB(1020353474u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridExistsFacilitie());
		agentMeta._0024IB(1050909282u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridMoveGridCountMax());
		agentMeta._0024IB(2926112701u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor());
		agentMeta._0024IB(2239377129u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor());
		agentMeta._0024IB(2357800801u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor());
		agentMeta._0024IB(3801817512u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor());
		agentMeta._0024IB(1253124944u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor());
		agentMeta._0024IB(4130515813u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonFightBack());
		agentMeta._0024IB(3294522744u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByNonActorRestraint());
		agentMeta._0024IB(4171753379u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor());
		agentMeta._0024IB(3110456069u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor());
		agentMeta._0024IB(2292582914u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor());
		agentMeta._0024IB(3646011647u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByCareerTypes());
		agentMeta._0024IB(2583269651u, new CAgentMethod<string>((Agent agent) => ((PredictSkillAIAgent)agent).GetCurrentBtName()));
		agentMeta._0024IB(455873978u, new CAgentMethod<int>((Agent agent) => ((PredictSkillAIAgent)agent).GetCurrHealthPercent()));
		agentMeta._0024IB(1062506047u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillId());
		agentMeta._0024IB(3794713028u, new CMethod_ProjectU_BT_CastSkillAIAgent_GetSkillAITargetFlag());
		agentMeta._0024IB(202947739u, new CAgentMethod<BattleGrid, int, int>((Agent agent, int num, int num2) => ((PredictSkillAIAgent)agent).GetBattleGrid(num, num2)));
		agentMeta._0024IB(3435168675u, new CMethod_ProjectU_BT_PredictSkillAIAgent_GetNextSkillFromNextTurnByAll());
		agentMeta._0024IB(3803865515u, new CAgentMethod<TeamAIType>((Agent agent) => ((PredictSkillAIAgent)agent).GetTeamAIType()));
		agentMeta._0024IB(746356272u, new CAgentMethod<TeamMemberAIType>((Agent agent) => ((PredictSkillAIAgent)agent).GetTeamMemberAIType()));
		agentMeta._0024IB(495756443u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByKillActor());
		agentMeta._0024IB(4269505625u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsCoolDownSkill());
		agentMeta._0024IB(2181216101u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsDebuff());
		agentMeta._0024IB(1808890894u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorExistsBuff());
		agentMeta._0024IB(3336611585u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan());
		agentMeta._0024IB(1711936311u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorCountGreaterThan());
		agentMeta._0024IB(2596237815u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan());
		agentMeta._0024IB(3900532826u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan());
		agentMeta._0024IB(1508439013u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan());
		agentMeta._0024IB(683869346u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorsCountLess());
		agentMeta._0024IB(369830880u, new CAgentMethod<bool, List<SkillCastPreview>>((Agent agent, List<SkillCastPreview> list) => ((PredictSkillAIAgent)agent).GenerateSkillCastCmd(list)));
		agentMeta._0024IB(1079190890u, new CAgentMethod<bool, List<SkillCastPreview>>((Agent agent, List<SkillCastPreview> list) => ((PredictSkillAIAgent)agent).GenerateCastPredictSkillCmd(list)));
		agentMeta._0024IB(548233560u, new CMethod_ProjectU_BT_PredictSkillAIAgent_CanCastNextTurnSkill());
		agentMeta._0024IB(3963052106u, new CMethod_ProjectU_BT_CastSkillAIAgent_IsSkillGroup());
		agentMeta._0024IB(3250023173u, new CMethod_ProjectU_BT_PredictSkillAIAgent_IsPredictSkill());
		agentMeta._0024IB(3415733825u, new CAgentMethodVoid<CastSkillStayGridSelectType, bool, int, int, bool>(delegate
		{
		}));
		agentMeta._0024IB(3176149295u, new CAgentMethodVoid<CastSkillStayGridSelectType>(delegate
		{
		}));
		agentMeta._0024IB(98525980u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan());
		agentMeta._0024IB(154447958u, new CMethod_ProjectU_BT_CastSkillAIAgent_FilterSkillCastPreviewsByActorHealthPercentLess());
		agentMeta._0024IB(125700491u, new CAgentMethodVoid((Agent agent) =>
		{
			((PredictSkillAIAgent)agent).ResetSkillForEach();
		}));
		AgentMeta._0024SB<Agent>("behaviac.Agent");
		AgentMeta._0024SB<CastSkillAIAgent>("ProjectU.BT.CastSkillAIAgent");
		AgentMeta._0024SB<AIAgent>("ProjectU.BT.AIAgent");
		AgentMeta._0024SB<PredictSkillAIAgent>("ProjectU.BT.PredictSkillAIAgent");
		AgentMeta._0024SB<TeamAIType>("BlackJack.ConfigData.TeamAIType");
		ComparerRegister._0024hc<TeamAIType, CompareValue_BlackJack_ConfigData_TeamAIType>();
		AgentMeta._0024SB<TeamMemberAIType>("BlackJack.ConfigData.TeamMemberAIType");
		ComparerRegister._0024hc<TeamMemberAIType, CompareValue_BlackJack_ConfigData_TeamMemberAIType>();
		AgentMeta._0024SB<CastSkillStayGridSelectType>("ProjectU.BT.CastSkillStayGridSelectType");
		ComparerRegister._0024hc<CastSkillStayGridSelectType, CompareValue_ProjectU_BT_CastSkillStayGridSelectType>();
		AgentMeta._0024SB<SkillGroup>("BlackJack.ConfigData.SkillGroup");
		ComparerRegister._0024hc<SkillGroup, CompareValue_BlackJack_ConfigData_SkillGroup>();
		AgentMeta._0024SB<AITargetFlag>("BlackJack.ConfigData.AITargetFlag");
		ComparerRegister._0024hc<AITargetFlag, CompareValue_BlackJack_ConfigData_AITargetFlag>();
		AgentMeta._0024SB<BattleTeamType>("BlackJack.ProjectU.Common.BattleTeamType");
		ComparerRegister._0024hc<BattleTeamType, CompareValue_BlackJack_ProjectU_Common_BattleTeamType>();
		AgentMeta._0024SB<CareerType>("BlackJack.ConfigData.CareerType");
		ComparerRegister._0024hc<CareerType, CompareValue_BlackJack_ConfigData_CareerType>();
		AgentMeta._0024SB<BattleGrid>("BlackJack.ProjectU.Common.BattleGrid");
		ComparerRegister._0024hc<BattleGrid, CompareValue_BlackJack_ProjectU_Common_BattleGrid>();
		AgentMeta._0024SB<BattleActorChar>("BlackJack.ProjectU.Common.BattleActorChar");
		ComparerRegister._0024hc<BattleActorChar, CompareValue_BlackJack_ProjectU_Common_BattleActorChar>();
		AgentMeta._0024SB<SkillCastPreview>("BlackJack.ProjectU.Common.SkillCastPreview");
		ComparerRegister._0024hc<SkillCastPreview, CompareValue_BlackJack_ProjectU_Common_SkillCastPreview>();
		AgentMeta._0024SB<ActorSkillBase>("BlackJack.ProjectU.Common.ActorSkillBase");
		ComparerRegister._0024hc<ActorSkillBase, CompareValue_BlackJack_ProjectU_Common_ActorSkillBase>();
		Workspace.Instance.UseIntValue = true;
		return true;
	}

	public override bool _0024lTc()
	{
		AgentMeta._0024tB<Agent>("behaviac.Agent");
		AgentMeta._0024tB<CastSkillAIAgent>("ProjectU.BT.CastSkillAIAgent");
		AgentMeta._0024tB<AIAgent>("ProjectU.BT.AIAgent");
		AgentMeta._0024tB<PredictSkillAIAgent>("ProjectU.BT.PredictSkillAIAgent");
		AgentMeta._0024tB<TeamAIType>("BlackJack.ConfigData.TeamAIType");
		AgentMeta._0024tB<TeamMemberAIType>("BlackJack.ConfigData.TeamMemberAIType");
		AgentMeta._0024tB<CastSkillStayGridSelectType>("ProjectU.BT.CastSkillStayGridSelectType");
		AgentMeta._0024tB<SkillGroup>("BlackJack.ConfigData.SkillGroup");
		AgentMeta._0024tB<AITargetFlag>("BlackJack.ConfigData.AITargetFlag");
		AgentMeta._0024tB<BattleTeamType>("BlackJack.ProjectU.Common.BattleTeamType");
		AgentMeta._0024tB<CareerType>("BlackJack.ConfigData.CareerType");
		AgentMeta._0024tB<BattleGrid>("BlackJack.ProjectU.Common.BattleGrid");
		AgentMeta._0024tB<BattleActorChar>("BlackJack.ProjectU.Common.BattleActorChar");
		AgentMeta._0024tB<SkillCastPreview>("BlackJack.ProjectU.Common.SkillCastPreview");
		AgentMeta._0024tB<ActorSkillBase>("BlackJack.ProjectU.Common.ActorSkillBase");
		return true;
	}
}

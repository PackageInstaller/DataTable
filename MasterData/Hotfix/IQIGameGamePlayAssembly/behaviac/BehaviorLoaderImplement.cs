using System.Collections;
using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using IQIGame.Onigao.Logic;

namespace behaviac;

public class BehaviorLoaderImplement : BehaviorLoader
{
	private class CInstanceConst_BtVector3Int : CInstanceConst<BtVector3Int>
	{
		private IInstanceMember _x;

		private IInstanceMember _y;

		private IInstanceMember _z;

		public CInstanceConst_BtVector3Int(string typeName, string valueStr)
			: base(typeName, valueStr)
		{
			List<string> list = StringUtils.SplitTokensForStruct(valueStr);
			_x = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(list.get_Item(0));
			_y = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(list.get_Item(1));
			_z = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(list.get_Item(2));
		}

		public override void Run(Agent self)
		{
			_value.x = ((CInstanceMember<int>)_x).GetValue(self);
			_value.y = ((CInstanceMember<int>)_y).GetValue(self);
			_value.z = ((CInstanceMember<int>)_z).GetValue(self);
		}
	}

	private class CMethod_behaviac_Agent_VectorAdd : CAgentMethodVoidBase
	{
		private IInstanceMember _param0;

		private IInstanceMember _param1;

		public CMethod_behaviac_Agent_VectorAdd()
		{
		}

		public CMethod_behaviac_Agent_VectorAdd(CMethod_behaviac_Agent_VectorAdd rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_behaviac_Agent_VectorAdd(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = AgentMeta.ParseProperty<IList>(paramStrs[0]);
			_param1 = AgentMeta.ParseProperty<object>(paramStrs[1]);
		}

		public override void Run(Agent self)
		{
			Agent.VectorAdd((IList)_param0.GetValueObject(self), _param1.GetValueObject(self));
		}
	}

	private class CMethod_behaviac_Agent_VectorClear : CAgentMethodVoidBase
	{
		private IInstanceMember _param0;

		public CMethod_behaviac_Agent_VectorClear()
		{
		}

		public CMethod_behaviac_Agent_VectorClear(CMethod_behaviac_Agent_VectorClear rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_behaviac_Agent_VectorClear(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = AgentMeta.ParseProperty<IList>(paramStrs[0]);
		}

		public override void Run(Agent self)
		{
			Agent.VectorClear((IList)_param0.GetValueObject(self));
		}
	}

	private class CMethod_behaviac_Agent_VectorContains : CAgentMethodBase<bool>
	{
		private IInstanceMember _param0;

		private IInstanceMember _param1;

		public CMethod_behaviac_Agent_VectorContains()
		{
		}

		public CMethod_behaviac_Agent_VectorContains(CMethod_behaviac_Agent_VectorContains rhs)
			: base((CAgentMethodBase<bool>)rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_behaviac_Agent_VectorContains(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = AgentMeta.ParseProperty<IList>(paramStrs[0]);
			_param1 = AgentMeta.ParseProperty<object>(paramStrs[1]);
		}

		public override void Run(Agent self)
		{
			_returnValue.value = Agent.VectorContains((IList)_param0.GetValueObject(self), _param1.GetValueObject(self));
		}
	}

	private class CMethod_behaviac_Agent_VectorLength : CAgentMethodBase<int>
	{
		private IInstanceMember _param0;

		public CMethod_behaviac_Agent_VectorLength()
		{
		}

		public CMethod_behaviac_Agent_VectorLength(CMethod_behaviac_Agent_VectorLength rhs)
			: base((CAgentMethodBase<int>)rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_behaviac_Agent_VectorLength(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = AgentMeta.ParseProperty<IList>(paramStrs[0]);
		}

		public override void Run(Agent self)
		{
			_returnValue.value = Agent.VectorLength((IList)_param0.GetValueObject(self));
		}
	}

	private class CMethod_behaviac_Agent_VectorRemove : CAgentMethodVoidBase
	{
		private IInstanceMember _param0;

		private IInstanceMember _param1;

		public CMethod_behaviac_Agent_VectorRemove()
		{
		}

		public CMethod_behaviac_Agent_VectorRemove(CMethod_behaviac_Agent_VectorRemove rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_behaviac_Agent_VectorRemove(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = AgentMeta.ParseProperty<IList>(paramStrs[0]);
			_param1 = AgentMeta.ParseProperty<object>(paramStrs[1]);
		}

		public override void Run(Agent self)
		{
			Agent.VectorRemove((IList)_param0.GetValueObject(self), _param1.GetValueObject(self));
		}
	}

	public override bool Load()
	{
		AgentMeta.TotalSignature = 3329962919u;
		AgentMeta agentMeta = new AgentMeta(24743406u);
		AgentMeta._AgentMetas_.set_Item(2436498804u, agentMeta);
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta = new AgentMeta(2926290257u);
		AgentMeta._AgentMetas_.set_Item(1244418390u, agentMeta);
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta = new AgentMeta(825735480u);
		AgentMeta._AgentMetas_.set_Item(3089747583u, agentMeta);
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(455849654u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation) => ((BattleAgent)self).CountUnit(area, centerRelation, targetRelation)));
		agentMeta.RegisterMethod(1973632497u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation) => ((BattleAgent)self).CountWeak(area, centerRelation, targetRelation)));
		agentMeta.RegisterMethod(1397883643u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation, EDamageType>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation, EDamageType weakType) => ((BattleAgent)self).CountWeakType(area, centerRelation, targetRelation, weakType)));
		agentMeta.RegisterMethod(3594709955u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation, float>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation, float rate) => ((BattleAgent)self).CountHPBelow(area, centerRelation, targetRelation, rate)));
		agentMeta.RegisterMethod(2604663487u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation, float>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation, float rate) => ((BattleAgent)self).CountHPAbove(area, centerRelation, targetRelation, rate)));
		agentMeta.RegisterMethod(2477600768u, new CAgentMethodVoid<int, int>((Agent self, int skillID, int priority) =>
		{
			((BattleAgent)self).AddPriority(skillID, priority);
		}));
		agentMeta.RegisterMethod(517319u, new CAgentMethod<int, float, ETargetRelation, ETargetRelation, int>((Agent self, float area, ETargetRelation centerRelation, ETargetRelation targetRelation, int buffID) => ((BattleAgent)self).CountBuffUnit(area, centerRelation, targetRelation, buffID)));
		agentMeta.RegisterMethod(1304728140u, new CAgentMethod<float, EBattleTarget, ETargetRelation>((Agent self, EBattleTarget target, ETargetRelation relation) => ((BattleAgent)self).GetSP(target, relation)));
		agentMeta.RegisterMethod(2776365395u, new CAgentMethod<float, EBattleTarget, ETargetRelation>((Agent self, EBattleTarget target, ETargetRelation relation) => ((BattleAgent)self).GetDistance(target, relation)));
		agentMeta = new AgentMeta(828245803u);
		AgentMeta._AgentMetas_.set_Item(2268822355u, agentMeta);
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		AgentMeta.Register<Agent>("behaviac.Agent");
		AgentMeta.Register<BaseEntityAgent>("BaseEntityAgent");
		AgentMeta.Register<BattleAgent>("BattleAgent");
		AgentMeta.Register<LgLevelEntityBtAgent>("LgLevelEntityBtAgent");
		AgentMeta.Register<ETargetRelation>("IQIGame.Onigao.Logic.ETargetRelation");
		ComparerRegister.RegisterType<ETargetRelation, CompareValue_IQIGame_Onigao_Logic_ETargetRelation>();
		AgentMeta.Register<EDamageType>("IQIGame.Onigao.GamePlay.EDamageType");
		ComparerRegister.RegisterType<EDamageType, CompareValue_IQIGame_Onigao_GamePlay_EDamageType>();
		AgentMeta.Register<EBattleTarget>("EBattleTarget");
		ComparerRegister.RegisterType<EBattleTarget, CompareValue_EBattleTarget>();
		AgentMeta.Register<BtVector3Int>("BtVector3Int");
		ComparerRegister.RegisterType<BtVector3Int, CompareValue_BtVector3Int>();
		Agent.RegisterInstanceName<BattleAgent>("BattleAgent");
		Workspace.Instance.UseIntValue = true;
		return true;
	}

	public override bool UnLoad()
	{
		AgentMeta.UnRegister<Agent>("behaviac.Agent");
		AgentMeta.UnRegister<BaseEntityAgent>("BaseEntityAgent");
		AgentMeta.UnRegister<BattleAgent>("BattleAgent");
		AgentMeta.UnRegister<LgLevelEntityBtAgent>("LgLevelEntityBtAgent");
		AgentMeta.UnRegister<ETargetRelation>("IQIGame.Onigao.Logic.ETargetRelation");
		AgentMeta.UnRegister<EDamageType>("IQIGame.Onigao.GamePlay.EDamageType");
		AgentMeta.UnRegister<EBattleTarget>("EBattleTarget");
		AgentMeta.UnRegister<BtVector3Int>("BtVector3Int");
		Agent.UnRegisterInstanceName<BattleAgent>("BattleAgent");
		return true;
	}
}

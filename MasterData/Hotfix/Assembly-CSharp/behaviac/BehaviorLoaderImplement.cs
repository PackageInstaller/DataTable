using System.Collections;
using System.Collections.Generic;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.StoryModule;
using UnityEngine;

namespace behaviac;

public class BehaviorLoaderImplement : BehaviorLoader
{
	private class CInstanceConst_UnityEngine_Vector3 : CInstanceConst<Vector3>
	{
		private IInstanceMember _x;

		private IInstanceMember _y;

		private IInstanceMember _z;

		public CInstanceConst_UnityEngine_Vector3(string typeName, string valueStr)
			: base(typeName, valueStr)
		{
			List<string> list = StringUtils.SplitTokensForStruct(valueStr);
			_x = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(list.get_Item(0));
			_y = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(list.get_Item(1));
			_z = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(list.get_Item(2));
		}

		public override void Run(Agent self)
		{
			_value.x = ((CInstanceMember<float>)_x).GetValue(self);
			_value.y = ((CInstanceMember<float>)_y).GetValue(self);
			_value.z = ((CInstanceMember<float>)_z).GetValue(self);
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

	private class CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget : CAgentMethodVoidBase
	{
		private CInstanceMember<Vector3> _param0;

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget()
		{
		}

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget(CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			if (paramStrs[0].StartsWith("{"))
			{
				_param0 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[0]);
			}
			else
			{
				_param0 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[0]);
			}
		}

		public override void Run(Agent self)
		{
			_param0.Run(self);
			Vector3 param = _param0.GetValue(self);
			((DCombatCore)Utils.GetParentAgent(self, _instance)).MoveToTarget(ref param);
			_param0.SetValue(self, param);
		}
	}

	private class CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust : CAgentMethodVoidBase
	{
		private CInstanceMember<Vector3> _LastBias;

		private CInstanceMember<AISmoothType> _AISmoothType;

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust()
		{
		}

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust(CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			if (paramStrs[0].StartsWith("{"))
			{
				_LastBias = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[0]);
			}
			else
			{
				_LastBias = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[0]);
			}
			_AISmoothType = (CInstanceMember<AISmoothType>)AgentMeta.ParseProperty<AISmoothType>(paramStrs[1]);
		}

		public override void Run(Agent self)
		{
			_LastBias.Run(self);
			((DCombatCore)Utils.GetParentAgent(self, _instance)).MoveToTargetAdjust(_LastBias.GetValue(self), _AISmoothType.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint : CAgentMethodVoidBase
	{
		private CInstanceMember<TargetType> _in_TargetType;

		private CInstanceMember<float> _in_minSearchRange;

		private CInstanceMember<float> _in_maxSearchRange;

		private CInstanceMember<int> _in_turnAngle;

		private CInstanceMember<int> _in_searchAngle;

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint()
		{
		}

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint(CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_in_TargetType = (CInstanceMember<TargetType>)AgentMeta.ParseProperty<TargetType>(paramStrs[0]);
			_in_minSearchRange = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(paramStrs[1]);
			_in_maxSearchRange = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(paramStrs[2]);
			_in_turnAngle = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[3]);
			_in_searchAngle = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[4]);
		}

		public override void Run(Agent self)
		{
			TargetType in_TargetType = _in_TargetType.GetValue(self);
			((DCombatCore)Utils.GetParentAgent(self, _instance)).MoveToTargetRandomPoint(ref in_TargetType, _in_minSearchRange.GetValue(self), _in_maxSearchRange.GetValue(self), _in_turnAngle.GetValue(self), _in_searchAngle.GetValue(self));
			_in_TargetType.SetValue(self, in_TargetType);
		}
	}

	private class CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget : CAgentMethodVoidBase
	{
		private CInstanceMember<Vector3> _Target;

		private CInstanceMember<int> _TurnSmooth;

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget()
		{
		}

		public CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget(CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			if (paramStrs[0].StartsWith("{"))
			{
				_Target = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[0]);
			}
			else
			{
				_Target = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[0]);
			}
			_TurnSmooth = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[1]);
		}

		public override void Run(Agent self)
		{
			_Target.Run(self);
			Vector3 Target = _Target.GetValue(self);
			((DCombatCore)Utils.GetParentAgent(self, _instance)).FaceToTarget(ref Target, _TurnSmooth.GetValue(self));
			_Target.SetValue(self, Target);
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo : CAgentMethodVoidBase
	{
		private CInstanceMember<int> _param0;

		private CInstanceMember<Vector3> _param1;

		private CInstanceMember<bool> _param2;

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo(CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[0]);
			if (paramStrs[1].StartsWith("{"))
			{
				_param1 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[1]);
			}
			else
			{
				_param1 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[1]);
			}
			_param2 = (CInstanceMember<bool>)AgentMeta.ParseProperty<bool>(paramStrs[2]);
		}

		public override void Run(Agent self)
		{
			_param1.Run(self);
			((DramaAgent)Utils.GetParentAgent(self, _instance)).NPC_moveTo(_param0.GetValue(self), _param1.GetValue(self), _param2.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create : CAgentMethodBase<uint>
	{
		private CInstanceMember<int> _param0;

		private CInstanceMember<Vector3> _param1;

		private CInstanceMember<float> _param2;

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create(CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create rhs)
			: base((CAgentMethodBase<uint>)rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[0]);
			if (paramStrs[1].StartsWith("{"))
			{
				_param1 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[1]);
			}
			else
			{
				_param1 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[1]);
			}
			_param2 = (CInstanceMember<float>)AgentMeta.ParseProperty<float>(paramStrs[2]);
		}

		public override void Run(Agent self)
		{
			_param1.Run(self);
			Agent parentAgent = Utils.GetParentAgent(self, _instance);
			_returnValue.value = ((DramaAgent)parentAgent).Character_create(_param0.GetValue(self), _param1.GetValue(self), _param2.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo : CAgentMethodVoidBase
	{
		private CInstanceMember<int> _param0;

		private CInstanceMember<Vector3> _param1;

		private CInstanceMember<bool> _param2;

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo(CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = (CInstanceMember<int>)AgentMeta.ParseProperty<int>(paramStrs[0]);
			if (paramStrs[1].StartsWith("{"))
			{
				_param1 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[1]);
			}
			else
			{
				_param1 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[1]);
			}
			_param2 = (CInstanceMember<bool>)AgentMeta.ParseProperty<bool>(paramStrs[2]);
		}

		public override void Run(Agent self)
		{
			_param1.Run(self);
			((DramaAgent)Utils.GetParentAgent(self, _instance)).Character_moveTo(_param0.GetValue(self), _param1.GetValue(self), _param2.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition : CAgentMethodVoidBase
	{
		private CInstanceMember<string> _param0;

		private CInstanceMember<Vector3> _param1;

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition(CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_param0 = (CInstanceMember<string>)AgentMeta.ParseProperty<string>(paramStrs[0]);
			if (paramStrs[1].StartsWith("{"))
			{
				_param1 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[1]);
			}
			else
			{
				_param1 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[1]);
			}
		}

		public override void Run(Agent self)
		{
			_param1.Run(self);
			((DramaAgent)Utils.GetParentAgent(self, _instance)).UI_changePosition(_param0.GetValue(self), _param1.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle : CAgentMethodBase<float>
	{
		private CInstanceMember<Vector3> _param0;

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle(CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle rhs)
			: base((CAgentMethodBase<float>)rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			if (paramStrs[0].StartsWith("{"))
			{
				_param0 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[0]);
			}
			else
			{
				_param0 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[0]);
			}
		}

		public override void Run(Agent self)
		{
			_param0.Run(self);
			Agent parentAgent = Utils.GetParentAgent(self, _instance);
			_returnValue.value = ((DramaSelectorAgent)parentAgent).Player_faceToPositionAngle(_param0.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition : CAgentMethodVoidBase
	{
		private CInstanceMember<Vector3> _param0;

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition(CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			if (paramStrs[0].StartsWith("{"))
			{
				_param0 = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[0]);
			}
			else
			{
				_param0 = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[0]);
			}
		}

		public override void Run(Agent self)
		{
			_param0.Run(self);
			((DramaSelectorAgent)Utils.GetParentAgent(self, _instance)).Player_faceToPosition(_param0.GetValue(self));
		}
	}

	private class CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition : CAgentMethodVoidBase
	{
		private CInstanceMember<string> _in_uiName;

		private CInstanceMember<Vector3> _in_localPosition;

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition()
		{
		}

		public CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition(CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition rhs)
			: base(rhs)
		{
		}

		public override IMethod Clone()
		{
			return new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition(this);
		}

		public override void Load(string instance, string[] paramStrs)
		{
			_instance = instance;
			_in_uiName = (CInstanceMember<string>)AgentMeta.ParseProperty<string>(paramStrs[0]);
			if (paramStrs[1].StartsWith("{"))
			{
				_in_localPosition = new CInstanceConst_UnityEngine_Vector3("UnityEngine.Vector3", paramStrs[1]);
			}
			else
			{
				_in_localPosition = (CInstanceMember<Vector3>)AgentMeta.ParseProperty<Vector3>(paramStrs[1]);
			}
		}

		public override void Run(Agent self)
		{
			_in_localPosition.Run(self);
			((DramaSelectorAgent)Utils.GetParentAgent(self, _instance)).UI_changePosition(_in_uiName.GetValue(self), _in_localPosition.GetValue(self));
		}
	}

	public override bool Load()
	{
		AgentMeta.TotalSignature = 2618213437u;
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
		agentMeta = new AgentMeta(4116515033u);
		AgentMeta._AgentMetas_.set_Item(3855860526u, agentMeta);
		agentMeta.RegisterMemberProperty(2149120718u, new CMemberProperty<string>("AILoopCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).AILoopCounter = value;
		}, (Agent self) => ((DCombatCore)self).AILoopCounter));
		agentMeta.RegisterMemberProperty(1221371230u, new CMemberProperty<string>("AISupportDodge", (Agent self, string value) =>
		{
			((DCombatCore)self).AISupportDodge = value;
		}, (Agent self) => ((DCombatCore)self).AISupportDodge));
		agentMeta.RegisterMemberProperty(2080868097u, new CMemberProperty<int>("AISupportDodgeBuffGroup", (Agent self, int value) =>
		{
			((DCombatCore)self).AISupportDodgeBuffGroup = value;
		}, (Agent self) => ((DCombatCore)self).AISupportDodgeBuffGroup));
		agentMeta.RegisterMemberProperty(4236069629u, new CMemberProperty<bool>("AISupportInLongPress", (Agent self, bool value) =>
		{
			((DCombatCore)self).AISupportInLongPress = value;
		}, (Agent self) => ((DCombatCore)self).AISupportInLongPress));
		agentMeta.RegisterMemberProperty(2890922835u, new CMemberProperty<string>("AISupportLongPress", (Agent self, string value) =>
		{
			((DCombatCore)self)._set_AISupportLongPress(value);
		}, (Agent self) => ((DCombatCore)self)._get_AISupportLongPress()));
		agentMeta.RegisterMemberProperty(3315072761u, new CMemberProperty<float>("AISupportStaminaLimit", (Agent self, float value) =>
		{
			((DCombatCore)self).AISupportStaminaLimit = value;
		}, (Agent self) => ((DCombatCore)self).AISupportStaminaLimit));
		agentMeta.RegisterMemberProperty(1591060034u, new CMemberProperty<string>("AISupportSwitchSkillCDCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).AISupportSwitchSkillCDCounter = value;
		}, (Agent self) => ((DCombatCore)self).AISupportSwitchSkillCDCounter));
		agentMeta.RegisterMemberProperty(723874063u, new CMemberProperty<string>("AtkCDCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).AtkCDCounter = value;
		}, (Agent self) => ((DCombatCore)self).AtkCDCounter));
		agentMeta.RegisterMemberProperty(895688374u, new CMemberProperty<float>("AttackDistanceSet", (Agent self, float value) =>
		{
			((DCombatCore)self).AttackDistanceSet = value;
		}, (Agent self) => ((DCombatCore)self).AttackDistanceSet));
		agentMeta.RegisterMemberProperty(2128372014u, new CMemberProperty<string>("AttAllowedWaitCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).AttAllowedWaitCounter = value;
		}, (Agent self) => ((DCombatCore)self).AttAllowedWaitCounter));
		agentMeta.RegisterMemberProperty(2627510748u, new CMemberProperty<float>("BornTimeSet", (Agent self, float value) =>
		{
			((DCombatCore)self)._set_BornTimeSet(value);
		}, (Agent self) => ((DCombatCore)self)._get_BornTimeSet()));
		agentMeta.RegisterMemberProperty(648313320u, new CMemberProperty<string>("ChaseLimitCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).ChaseLimitCounter = value;
		}, (Agent self) => ((DCombatCore)self).ChaseLimitCounter));
		agentMeta.RegisterMemberProperty(1102504526u, new CMemberProperty<string>("ChaseLimitOdometer", (Agent self, string value) =>
		{
			((DCombatCore)self).ChaseLimitOdometer = value;
		}, (Agent self) => ((DCombatCore)self).ChaseLimitOdometer));
		agentMeta.RegisterMemberProperty(2661476367u, new CMemberProperty<int>("ComboCount", (Agent self, int value) =>
		{
			((DCombatCore)self).ComboCount = value;
		}, (Agent self) => ((DCombatCore)self).ComboCount));
		agentMeta.RegisterMemberProperty(958198u, new CMemberProperty<List<string>>("ComboSkillIdxGroup", (Agent self, List<string> value) =>
		{
			((DCombatCore)self).ComboSkillIdxGroup = value;
		}, (Agent self) => ((DCombatCore)self).ComboSkillIdxGroup));
		agentMeta.RegisterMemberProperty(1070971229u, new CMemberArrayItemProperty<string>("ComboSkillIdxGroup[]", (Agent self, string value, int index) =>
		{
			((DCombatCore)self).ComboSkillIdxGroup.set_Item(index, value);
		}, (Agent self, int index) => ((DCombatCore)self).ComboSkillIdxGroup.get_Item(index)));
		agentMeta.RegisterMemberProperty(181267537u, new CMemberProperty<float>("CounterTemp", (Agent self, float value) =>
		{
			((DCombatCore)self).CounterTemp = value;
		}, (Agent self) => ((DCombatCore)self).CounterTemp));
		agentMeta.RegisterMemberProperty(4153411068u, new CMemberProperty<float>("CurrentTime", (Agent self, float value) =>
		{
			((DCombatCore)self).CurrentTime = value;
		}, (Agent self) => ((DCombatCore)self).CurrentTime));
		agentMeta.RegisterMemberProperty(4238308663u, new CMemberProperty<MonsterActionMode>("DecisionActionMode", (Agent self, MonsterActionMode value) =>
		{
			((DCombatCore)self).DecisionActionMode = value;
		}, (Agent self) => ((DCombatCore)self).DecisionActionMode));
		agentMeta.RegisterMemberProperty(938316777u, new CMemberProperty<int>("DecisionTemp", (Agent self, int value) =>
		{
			((DCombatCore)self).DecisionTemp = value;
		}, (Agent self) => ((DCombatCore)self).DecisionTemp));
		agentMeta.RegisterMemberProperty(3666410550u, new CMemberProperty<int>("DefCDCount", (Agent self, int value) =>
		{
			((DCombatCore)self).DefCDCount = value;
		}, (Agent self) => ((DCombatCore)self).DefCDCount));
		agentMeta.RegisterMemberProperty(477525334u, new CMemberProperty<int>("DefCDSet", (Agent self, int value) =>
		{
			((DCombatCore)self).DefCDSet = value;
		}, (Agent self) => ((DCombatCore)self).DefCDSet));
		agentMeta.RegisterMemberProperty(3816948490u, new CMemberProperty<int>("DustBuffGroup", (Agent self, int value) =>
		{
			((DCombatCore)self).DustBuffGroup = value;
		}, (Agent self) => ((DCombatCore)self).DustBuffGroup));
		agentMeta.RegisterMemberProperty(2975524535u, new CMemberProperty<int>("DustConfigSet", (Agent self, int value) =>
		{
			((DCombatCore)self).DustConfigSet = value;
		}, (Agent self) => ((DCombatCore)self).DustConfigSet));
		agentMeta.RegisterMemberProperty(2897431560u, new CMemberProperty<string>("EscapeCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).EscapeCounter = value;
		}, (Agent self) => ((DCombatCore)self).EscapeCounter));
		agentMeta.RegisterMemberProperty(1197529377u, new CMemberProperty<string>("FileNameWatchOn", (Agent self, string value) =>
		{
			((DCombatCore)self).FileNameWatchOn = value;
		}, (Agent self) => ((DCombatCore)self).FileNameWatchOn));
		agentMeta.RegisterMemberProperty(1469722895u, new CMemberProperty<bool>("IgnoreClassSkillCheck", (Agent self, bool value) =>
		{
			((DCombatCore)self).IgnoreClassSkillCheck = value;
		}, (Agent self) => ((DCombatCore)self).IgnoreClassSkillCheck));
		agentMeta.RegisterMemberProperty(768626898u, new CMemberProperty<bool>("IgnoreLongPressSkillCheck", (Agent self, bool value) =>
		{
			((DCombatCore)self).IgnoreLongPressSkillCheck = value;
		}, (Agent self) => ((DCombatCore)self).IgnoreLongPressSkillCheck));
		agentMeta.RegisterMemberProperty(480123436u, new CMemberProperty<bool>("IgnoreOugiSkillCheck", (Agent self, bool value) =>
		{
			((DCombatCore)self).IgnoreOugiSkillCheck = value;
		}, (Agent self) => ((DCombatCore)self).IgnoreOugiSkillCheck));
		agentMeta.RegisterMemberProperty(456557805u, new CMemberProperty<string>("InCombo", (Agent self, string value) =>
		{
			((DCombatCore)self).InCombo = value;
		}, (Agent self) => ((DCombatCore)self).InCombo));
		agentMeta.RegisterMemberProperty(3378199330u, new CMemberProperty<float>("InitAILoopCost", (Agent self, float value) =>
		{
			((DCombatCore)self).InitAILoopCost = value;
		}, (Agent self) => ((DCombatCore)self).InitAILoopCost));
		agentMeta.RegisterMemberProperty(3565856141u, new CMemberProperty<string>("InPolicy", (Agent self, string value) =>
		{
			((DCombatCore)self).InPolicy = value;
		}, (Agent self) => ((DCombatCore)self).InPolicy));
		agentMeta.RegisterMemberProperty(3106059580u, new CMemberProperty<int>("InStage", (Agent self, int value) =>
		{
			((DCombatCore)self).InStage = value;
		}, (Agent self) => ((DCombatCore)self).InStage));
		agentMeta.RegisterMemberProperty(984144922u, new CMemberProperty<int>("IsBorn", (Agent self, int value) =>
		{
			((DCombatCore)self).IsBorn = value;
		}, (Agent self) => ((DCombatCore)self).IsBorn));
		agentMeta.RegisterMemberProperty(522949316u, new CMemberProperty<bool>("IsHighPriority", (Agent self, bool value) =>
		{
			((DCombatCore)self).IsHighPriority = value;
		}, (Agent self) => ((DCombatCore)self).IsHighPriority));
		agentMeta.RegisterMemberProperty(3391707315u, new CMemberProperty<int>("isInDust", (Agent self, int value) =>
		{
			((DCombatCore)self).isInDust = value;
		}, (Agent self) => ((DCombatCore)self).isInDust));
		agentMeta.RegisterMemberProperty(1148976358u, new CMemberProperty<int>("isInDustLv", (Agent self, int value) =>
		{
			((DCombatCore)self).isInDustLv = value;
		}, (Agent self) => ((DCombatCore)self).isInDustLv));
		agentMeta.RegisterMemberProperty(3656914583u, new CMemberProperty<bool>("isManual", (Agent self, bool value) =>
		{
			((DCombatCore)self).isManual = value;
		}, (Agent self) => ((DCombatCore)self).isManual));
		agentMeta.RegisterMemberProperty(1705687901u, new CStaticMemberProperty<int>("IsManualCount", (int value) =>
		{
			DCombatCore.IsManualCount = value;
		}, () => DCombatCore.IsManualCount));
		agentMeta.RegisterMemberProperty(421841265u, new CMemberProperty<bool>("IsNeedWaitAILoop", (Agent self, bool value) =>
		{
			((DCombatCore)self).IsNeedWaitAILoop = value;
		}, (Agent self) => ((DCombatCore)self).IsNeedWaitAILoop));
		agentMeta.RegisterMemberProperty(644155714u, new CMemberProperty<bool>("IsOrderFlow", (Agent self, bool value) =>
		{
			((DCombatCore)self).IsOrderFlow = value;
		}, (Agent self) => ((DCombatCore)self).IsOrderFlow));
		agentMeta.RegisterMemberProperty(3451261234u, new CMemberProperty<int>("IsRunTo", (Agent self, int value) =>
		{
			((DCombatCore)self).IsRunTo = value;
		}, (Agent self) => ((DCombatCore)self).IsRunTo));
		agentMeta.RegisterMemberProperty(3840858119u, new CMemberProperty<int>("isStageActCount", (Agent self, int value) =>
		{
			((DCombatCore)self).isStageActCount = value;
		}, (Agent self) => ((DCombatCore)self).isStageActCount));
		agentMeta.RegisterMemberProperty(3540646192u, new CMemberProperty<bool>("isSummonPre", (Agent self, bool value) =>
		{
			((DCombatCore)self).isSummonPre = value;
		}, (Agent self) => ((DCombatCore)self).isSummonPre));
		agentMeta.RegisterMemberProperty(3829698121u, new CMemberProperty<bool>("isTriggered", (Agent self, bool value) =>
		{
			((DCombatCore)self).isTriggered = value;
		}, (Agent self) => ((DCombatCore)self).isTriggered));
		agentMeta.RegisterMemberProperty(3233438513u, new CMemberProperty<bool>("IsWeakened", (Agent self, bool value) =>
		{
			((DCombatCore)self).IsWeakened = value;
		}, (Agent self) => ((DCombatCore)self).IsWeakened));
		agentMeta.RegisterMemberProperty(1474530998u, new CMemberProperty<Vector3>("LastBias", (Agent self, Vector3 value) =>
		{
			((DCombatCore)self).LastBias = value;
		}, (Agent self) => ((DCombatCore)self).LastBias));
		agentMeta.RegisterMemberProperty(3631158940u, new CMemberProperty<int>("MasterAwakenLevel", (Agent self, int value) =>
		{
			((DCombatCore)self).MasterAwakenLevel = value;
		}, (Agent self) => ((DCombatCore)self).MasterAwakenLevel));
		agentMeta.RegisterMemberProperty(3264404557u, new CMemberProperty<string>("MechanismActiveCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).MechanismActiveCounter = value;
		}, (Agent self) => ((DCombatCore)self).MechanismActiveCounter));
		agentMeta.RegisterMemberProperty(3183670797u, new CMemberProperty<string>("MechanismIntervalCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).MechanismIntervalCounter = value;
		}, (Agent self) => ((DCombatCore)self).MechanismIntervalCounter));
		agentMeta.RegisterMemberProperty(3831158278u, new CMemberProperty<int>("MechanismSearchArrayBuff", (Agent self, int value) =>
		{
			((DCombatCore)self).MechanismSearchArrayBuff = value;
		}, (Agent self) => ((DCombatCore)self).MechanismSearchArrayBuff));
		agentMeta.RegisterMemberProperty(3715715310u, new CMemberProperty<int>("ModeBranch", (Agent self, int value) =>
		{
			((DCombatCore)self).ModeBranch = value;
		}, (Agent self) => ((DCombatCore)self).ModeBranch));
		agentMeta.RegisterMemberProperty(4270062265u, new CMemberProperty<float>("ParamFloat", (Agent self, float value) =>
		{
			((DCombatCore)self).ParamFloat = value;
		}, (Agent self) => ((DCombatCore)self).ParamFloat));
		agentMeta.RegisterMemberProperty(1338335582u, new CMemberProperty<int>("ParamInt", (Agent self, int value) =>
		{
			((DCombatCore)self).ParamInt = value;
		}, (Agent self) => ((DCombatCore)self).ParamInt));
		agentMeta.RegisterMemberProperty(1674848853u, new CMemberProperty<string>("ParamString", (Agent self, string value) =>
		{
			((DCombatCore)self).ParamString = value;
		}, (Agent self) => ((DCombatCore)self).ParamString));
		agentMeta.RegisterMemberProperty(239272973u, new CMemberProperty<string>("ParamString_ActSkill", (Agent self, string value) =>
		{
			((DCombatCore)self).ParamString_ActSkill = value;
		}, (Agent self) => ((DCombatCore)self).ParamString_ActSkill));
		agentMeta.RegisterMemberProperty(1540684224u, new CMemberProperty<List<string>>("PolicyComboGroup", (Agent self, List<string> value) =>
		{
			((DCombatCore)self).PolicyComboGroup = value;
		}, (Agent self) => ((DCombatCore)self).PolicyComboGroup));
		agentMeta.RegisterMemberProperty(2415457874u, new CMemberArrayItemProperty<string>("PolicyComboGroup[]", (Agent self, string value, int index) =>
		{
			((DCombatCore)self).PolicyComboGroup.set_Item(index, value);
		}, (Agent self, int index) => ((DCombatCore)self).PolicyComboGroup.get_Item(index)));
		agentMeta.RegisterMemberProperty(1412633135u, new CMemberProperty<List<string>>("SceneMarkerList", (Agent self, List<string> value) =>
		{
			((DCombatCore)self).SceneMarkerList = value;
		}, (Agent self) => ((DCombatCore)self).SceneMarkerList));
		agentMeta.RegisterMemberProperty(4021655697u, new CMemberArrayItemProperty<string>("SceneMarkerList[]", (Agent self, string value, int index) =>
		{
			((DCombatCore)self).SceneMarkerList.set_Item(index, value);
		}, (Agent self, int index) => ((DCombatCore)self).SceneMarkerList.get_Item(index)));
		agentMeta.RegisterMemberProperty(2938898035u, new CMemberProperty<string>("SelfGroupName", (Agent self, string value) =>
		{
			((DCombatCore)self).SelfGroupName = value;
		}, (Agent self) => ((DCombatCore)self).SelfGroupName));
		agentMeta.RegisterMemberProperty(4167101618u, new CMemberProperty<int>("SelfRoleID", (Agent self, int value) =>
		{
			((DCombatCore)self).SelfRoleID = value;
		}, (Agent self) => ((DCombatCore)self).SelfRoleID));
		agentMeta.RegisterMemberProperty(2324868549u, new CMemberProperty<int>("SkillChose", (Agent self, int value) =>
		{
			((DCombatCore)self).SkillChose = value;
		}, (Agent self) => ((DCombatCore)self).SkillChose));
		agentMeta.RegisterMemberProperty(63239413u, new CMemberProperty<string>("SkillChoseAlias", (Agent self, string value) =>
		{
			((DCombatCore)self).SkillChoseAlias = value;
		}, (Agent self) => ((DCombatCore)self).SkillChoseAlias));
		agentMeta.RegisterMemberProperty(3355363706u, new CMemberProperty<int>("SkillChoseSave", (Agent self, int value) =>
		{
			((DCombatCore)self).SkillChoseSave = value;
		}, (Agent self) => ((DCombatCore)self).SkillChoseSave));
		agentMeta.RegisterMemberProperty(3715770552u, new CMemberProperty<int>("SkillChoseTemp", (Agent self, int value) =>
		{
			((DCombatCore)self).SkillChoseTemp = value;
		}, (Agent self) => ((DCombatCore)self).SkillChoseTemp));
		agentMeta.RegisterMemberProperty(4133378643u, new CMemberProperty<float>("SkillFixTemp", (Agent self, float value) =>
		{
			((DCombatCore)self).SkillFixTemp = value;
		}, (Agent self) => ((DCombatCore)self).SkillFixTemp));
		agentMeta.RegisterMemberProperty(2662610743u, new CMemberProperty<int>("SkillLength", (Agent self, int value) =>
		{
			((DCombatCore)self).SkillLength = value;
		}, (Agent self) => ((DCombatCore)self).SkillLength));
		agentMeta.RegisterMemberProperty(353070649u, new CMemberProperty<int>("SkillNum", (Agent self, int value) =>
		{
			((DCombatCore)self).SkillNum = value;
		}, (Agent self) => ((DCombatCore)self).SkillNum));
		agentMeta.RegisterMemberProperty(1420029994u, new CMemberProperty<List<string>>("StagePolicyGroup", (Agent self, List<string> value) =>
		{
			((DCombatCore)self).StagePolicyGroup = value;
		}, (Agent self) => ((DCombatCore)self).StagePolicyGroup));
		agentMeta.RegisterMemberProperty(1387616999u, new CMemberArrayItemProperty<string>("StagePolicyGroup[]", (Agent self, string value, int index) =>
		{
			((DCombatCore)self).StagePolicyGroup.set_Item(index, value);
		}, (Agent self, int index) => ((DCombatCore)self).StagePolicyGroup.get_Item(index)));
		agentMeta.RegisterMemberProperty(2596131628u, new CMemberProperty<int>("StagePolicyIdx", (Agent self, int value) =>
		{
			((DCombatCore)self).StagePolicyIdx = value;
		}, (Agent self) => ((DCombatCore)self).StagePolicyIdx));
		agentMeta.RegisterMemberProperty(2780710497u, new CMemberProperty<int>("SummonLimit", (Agent self, int value) =>
		{
			((DCombatCore)self).SummonLimit = value;
		}, (Agent self) => ((DCombatCore)self).SummonLimit));
		agentMeta.RegisterMemberProperty(171173967u, new CMemberProperty<int>("SummonNum", (Agent self, int value) =>
		{
			((DCombatCore)self).SummonNum = value;
		}, (Agent self) => ((DCombatCore)self).SummonNum));
		agentMeta.RegisterMemberProperty(448808725u, new CMemberProperty<int>("SummonSkillIndex", (Agent self, int value) =>
		{
			((DCombatCore)self).SummonSkillIndex = value;
		}, (Agent self) => ((DCombatCore)self).SummonSkillIndex));
		agentMeta.RegisterMemberProperty(2531273814u, new CMemberProperty<string>("UnAttackedCounter", (Agent self, string value) =>
		{
			((DCombatCore)self).UnAttackedCounter = value;
		}, (Agent self) => ((DCombatCore)self).UnAttackedCounter));
		agentMeta.RegisterMemberProperty(3118930766u, new CMemberProperty<int>("WatchOnNumRandom", (Agent self, int value) =>
		{
			((DCombatCore)self).WatchOnNumRandom = value;
		}, (Agent self) => ((DCombatCore)self).WatchOnNumRandom));
		agentMeta.RegisterMethod(2071144712u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DCombatCore)self).BossRobot_changeDefaultAction(param0);
		}));
		agentMeta.RegisterMethod(1764212478u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((DCombatCore)self).BossRobot_changeHandCollider(param0);
		}));
		agentMeta.RegisterMethod(2001630672u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).BossRobot_lockDir();
		}));
		agentMeta.RegisterMethod(3047422187u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).BossRobot_lockPos();
		}));
		agentMeta.RegisterMethod(917964387u, new CAgentMethodVoid<List<string>, List<Vector3>, bool>((Agent self, List<string> talk_string, List<Vector3> talk_time, bool dark_side) =>
		{
			((DCombatCore)self).Boss_talk(talk_string, talk_time, dark_side);
		}));
		agentMeta.RegisterMethod(2041574266u, new CAgentMethodVoid<float>((Agent self, float in_Value) =>
		{
			((DCombatCore)self).LogFloatValue(in_Value);
		}));
		agentMeta.RegisterMethod(1010064518u, new CAgentMethodVoid<int>((Agent self, int in_Value) =>
		{
			((DCombatCore)self).LogIntValue(in_Value);
		}));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(545531807u, new CAgentMethodVoid<string>((Agent self, string in_Value) =>
		{
			((DCombatCore)self).LogStringValue(in_Value);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(3320748140u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DCombatCore)self).ActiveAnim(param0);
		}));
		agentMeta.RegisterMethod(1292234433u, new CAgentMethodVoid<string, string, bool, bool, float, string>((Agent self, string in_name, string in_bindPoint, bool in_followPos, bool in_followRot, float in_lifeTime, string in_alias) =>
		{
			((DCombatCore)self).Effect_play(in_name, in_bindPoint, in_followPos, in_followRot, in_lifeTime, in_alias);
		}));
		agentMeta.RegisterMethod(3282735389u, new CAgentMethod<float, string, CounterParam>((Agent self, string CounterKey, CounterParam ParamType) => ((DCombatCore)self).GetCounterValue(CounterKey, ParamType)));
		agentMeta.RegisterMethod(420134307u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetSelfAISupportDodgeCD()));
		agentMeta.RegisterMethod(4174374674u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetSelfAIattackCD()));
		agentMeta.RegisterMethod(2690909775u, new CAgentMethod<int, string>((Agent self, string charAlias) => ((DCombatCore)self).GetSelfIdxinListByAlias(charAlias)));
		agentMeta.RegisterMethod(1126614389u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetSelfAILoopCD()));
		agentMeta.RegisterMethod(411702248u, new CAgentMethodVoid<TargetType, bool, string, SearchTargetMode, bool, bool, bool>((Agent self, TargetType TargetType, bool include_neutral, string buffAlias, SearchTargetMode searchTargetMode, bool ignoreCloaking, bool is_selfInstigate, bool is_OwnerInstigate) =>
		{
			((DCombatCore)self).FindTargetHasBuff(TargetType, include_neutral, buffAlias, searchTargetMode, ignoreCloaking, is_selfInstigate, is_OwnerInstigate);
		}));
		agentMeta.RegisterMethod(4161530785u, new CAgentMethodVoid<bool, bool>((Agent self, bool include_neutral, bool is_coercion) =>
		{
			((DCombatCore)self).FindHostileTarget(include_neutral, is_coercion);
		}));
		agentMeta.RegisterMethod(2666281743u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).FindMarkTarget();
		}));
		agentMeta.RegisterMethod(2081974532u, new CAgentMethodVoid<int>((Agent self, int targetIdx) =>
		{
			((DCombatCore)self).FindPlayerTarget(targetIdx);
		}));
		agentMeta.RegisterMethod(1798024513u, new CAgentMethodVoid<bool>((Agent self, bool include_neutral) =>
		{
			((DCombatCore)self).FindMiniHPTarget(include_neutral);
		}));
		agentMeta.RegisterMethod(1032873764u, new CAgentMethodVoid<int, bool>((Agent self, int character_id, bool include_neatral) =>
		{
			((DCombatCore)self).FindDesignatedCharacter(character_id, include_neatral);
		}));
		agentMeta.RegisterMethod(4227329445u, new CAgentMethodVoid<string>((Agent self, string MonsterGroup) =>
		{
			((DCombatCore)self).FindDesignatedGroupCharacter(MonsterGroup);
		}));
		agentMeta.RegisterMethod(318265588u, new CAgentMethodVoid<bool>((Agent self, bool is_coercion) =>
		{
			((DCombatCore)self).FindMasterTarget(is_coercion);
		}));
		agentMeta.RegisterMethod(3151062568u, new CAgentMethod<bool, string, float, float, float, float, bool>((Agent self, string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime, bool IsCover) => ((DCombatCore)self).RequestCreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime, IsCover)));
		agentMeta.RegisterMethod(2931802602u, new CAgentMethod<bool, int, float, float>((Agent self, int in_skillIdx, float in_skillCD, float in_distance) => ((DCombatCore)self).TryToCreateSkillCounter(in_skillIdx, in_skillCD, in_distance)));
		agentMeta.RegisterMethod(2678342898u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DCombatCore)self).TryAutoAttack(param0)));
		agentMeta.RegisterMethod(3723186796u, new CAgentMethod<bool, int, bool>((Agent self, int in_skillIdx, bool is_buttonPress) => ((DCombatCore)self).TryAutoAttacknpc(in_skillIdx, is_buttonPress)));
		agentMeta.RegisterMethod(885001285u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).RequestInitPatrolByDungeonSettings()));
		agentMeta.RegisterMethod(3242375216u, new CAgentMethod<bool, string, string, float>((Agent self, string EffectAlias, string BindPoint, float posSmooth) => ((DCombatCore)self).TrytoFollowOwnerEffectBind(EffectAlias, BindPoint, posSmooth)));
		agentMeta.RegisterMethod(2410620852u, new CAgentMethod<bool, string, float>((Agent self, string BindPoint, float posSmooth) => ((DCombatCore)self).TrytoFollowOwnerBind(BindPoint, posSmooth)));
		agentMeta.RegisterMethod(3572866730u, new CAgentMethod<bool, string, bool>((Agent self, string SceneObject, bool IsOverWrite) => ((DCombatCore)self).TryToGetMarkerListInChildren(SceneObject, IsOverWrite)));
		agentMeta.RegisterMethod(3265383669u, new CAgentMethod<bool, string, int, bool>((Agent self, string charAlias, int numLimit, bool isStackMode) => ((DCombatCore)self).TryToApplyCharGroupListByAlias(charAlias, numLimit, isStackMode)));
		agentMeta.RegisterMethod(3674218943u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).TryToChaseTarget()));
		agentMeta.RegisterMethod(3098439946u, new CAgentMethod<bool, string, bool>((Agent self, string comboFlowName, bool ignoreInCombo) => ((DCombatCore)self).TryToStartComboFlow(comboFlowName, ignoreInCombo)));
		agentMeta.RegisterMethod(2596077634u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).TryToStartOrderFlow()));
		agentMeta.RegisterMethod(559985852u, new CAgentMethod<bool, bool>((Agent self, bool SwitchON) => ((DCombatCore)self).TryToSwitchHerdStruggle(SwitchON)));
		agentMeta.RegisterMethod(2698140614u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).RequestInFight()));
		agentMeta.RegisterMethod(433847695u, new CAgentMethod<bool, AISmoothType, float>((Agent self, AISmoothType AISmoothType, float inDistance) => ((DCombatCore)self).TryMoveToGuideMarker(AISmoothType, inDistance)));
		agentMeta.RegisterMethod(1782321568u, new CAgentMethod<bool, bool, bool, string>((Agent self, bool is_Run, bool is_FindFarthestPoint, string in_PatrolCDCounter) => ((DCombatCore)self).TryToPatrolMove(is_Run, is_FindFarthestPoint, in_PatrolCDCounter)));
		agentMeta.RegisterMethod(781566750u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).RequestUnfoldATField()));
		agentMeta.RegisterMethod(2930388442u, new CAgentMethod<bool, int, int, bool>((Agent self, int in_PolicyIdx, int in_comboIdx, bool ignoreInCombo) => ((DCombatCore)self).ApplyToStartCurPolicyCombo(in_PolicyIdx, in_comboIdx, ignoreInCombo)));
		agentMeta.RegisterMethod(3377137135u, new CAgentMethod<int, int>((Agent self, int param0) => ((DCombatCore)self).GetNumberOfRoleType(param0)));
		agentMeta.RegisterMethod(1750612713u, new CAgentMethod<int, string>((Agent self, string in_alias) => ((DCombatCore)self).GetNumberOfAlias(in_alias)));
		agentMeta.RegisterMethod(3032262881u, new CAgentMethod<int, TargetType, CharacterCamp, bool>((Agent self, TargetType TargetType, CharacterCamp TargetCamp, bool IncludeNeutral) => ((DCombatCore)self).GetNumOfTargetType(TargetType, TargetCamp, IncludeNeutral)));
		agentMeta.RegisterMethod(1981057243u, new CAgentMethod<int, string, bool>((Agent self, string in_GroupName, bool is_ExceptSelf) => ((DCombatCore)self).getGroupMonsterNum(in_GroupName, is_ExceptSelf)));
		agentMeta.RegisterMethod(2727678483u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetSelfAideNum()));
		agentMeta.RegisterMethod(1247541025u, new CAgentMethodVoid<string, int, float, int>((Agent self, string fileNameWatchOn, int dustConfigSet, float bornTimeSet, int bornArmorBuff) =>
		{
			((DCombatCore)self).BornSettings(fileNameWatchOn, dustConfigSet, bornTimeSet, bornArmorBuff);
		}));
		agentMeta.RegisterMethod(1865538465u, new CAgentMethodVoid<string, float, float, float, float>((Agent self, string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime) =>
		{
			((DCombatCore)self).CreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime);
		}));
		agentMeta.RegisterMethod(113284735u, new CAgentMethod<int, string, int, bool>((Agent self, string randomListName, int idexCount, bool isCoverSave) => ((DCombatCore)self).CreateRandomList(randomListName, idexCount, isCoverSave)));
		agentMeta.RegisterMethod(2580940138u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).PrintfGenParam();
		}));
		agentMeta.RegisterMethod(1636810304u, new CAgentMethodVoid<string>((Agent self, string in_counterName) =>
		{
			((DCombatCore)self).CombatLogCounter(in_counterName);
		}));
		agentMeta.RegisterMethod(42395830u, new CAgentMethod<EBTStatus, float>((Agent self, float time) => ((DCombatCore)self).wait_time(time)));
		agentMeta.RegisterMethod(2288004566u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).AISupportTryToInvokeMateSwitchWithOugiReady()));
		agentMeta.RegisterMethod(4044597904u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).AISupportTryToInvokeMateSwitchSkill()));
		agentMeta.RegisterMethod(1962889860u, new CAgentMethodVoid<List<string>>((Agent self, List<string> chooseSkillIdx) =>
		{
			((DCombatCore)self).SetAISupportSkillLauncher(chooseSkillIdx);
		}));
		agentMeta.RegisterMethod(2899464133u, new CAgentMethod<float, int, string>((Agent self, int in_skillNum, string in_skillAlias) => ((DCombatCore)self).GetAISupportSkillChoseDistance(in_skillNum, in_skillAlias)));
		agentMeta.RegisterMethod(1090349405u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetAISupportSkillNum()));
		agentMeta.RegisterMethod(341493096u, new CAgentMethod<int, int, string>((Agent self, int in_skillNum, string in_skillAlias) => ((DCombatCore)self).GetAISupportSkillChose(in_skillNum, in_skillAlias)));
		agentMeta.RegisterMethod(169885325u, new CAgentMethod<bool, int, string>((Agent self, int in_skillIdx, string in_skillAlias) => ((DCombatCore)self).CheckAISupportSelectSkillAllowed(in_skillIdx, in_skillAlias)));
		agentMeta.RegisterMethod(2098141081u, new CAgentMethod<bool, int, string>((Agent self, int in_skillIdx, string in_skillAlias) => ((DCombatCore)self).AISupportCheckSkillState(in_skillIdx, in_skillAlias)));
		agentMeta.RegisterMethod(128169465u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckAISupportSelfHasMaxSlp()));
		agentMeta.RegisterMethod(988183123u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckAISupportHasTeamMateWithMaxSlp()));
		agentMeta.RegisterMethod(1783731742u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckAISupportHasTeamMateWithOugiReady()));
		agentMeta.RegisterMethod(1267666383u, new CAgentMethodVoid<int, float, bool>((Agent self, int BuffId, float BuffTime, bool IsBuffGroup) =>
		{
			((DCombatCore)self).AddBuffToAlly(BuffId, BuffTime, IsBuffGroup);
		}));
		agentMeta.RegisterMethod(4258331350u, new CAgentMethodVoid<int, float, bool, string>((Agent self, int in_buffID, float in_buffLife, bool isBuffGroup, string in_groupCode) =>
		{
			((DCombatCore)self).AddBuffToMonsterGroup(in_buffID, in_buffLife, isBuffGroup, in_groupCode);
		}));
		agentMeta.RegisterMethod(205353672u, new CAgentMethodVoid<int, float>((Agent self, int param0, float param1) =>
		{
			((DCombatCore)self).AddBuff(param0, param1);
		}));
		agentMeta.RegisterMethod(65614642u, new CAgentMethodVoid<int, float>((Agent self, int BuffGroupID, float LifeTime) =>
		{
			((DCombatCore)self).AddBuffGroup(BuffGroupID, LifeTime);
		}));
		agentMeta.RegisterMethod(372408542u, new CAgentMethodVoid<float, string>((Agent self, float in_buffLife, string in_buffGroupAlias) =>
		{
			((DCombatCore)self).AddExtraBlueBuffGroup(in_buffLife, in_buffGroupAlias);
		}));
		agentMeta.RegisterMethod(920401340u, new CAgentMethodVoid<string>((Agent self, string in_CounterName) =>
		{
			((DCombatCore)self).InitAliasCounterByStageState(in_CounterName);
		}));
		agentMeta.RegisterMethod(3681644264u, new CAgentMethodVoid<bool, int>((Agent self, bool include_neutral, int target_number) =>
		{
			((DCombatCore)self).FindThreatenedTarget(include_neutral, target_number);
		}));
		agentMeta.RegisterMethod(1529377772u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).AddAuraBuffGroupByCharAlias();
		}));
		agentMeta.RegisterMethod(3012900685u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).AddTriggerAuxByCharAlias();
		}));
		agentMeta.RegisterMethod(3710786889u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).AddIndividualsBuffByCharAlias();
		}));
		agentMeta.RegisterMethod(1685894423u, new CAgentMethodVoid<string, AICounterUpdateType>((Agent self, string CounterName, AICounterUpdateType CounterUpdateType) =>
		{
			((DCombatCore)self).UpdateAICounter(CounterName, CounterUpdateType);
		}));
		agentMeta.RegisterMethod(2278091894u, new CAgentMethod<bool, int>((Agent self, int StageSet) => ((DCombatCore)self).TryToSwitchStage(StageSet)));
		agentMeta.RegisterMethod(1183848905u, new CAgentMethodVoid<string, string, float>((Agent self, string scriptName, string funcName, float timeInterval) =>
		{
			((DCombatCore)self).WatchOn(scriptName, funcName, timeInterval);
		}));
		agentMeta.RegisterMethod(1637928881u, new CAgentMethodVoid<string, MonsterWatchOnType, int, float, float>((Agent self, string ScriptName, MonsterWatchOnType WanderType, int SampleNum, float MinActTime, float ActTimeDelta) =>
		{
			((DCombatCore)self).MonsterWatchOn(ScriptName, WanderType, SampleNum, MinActTime, ActTimeDelta);
		}));
		agentMeta.RegisterMethod(409760916u, new CAgentMethod<bool, string, int, int, bool, bool, string>((Agent self, string bullet_alias, int bulletId, int targetType, bool followPos, bool followRot, string bindPoint) => ((DCombatCore)self).MechanismRequestCreateMovingWalls(bullet_alias, bulletId, targetType, followPos, followRot, bindPoint)));
		agentMeta.RegisterMethod(3571838087u, new CAgentMethod<int, int, int>((Agent self, int ParamInt, int Num) => ((DCombatCore)self).GetMantissaOfIntValue(ParamInt, Num)));
		agentMeta.RegisterMethod(2703800761u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetCurrentStage()));
		agentMeta.RegisterMethod(14093626u, new CAgentMethod<float, TargetType>((Agent self, TargetType TargetType) => ((DCombatCore)self).GetTargetRpRatio(TargetType)));
		agentMeta.RegisterMethod(3987480793u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetTargetHpRatio()));
		agentMeta.RegisterMethod(2510893365u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetNowTime()));
		agentMeta.RegisterMethod(1761926177u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetNowStamina()));
		agentMeta.RegisterMethod(3217148431u, new CAgentMethod<string, int>((Agent self, int ParamIdx) => ((DCombatCore)self).GetGenParamIdx(ParamIdx)));
		agentMeta.RegisterMethod(721883394u, new CAgentMethod<string>((Agent self) => ((DCombatCore)self).GetGenTargetGroupDefine()));
		agentMeta.RegisterMethod(1781085632u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetGenDistanceDefine()));
		agentMeta.RegisterMethod(2051560643u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetGenLogicType()));
		agentMeta.RegisterMethod(362924823u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetGenLogicTypeMode()));
		agentMeta.RegisterMethod(3408549716u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetGenHpRatioDefine()));
		agentMeta.RegisterMethod(3141262269u, new CAgentMethod<string>((Agent self) => ((DCombatCore)self).GetGenPatrolNode()));
		agentMeta.RegisterMethod(1254219731u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetMechanismColdType()));
		agentMeta.RegisterMethod(718580878u, new CAgentMethod<int, int, bool, int>((Agent self, int TargetType, bool include_neutral, int BuffID) => ((DCombatCore)self).CountTargetCampMemberHasBuff(TargetType, include_neutral, BuffID)));
		agentMeta.RegisterMethod(1939786773u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType targetType, string buffAlias) => ((DCombatCore)self).GetTargetBuffCountOfAlias(targetType, buffAlias)));
		agentMeta.RegisterMethod(530147303u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType TargetType, string BuffAlias) => ((DCombatCore)self).GetTargetBuffOfAlias(TargetType, BuffAlias)));
		agentMeta.RegisterMethod(3741770095u, new CAgentMethod<int, float>((Agent self, float in_hpRatio) => ((DCombatCore)self).CountPlayerTeamMemberLower(in_hpRatio)));
		agentMeta.RegisterMethod(1891035208u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetManualDtime()));
		agentMeta.RegisterMethod(4252223979u, new CAgentMethod<int, int>((Agent self, int in_skillIdx) => ((DCombatCore)self).GetChoseSkillType(in_skillIdx)));
		agentMeta.RegisterMethod(704121826u, new CAgentMethod<float, int>((Agent self, int mon_id) => ((DCombatCore)self).GetDistanceToMonster(mon_id)));
		agentMeta.RegisterMethod(3882730450u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetDistanceToTarget()));
		agentMeta.RegisterMethod(1851825767u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetDistanceToPlayer()));
		agentMeta.RegisterMethod(1019047048u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetDistanceToMaster()));
		agentMeta.RegisterMethod(2077020788u, new CAgentMethod<float, int>((Agent self, int mon_id) => ((DCombatCore)self).GetMonsterHpRatio(mon_id)));
		agentMeta.RegisterMethod(3626475836u, new CAgentMethod<float, int>((Agent self, int in_skillIdx) => ((DCombatCore)self).GetSkillRange(in_skillIdx)));
		agentMeta.RegisterMethod(1698041310u, new CAgentMethod<int, string>((Agent self, string in_Combo) => ((DCombatCore)self).GetComboStep(in_Combo)));
		agentMeta.RegisterMethod(2403655176u, new CAgentMethod<int, string>((Agent self, string randomListName) => ((DCombatCore)self).GetRandomListResult(randomListName)));
		agentMeta.RegisterMethod(1567588167u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetSelfCharacterID()));
		agentMeta.RegisterMethod(129175534u, new CAgentMethod<string>((Agent self) => ((DCombatCore)self).GetSelfCharacterName()));
		agentMeta.RegisterMethod(961104414u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetSelfAttackWaitCount()));
		agentMeta.RegisterMethod(2429606442u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetSelfMaxStamina()));
		agentMeta.RegisterMethod(2741352690u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).GetHpRatio()));
		agentMeta.RegisterMethod(1048415303u, new CAgentMethod<int>((Agent self) => ((DCombatCore)self).GetSelfGenMonsterIndex()));
		agentMeta.RegisterMethod(1896651836u, new CAgentMethod<string>((Agent self) => ((DCombatCore)self).GetSelfGroupCode()));
		agentMeta.RegisterMethod(3959675302u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).MechanismGetActiveLifeSetting()));
		agentMeta.RegisterMethod(3450199718u, new CAgentMethod<float>((Agent self) => ((DCombatCore)self).MechanismGetIntervalSetting()));
		agentMeta.RegisterMethod(2041855821u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).MechanismCheckLevelSceneObjectActive()));
		agentMeta.RegisterMethod(201396257u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).MechanismRequestSwitchLevelSceneGameObject()));
		agentMeta.RegisterMethod(480209611u, new CAgentMethodVoid<bool>((Agent self, bool switch_on) =>
		{
			((DCombatCore)self).MechanismSwitchLevelSceneGameObject(switch_on);
		}));
		agentMeta.RegisterMethod(1602862331u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DCombatCore)self).IsSkillCDOk(param0)));
		agentMeta.RegisterMethod(2217049449u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckThink()));
		agentMeta.RegisterMethod(15480560u, new CAgentMethodVoid<float>((Agent self, float range_radius) =>
		{
			((DCombatCore)self).SetTargetToOtherMonster(range_radius);
		}));
		agentMeta.RegisterMethod(359131476u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).TermCurrentCombo();
		}));
		agentMeta.RegisterMethod(3509076947u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).TermOrderFlow();
		}));
		agentMeta.RegisterMethod(3921072251u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_PolicyComboGroup) =>
		{
			((DCombatCore)self).SetPolicyComboGroup(in_PolicyComboGroup);
		}));
		agentMeta.RegisterMethod(3871463825u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_StagePolicyGroup) =>
		{
			((DCombatCore)self).SetStagePolicyGroup(in_StagePolicyGroup);
		}));
		agentMeta.RegisterMethod(3652184177u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_ComboSkillIdxGroup) =>
		{
			((DCombatCore)self).SetComboSkillIdxGroup(in_ComboSkillIdxGroup);
		}));
		agentMeta.RegisterMethod(1369874510u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).BeginFindAutoTarget();
		}));
		agentMeta.RegisterMethod(3035626515u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ToNextSkill();
		}));
		agentMeta.RegisterMethod(217981247u, new CAgentMethod<bool, int>((Agent self, int in_subType) => ((DCombatCore)self).CheckDungeonType(in_subType)));
		agentMeta.RegisterMethod(2669390736u, new CAgentMethod<bool, TargetType, TargetType>((Agent self, TargetType in_targetType, TargetType in_charType) => ((DCombatCore)self).CheckCurrentTargetType(in_targetType, in_charType)));
		agentMeta.RegisterMethod(3527720027u, new CAgentMethod<bool, string>((Agent self, string in_buffAlias) => ((DCombatCore)self).CheckSelfTrigger(in_buffAlias)));
		agentMeta.RegisterMethod(190589207u, new CAgentMethod<bool, int, int>((Agent self, int target_type, int buff_id) => ((DCombatCore)self).Check_target_buff(target_type, buff_id)));
		agentMeta.RegisterMethod(639218040u, new CAgentMethod<bool, int, string>((Agent self, int target_type, string buff_alias) => ((DCombatCore)self).Check_target_buffAlias(target_type, buff_alias)));
		agentMeta.RegisterMethod(3458767418u, new CAgentMethod<bool, TargetType, string>((Agent self, TargetType TargetType, string Alias) => ((DCombatCore)self).CheckTargetCharacterAlias(TargetType, Alias)));
		agentMeta.RegisterMethod(3058569658u, new CAgentMethod<bool, TargetType, AISkillType>((Agent self, TargetType inTargetType, AISkillType inSkillType) => ((DCombatCore)self).CheckTargetActingSkillType(inTargetType, inSkillType)));
		agentMeta.RegisterMethod(2743124339u, new CAgentMethod<bool, TargetType, CharacterCamp>((Agent self, TargetType in_target, CharacterCamp in_camp) => ((DCombatCore)self).CheckTargetCamp(in_target, in_camp)));
		agentMeta.RegisterMethod(1564715148u, new CAgentMethod<bool, int, bool, int>((Agent self, int TargetType, bool include_neutral, int BuffID) => ((DCombatCore)self).CheckTargetCampAllHasBuff(TargetType, include_neutral, BuffID)));
		agentMeta.RegisterMethod(2404024331u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IfGiveUpChase()));
		agentMeta.RegisterMethod(1952638925u, new CAgentMethod<bool, string>((Agent self, string in_buffGroupAlias) => ((DCombatCore)self).CheckWantedDungeonKeepElementState(in_buffGroupAlias)));
		agentMeta.RegisterMethod(3638787065u, new CAgentMethod<bool, string>((Agent self, string in_CounterName) => ((DCombatCore)self).CheckCounterOverLimit(in_CounterName)));
		agentMeta.RegisterMethod(4271260249u, new CAgentMethod<bool, int, string>((Agent self, int in_skillIdx, string in_alias) => ((DCombatCore)self).CheckSkillIncludeAlias(in_skillIdx, in_alias)));
		agentMeta.RegisterMethod(1727674327u, new CAgentMethod<bool, int, float>((Agent self, int in_skillIdx, float in_deltaTime) => ((DCombatCore)self).CheckSkillCDReady(in_skillIdx, in_deltaTime)));
		agentMeta.RegisterMethod(1620858494u, new CAgentMethod<bool, int>((Agent self, int in_skillIdx) => ((DCombatCore)self).IsSkillInAttackFlow(in_skillIdx)));
		agentMeta.RegisterMethod(1948150725u, new CAgentMethod<bool, string>((Agent self, string in_Combo) => ((DCombatCore)self).IsComboFinished(in_Combo)));
		agentMeta.RegisterMethod(12755150u, new CAgentMethod<bool, int>((Agent self, int in_target_type) => ((DCombatCore)self).CheckSearchRange(in_target_type)));
		agentMeta.RegisterMethod(3909103464u, new CAgentMethod<bool, string>((Agent self, string randomListName) => ((DCombatCore)self).CheckRandomListHasValidValue(randomListName)));
		agentMeta.RegisterMethod(2840108969u, new CAgentMethod<bool, string>((Agent self, string UnLockParam) => ((DCombatCore)self).CheckMasterUnLockParamFullFill(UnLockParam)));
		agentMeta.RegisterMethod(546769726u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsOwnerAlive()));
		agentMeta.RegisterMethod(4285257874u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsOwnerValid()));
		agentMeta.RegisterMethod(957127449u, new CAgentMethod<bool, string>((Agent self, string in_buffAlias) => ((DCombatCore)self).CheckOwnerHasBuffOfAlias(in_buffAlias)));
		agentMeta.RegisterMethod(2076753769u, new CAgentMethod<bool, AISkillType>((Agent self, AISkillType skill_type) => ((DCombatCore)self).CheckCurrentSkillActionType(skill_type)));
		agentMeta.RegisterMethod(1108659281u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).Check_attack_state()));
		agentMeta.RegisterMethod(3142508021u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfAllowedToAttack()));
		agentMeta.RegisterMethod(3041635514u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfAllowedToInvokeCounterAttack()));
		agentMeta.RegisterMethod(4098442139u, new CAgentMethod<bool, string>((Agent self, string in_comboName) => ((DCombatCore)self).IsComboValid(in_comboName)));
		agentMeta.RegisterMethod(2698694615u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfRpAlmostEnough()));
		agentMeta.RegisterMethod(3349069690u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfStaminaAlmostEnough()));
		agentMeta.RegisterMethod(3310332654u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfValidPlayerRole()));
		agentMeta.RegisterMethod(2927432755u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfAppliedToAttack()));
		agentMeta.RegisterMethod(3041608427u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsSelfAppliedToInvokeCounterAttack()));
		agentMeta.RegisterMethod(2842849761u, new CAgentMethod<bool, string, int>((Agent self, string charAlias, int numLimit) => ((DCombatCore)self).IsSelfShouldLeaveByAlias(charAlias, numLimit)));
		agentMeta.RegisterMethod(1495786008u, new CAgentMethod<bool, string>((Agent self, string in_Alias) => ((DCombatCore)self).IsInAliasSkill(in_Alias)));
		agentMeta.RegisterMethod(120425482u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckSelfInPatrolMove()));
		agentMeta.RegisterMethod(2252363584u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).Check_hit_state()));
		agentMeta.RegisterMethod(4260249528u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).Check_IsWeakened()));
		agentMeta.RegisterMethod(483296217u, new CAgentMethod<bool, int>((Agent self, int in_skillIdx) => ((DCombatCore)self).CheckSkillIdxActive(in_skillIdx)));
		agentMeta.RegisterMethod(2413900503u, new CAgentMethod<bool, string>((Agent self, string in_Alias) => ((DCombatCore)self).IsAliasSkillAllStandby(in_Alias)));
		agentMeta.RegisterMethod(500874990u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckStateCanFinish()));
		agentMeta.RegisterMethod(2730677928u, new CAgentMethod<bool, int>((Agent self, int in_skillIdx) => ((DCombatCore)self).IsSelfStateCanActSkill(in_skillIdx)));
		agentMeta.RegisterMethod(216774890u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DCombatCore)self).Change_self_layer(param0);
		}));
		agentMeta.RegisterMethod(634682019u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).RemoveCurrentRecorder();
		}));
		agentMeta.RegisterMethod(2834732462u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ClearTarget();
		}));
		agentMeta.RegisterMethod(2482324139u, new CAgentMethodVoid<int, string>((Agent self, int in_buffID, string in_buffAlias) =>
		{
			((DCombatCore)self).RemoveSelfBuff(in_buffID, in_buffAlias);
		}));
		agentMeta.RegisterMethod(230838575u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckFindNextTargetMode1()));
		agentMeta.RegisterMethod(2941507978u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DCombatCore)self).Effect_remove(param0);
		}));
		agentMeta.RegisterMethod(63498129u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_buffCharAliasPaire) =>
		{
			((DCombatCore)self).SettingAuraResistanceBuffGroup(in_buffCharAliasPaire);
		}));
		agentMeta.RegisterMethod(920397226u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_AuxGroup) =>
		{
			((DCombatCore)self).SettingMechanismAliasAuxGroup(in_AuxGroup);
		}));
		agentMeta.RegisterMethod(3883525742u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_PatrolView) =>
		{
			((DCombatCore)self).SetPatrolView(in_PatrolView);
		}));
		agentMeta.RegisterMethod(3678835759u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_buffCharAliasPaire) =>
		{
			((DCombatCore)self).SettingIndividualsBonusBuffGroup(in_buffCharAliasPaire);
		}));
		agentMeta.RegisterMethod(2100559096u, new CAgentMethodVoid<List<string>, bool>((Agent self, List<string> param0, bool param1) =>
		{
			((DCombatCore)self).SetPatrolPath(param0, param1);
		}));
		agentMeta.RegisterMethod(4028370270u, new CAgentMethodVoid<bool>((Agent self, bool is_visible) =>
		{
			((DCombatCore)self).SetSelfVisible(is_visible);
		}));
		agentMeta.RegisterMethod(1127804233u, new CAgentMethod<bool, int, bool, bool>((Agent self, int in_skillIdx, bool isHighPriority, bool unNeedWaitAILoop) => ((DCombatCore)self).ApplyToUseSkill(in_skillIdx, isHighPriority, unNeedWaitAILoop)));
		agentMeta.RegisterMethod(46981545u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).CheckFindUseCurrent()));
		agentMeta.RegisterMethod(2400639199u, new CAgentMethod<string, float>((Agent self, float ParamFloat) => ((DCombatCore)self).TryParseFloatToString(ParamFloat)));
		agentMeta.RegisterMethod(2107146644u, new CAgentMethod<string, int>((Agent self, int ParamInt) => ((DCombatCore)self).TryParseIntToString(ParamInt)));
		agentMeta.RegisterMethod(3801696563u, new CAgentMethod<float, string>((Agent self, string ParamString) => ((DCombatCore)self).TryParseStringToFloat(ParamString)));
		agentMeta.RegisterMethod(3406395122u, new CAgentMethod<int, string>((Agent self, string ParamString) => ((DCombatCore)self).TryParseStringToInt(ParamString)));
		agentMeta.RegisterMethod(4093020710u, new CAgentMethodVoid<bool, bool>((Agent self, bool include_neutral, bool is_coercion) =>
		{
			((DCombatCore)self).FindRandomTarget(include_neutral, is_coercion);
		}));
		agentMeta.RegisterMethod(1214949612u, new CAgentMethod<int, int>((Agent self, int maxNum) => ((DCombatCore)self).RandomNum(maxNum)));
		agentMeta.RegisterMethod(2077749680u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).requestStop();
		}));
		agentMeta.RegisterMethod(2967669232u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ApplyToInvokeCounter();
		}));
		agentMeta.RegisterMethod(663784492u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ApplyToFinishInvokeCounter();
		}));
		agentMeta.RegisterMethod(1434794452u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ApplyToAttack();
		}));
		agentMeta.RegisterMethod(3550305671u, new CAgentMethodVoid((Agent self) =>
		{
			((DCombatCore)self).ApplyToFinishAttack();
		}));
		agentMeta.RegisterMethod(1793645156u, new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTarget());
		agentMeta.RegisterMethod(3509350545u, new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetAdjust());
		agentMeta.RegisterMethod(3672855028u, new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_MoveToTargetRandomPoint());
		agentMeta.RegisterMethod(692984115u, new CAgentMethodVoid<TargetType>((Agent self, TargetType in_targetType) =>
		{
			((DCombatCore)self).SetPatrolFarawayFromTarget(in_targetType);
		}));
		agentMeta.RegisterMethod(1003649732u, new CAgentMethodVoid<string, string>((Agent self, string ui_name, string anchor_point) =>
		{
			((DCombatCore)self).Tutorial_UI_Highlight(ui_name, anchor_point);
		}));
		agentMeta.RegisterMethod(4055687940u, new CAgentMethodVoid<string, CounterParam, float>((Agent self, string CounterKey, CounterParam ParamType, float ValueSet) =>
		{
			((DCombatCore)self).SetCounterValue(CounterKey, ParamType, ValueSet);
		}));
		agentMeta.RegisterMethod(1216862503u, new CAgentMethodVoid<float, float, int, int, int, bool>((Agent self, float in_minSearchRange, float in_maxSearchRange, int in_forceAngle, int in_searchAngle, int in_sampleCount, bool in_loop) =>
		{
			((DCombatCore)self).SetRandomPatrolPathNearby(in_minSearchRange, in_maxSearchRange, in_forceAngle, in_searchAngle, in_sampleCount, in_loop);
		}));
		agentMeta.RegisterMethod(1839453447u, new CAgentMethodVoid<string, int, string, float, int>((Agent self, string group_name, int monster_id, string marker_name, float delay_time, int camp_num) =>
		{
			((DCombatCore)self).Summon_monster(group_name, monster_id, marker_name, delay_time, camp_num);
		}));
		agentMeta.RegisterMethod(3035987800u, new CAgentMethod<bool, TargetType>((Agent self, TargetType target_type) => ((DCombatCore)self).CheckExistTargetType(target_type)));
		agentMeta.RegisterMethod(326099480u, new CAgentMethod<bool, int>((Agent self, int target_type) => ((DCombatCore)self).CheckExistTarget(target_type)));
		agentMeta.RegisterMethod(786415236u, new CAgentMethod<bool>((Agent self) => ((DCombatCore)self).IsTargetaAfterBorn()));
		agentMeta.RegisterMethod(1769888827u, new CAgentMethodVoid<bool>((Agent self, bool WeakenedState) =>
		{
			((DCombatCore)self).Reset_IsWeakened(WeakenedState);
		}));
		agentMeta.RegisterMethod(3148996176u, new CMethod_GameLogic_GameModules_CombatModule_DCombatCore_FaceToTarget());
		agentMeta.RegisterMethod(1120567845u, new CAgentMethod<bool, string>((Agent self, string in_string) => ((DCombatCore)self).CheckParamStringNullOrEmpty(in_string)));
		agentMeta = new AgentMeta(3007193862u);
		AgentMeta._AgentMetas_.set_Item(684455829u, agentMeta);
		agentMeta.RegisterMemberProperty(3618682982u, new CMemberProperty<int>("ChoosedDialogBranchIdx", (Agent self, int value) =>
		{
			((DramaAgent)self).ChoosedDialogBranchIdx = value;
		}, (Agent self) => ((DramaAgent)self).ChoosedDialogBranchIdx));
		agentMeta.RegisterMemberProperty(1227737077u, new CMemberProperty<int>("ChoosedTelestoryBranchIdx", (Agent self, int value) =>
		{
			((DramaAgent)self)._set_ChoosedTelestoryBranchIdx(value);
		}, (Agent self) => ((DramaAgent)self)._get_ChoosedTelestoryBranchIdx()));
		agentMeta.RegisterMemberProperty(4135441148u, new CStaticMemberProperty<int>("isWorldSwitchEffectON", (int value) =>
		{
			DramaAgent.isWorldSwitchEffectON = value;
		}, () => DramaAgent.isWorldSwitchEffectON));
		agentMeta.RegisterMemberProperty(4270062265u, new CMemberProperty<float>("ParamFloat", (Agent self, float value) =>
		{
			((DramaAgent)self).ParamFloat = value;
		}, (Agent self) => ((DramaAgent)self).ParamFloat));
		agentMeta.RegisterMemberProperty(1338335582u, new CMemberProperty<int>("ParamInt", (Agent self, int value) =>
		{
			((DramaAgent)self).ParamInt = value;
		}, (Agent self) => ((DramaAgent)self).ParamInt));
		agentMeta.RegisterMemberProperty(1674848853u, new CMemberProperty<string>("ParamString", (Agent self, string value) =>
		{
			((DramaAgent)self).ParamString = value;
		}, (Agent self) => ((DramaAgent)self).ParamString));
		agentMeta.RegisterMemberProperty(3720722877u, new CMemberProperty<int>("RandomNumber", (Agent self, int value) =>
		{
			((DramaAgent)self).RandomNumber = value;
		}, (Agent self) => ((DramaAgent)self).RandomNumber));
		agentMeta.RegisterMemberProperty(3295634330u, new CMemberProperty<int>("RandomNumber02", (Agent self, int value) =>
		{
			((DramaAgent)self).RandomNumber02 = value;
		}, (Agent self) => ((DramaAgent)self).RandomNumber02));
		agentMeta.RegisterMemberProperty(3715388123u, new CMemberProperty<int>("RandomNumber03", (Agent self, int value) =>
		{
			((DramaAgent)self).RandomNumber03 = value;
		}, (Agent self) => ((DramaAgent)self).RandomNumber03));
		agentMeta.RegisterMethod(917964387u, new CAgentMethodVoid<List<string>, List<Vector3>, bool>((Agent self, List<string> talk_string, List<Vector3> talk_time, bool dark_side) =>
		{
			((DramaAgent)self).Boss_talk(talk_string, talk_time, dark_side);
		}));
		agentMeta.RegisterMethod(1217582522u, new CAgentMethodVoid<int, string>((Agent self, int char_id, string marker_name) =>
		{
			((DramaAgent)self).Character_setPosition(char_id, marker_name);
		}));
		agentMeta.RegisterMethod(1478786959u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Loading_drama()));
		agentMeta.RegisterMethod(1919716985u, new CAgentMethod<EBTStatus, string>((Agent self, string in_text) => ((DramaAgent)self).Loading_drama_pre(in_text)));
		agentMeta.RegisterMethod(3689430573u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Loading_drama_choose()));
		agentMeta.RegisterMethod(3817127823u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> in_option) => ((DramaAgent)self).Loading_drama_choose_pre(in_option)));
		agentMeta.RegisterMethod(2026418348u, new CAgentMethodVoid<int>((Agent self, int in_result) =>
		{
			((DramaAgent)self).Loading_drama_result(in_result);
		}));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(1140964784u, new CAgentMethodVoid<int, string>((Agent self, int param0, string param1) =>
		{
			((DramaAgent)self).Npc_playAnim(param0, param1);
		}));
		agentMeta.RegisterMethod(3552213115u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).Npc_delete(param0);
		}));
		agentMeta.RegisterMethod(1257850750u, new CAgentMethodVoid<int, List<Vector3>, int, bool>((Agent self, int param0, List<Vector3> param1, int param2, bool param3) =>
		{
			((DramaAgent)self).NPC_patrol(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(3861013085u, new CAgentMethodVoid<int, string>((Agent self, int model_id, string marker_name) =>
		{
			((DramaAgent)self).NPC_setPosition(model_id, marker_name);
		}));
		agentMeta.RegisterMethod(3269967604u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo());
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(1638891849u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).Portrait_changePose(param0);
		}));
		agentMeta.RegisterMethod(672994174u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).Portrait_show(param0);
		}));
		agentMeta.RegisterMethod(4080029114u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Portrait_hide();
		}));
		agentMeta.RegisterMethod(2225256776u, new CAgentMethod<int, int>((Agent self, int item_id) => ((DramaAgent)self).Package_item_amount(item_id)));
		agentMeta.RegisterMethod(4254858549u, new CAgentMethodVoid<string, float, float>((Agent self, string effect_name, float v_volume, float v_pitch) =>
		{
			((DramaAgent)self).Play_soundEffect(effect_name, v_volume, v_pitch);
		}));
		agentMeta.RegisterMethod(3534954437u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Play_DramaFile()));
		agentMeta.RegisterMethod(601268361u, new CAgentMethod<EBTStatus, string, string, string>((Agent self, string DramaFile_name, string in_preString, string in_sufString) => ((DramaAgent)self).Play_DramaFile_pre(DramaFile_name, in_preString, in_sufString)));
		agentMeta.RegisterMethod(104337179u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).play_anim_prefab()));
		agentMeta.RegisterMethod(2516653768u, new CAgentMethod<EBTStatus, string, int>((Agent self, string anim_name, int anim_time) => ((DramaAgent)self).play_anim_prefab_pre(anim_name, anim_time)));
		agentMeta.RegisterMethod(2403021632u, new CAgentMethodVoid<float>((Agent self, float param0) =>
		{
			((DramaAgent)self).WorldSwitchEffect_play(param0);
		}));
		agentMeta.RegisterMethod(2592947144u, new CAgentMethod<int, int>((Agent self, int param0) => ((DramaAgent)self).Taskstep_state_inquire(param0)));
		agentMeta.RegisterMethod(2156564836u, new CAgentMethod<int, int>((Agent self, int param0) => ((DramaAgent)self).Task_state_inquire(param0)));
		agentMeta.RegisterMethod(2298859258u, new CAgentMethodVoid<int>((Agent self, int page_id) =>
		{
			((DramaAgent)self).Long_level_Tutorial(page_id);
		}));
		agentMeta.RegisterMethod(3738594915u, new CAgentMethodVoid<int, int>((Agent self, int reward_id, int page_id) =>
		{
			((DramaAgent)self).Long_level_reward(reward_id, page_id);
		}));
		agentMeta.RegisterMethod(2937584209u, new CAgentMethodVoid<int, string>((Agent self, int in_WorldID, string Marker_name) =>
		{
			((DramaAgent)self).World_Warp(in_WorldID, Marker_name);
		}));
		agentMeta.RegisterMethod(1571573669u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create());
		agentMeta.RegisterMethod(4027305469u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).UI_open(param0);
		}));
		agentMeta.RegisterMethod(2249455574u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).UI_open_entrance(param0);
		}));
		agentMeta.RegisterMethod(2122187695u, new CAgentMethod<bool, int, int>((Agent self, int hour_time, int minute_time) => ((DramaAgent)self).Is_nowTime_passed(hour_time, minute_time)));
		agentMeta.RegisterMethod(1090174731u, new CAgentMethod<EBTStatus, float>((Agent self, float in_time) => ((DramaAgent)self).WaitTime(in_time)));
		agentMeta.RegisterMethod(4186362659u, new CAgentStaticMethod<int, string>((string param0) => DramaAgent.Param_get(param0)));
		agentMeta.RegisterMethod(2294128335u, new CAgentMethodVoid<bool>((Agent self, bool is_cut) =>
		{
			((DramaAgent)self).Cut_off_player_control(is_cut);
		}));
		agentMeta.RegisterMethod(3530968956u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Dialog_showText()));
		agentMeta.RegisterMethod(3556422916u, new CAgentMethod<EBTStatus, string, string>((Agent self, string param0, string param1) => ((DramaAgent)self).Dialog_showText_pre(param0, param1)));
		agentMeta.RegisterMethod(1774433768u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Dialog_chooseBranch()));
		agentMeta.RegisterMethod(2028675794u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Dialog_chooseBranch_screen()));
		agentMeta.RegisterMethod(438065583u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> param0) => ((DramaAgent)self).Dialog_chooseBranch_screen_pre(param0)));
		agentMeta.RegisterMethod(1132464982u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Dialog_chooseBranch_portrait()));
		agentMeta.RegisterMethod(915977967u, new CAgentMethod<EBTStatus, int, List<string>, string>((Agent self, int param0, List<string> param1, string param2) => ((DramaAgent)self).Dialog_chooseBranch_portrait_pre(param0, param1, param2)));
		agentMeta.RegisterMethod(1056422802u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> param0) => ((DramaAgent)self).Dialog_chooseBranch_pre(param0)));
		agentMeta.RegisterMethod(2172110427u, new CAgentMethodVoid<int>((Agent self, int mail_id) =>
		{
			((DramaAgent)self).Send_mail_to_player(mail_id);
		}));
		agentMeta.RegisterMethod(3859940019u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Condition_BT_Pause()));
		agentMeta.RegisterMethod(1302964333u, new CAgentMethodVoid<int, string>((Agent self, int condition_type, string extra_param) =>
		{
			((DramaAgent)self).Condition_BT_Pause_pre(condition_type, extra_param);
		}));
		agentMeta.RegisterMethod(863858372u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).UI_close(param0);
		}));
		agentMeta.RegisterMethod(2531838785u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).DeactivateActiveArtScene();
		}));
		agentMeta.RegisterMethod(492576165u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).CameraPositionSmoothRevert();
		}));
		agentMeta.RegisterMethod(2767665567u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).CameraRotationSmoothRevert();
		}));
		agentMeta.RegisterMethod(3292646276u, new CAgentMethod<float>((Agent self) => ((DramaAgent)self).GetCurrentGenBossBornWaitting()));
		agentMeta.RegisterMethod(3515837663u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).get_now_date()));
		agentMeta.RegisterMethod(3780887914u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).get_now_day_week()));
		agentMeta.RegisterMethod(1904933070u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Now_model_id()));
		agentMeta.RegisterMethod(140615444u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Personality_get()));
		agentMeta.RegisterMethod(478663424u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Get_Player_sex()));
		agentMeta.RegisterMethod(900428702u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Get_ClearanceLevel()));
		agentMeta.RegisterMethod(2733488847u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Get_Mainbuddy_level()));
		agentMeta.RegisterMethod(1125017044u, new CAgentMethod<bool>((Agent self) => ((DramaAgent)self).check_clearance_salary()));
		agentMeta.RegisterMethod(2604403518u, new CAgentMethodVoid<int, string>((Agent self, int param0, string param1) =>
		{
			((DramaAgent)self).Character_changePose(param0, param1);
		}));
		agentMeta.RegisterMethod(2903146237u, new CAgentMethodVoid<string>((Agent self, string in_lightName) =>
		{
			((DramaAgent)self).Light_switch(in_lightName);
		}));
		agentMeta.RegisterMethod(3629904338u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo());
		agentMeta.RegisterMethod(2002582142u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).Taskstep_take(param0);
		}));
		agentMeta.RegisterMethod(1696483231u, new CAgentMethod<EBTStatus, int>((Agent self, int step_id) => ((DramaAgent)self).Taskstep_take_block(step_id)));
		agentMeta.RegisterMethod(440536331u, new CAgentMethodVoid<uint>((Agent self, uint param0) =>
		{
			((DramaAgent)self).Unlock_buddy(param0);
		}));
		agentMeta.RegisterMethod(861847866u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Dialog_clubTalk()));
		agentMeta.RegisterMethod(209647659u, new CAgentMethod<EBTStatus, string, string, int, int>((Agent self, string in_text, string in_name, int club_level, int model_id) => ((DramaAgent)self).Dialog_clubTalk_pre(in_text, in_name, club_level, model_id)));
		agentMeta.RegisterMethod(2067187611u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((DramaAgent)self).UI_setShow(param0);
		}));
		agentMeta.RegisterMethod(1595619979u, new CAgentMethodVoid<string, bool>((Agent self, string ui_name, bool in_show) =>
		{
			((DramaAgent)self).UI_setShow_mask(ui_name, in_show);
		}));
		agentMeta.RegisterMethod(505359254u, new CAgentMethodVoid<bool, float>((Agent self, bool is_fadeIn, float smooth_time) =>
		{
			((DramaAgent)self).UI_setShowFade(is_fadeIn, smooth_time);
		}));
		agentMeta.RegisterMethod(1727701801u, new CAgentMethodVoid<ControlButtonDrama, bool>((Agent self, ControlButtonDrama button_name, bool in_show) =>
		{
			((DramaAgent)self).ControlButton_SetShow(button_name, in_show);
		}));
		agentMeta.RegisterMethod(98891765u, new CAgentMethodVoid<DungeonUIDrama, bool>((Agent self, DungeonUIDrama ui_name, bool in_show) =>
		{
			((DramaAgent)self).DungeonUI_SetShow(ui_name, in_show);
		}));
		agentMeta.RegisterMethod(3616400948u, new CAgentMethodVoid<string>((Agent self, string record_name) =>
		{
			((DramaAgent)self).Start_BT_Record(record_name);
		}));
		agentMeta.RegisterMethod(810519635u, new CAgentMethodVoid<string>((Agent self, string Param) =>
		{
			((DramaAgent)self).PreloadScene(Param);
		}));
		agentMeta.RegisterMethod(4169909193u, new CAgentMethodVoid<float, float>((Agent self, float in_posX, float in_posZ) =>
		{
			((DramaAgent)self).Player_faceto(in_posX, in_posZ);
		}));
		agentMeta.RegisterMethod(666136965u, new CAgentMethodVoid<float, float, float, float>((Agent self, float param0, float param1, float param2, float param3) =>
		{
			((DramaAgent)self).Player_setPosition(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(2018789288u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Clearance_salary();
		}));
		agentMeta.RegisterMethod(1889946584u, new CAgentMethod<bool, int, int>((Agent self, int buddy_id, int item_type) => ((DramaAgent)self).Item_Wear_Condition(buddy_id, item_type)));
		agentMeta.RegisterMethod(1467977856u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Block_Result_Condition()));
		agentMeta.RegisterMethod(129055200u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).Dodge_Result_Condition()));
		agentMeta.RegisterMethod(2094759841u, new CAgentMethod<bool, int>((Agent self, int challenge_id) => ((DramaAgent)self).Practice_Done_Condition(challenge_id)));
		agentMeta.RegisterMethod(8673458u, new CAgentMethod<bool, int>((Agent self, int buddy_id) => ((DramaAgent)self).Player_Buddy_Condition(buddy_id)));
		agentMeta.RegisterMethod(3184587213u, new CAgentMethod<bool>((Agent self) => ((DramaAgent)self).Is_Equipcore_equiped()));
		agentMeta.RegisterMethod(1923560002u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).StartGacha();
		}));
		agentMeta.RegisterMethod(3106538610u, new CAgentMethodVoid<string>((Agent self, string bt_name) =>
		{
			((DramaAgent)self).Star_BT(bt_name);
		}));
		agentMeta.RegisterMethod(2413675819u, new CAgentMethodVoid<int>((Agent self, int buddy_id) =>
		{
			((DramaAgent)self).Change_main_buddy(buddy_id);
		}));
		agentMeta.RegisterMethod(3872028659u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).ReplaceActiveArtScene();
		}));
		agentMeta.RegisterMethod(3877928590u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DramaAgent)self).Is_step_condition_clear(param0)));
		agentMeta.RegisterMethod(2211702125u, new CAgentMethod<bool, int, int>((Agent self, int param0, int param1) => ((DramaAgent)self).Is_specified_condition_get(param0, param1)));
		agentMeta.RegisterMethod(2185718121u, new CAgentMethodVoid<int>((Agent self, int gachapool_id) =>
		{
			((DramaAgent)self).First_Gacha_JP(gachapool_id);
		}));
		agentMeta.RegisterMethod(1768802734u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Delete_role();
		}));
		agentMeta.RegisterMethod(2241954579u, new CAgentMethodVoid<uint>((Agent self, uint param0) =>
		{
			((DramaAgent)self).Character_destroy(param0);
		}));
		agentMeta.RegisterMethod(287067179u, new CAgentMethodVoid<int, int>((Agent self, int param0, int param1) =>
		{
			((DramaAgent)self).Destroy_item(param0, param1);
		}));
		agentMeta.RegisterMethod(807907765u, new CAgentMethodVoid<bool, string>((Agent self, bool param0, string param1) =>
		{
			((DramaAgent)self).UI_textBoard2_SetContent(param0, param1);
		}));
		agentMeta.RegisterMethod(3987826736u, new CAgentMethodVoid<string, string>((Agent self, string title, string text) =>
		{
			((DramaAgent)self).UI_textBoard3_SetContent(title, text);
		}));
		agentMeta.RegisterMethod(377505715u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).UI_textBoard_SetContent(param0);
		}));
		agentMeta.RegisterMethod(654119915u, new CAgentStaticMethodVoid<string, int>((string param0, int param1) =>
		{
			DramaAgent.Param_set(param0, param1);
		}));
		agentMeta.RegisterMethod(2730229713u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).Joystick_SetSprite_A(param0);
		}));
		agentMeta.RegisterMethod(426971556u, new CAgentMethodVoid<string, string>((Agent self, string param0, string param1) =>
		{
			((DramaAgent)self).Camera_playAnim(param0, param1);
		}));
		agentMeta.RegisterMethod(2211394556u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Camera_move()));
		agentMeta.RegisterMethod(2879527959u, new CAgentMethod<EBTStatus, int, float, float>((Agent self, int param0, float param1, float param2) => ((DramaAgent)self).Camera_move_pre(param0, param1, param2)));
		agentMeta.RegisterMethod(1090067502u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Camera_switch()));
		agentMeta.RegisterMethod(3939542628u, new CAgentMethod<EBTStatus, string, float>((Agent self, string param0, float param1) => ((DramaAgent)self).Camera_switch_pre(param0, param1)));
		agentMeta.RegisterMethod(1802717414u, new CAgentMethodVoid<int>((Agent self, int world_type) =>
		{
			((DramaAgent)self).World_switch(world_type);
		}));
		agentMeta.RegisterMethod(4053594458u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((DramaAgent)self).Control_switch(param0);
		}));
		agentMeta.RegisterMethod(1214949612u, new CAgentMethod<int>((Agent self) => ((DramaAgent)self).RandomNum()));
		agentMeta.RegisterMethod(1028728660u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Submit_BT_Record()));
		agentMeta.RegisterMethod(3608258525u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Stage_clear();
		}));
		agentMeta.RegisterMethod(1602856032u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Syn_package_head();
		}));
		agentMeta.RegisterMethod(3006370308u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Syn_package_tail();
		}));
		agentMeta.RegisterMethod(3695102489u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).Current_level_clear();
		}));
		agentMeta.RegisterMethod(4054374436u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).Taskstep_done(param0);
		}));
		agentMeta.RegisterMethod(3683029148u, new CAgentMethodVoid<int, string, string, int>((Agent self, int param0, string param1, string param2, int param3) =>
		{
			((DramaAgent)self).UI_bossShow(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(2835619304u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Show_telestory_list()));
		agentMeta.RegisterMethod(4131599475u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> tele_id) => ((DramaAgent)self).Show_telestory_list_pre(tele_id)));
		agentMeta.RegisterMethod(951237910u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Show_Newbie_Guide()));
		agentMeta.RegisterMethod(1223245593u, new CAgentMethodVoid<string, string, bool, string, bool, int, bool>((Agent self, string ui_name, string ui_anchor, bool is_cover, string guide_txt, bool anykey_continue, int effect_type, bool use_btn_click) =>
		{
			((DramaAgent)self).Show_Newbie_Guide_Pre(ui_name, ui_anchor, is_cover, guide_txt, anykey_continue, effect_type, use_btn_click);
		}));
		agentMeta.RegisterMethod(1003649732u, new CAgentMethodVoid<string, string>((Agent self, string ui_name, string anchor_point) =>
		{
			((DramaAgent)self).Tutorial_UI_Highlight(ui_name, anchor_point);
		}));
		agentMeta.RegisterMethod(3281765316u, new CAgentMethodVoid<string>((Agent self, string ui_name) =>
		{
			((DramaAgent)self).Tutorial_Open_UI(ui_name);
		}));
		agentMeta.RegisterMethod(815380445u, new CAgentMethodVoid<int, string>((Agent self, int UI_position, string head_icon) =>
		{
			((DramaAgent)self).Tutorial_change_UI_position(UI_position, head_icon);
		}));
		agentMeta.RegisterMethod(1628680699u, new CAgentMethodVoid<string, bool>((Agent self, string button_name, bool button_state) =>
		{
			((DramaAgent)self).Switch_button_state(button_name, button_state);
		}));
		agentMeta.RegisterMethod(757804935u, new CAgentMethodVoid<int, int>((Agent self, int skill_id_new, int skill_id_org) =>
		{
			((DramaAgent)self).Tutorial_change_skill(skill_id_new, skill_id_org);
		}));
		agentMeta.RegisterMethod(1301222387u, new CAgentMethod<bool>((Agent self) => ((DramaAgent)self).GachaPool_status_check()));
		agentMeta.RegisterMethod(3390560576u, new CAgentMethodVoid<int, int>((Agent self, int new_skill, int current_skill) =>
		{
			((DramaAgent)self).Tutorial_replace_skill(new_skill, current_skill);
		}));
		agentMeta.RegisterMethod(2051235434u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaAgent)self).Tutorial_battle_fake_button()));
		agentMeta.RegisterMethod(1569120261u, new CAgentMethod<EBTStatus, List<string>, int, int, string, string>((Agent self, List<string> btn_list, int btn_current, int btn_press_time, string ui_name, string ui_anchor) => ((DramaAgent)self).Tutorial_battle_fake_button_pre(btn_list, btn_current, btn_press_time, ui_name, ui_anchor)));
		agentMeta.RegisterMethod(860360344u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition());
		agentMeta.RegisterMethod(748558105u, new CAgentMethodVoid<float>((Agent self, float PosSmooth) =>
		{
			((DramaAgent)self).CameraPositionSmoothChange(PosSmooth);
		}));
		agentMeta.RegisterMethod(2503291683u, new CAgentMethodVoid<float>((Agent self, float RotSmooth) =>
		{
			((DramaAgent)self).CameraRotationSmoothChange(RotSmooth);
		}));
		agentMeta.RegisterMethod(276037103u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((DramaAgent)self).Control_switchVirtual(param0);
		}));
		agentMeta.RegisterMethod(195757319u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((DramaAgent)self).Control_setShow(param0);
		}));
		agentMeta.RegisterMethod(3724204767u, new CAgentMethodVoid<bool>((Agent self, bool isPause) =>
		{
			((DramaAgent)self).Pause_level_time(isPause);
		}));
		agentMeta.RegisterMethod(3862472718u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaAgent)self).StopBubble();
		}));
		agentMeta.RegisterMethod(4014070290u, new CAgentMethodVoid<bool>((Agent self, bool is_pause) =>
		{
			((DramaAgent)self).Game_Pause(is_pause);
		}));
		agentMeta.RegisterMethod(2384959682u, new CAgentMethodVoid<int, int>((Agent self, int item_id, int item_num) =>
		{
			((DramaAgent)self).Add_task_item(item_id, item_num);
		}));
		agentMeta.RegisterMethod(3866375780u, new CAgentMethodVoid<int, int>((Agent self, int item_id, int item_num) =>
		{
			((DramaAgent)self).Add_item(item_id, item_num);
		}));
		agentMeta.RegisterMethod(488357284u, new CAgentMethodVoid<string>((Agent self, string key_id_string) =>
		{
			((DramaAgent)self).Joystick_use_control(key_id_string);
		}));
		agentMeta.RegisterMethod(2352098989u, new CAgentMethodVoid<string, int>((Agent self, string key_id_string, int show_type) =>
		{
			((DramaAgent)self).Joystick_show_control(key_id_string, show_type);
		}));
		agentMeta.RegisterMethod(1839453447u, new CAgentMethodVoid<string, int, string, float, int>((Agent self, string group_name, int monster_id, string marker_name, float delay_time, int camp_num) =>
		{
			((DramaAgent)self).Summon_monster(group_name, monster_id, marker_name, delay_time, camp_num);
		}));
		agentMeta.RegisterMethod(2298544729u, new CAgentMethodVoid<int>((Agent self, int gachapool_id) =>
		{
			((DramaAgent)self).GachaPool_Choice(gachapool_id);
		}));
		agentMeta.RegisterMethod(1469356832u, new CAgentMethodVoid<int>((Agent self, int guide_id) =>
		{
			((DramaAgent)self).Newbie_Guide_Start(guide_id);
		}));
		agentMeta.RegisterMethod(3329671486u, new CAgentMethod<bool, int>((Agent self, int guide_id) => ((DramaAgent)self).Newbie_Guide_Condition(guide_id)));
		agentMeta.RegisterMethod(3660847531u, new CAgentMethodVoid<int>((Agent self, int guide_id) =>
		{
			((DramaAgent)self).Newbie_Guide_Complete(guide_id);
		}));
		agentMeta.RegisterMethod(1153939630u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaAgent)self).Player_MovetoMarker(param0);
		}));
		agentMeta.RegisterMethod(3928193586u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((DramaAgent)self).Level_Switch(param0);
		}));
		agentMeta.RegisterMethod(2472015476u, new CAgentMethodVoid<int, int>((Agent self, int cl_level, int challenge_id) =>
		{
			((DramaAgent)self).Auto_Focus_ClearanceChallenge(cl_level, challenge_id);
		}));
		agentMeta = new AgentMeta(2654374267u);
		AgentMeta._AgentMetas_.set_Item(2695566605u, agentMeta);
		agentMeta.RegisterMemberProperty(3618682982u, new CMemberProperty<int>("ChoosedDialogBranchIdx", (Agent self, int value) =>
		{
			((DramaSelectorAgent)self).ChoosedDialogBranchIdx = value;
		}, (Agent self) => ((DramaSelectorAgent)self).ChoosedDialogBranchIdx));
		agentMeta.RegisterMemberProperty(1227737077u, new CMemberProperty<int>("ChoosedTelestoryBranchIdx", (Agent self, int value) =>
		{
			((DramaSelectorAgent)self)._set_ChoosedTelestoryBranchIdx(value);
		}, (Agent self) => ((DramaSelectorAgent)self)._get_ChoosedTelestoryBranchIdx()));
		agentMeta.RegisterMemberProperty(3720722877u, new CMemberProperty<int>("RandomNumber", (Agent self, int value) =>
		{
			((DramaSelectorAgent)self).RandomNumber = value;
		}, (Agent self) => ((DramaSelectorAgent)self).RandomNumber));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(1140964784u, new CAgentMethodVoid<int, string>((Agent self, int in_modelID, string in_animName) =>
		{
			((DramaSelectorAgent)self).Npc_playAnim(in_modelID, in_animName);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(1638891849u, new CAgentMethodVoid<string>((Agent self, string in_animName) =>
		{
			((DramaSelectorAgent)self).Portrait_changePose(in_animName);
		}));
		agentMeta.RegisterMethod(672994174u, new CAgentMethodVoid<int>((Agent self, int in_roleId) =>
		{
			((DramaSelectorAgent)self).Portrait_show(in_roleId);
		}));
		agentMeta.RegisterMethod(4080029114u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaSelectorAgent)self).Portrait_hide();
		}));
		agentMeta.RegisterMethod(4254858549u, new CAgentMethodVoid<string, float, float>((Agent self, string effect_name, float v_volume, float v_pitch) =>
		{
			((DramaSelectorAgent)self).Play_soundEffect(effect_name, v_volume, v_pitch);
		}));
		agentMeta.RegisterMethod(104337179u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).play_anim_prefab()));
		agentMeta.RegisterMethod(2516653768u, new CAgentMethod<EBTStatus, string, int>((Agent self, string anim_name, int anim_time) => ((DramaSelectorAgent)self).play_anim_prefab_pre(anim_name, anim_time)));
		agentMeta.RegisterMethod(2592947144u, new CAgentMethod<int, int>((Agent self, int step_id) => ((DramaSelectorAgent)self).Taskstep_state_inquire(step_id)));
		agentMeta.RegisterMethod(4027305469u, new CAgentMethodVoid<string>((Agent self, string in_uiName) =>
		{
			((DramaSelectorAgent)self).UI_open(in_uiName);
		}));
		agentMeta.RegisterMethod(2122187695u, new CAgentMethod<bool, int, int>((Agent self, int hour_time, int minute_time) => ((DramaSelectorAgent)self).Is_nowTime_passed(hour_time, minute_time)));
		agentMeta.RegisterMethod(1543424334u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaSelectorAgent)self).Scenario_active(param0);
		}));
		agentMeta.RegisterMethod(4186362659u, new CAgentStaticMethod<int, string>((string param0) => DramaSelectorAgent.Param_get(param0)));
		agentMeta.RegisterMethod(3530968956u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).Dialog_showText()));
		agentMeta.RegisterMethod(3556422916u, new CAgentMethod<EBTStatus, string, string>((Agent self, string in_text, string in_name) => ((DramaSelectorAgent)self).Dialog_showText_pre(in_text, in_name)));
		agentMeta.RegisterMethod(1774433768u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).Dialog_chooseBranch()));
		agentMeta.RegisterMethod(2028675794u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).Dialog_chooseBranch_screen()));
		agentMeta.RegisterMethod(438065583u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> in_branchs) => ((DramaSelectorAgent)self).Dialog_chooseBranch_screen_pre(in_branchs)));
		agentMeta.RegisterMethod(1132464982u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).Dialog_chooseBranch_portrait()));
		agentMeta.RegisterMethod(915977967u, new CAgentMethod<EBTStatus, int, List<string>, string>((Agent self, int in_roleId, List<string> in_branchs, string in_NPC_name) => ((DramaSelectorAgent)self).Dialog_chooseBranch_portrait_pre(in_roleId, in_branchs, in_NPC_name)));
		agentMeta.RegisterMethod(1056422802u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> in_branchs) => ((DramaSelectorAgent)self).Dialog_chooseBranch_pre(in_branchs)));
		agentMeta.RegisterMethod(863858372u, new CAgentMethodVoid<string>((Agent self, string in_uiName) =>
		{
			((DramaSelectorAgent)self).UI_close(in_uiName);
		}));
		agentMeta.RegisterMethod(3515837663u, new CAgentMethod<int>((Agent self) => ((DramaSelectorAgent)self).get_now_date()));
		agentMeta.RegisterMethod(3780887914u, new CAgentMethod<int>((Agent self) => ((DramaSelectorAgent)self).get_now_day_week()));
		agentMeta.RegisterMethod(2569819060u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaSelectorAgent)self).DramaAgent_active(param0);
		}));
		agentMeta.RegisterMethod(8673458u, new CAgentMethod<bool, int>((Agent self, int buddy_id) => ((DramaSelectorAgent)self).Player_Buddy_Condition(buddy_id)));
		agentMeta.RegisterMethod(1923560002u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaSelectorAgent)self).StartGacha();
		}));
		agentMeta.RegisterMethod(980195600u, new CAgentStaticMethodVoid(() =>
		{
			DramaSelectorAgent.Param_clearAll();
		}));
		agentMeta.RegisterMethod(31580762u, new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPositionAngle());
		agentMeta.RegisterMethod(3877928590u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DramaSelectorAgent)self).Is_step_condition_clear(param0)));
		agentMeta.RegisterMethod(2211702125u, new CAgentMethod<bool, int, int>((Agent self, int param0, int param1) => ((DramaSelectorAgent)self).Is_specified_condition_get(param0, param1)));
		agentMeta.RegisterMethod(414388455u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DramaSelectorAgent)self).Task_isRunning(param0)));
		agentMeta.RegisterMethod(2492062523u, new CAgentMethod<bool, int>((Agent self, int param0) => ((DramaSelectorAgent)self).Task_isFinish(param0)));
		agentMeta.RegisterMethod(654119915u, new CAgentStaticMethodVoid<string, int>((string param0, int param1) =>
		{
			DramaSelectorAgent.Param_set(param0, param1);
		}));
		agentMeta.RegisterMethod(2730229713u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((DramaSelectorAgent)self).Joystick_SetSprite_A(param0);
		}));
		agentMeta.RegisterMethod(4115331345u, new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_Player_faceToPosition());
		agentMeta.RegisterMethod(1214949612u, new CAgentMethod<int>((Agent self) => ((DramaSelectorAgent)self).RandomNum()));
		agentMeta.RegisterMethod(2835619304u, new CAgentMethod<EBTStatus>((Agent self) => ((DramaSelectorAgent)self).Show_telestory_list()));
		agentMeta.RegisterMethod(4131599475u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> tele_id) => ((DramaSelectorAgent)self).Show_telestory_list_pre(tele_id)));
		agentMeta.RegisterMethod(3281765316u, new CAgentMethodVoid<string>((Agent self, string ui_name) =>
		{
			((DramaSelectorAgent)self).Tutorial_Open_UI(ui_name);
		}));
		agentMeta.RegisterMethod(860360344u, new CMethod_GameLogic_GameModules_StoryModule_DramaSelectorAgent_UI_changePosition());
		agentMeta.RegisterMethod(3862472718u, new CAgentMethodVoid((Agent self) =>
		{
			((DramaSelectorAgent)self).StopBubble();
		}));
		agentMeta.RegisterMethod(1469356832u, new CAgentMethodVoid<int>((Agent self, int guide_id) =>
		{
			((DramaSelectorAgent)self).Newbie_Guide_Start(guide_id);
		}));
		agentMeta.RegisterMethod(3329671486u, new CAgentMethod<bool, int>((Agent self, int guide_id) => ((DramaSelectorAgent)self).Newbie_Guide_Condition(guide_id)));
		agentMeta = new AgentMeta(1585795124u);
		AgentMeta._AgentMetas_.set_Item(3908842130u, agentMeta);
		agentMeta.RegisterMemberProperty(3618682982u, new CMemberProperty<int>("ChoosedDialogBranchIdx", (Agent self, int value) =>
		{
			((NpcBubble)self).ChoosedDialogBranchIdx = value;
		}, (Agent self) => ((NpcBubble)self).ChoosedDialogBranchIdx));
		agentMeta.RegisterMemberProperty(1227737077u, new CMemberProperty<int>("ChoosedTelestoryBranchIdx", (Agent self, int value) =>
		{
			((NpcBubble)self)._set_ChoosedTelestoryBranchIdx(value);
		}, (Agent self) => ((NpcBubble)self)._get_ChoosedTelestoryBranchIdx()));
		agentMeta.RegisterMemberProperty(4135441148u, new CStaticMemberProperty<int>("isWorldSwitchEffectON", (int value) =>
		{
			DramaAgent.isWorldSwitchEffectON = value;
		}, () => DramaAgent.isWorldSwitchEffectON));
		agentMeta.RegisterMemberProperty(4270062265u, new CMemberProperty<float>("ParamFloat", (Agent self, float value) =>
		{
			((NpcBubble)self).ParamFloat = value;
		}, (Agent self) => ((NpcBubble)self).ParamFloat));
		agentMeta.RegisterMemberProperty(1338335582u, new CMemberProperty<int>("ParamInt", (Agent self, int value) =>
		{
			((NpcBubble)self).ParamInt = value;
		}, (Agent self) => ((NpcBubble)self).ParamInt));
		agentMeta.RegisterMemberProperty(1674848853u, new CMemberProperty<string>("ParamString", (Agent self, string value) =>
		{
			((NpcBubble)self).ParamString = value;
		}, (Agent self) => ((NpcBubble)self).ParamString));
		agentMeta.RegisterMemberProperty(3720722877u, new CMemberProperty<int>("RandomNumber", (Agent self, int value) =>
		{
			((NpcBubble)self).RandomNumber = value;
		}, (Agent self) => ((NpcBubble)self).RandomNumber));
		agentMeta.RegisterMemberProperty(3295634330u, new CMemberProperty<int>("RandomNumber02", (Agent self, int value) =>
		{
			((NpcBubble)self).RandomNumber02 = value;
		}, (Agent self) => ((NpcBubble)self).RandomNumber02));
		agentMeta.RegisterMemberProperty(3715388123u, new CMemberProperty<int>("RandomNumber03", (Agent self, int value) =>
		{
			((NpcBubble)self).RandomNumber03 = value;
		}, (Agent self) => ((NpcBubble)self).RandomNumber03));
		agentMeta.RegisterMethod(917964387u, new CAgentMethodVoid<List<string>, List<Vector3>, bool>((Agent self, List<string> talk_string, List<Vector3> talk_time, bool dark_side) =>
		{
			((NpcBubble)self).Boss_talk(talk_string, talk_time, dark_side);
		}));
		agentMeta.RegisterMethod(1217582522u, new CAgentMethodVoid<int, string>((Agent self, int char_id, string marker_name) =>
		{
			((NpcBubble)self).Character_setPosition(char_id, marker_name);
		}));
		agentMeta.RegisterMethod(1478786959u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Loading_drama()));
		agentMeta.RegisterMethod(1919716985u, new CAgentMethod<EBTStatus, string>((Agent self, string in_text) => ((NpcBubble)self).Loading_drama_pre(in_text)));
		agentMeta.RegisterMethod(3689430573u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Loading_drama_choose()));
		agentMeta.RegisterMethod(3817127823u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> in_option) => ((NpcBubble)self).Loading_drama_choose_pre(in_option)));
		agentMeta.RegisterMethod(2026418348u, new CAgentMethodVoid<int>((Agent self, int in_result) =>
		{
			((NpcBubble)self).Loading_drama_result(in_result);
		}));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(1140964784u, new CAgentMethodVoid<int, string>((Agent self, int param0, string param1) =>
		{
			((NpcBubble)self).Npc_playAnim(param0, param1);
		}));
		agentMeta.RegisterMethod(3552213115u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).Npc_delete(param0);
		}));
		agentMeta.RegisterMethod(1257850750u, new CAgentMethodVoid<int, List<Vector3>, int, bool>((Agent self, int param0, List<Vector3> param1, int param2, bool param3) =>
		{
			((NpcBubble)self).NPC_patrol(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(3861013085u, new CAgentMethodVoid<int, string>((Agent self, int model_id, string marker_name) =>
		{
			((NpcBubble)self).NPC_setPosition(model_id, marker_name);
		}));
		agentMeta.RegisterMethod(3269967604u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_NPC_moveTo());
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(1638891849u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).Portrait_changePose(param0);
		}));
		agentMeta.RegisterMethod(672994174u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).Portrait_show(param0);
		}));
		agentMeta.RegisterMethod(4080029114u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Portrait_hide();
		}));
		agentMeta.RegisterMethod(2225256776u, new CAgentMethod<int, int>((Agent self, int item_id) => ((NpcBubble)self).Package_item_amount(item_id)));
		agentMeta.RegisterMethod(4254858549u, new CAgentMethodVoid<string, float, float>((Agent self, string effect_name, float v_volume, float v_pitch) =>
		{
			((NpcBubble)self).Play_soundEffect(effect_name, v_volume, v_pitch);
		}));
		agentMeta.RegisterMethod(3534954437u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Play_DramaFile()));
		agentMeta.RegisterMethod(601268361u, new CAgentMethod<EBTStatus, string, string, string>((Agent self, string DramaFile_name, string in_preString, string in_sufString) => ((NpcBubble)self).Play_DramaFile_pre(DramaFile_name, in_preString, in_sufString)));
		agentMeta.RegisterMethod(104337179u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).play_anim_prefab()));
		agentMeta.RegisterMethod(2516653768u, new CAgentMethod<EBTStatus, string, int>((Agent self, string anim_name, int anim_time) => ((NpcBubble)self).play_anim_prefab_pre(anim_name, anim_time)));
		agentMeta.RegisterMethod(2403021632u, new CAgentMethodVoid<float>((Agent self, float param0) =>
		{
			((NpcBubble)self).WorldSwitchEffect_play(param0);
		}));
		agentMeta.RegisterMethod(1065944056u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).ClearBubble();
		}));
		agentMeta.RegisterMethod(2592947144u, new CAgentMethod<int, int>((Agent self, int param0) => ((NpcBubble)self).Taskstep_state_inquire(param0)));
		agentMeta.RegisterMethod(2156564836u, new CAgentMethod<int, int>((Agent self, int param0) => ((NpcBubble)self).Task_state_inquire(param0)));
		agentMeta.RegisterMethod(2298859258u, new CAgentMethodVoid<int>((Agent self, int page_id) =>
		{
			((NpcBubble)self).Long_level_Tutorial(page_id);
		}));
		agentMeta.RegisterMethod(3738594915u, new CAgentMethodVoid<int, int>((Agent self, int reward_id, int page_id) =>
		{
			((NpcBubble)self).Long_level_reward(reward_id, page_id);
		}));
		agentMeta.RegisterMethod(2937584209u, new CAgentMethodVoid<int, string>((Agent self, int in_WorldID, string Marker_name) =>
		{
			((NpcBubble)self).World_Warp(in_WorldID, Marker_name);
		}));
		agentMeta.RegisterMethod(1571573669u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_create());
		agentMeta.RegisterMethod(4027305469u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).UI_open(param0);
		}));
		agentMeta.RegisterMethod(2249455574u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).UI_open_entrance(param0);
		}));
		agentMeta.RegisterMethod(2122187695u, new CAgentMethod<bool, int, int>((Agent self, int hour_time, int minute_time) => ((NpcBubble)self).Is_nowTime_passed(hour_time, minute_time)));
		agentMeta.RegisterMethod(1090174731u, new CAgentMethod<EBTStatus, float>((Agent self, float in_time) => ((NpcBubble)self).WaitTime(in_time)));
		agentMeta.RegisterMethod(4186362659u, new CAgentStaticMethod<int, string>((string param0) => DramaAgent.Param_get(param0)));
		agentMeta.RegisterMethod(2294128335u, new CAgentMethodVoid<bool>((Agent self, bool is_cut) =>
		{
			((NpcBubble)self).Cut_off_player_control(is_cut);
		}));
		agentMeta.RegisterMethod(3530968956u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Dialog_showText()));
		agentMeta.RegisterMethod(3556422916u, new CAgentMethod<EBTStatus, string, string>((Agent self, string param0, string param1) => ((NpcBubble)self).Dialog_showText_pre(param0, param1)));
		agentMeta.RegisterMethod(1774433768u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Dialog_chooseBranch()));
		agentMeta.RegisterMethod(2028675794u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Dialog_chooseBranch_screen()));
		agentMeta.RegisterMethod(438065583u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> param0) => ((NpcBubble)self).Dialog_chooseBranch_screen_pre(param0)));
		agentMeta.RegisterMethod(1132464982u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Dialog_chooseBranch_portrait()));
		agentMeta.RegisterMethod(915977967u, new CAgentMethod<EBTStatus, int, List<string>, string>((Agent self, int param0, List<string> param1, string param2) => ((NpcBubble)self).Dialog_chooseBranch_portrait_pre(param0, param1, param2)));
		agentMeta.RegisterMethod(1056422802u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> param0) => ((NpcBubble)self).Dialog_chooseBranch_pre(param0)));
		agentMeta.RegisterMethod(2172110427u, new CAgentMethodVoid<int>((Agent self, int mail_id) =>
		{
			((NpcBubble)self).Send_mail_to_player(mail_id);
		}));
		agentMeta.RegisterMethod(3859940019u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Condition_BT_Pause()));
		agentMeta.RegisterMethod(1302964333u, new CAgentMethodVoid<int, string>((Agent self, int condition_type, string extra_param) =>
		{
			((NpcBubble)self).Condition_BT_Pause_pre(condition_type, extra_param);
		}));
		agentMeta.RegisterMethod(863858372u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).UI_close(param0);
		}));
		agentMeta.RegisterMethod(2531838785u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).DeactivateActiveArtScene();
		}));
		agentMeta.RegisterMethod(492576165u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).CameraPositionSmoothRevert();
		}));
		agentMeta.RegisterMethod(2767665567u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).CameraRotationSmoothRevert();
		}));
		agentMeta.RegisterMethod(3292646276u, new CAgentMethod<float>((Agent self) => ((NpcBubble)self).GetCurrentGenBossBornWaitting()));
		agentMeta.RegisterMethod(3515837663u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).get_now_date()));
		agentMeta.RegisterMethod(3780887914u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).get_now_day_week()));
		agentMeta.RegisterMethod(1904933070u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Now_model_id()));
		agentMeta.RegisterMethod(140615444u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Personality_get()));
		agentMeta.RegisterMethod(478663424u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Get_Player_sex()));
		agentMeta.RegisterMethod(900428702u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Get_ClearanceLevel()));
		agentMeta.RegisterMethod(2733488847u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Get_Mainbuddy_level()));
		agentMeta.RegisterMethod(1125017044u, new CAgentMethod<bool>((Agent self) => ((NpcBubble)self).check_clearance_salary()));
		agentMeta.RegisterMethod(2604403518u, new CAgentMethodVoid<int, string>((Agent self, int param0, string param1) =>
		{
			((NpcBubble)self).Character_changePose(param0, param1);
		}));
		agentMeta.RegisterMethod(2903146237u, new CAgentMethodVoid<string>((Agent self, string in_lightName) =>
		{
			((NpcBubble)self).Light_switch(in_lightName);
		}));
		agentMeta.RegisterMethod(3629904338u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_Character_moveTo());
		agentMeta.RegisterMethod(2002582142u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).Taskstep_take(param0);
		}));
		agentMeta.RegisterMethod(1696483231u, new CAgentMethod<EBTStatus, int>((Agent self, int step_id) => ((NpcBubble)self).Taskstep_take_block(step_id)));
		agentMeta.RegisterMethod(440536331u, new CAgentMethodVoid<uint>((Agent self, uint param0) =>
		{
			((NpcBubble)self).Unlock_buddy(param0);
		}));
		agentMeta.RegisterMethod(861847866u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Dialog_clubTalk()));
		agentMeta.RegisterMethod(209647659u, new CAgentMethod<EBTStatus, string, string, int, int>((Agent self, string in_text, string in_name, int club_level, int model_id) => ((NpcBubble)self).Dialog_clubTalk_pre(in_text, in_name, club_level, model_id)));
		agentMeta.RegisterMethod(2067187611u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((NpcBubble)self).UI_setShow(param0);
		}));
		agentMeta.RegisterMethod(1595619979u, new CAgentMethodVoid<string, bool>((Agent self, string ui_name, bool in_show) =>
		{
			((NpcBubble)self).UI_setShow_mask(ui_name, in_show);
		}));
		agentMeta.RegisterMethod(505359254u, new CAgentMethodVoid<bool, float>((Agent self, bool is_fadeIn, float smooth_time) =>
		{
			((NpcBubble)self).UI_setShowFade(is_fadeIn, smooth_time);
		}));
		agentMeta.RegisterMethod(1727701801u, new CAgentMethodVoid<ControlButtonDrama, bool>((Agent self, ControlButtonDrama button_name, bool in_show) =>
		{
			((NpcBubble)self).ControlButton_SetShow(button_name, in_show);
		}));
		agentMeta.RegisterMethod(98891765u, new CAgentMethodVoid<DungeonUIDrama, bool>((Agent self, DungeonUIDrama ui_name, bool in_show) =>
		{
			((NpcBubble)self).DungeonUI_SetShow(ui_name, in_show);
		}));
		agentMeta.RegisterMethod(3616400948u, new CAgentMethodVoid<string>((Agent self, string record_name) =>
		{
			((NpcBubble)self).Start_BT_Record(record_name);
		}));
		agentMeta.RegisterMethod(810519635u, new CAgentMethodVoid<string>((Agent self, string Param) =>
		{
			((NpcBubble)self).PreloadScene(Param);
		}));
		agentMeta.RegisterMethod(4169909193u, new CAgentMethodVoid<float, float>((Agent self, float in_posX, float in_posZ) =>
		{
			((NpcBubble)self).Player_faceto(in_posX, in_posZ);
		}));
		agentMeta.RegisterMethod(666136965u, new CAgentMethodVoid<float, float, float, float>((Agent self, float param0, float param1, float param2, float param3) =>
		{
			((NpcBubble)self).Player_setPosition(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(2018789288u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Clearance_salary();
		}));
		agentMeta.RegisterMethod(1889946584u, new CAgentMethod<bool, int, int>((Agent self, int buddy_id, int item_type) => ((NpcBubble)self).Item_Wear_Condition(buddy_id, item_type)));
		agentMeta.RegisterMethod(1467977856u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Block_Result_Condition()));
		agentMeta.RegisterMethod(129055200u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).Dodge_Result_Condition()));
		agentMeta.RegisterMethod(2094759841u, new CAgentMethod<bool, int>((Agent self, int challenge_id) => ((NpcBubble)self).Practice_Done_Condition(challenge_id)));
		agentMeta.RegisterMethod(8673458u, new CAgentMethod<bool, int>((Agent self, int buddy_id) => ((NpcBubble)self).Player_Buddy_Condition(buddy_id)));
		agentMeta.RegisterMethod(3184587213u, new CAgentMethod<bool>((Agent self) => ((NpcBubble)self).Is_Equipcore_equiped()));
		agentMeta.RegisterMethod(1923560002u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).StartGacha();
		}));
		agentMeta.RegisterMethod(3106538610u, new CAgentMethodVoid<string>((Agent self, string bt_name) =>
		{
			((NpcBubble)self).Star_BT(bt_name);
		}));
		agentMeta.RegisterMethod(2413675819u, new CAgentMethodVoid<int>((Agent self, int buddy_id) =>
		{
			((NpcBubble)self).Change_main_buddy(buddy_id);
		}));
		agentMeta.RegisterMethod(3872028659u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).ReplaceActiveArtScene();
		}));
		agentMeta.RegisterMethod(3877928590u, new CAgentMethod<bool, int>((Agent self, int param0) => ((NpcBubble)self).Is_step_condition_clear(param0)));
		agentMeta.RegisterMethod(2211702125u, new CAgentMethod<bool, int, int>((Agent self, int param0, int param1) => ((NpcBubble)self).Is_specified_condition_get(param0, param1)));
		agentMeta.RegisterMethod(2185718121u, new CAgentMethodVoid<int>((Agent self, int gachapool_id) =>
		{
			((NpcBubble)self).First_Gacha_JP(gachapool_id);
		}));
		agentMeta.RegisterMethod(1768802734u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Delete_role();
		}));
		agentMeta.RegisterMethod(2241954579u, new CAgentMethodVoid<uint>((Agent self, uint param0) =>
		{
			((NpcBubble)self).Character_destroy(param0);
		}));
		agentMeta.RegisterMethod(287067179u, new CAgentMethodVoid<int, int>((Agent self, int param0, int param1) =>
		{
			((NpcBubble)self).Destroy_item(param0, param1);
		}));
		agentMeta.RegisterMethod(807907765u, new CAgentMethodVoid<bool, string>((Agent self, bool param0, string param1) =>
		{
			((NpcBubble)self).UI_textBoard2_SetContent(param0, param1);
		}));
		agentMeta.RegisterMethod(3987826736u, new CAgentMethodVoid<string, string>((Agent self, string title, string text) =>
		{
			((NpcBubble)self).UI_textBoard3_SetContent(title, text);
		}));
		agentMeta.RegisterMethod(377505715u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).UI_textBoard_SetContent(param0);
		}));
		agentMeta.RegisterMethod(654119915u, new CAgentStaticMethodVoid<string, int>((string param0, int param1) =>
		{
			DramaAgent.Param_set(param0, param1);
		}));
		agentMeta.RegisterMethod(2730229713u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).Joystick_SetSprite_A(param0);
		}));
		agentMeta.RegisterMethod(426971556u, new CAgentMethodVoid<string, string>((Agent self, string param0, string param1) =>
		{
			((NpcBubble)self).Camera_playAnim(param0, param1);
		}));
		agentMeta.RegisterMethod(2211394556u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Camera_move()));
		agentMeta.RegisterMethod(2879527959u, new CAgentMethod<EBTStatus, int, float, float>((Agent self, int param0, float param1, float param2) => ((NpcBubble)self).Camera_move_pre(param0, param1, param2)));
		agentMeta.RegisterMethod(1090067502u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Camera_switch()));
		agentMeta.RegisterMethod(3939542628u, new CAgentMethod<EBTStatus, string, float>((Agent self, string param0, float param1) => ((NpcBubble)self).Camera_switch_pre(param0, param1)));
		agentMeta.RegisterMethod(1802717414u, new CAgentMethodVoid<int>((Agent self, int world_type) =>
		{
			((NpcBubble)self).World_switch(world_type);
		}));
		agentMeta.RegisterMethod(4053594458u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((NpcBubble)self).Control_switch(param0);
		}));
		agentMeta.RegisterMethod(1214949612u, new CAgentMethod<int>((Agent self) => ((NpcBubble)self).RandomNum()));
		agentMeta.RegisterMethod(1028728660u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Submit_BT_Record()));
		agentMeta.RegisterMethod(3608258525u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Stage_clear();
		}));
		agentMeta.RegisterMethod(1602856032u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Syn_package_head();
		}));
		agentMeta.RegisterMethod(3006370308u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Syn_package_tail();
		}));
		agentMeta.RegisterMethod(3695102489u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).Current_level_clear();
		}));
		agentMeta.RegisterMethod(4054374436u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).Taskstep_done(param0);
		}));
		agentMeta.RegisterMethod(3683029148u, new CAgentMethodVoid<int, string, string, int>((Agent self, int param0, string param1, string param2, int param3) =>
		{
			((NpcBubble)self).UI_bossShow(param0, param1, param2, param3);
		}));
		agentMeta.RegisterMethod(2835619304u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Show_telestory_list()));
		agentMeta.RegisterMethod(4131599475u, new CAgentMethod<EBTStatus, List<string>>((Agent self, List<string> tele_id) => ((NpcBubble)self).Show_telestory_list_pre(tele_id)));
		agentMeta.RegisterMethod(3513761905u, new CAgentMethodVoid<string>((Agent self, string name) =>
		{
			((NpcBubble)self).ShowBubble(name);
		}));
		agentMeta.RegisterMethod(951237910u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Show_Newbie_Guide()));
		agentMeta.RegisterMethod(1223245593u, new CAgentMethodVoid<string, string, bool, string, bool, int, bool>((Agent self, string ui_name, string ui_anchor, bool is_cover, string guide_txt, bool anykey_continue, int effect_type, bool use_btn_click) =>
		{
			((NpcBubble)self).Show_Newbie_Guide_Pre(ui_name, ui_anchor, is_cover, guide_txt, anykey_continue, effect_type, use_btn_click);
		}));
		agentMeta.RegisterMethod(1003649732u, new CAgentMethodVoid<string, string>((Agent self, string ui_name, string anchor_point) =>
		{
			((NpcBubble)self).Tutorial_UI_Highlight(ui_name, anchor_point);
		}));
		agentMeta.RegisterMethod(3281765316u, new CAgentMethodVoid<string>((Agent self, string ui_name) =>
		{
			((NpcBubble)self).Tutorial_Open_UI(ui_name);
		}));
		agentMeta.RegisterMethod(815380445u, new CAgentMethodVoid<int, string>((Agent self, int UI_position, string head_icon) =>
		{
			((NpcBubble)self).Tutorial_change_UI_position(UI_position, head_icon);
		}));
		agentMeta.RegisterMethod(1628680699u, new CAgentMethodVoid<string, bool>((Agent self, string button_name, bool button_state) =>
		{
			((NpcBubble)self).Switch_button_state(button_name, button_state);
		}));
		agentMeta.RegisterMethod(757804935u, new CAgentMethodVoid<int, int>((Agent self, int skill_id_new, int skill_id_org) =>
		{
			((NpcBubble)self).Tutorial_change_skill(skill_id_new, skill_id_org);
		}));
		agentMeta.RegisterMethod(1301222387u, new CAgentMethod<bool>((Agent self) => ((NpcBubble)self).GachaPool_status_check()));
		agentMeta.RegisterMethod(3390560576u, new CAgentMethodVoid<int, int>((Agent self, int new_skill, int current_skill) =>
		{
			((NpcBubble)self).Tutorial_replace_skill(new_skill, current_skill);
		}));
		agentMeta.RegisterMethod(2051235434u, new CAgentMethod<EBTStatus>((Agent self) => ((NpcBubble)self).Tutorial_battle_fake_button()));
		agentMeta.RegisterMethod(1569120261u, new CAgentMethod<EBTStatus, List<string>, int, int, string, string>((Agent self, List<string> btn_list, int btn_current, int btn_press_time, string ui_name, string ui_anchor) => ((NpcBubble)self).Tutorial_battle_fake_button_pre(btn_list, btn_current, btn_press_time, ui_name, ui_anchor)));
		agentMeta.RegisterMethod(860360344u, new CMethod_GameLogic_GameModules_StoryModule_DramaAgent_UI_changePosition());
		agentMeta.RegisterMethod(748558105u, new CAgentMethodVoid<float>((Agent self, float PosSmooth) =>
		{
			((NpcBubble)self).CameraPositionSmoothChange(PosSmooth);
		}));
		agentMeta.RegisterMethod(2503291683u, new CAgentMethodVoid<float>((Agent self, float RotSmooth) =>
		{
			((NpcBubble)self).CameraRotationSmoothChange(RotSmooth);
		}));
		agentMeta.RegisterMethod(276037103u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((NpcBubble)self).Control_switchVirtual(param0);
		}));
		agentMeta.RegisterMethod(195757319u, new CAgentMethodVoid<bool>((Agent self, bool param0) =>
		{
			((NpcBubble)self).Control_setShow(param0);
		}));
		agentMeta.RegisterMethod(3724204767u, new CAgentMethodVoid<bool>((Agent self, bool isPause) =>
		{
			((NpcBubble)self).Pause_level_time(isPause);
		}));
		agentMeta.RegisterMethod(3862472718u, new CAgentMethodVoid((Agent self) =>
		{
			((NpcBubble)self).StopBubble();
		}));
		agentMeta.RegisterMethod(4014070290u, new CAgentMethodVoid<bool>((Agent self, bool is_pause) =>
		{
			((NpcBubble)self).Game_Pause(is_pause);
		}));
		agentMeta.RegisterMethod(2384959682u, new CAgentMethodVoid<int, int>((Agent self, int item_id, int item_num) =>
		{
			((NpcBubble)self).Add_task_item(item_id, item_num);
		}));
		agentMeta.RegisterMethod(3866375780u, new CAgentMethodVoid<int, int>((Agent self, int item_id, int item_num) =>
		{
			((NpcBubble)self).Add_item(item_id, item_num);
		}));
		agentMeta.RegisterMethod(488357284u, new CAgentMethodVoid<string>((Agent self, string key_id_string) =>
		{
			((NpcBubble)self).Joystick_use_control(key_id_string);
		}));
		agentMeta.RegisterMethod(2352098989u, new CAgentMethodVoid<string, int>((Agent self, string key_id_string, int show_type) =>
		{
			((NpcBubble)self).Joystick_show_control(key_id_string, show_type);
		}));
		agentMeta.RegisterMethod(1839453447u, new CAgentMethodVoid<string, int, string, float, int>((Agent self, string group_name, int monster_id, string marker_name, float delay_time, int camp_num) =>
		{
			((NpcBubble)self).Summon_monster(group_name, monster_id, marker_name, delay_time, camp_num);
		}));
		agentMeta.RegisterMethod(2298544729u, new CAgentMethodVoid<int>((Agent self, int gachapool_id) =>
		{
			((NpcBubble)self).GachaPool_Choice(gachapool_id);
		}));
		agentMeta.RegisterMethod(1469356832u, new CAgentMethodVoid<int>((Agent self, int guide_id) =>
		{
			((NpcBubble)self).Newbie_Guide_Start(guide_id);
		}));
		agentMeta.RegisterMethod(3329671486u, new CAgentMethod<bool, int>((Agent self, int guide_id) => ((NpcBubble)self).Newbie_Guide_Condition(guide_id)));
		agentMeta.RegisterMethod(3660847531u, new CAgentMethodVoid<int>((Agent self, int guide_id) =>
		{
			((NpcBubble)self).Newbie_Guide_Complete(guide_id);
		}));
		agentMeta.RegisterMethod(1153939630u, new CAgentMethodVoid<string>((Agent self, string param0) =>
		{
			((NpcBubble)self).Player_MovetoMarker(param0);
		}));
		agentMeta.RegisterMethod(3928193586u, new CAgentMethodVoid<int>((Agent self, int param0) =>
		{
			((NpcBubble)self).Level_Switch(param0);
		}));
		agentMeta.RegisterMethod(2472015476u, new CAgentMethodVoid<int, int>((Agent self, int cl_level, int challenge_id) =>
		{
			((NpcBubble)self).Auto_Focus_ClearanceChallenge(cl_level, challenge_id);
		}));
		agentMeta = new AgentMeta(4120990539u);
		AgentMeta._AgentMetas_.set_Item(1895330783u, agentMeta);
		agentMeta.RegisterMemberProperty(628097987u, new CMemberProperty<int>("CanAttMonCounter", (Agent self, int value) =>
		{
			((DungeonMonsterController)self).CanAttMonCounter = value;
		}, (Agent self) => ((DungeonMonsterController)self).CanAttMonCounter));
		agentMeta.RegisterMemberProperty(2915734670u, new CMemberProperty<int>("CanAttMonInterval", (Agent self, int value) =>
		{
			((DungeonMonsterController)self).CanAttMonInterval = value;
		}, (Agent self) => ((DungeonMonsterController)self).CanAttMonInterval));
		agentMeta.RegisterMemberProperty(3218867202u, new CMemberProperty<int>("CanAttMonNum", (Agent self, int value) =>
		{
			((DungeonMonsterController)self).CanAttMonNum = value;
		}, (Agent self) => ((DungeonMonsterController)self).CanAttMonNum));
		agentMeta.RegisterMemberProperty(2200154279u, new CMemberProperty<float>("CanInvokeCounterAttackCD", (Agent self, float value) =>
		{
			((DungeonMonsterController)self).CanInvokeCounterAttackCD = value;
		}, (Agent self) => ((DungeonMonsterController)self).CanInvokeCounterAttackCD));
		agentMeta.RegisterMemberProperty(2798252207u, new CMemberProperty<bool>("IsControllerInitial", (Agent self, bool value) =>
		{
			((DungeonMonsterController)self).IsControllerInitial = value;
		}, (Agent self) => ((DungeonMonsterController)self).IsControllerInitial));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(2578120458u, new CAgentMethod<int>((Agent self) => ((DungeonMonsterController)self).GetDungeonCanAttMonInterval()));
		agentMeta.RegisterMethod(4250778755u, new CAgentMethod<int>((Agent self) => ((DungeonMonsterController)self).GetDungeonCanAttMonNum()));
		agentMeta.RegisterMethod(90084075u, new CAgentMethodVoid((Agent self) =>
		{
			((DungeonMonsterController)self).FindMonsterCanAttack();
		}));
		agentMeta.RegisterMethod(2207441372u, new CAgentMethodVoid((Agent self) =>
		{
			((DungeonMonsterController)self).FindMonsterCanInvokeCounterAttack();
		}));
		agentMeta.RegisterMethod(2827817349u, new CAgentMethod<bool>((Agent self) => ((DungeonMonsterController)self).CheckControllerLoop()));
		agentMeta = new AgentMeta(3540012462u);
		AgentMeta._AgentMetas_.set_Item(3423714150u, agentMeta);
		agentMeta.RegisterMemberProperty(3668348970u, new CMemberProperty<int>("BuffBase", (Agent self, int value) =>
		{
			((SkillAuxController)self).BuffBase = value;
		}, (Agent self) => ((SkillAuxController)self).BuffBase));
		agentMeta.RegisterMemberProperty(212197451u, new CMemberProperty<int>("BuffLastAdd", (Agent self, int value) =>
		{
			((SkillAuxController)self).BuffLastAdd = value;
		}, (Agent self) => ((SkillAuxController)self).BuffLastAdd));
		agentMeta.RegisterMemberProperty(1534611139u, new CMemberProperty<int>("BuffLevel", (Agent self, int value) =>
		{
			((SkillAuxController)self).BuffLevel = value;
		}, (Agent self) => ((SkillAuxController)self).BuffLevel));
		agentMeta.RegisterMemberProperty(2721162751u, new CMemberProperty<float>("CoreAuxDeltaTime", (Agent self, float value) =>
		{
			((SkillAuxController)self).CoreAuxDeltaTime = value;
		}, (Agent self) => ((SkillAuxController)self).CoreAuxDeltaTime));
		agentMeta.RegisterMemberProperty(4058476782u, new CMemberProperty<float>("CoreAuxLastTime", (Agent self, float value) =>
		{
			((SkillAuxController)self).CoreAuxLastTime = value;
		}, (Agent self) => ((SkillAuxController)self).CoreAuxLastTime));
		agentMeta.RegisterMemberProperty(1814628244u, new CMemberProperty<float>("CoreAuxNowTime", (Agent self, float value) =>
		{
			((SkillAuxController)self)._set_CoreAuxNowTime(value);
		}, (Agent self) => ((SkillAuxController)self)._get_CoreAuxNowTime()));
		agentMeta.RegisterMemberProperty(181267537u, new CMemberProperty<float>("CounterTemp", (Agent self, float value) =>
		{
			((SkillAuxController)self).CounterTemp = value;
		}, (Agent self) => ((SkillAuxController)self).CounterTemp));
		agentMeta.RegisterMemberProperty(4153411068u, new CMemberProperty<float>("CurrentTime", (Agent self, float value) =>
		{
			((SkillAuxController)self).CurrentTime = value;
		}, (Agent self) => ((SkillAuxController)self).CurrentTime));
		agentMeta.RegisterMemberProperty(2546000772u, new CMemberProperty<int>("DecisionCount", (Agent self, int value) =>
		{
			((SkillAuxController)self).DecisionCount = value;
		}, (Agent self) => ((SkillAuxController)self).DecisionCount));
		agentMeta.RegisterMemberProperty(1233497127u, new CMemberProperty<int>("DecisionCountLimit", (Agent self, int value) =>
		{
			((SkillAuxController)self).DecisionCountLimit = value;
		}, (Agent self) => ((SkillAuxController)self).DecisionCountLimit));
		agentMeta.RegisterMemberProperty(3299496512u, new CMemberProperty<int>("EquipMechanismBuff01", (Agent self, int value) =>
		{
			((SkillAuxController)self).EquipMechanismBuff01 = value;
		}, (Agent self) => ((SkillAuxController)self).EquipMechanismBuff01));
		agentMeta.RegisterMemberProperty(984144922u, new CMemberProperty<int>("IsBorn", (Agent self, int value) =>
		{
			((SkillAuxController)self).IsBorn = value;
		}, (Agent self) => ((SkillAuxController)self).IsBorn));
		agentMeta.RegisterMemberProperty(4270062265u, new CMemberProperty<float>("ParamFloat", (Agent self, float value) =>
		{
			((SkillAuxController)self).ParamFloat = value;
		}, (Agent self) => ((SkillAuxController)self).ParamFloat));
		agentMeta.RegisterMemberProperty(1338335582u, new CMemberProperty<int>("ParamInt", (Agent self, int value) =>
		{
			((SkillAuxController)self).ParamInt = value;
		}, (Agent self) => ((SkillAuxController)self).ParamInt));
		agentMeta.RegisterMemberProperty(1674848853u, new CMemberProperty<string>("ParamString", (Agent self, string value) =>
		{
			((SkillAuxController)self).ParamString = value;
		}, (Agent self) => ((SkillAuxController)self).ParamString));
		agentMeta.RegisterMemberProperty(3715770552u, new CMemberProperty<int>("SkillChoseTemp", (Agent self, int value) =>
		{
			((SkillAuxController)self).SkillChoseTemp = value;
		}, (Agent self) => ((SkillAuxController)self).SkillChoseTemp));
		agentMeta.RegisterMemberProperty(4133378643u, new CMemberProperty<float>("SkillFixTemp", (Agent self, float value) =>
		{
			((SkillAuxController)self).SkillFixTemp = value;
		}, (Agent self) => ((SkillAuxController)self).SkillFixTemp));
		agentMeta.RegisterMemberProperty(2280958168u, new CMemberProperty<int>("TargetIdex", (Agent self, int value) =>
		{
			((SkillAuxController)self).TargetIdex = value;
		}, (Agent self) => ((SkillAuxController)self).TargetIdex));
		agentMeta.RegisterMemberProperty(2481139911u, new CMemberProperty<int>("TargetNum", (Agent self, int value) =>
		{
			((SkillAuxController)self).TargetNum = value;
		}, (Agent self) => ((SkillAuxController)self).TargetNum));
		agentMeta.RegisterMethod(2041574266u, new CAgentMethodVoid<float>((Agent self, float in_value) =>
		{
			((SkillAuxController)self).LogFloatValue(in_value);
		}));
		agentMeta.RegisterMethod(1010064518u, new CAgentMethodVoid<int>((Agent self, int in_value) =>
		{
			((SkillAuxController)self).LogIntValue(in_value);
		}));
		agentMeta.RegisterMethod(1045109914u, new CAgentStaticMethodVoid<string>((string param0) =>
		{
			Agent.LogMessage(param0);
		}));
		agentMeta.RegisterMethod(545531807u, new CAgentMethodVoid<string>((Agent self, string in_value) =>
		{
			((SkillAuxController)self).LogStringValue(in_value);
		}));
		agentMeta.RegisterMethod(2521019022u, new CMethod_behaviac_Agent_VectorAdd());
		agentMeta.RegisterMethod(2306090221u, new CMethod_behaviac_Agent_VectorClear());
		agentMeta.RegisterMethod(3483755530u, new CMethod_behaviac_Agent_VectorContains());
		agentMeta.RegisterMethod(505785840u, new CMethod_behaviac_Agent_VectorLength());
		agentMeta.RegisterMethod(502968959u, new CMethod_behaviac_Agent_VectorRemove());
		agentMeta.RegisterMethod(3282735389u, new CAgentMethod<float, string, CounterParam>((Agent self, string CounterKey, CounterParam ParamType) => ((SkillAuxController)self).GetCounterValue(CounterKey, ParamType)));
		agentMeta.RegisterMethod(982639329u, new CAgentMethodVoid<bool, int>((Agent self, bool IncludeSelf, int TargetIdx) =>
		{
			((SkillAuxController)self).FindAliveTeamMemberTarget(IncludeSelf, TargetIdx);
		}));
		agentMeta.RegisterMethod(2081974532u, new CAgentMethodVoid<int>((Agent self, int targetIdx) =>
		{
			((SkillAuxController)self).FindPlayerTarget(targetIdx);
		}));
		agentMeta.RegisterMethod(3197075193u, new CAgentMethodVoid((Agent self) =>
		{
			((SkillAuxController)self).FindMiniHPTargetInTeamStandby();
		}));
		agentMeta.RegisterMethod(1032653503u, new CAgentMethodVoid<int>((Agent self, int ActionID) =>
		{
			((SkillAuxController)self).GetAttackHitTargetInAction(ActionID);
		}));
		agentMeta.RegisterMethod(1865538465u, new CAgentMethodVoid<string, float, float, float, float>((Agent self, string CounterKey, float CountLimitSet, float CountFix, float Counter, float CountStartTime) =>
		{
			((SkillAuxController)self).CreateCounter(CounterKey, CountLimitSet, CountFix, Counter, CountStartTime);
		}));
		agentMeta.RegisterMethod(3836965054u, new CAgentMethodVoid<int, int, float>((Agent self, int TargetIdx, int Buff_ID, float Life_Time) =>
		{
			((SkillAuxController)self).AddBuffOnHitTargetInAction(TargetIdx, Buff_ID, Life_Time);
		}));
		agentMeta.RegisterMethod(65614642u, new CAgentMethodVoid<TargetType, int, float>((Agent self, TargetType targetType, int buffGroup_ID, float lifeTime) =>
		{
			((SkillAuxController)self).AddBuffGroup(targetType, buffGroup_ID, lifeTime);
		}));
		agentMeta.RegisterMethod(205353672u, new CAgentMethodVoid<TargetType, int, float>((Agent self, TargetType target_type, int buff_id, float life_time) =>
		{
			((SkillAuxController)self).AddBuff(target_type, buff_id, life_time);
		}));
		agentMeta.RegisterMethod(2921926469u, new CAgentMethodVoid<TargetType, int>((Agent self, TargetType target_type, int hp_value) =>
		{
			((SkillAuxController)self).AddHPToTarget(target_type, hp_value);
		}));
		agentMeta.RegisterMethod(1685894423u, new CAgentMethodVoid<string, AICounterUpdateType>((Agent self, string CounterName, AICounterUpdateType CounterUpdateType) =>
		{
			((SkillAuxController)self).UpdateAICounter(CounterName, CounterUpdateType);
		}));
		agentMeta.RegisterMethod(57714156u, new CAgentMethod<int, string>((Agent self, string in_buffAlias) => ((SkillAuxController)self).GetAliasBuffInSettingList(in_buffAlias)));
		agentMeta.RegisterMethod(3571838087u, new CAgentMethod<int, int, int>((Agent self, int ParamInt, int Num) => ((SkillAuxController)self).GetMantissaOfIntValue(ParamInt, Num)));
		agentMeta.RegisterMethod(3705969094u, new CAgentMethod<int>((Agent self) => ((SkillAuxController)self).CountAttackHitTargetInAction()));
		agentMeta.RegisterMethod(3837962903u, new CAgentMethod<float, int>((Agent self, int TargetIdx) => ((SkillAuxController)self).GetHitTargetHpRatioInAction(TargetIdx)));
		agentMeta.RegisterMethod(2473750203u, new CAgentMethod<int, int, string>((Agent self, int TargetIdx, string BuffAlias) => ((SkillAuxController)self).GetHitTargetTargetBuffOfAliasInAction(TargetIdx, BuffAlias)));
		agentMeta.RegisterMethod(2365802834u, new CAgentMethod<int>((Agent self) => ((SkillAuxController)self).GetComboLevel()));
		agentMeta.RegisterMethod(14093626u, new CAgentMethod<float, TargetType>((Agent self, TargetType target_type) => ((SkillAuxController)self).GetTargetRpRatio(target_type)));
		agentMeta.RegisterMethod(3778577090u, new CAgentMethod<int, TargetType>((Agent self, TargetType target_type) => ((SkillAuxController)self).GetTargetRpValue(target_type)));
		agentMeta.RegisterMethod(3987480793u, new CAgentMethod<float, TargetType>((Agent self, TargetType target_type) => ((SkillAuxController)self).GetTargetHpRatio(target_type)));
		agentMeta.RegisterMethod(2510893365u, new CAgentMethod<float>((Agent self) => ((SkillAuxController)self).GetNowTime()));
		agentMeta.RegisterMethod(990328742u, new CAgentMethod<int>((Agent self) => ((SkillAuxController)self).GetDungeonResistCount()));
		agentMeta.RegisterMethod(2833242099u, new CAgentMethod<string, string>((Agent self, string in_Mechanism_OrderElementState) => ((SkillAuxController)self).GetMechanismOrderElementState(in_Mechanism_OrderElementState)));
		agentMeta.RegisterMethod(2185938107u, new CAgentMethod<int, TargetType, string, float, CharacterCamp>((Agent self, TargetType in_targetType, string in_alias, float in_distance, CharacterCamp in_camp) => ((SkillAuxController)self).GetNumOfCharacterByAlias(in_targetType, in_alias, in_distance, in_camp)));
		agentMeta.RegisterMethod(402796375u, new CAgentMethod<int, TargetType>((Agent self, TargetType in_targetType) => ((SkillAuxController)self).GetTargetElementType(in_targetType)));
		agentMeta.RegisterMethod(1939786773u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType targetType, string in_buffAlias) => ((SkillAuxController)self).GetTargetBuffCountOfAlias(targetType, in_buffAlias)));
		agentMeta.RegisterMethod(2050351894u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType TargetType, string in_buffAlias) => ((SkillAuxController)self).GetNumOfAliasBuff(TargetType, in_buffAlias)));
		agentMeta.RegisterMethod(530147303u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType TargetType, string BuffAlias) => ((SkillAuxController)self).GetTargetBuffOfAlias(TargetType, BuffAlias)));
		agentMeta.RegisterMethod(3667806543u, new CAgentMethod<int, TargetType, string>((Agent self, TargetType target_type, string in_alias) => ((SkillAuxController)self).GetTargetRecordBuffOfAliasBuffCount(target_type, in_alias)));
		agentMeta.RegisterMethod(588132624u, new CAgentMethod<int, TargetType, int>((Agent self, TargetType targetType, int in_buffShowType) => ((SkillAuxController)self).GetTargetBuffNumOfShowType(targetType, in_buffShowType)));
		agentMeta.RegisterMethod(3427061742u, new CAgentMethod<int, TargetType, float, string>((Agent self, TargetType Target, float Range, string ExtraParam) => ((SkillAuxController)self).CountEnemyAroundTarget(Target, Range, ExtraParam)));
		agentMeta.RegisterMethod(3813886076u, new CAgentMethod<int, string>((Agent self, string in_buffAlias) => ((SkillAuxController)self).CountPlayerTeamMembersHasBuffOfAlias(in_buffAlias)));
		agentMeta.RegisterMethod(3847442602u, new CAgentMethod<int, int>((Agent self, int in_elementType) => ((SkillAuxController)self).CountPlayerTeamMembersOfElement(in_elementType)));
		agentMeta.RegisterMethod(1251473591u, new CAgentMethod<int>((Agent self) => ((SkillAuxController)self).GetSelfCurrentAction()));
		agentMeta.RegisterMethod(3388787256u, new CAgentMethod<int>((Agent self) => ((SkillAuxController)self).GetSelfEquipWearAwakenLevel()));
		agentMeta.RegisterMethod(3530788493u, new CAgentMethod<bool>((Agent self) => ((SkillAuxController)self).CheckTimePass()));
		agentMeta.RegisterMethod(2217049449u, new CAgentMethod<bool>((Agent self) => ((SkillAuxController)self).CheckThink()));
		agentMeta.RegisterMethod(2232755256u, new CAgentMethod<bool, string, string>((Agent self, string buffAlias_Mechanism, string buffAlias_Active) => ((SkillAuxController)self).CheckMechanismActive(buffAlias_Mechanism, buffAlias_Active)));
		agentMeta.RegisterMethod(3825369190u, new CAgentMethod<bool, int, string>((Agent self, int TargetIdx, string Buff_Alias) => ((SkillAuxController)self).CheckHitTargetTargetBuffAliasInAction(TargetIdx, Buff_Alias)));
		agentMeta.RegisterMethod(4245893178u, new CAgentMethod<bool, int, int>((Agent self, int TargetIdx, int Buff_ID) => ((SkillAuxController)self).CheckHitTargetBuffInAction(TargetIdx, Buff_ID)));
		agentMeta.RegisterMethod(3349554086u, new CAgentMethod<bool, TargetType>((Agent self, TargetType TargetType) => ((SkillAuxController)self).CheckTargetType(TargetType)));
		agentMeta.RegisterMethod(729103537u, new CAgentMethod<bool, TargetType, string>((Agent self, TargetType target_type, string buff_alias) => ((SkillAuxController)self).CheckTargetBuffAlias(target_type, buff_alias)));
		agentMeta.RegisterMethod(1364619837u, new CAgentMethod<bool, TargetType, int>((Agent self, TargetType target_type, int buff_id) => ((SkillAuxController)self).CheckTargetBuff(target_type, buff_id)));
		agentMeta.RegisterMethod(2209741327u, new CAgentMethod<bool, TargetType, string>((Agent self, TargetType targetType, string buffAlias) => ((SkillAuxController)self).CheckTargetBuffCountLimit(targetType, buffAlias)));
		agentMeta.RegisterMethod(2615803800u, new CAgentMethod<bool, string>((Agent self, string role_alias) => ((SkillAuxController)self).IsTargetHasAlias(role_alias)));
		agentMeta.RegisterMethod(1446106467u, new CAgentMethod<bool, string>((Agent self, string in_unlockParam) => ((SkillAuxController)self).CheckSelfUnlockParam(in_unlockParam)));
		agentMeta.RegisterMethod(73115419u, new CAgentMethod<bool>((Agent self) => ((SkillAuxController)self).ChechSelfAttackState()));
		agentMeta.RegisterMethod(3868878400u, new CAgentMethod<bool>((Agent self) => ((SkillAuxController)self).ChechSelfHitState()));
		agentMeta.RegisterMethod(1293174182u, new CAgentMethod<bool>((Agent self) => ((SkillAuxController)self).IsSelfOnStage()));
		agentMeta.RegisterMethod(2482324139u, new CAgentMethodVoid<int, string>((Agent self, int in_buffID, string in_buffAlias) =>
		{
			((SkillAuxController)self).RemoveSelfBuff(in_buffID, in_buffAlias);
		}));
		agentMeta.RegisterMethod(4283075979u, new CAgentMethodVoid<List<string>>((Agent self, List<string> in_BuffAliasList) =>
		{
			((SkillAuxController)self).SettingBuffAliasList(in_BuffAliasList);
		}));
		agentMeta.RegisterMethod(46981545u, new CAgentMethod<bool, bool>((Agent self, bool IncludeStageOut) => ((SkillAuxController)self).CheckFindUseCurrent(IncludeStageOut)));
		agentMeta.RegisterMethod(3631367811u, new CAgentMethod<int, int>((Agent self, int max_value) => ((SkillAuxController)self).RandomNumMax(max_value)));
		agentMeta.RegisterMethod(4055687940u, new CAgentMethodVoid<string, CounterParam, float>((Agent self, string CounterKey, CounterParam ParamType, float ValueSet) =>
		{
			((SkillAuxController)self).SetCounterValue(CounterKey, ParamType, ValueSet);
		}));
		agentMeta.RegisterMethod(2035403272u, new CAgentMethodVoid<string, int>((Agent self, string in_buffAlias, int in_buffCount) =>
		{
			((SkillAuxController)self).ChangeSelfAliasBuffCount(in_buffAlias, in_buffCount);
		}));
		AgentMeta.Register<Agent>("behaviac.Agent");
		AgentMeta.Register<DCombatCore>("GameLogic.GameModules.CombatModule.DCombatCore");
		AgentMeta.Register<DramaAgent>("GameLogic.GameModules.StoryModule.DramaAgent");
		AgentMeta.Register<DramaSelectorAgent>("GameLogic.GameModules.StoryModule.DramaSelectorAgent");
		AgentMeta.Register<NpcBubble>("NpcBubble");
		AgentMeta.Register<DungeonMonsterController>("DungeonMonsterController");
		AgentMeta.Register<SkillAuxController>("SkillAuxController");
		AgentMeta.Register<EBTStatus>("behaviac.EBTStatus");
		ComparerRegister.RegisterType<EBTStatus, CompareValue_behaviac_EBTStatus>();
		AgentMeta.Register<CounterParam>("GameLogic.GameModules.CombatModule.CounterParam");
		ComparerRegister.RegisterType<CounterParam, CompareValue_GameLogic_GameModules_CombatModule_CounterParam>();
		AgentMeta.Register<MonsterWatchOnType>("GameLogic.GameModules.CombatModule.MonsterWatchOnType");
		ComparerRegister.RegisterType<MonsterWatchOnType, CompareValue_GameLogic_GameModules_CombatModule_MonsterWatchOnType>();
		AgentMeta.Register<CombatParamType>("GameLogic.GameModules.CombatModule.CombatParamType");
		ComparerRegister.RegisterType<CombatParamType, CompareValue_GameLogic_GameModules_CombatModule_CombatParamType>();
		AgentMeta.Register<TargetType>("GameLogic.GameModules.CombatModule.TargetType");
		ComparerRegister.RegisterType<TargetType, CompareValue_GameLogic_GameModules_CombatModule_TargetType>();
		AgentMeta.Register<AISmoothType>("GameLogic.GameModules.CombatModule.AISmoothType");
		ComparerRegister.RegisterType<AISmoothType, CompareValue_GameLogic_GameModules_CombatModule_AISmoothType>();
		AgentMeta.Register<AICounterUpdateType>("GameLogic.GameModules.CombatModule.AICounterUpdateType");
		ComparerRegister.RegisterType<AICounterUpdateType, CompareValue_GameLogic_GameModules_CombatModule_AICounterUpdateType>();
		AgentMeta.Register<CharacterCamp>("GameLogic.GameModules.CombatModule.CharacterCamp");
		ComparerRegister.RegisterType<CharacterCamp, CompareValue_GameLogic_GameModules_CombatModule_CharacterCamp>();
		AgentMeta.Register<MonsterActionMode>("GameLogic.GameModules.CombatModule.MonsterActionMode");
		ComparerRegister.RegisterType<MonsterActionMode, CompareValue_GameLogic_GameModules_CombatModule_MonsterActionMode>();
		AgentMeta.Register<AISkillType>("GameLogic.GameModules.CombatModule.AISkillType");
		ComparerRegister.RegisterType<AISkillType, CompareValue_GameLogic_GameModules_CombatModule_AISkillType>();
		AgentMeta.Register<SearchTargetMode>("GameLogic.GameModules.CombatModule.SearchTargetMode");
		ComparerRegister.RegisterType<SearchTargetMode, CompareValue_GameLogic_GameModules_CombatModule_SearchTargetMode>();
		AgentMeta.Register<ControlButtonDrama>("GameLogic.GameModules.CombatModule.ControlButtonDrama");
		ComparerRegister.RegisterType<ControlButtonDrama, CompareValue_GameLogic_GameModules_CombatModule_ControlButtonDrama>();
		AgentMeta.Register<DungeonUIDrama>("GameLogic.GameModules.CombatModule.DungeonUIDrama");
		ComparerRegister.RegisterType<DungeonUIDrama, CompareValue_GameLogic_GameModules_CombatModule_DungeonUIDrama>();
		AgentMeta.Register<Vector3>("UnityEngine.Vector3");
		ComparerRegister.RegisterType<Vector3, CompareValue_UnityEngine_Vector3>();
		return true;
	}

	public override bool UnLoad()
	{
		AgentMeta.UnRegister<Agent>("behaviac.Agent");
		AgentMeta.UnRegister<DCombatCore>("GameLogic.GameModules.CombatModule.DCombatCore");
		AgentMeta.UnRegister<DramaAgent>("GameLogic.GameModules.StoryModule.DramaAgent");
		AgentMeta.UnRegister<DramaSelectorAgent>("GameLogic.GameModules.StoryModule.DramaSelectorAgent");
		AgentMeta.UnRegister<NpcBubble>("NpcBubble");
		AgentMeta.UnRegister<DungeonMonsterController>("DungeonMonsterController");
		AgentMeta.UnRegister<SkillAuxController>("SkillAuxController");
		AgentMeta.UnRegister<EBTStatus>("behaviac.EBTStatus");
		AgentMeta.UnRegister<CounterParam>("GameLogic.GameModules.CombatModule.CounterParam");
		AgentMeta.UnRegister<MonsterWatchOnType>("GameLogic.GameModules.CombatModule.MonsterWatchOnType");
		AgentMeta.UnRegister<CombatParamType>("GameLogic.GameModules.CombatModule.CombatParamType");
		AgentMeta.UnRegister<TargetType>("GameLogic.GameModules.CombatModule.TargetType");
		AgentMeta.UnRegister<AISmoothType>("GameLogic.GameModules.CombatModule.AISmoothType");
		AgentMeta.UnRegister<AICounterUpdateType>("GameLogic.GameModules.CombatModule.AICounterUpdateType");
		AgentMeta.UnRegister<CharacterCamp>("GameLogic.GameModules.CombatModule.CharacterCamp");
		AgentMeta.UnRegister<MonsterActionMode>("GameLogic.GameModules.CombatModule.MonsterActionMode");
		AgentMeta.UnRegister<AISkillType>("GameLogic.GameModules.CombatModule.AISkillType");
		AgentMeta.UnRegister<SearchTargetMode>("GameLogic.GameModules.CombatModule.SearchTargetMode");
		AgentMeta.UnRegister<ControlButtonDrama>("GameLogic.GameModules.CombatModule.ControlButtonDrama");
		AgentMeta.UnRegister<DungeonUIDrama>("GameLogic.GameModules.CombatModule.DungeonUIDrama");
		AgentMeta.UnRegister<Vector3>("UnityEngine.Vector3");
		return true;
	}
}

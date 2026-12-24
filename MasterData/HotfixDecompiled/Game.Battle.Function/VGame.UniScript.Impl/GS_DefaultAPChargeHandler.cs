namespace VGame.UniScript.Impl
{
	public class GS_DefaultAPChargeHandler : AFlowNodeHandler<GS_DefaultAPCharge>
	{
		public override void RegisterPorts(GS_DefaultAPCharge self)
		{
		}

		public override void OnPostGraphStarted(GS_DefaultAPCharge self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0100;
			IL_0100:
			num = 2;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PSkillInitEvent>)(new Action<Evt_PSkillInitEvent>(self.OnPSkillInit)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					obj2 = buffGraph.buff.ownerSkill;
					goto IL_0151;
				case 2:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 3;
					}
					else
					{
						buffGraph = obj3;
						num = 5;
					}
					continue;
				}
				case 3:
					obj2 = null;
					goto IL_0151;
				case 1:
					{
						passiveSkillInstance = (PassiveSkillInstance)obj;
						if (passiveSkillInstance != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0151:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((475675201));
			goto IL_0100;
		}

		public override void OnGraphStoped(GS_DefaultAPCharge self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00d2;
			IL_00d2:
			num = 1;
			goto IL_0008;
			IL_0008:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 3;
					}
					else
					{
						buffGraph = obj3;
						num = 5;
					}
					continue;
				}
				case 3:
					obj = null;
					goto IL_0124;
				case 4:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PSkillInitEvent>)(new Action<Evt_PSkillInitEvent>(self.OnPSkillInit)));
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnSelfBattleEvent)));
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnEnemyBattleEvent)));
					return;
				case 5:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_0124;
					}
					IL_0124:
					obj2 = obj;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((390452601));
			goto IL_00d2;
		}
	}
}

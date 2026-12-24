namespace VGame.Battle.Function
{
	[LogTrackIgnore]
	public static class UnitViewOutputSystem
	{
		public unsafe static void EmitViewCreated(this Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_01d5;
			IL_01d5:
			num = 5;
			goto IL_000b;
			IL_000b:
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_ViewUnitCreated reference5 = default;
			Evt_ViewUnitCreated evt_ViewUnitCreated = default;
			Unit unit2 = default;
			EventSystem eventSystem13 = default;
			Scene scene13 = default;
			ref Evt_ViewUnitCreated reference10 = default;
			UnitTimeComponent unitTimeComponent2 = default;
			EventSystem eventSystem10 = default;
			Scene scene10 = default;
			ref Evt_ViewUnitCreated reference9 = default;
			int rootLogicId = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ViewUnitCreated reference3 = default;
			EventSystem eventSystem8 = default;
			Scene scene8 = default;
			ref Evt_ViewUnitCreated reference6 = default;
			int parentLogicId = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ViewUnitCreated reference = default;
			FP fixedTime = default;
			while (true)
			{
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_ViewUnitCreated reference4;
				int num3;
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_ViewUnitCreated reference8;
				FP fP;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_ViewUnitCreated reference7;
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ViewUnitCreated reference2;
				int num2;
				switch (num)
				{
				case 6:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference4 = ref reference5;
					num3 = 0;
					goto IL_026f;
				case 5:
				{
					EventSystem eventSystem11 = Singleton<EventSystem>.Instance;
					Scene scene11 = ((Entity)(unit)).DomainScene();
					evt_ViewUnitCreated = new Evt_ViewUnitCreated
					{
						LogicId = ((Unit)(unit)).LogicId
					};
					unit2 = ((Entity)(unit)).Parent as Unit;
					if (unit2 == null)
					{
						reference5 = ref evt_ViewUnitCreated;
						scene6 = scene11;
						eventSystem6 = eventSystem11;
						num = 6;
					}
					else
					{
						reference5 = ref evt_ViewUnitCreated;
						scene6 = scene11;
						eventSystem6 = eventSystem11;
						num = 3;
					}
					continue;
				}
				case 0:
					eventSystem9 = eventSystem13;
					scene9 = scene13;
					reference8 = ref reference10;
					fP = ((UnitTimeComponent)(unitTimeComponent2)).FixedTime;
					goto IL_02ee;
				case 11:
					eventSystem9 = eventSystem13;
					scene9 = scene13;
					reference8 = ref reference10;
					fP = ((Entity)(unit)).BattleMainFixedTime();
					goto IL_02ee;
				case 7:
				{
					EventSystem eventSystem12 = eventSystem10;
					Scene scene12 = scene10;
					reference9.RootLogicId = rootLogicId;
					evt_ViewUnitCreated.ConfigId = ((Unit)(unit)).ConfigId;
					evt_ViewUnitCreated.Type = ((Unit)(unit)).Type;
					evt_ViewUnitCreated.Group = ((Unit)(unit)).Group;
					evt_ViewUnitCreated.TeamCode = ((Unit)(unit)).TeamCode;
					evt_ViewUnitCreated.SyncTransform = ((Entity)(unit)).GetComponent<PhysicsComponent>() != null;
					evt_ViewUnitCreated.Position = ((Unit)(unit)).Position;
					evt_ViewUnitCreated.Rotation = ((Unit)(unit)).Rotation;
					evt_ViewUnitCreated.Scale = ((Unit)(unit)).LocalScale;
					UnitTimeComponent unitTimeComponent = ((Entity)(unit)).GetComponent<UnitTimeComponent>();
					if (unitTimeComponent == null)
					{
						unitTimeComponent2 = unitTimeComponent;
						reference10 = ref evt_ViewUnitCreated;
						scene13 = scene12;
						eventSystem13 = eventSystem12;
						num = 11;
					}
					else
					{
						unitTimeComponent2 = unitTimeComponent;
						reference10 = ref evt_ViewUnitCreated;
						scene13 = scene12;
						eventSystem13 = eventSystem12;
						num = 0;
					}
					continue;
				}
				case 2:
					eventSystem7 = eventSystem4;
					scene7 = scene4;
					reference7 = ref reference3;
					if (((Entity)(((Unit)(unit)).RootUnit)).IsDisposed)
					{
						goto IL_0293;
					}
					reference3 = ref reference7;
					scene4 = scene7;
					eventSystem4 = eventSystem7;
					num = 1;
					continue;
				case 1:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = ((Unit)(((Unit)(unit)).RootUnit)).LogicId;
					goto IL_02b5;
				case 8:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference6.ParentLogicId = parentLogicId;
					reference7 = ref evt_ViewUnitCreated;
					if (((Unit)(unit)).RootUnit != null)
					{
						reference3 = ref reference7;
						scene4 = scene7;
						eventSystem4 = eventSystem7;
						num = 2;
						continue;
					}
					goto IL_0293;
				case 3:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference4 = ref reference5;
					num3 = ((Unit)(unit2)).LogicId;
					goto IL_026f;
				case 10:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference2 = ref reference3;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_02b5;
				case 9:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						reference.FixedTime = fixedTime;
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitCreated*)((UIntPtr)(&evt_ViewUnitCreated)));
						return;
					}
					IL_02ee:
					fixedTime = fP;
					reference = ref reference8;
					scene2 = scene9;
					eventSystem2 = eventSystem9;
					num = 9;
					continue;
					IL_02b5:
					rootLogicId = num2;
					reference9 = ref reference2;
					scene10 = scene3;
					eventSystem10 = eventSystem3;
					num = 7;
					continue;
					IL_0293:
					reference3 = ref reference7;
					scene4 = scene7;
					eventSystem4 = eventSystem7;
					num = 10;
					continue;
					IL_026f:
					parentLogicId = num3;
					reference6 = ref reference4;
					scene8 = scene5;
					eventSystem8 = eventSystem5;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((410915829));
			goto IL_01d5;
		}

		public unsafe static void EmitViewDeleting(this Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Unit)(unit)).LogicId != 0)
					{
						goto IL_0056;
					}
					return;
				case 1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_ViewUnitDeleting evt_ViewUnitDeleting = new Evt_ViewUnitDeleting
					{
						LogicId = ((Unit)(unit)).LogicId
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitDeleting*)((UIntPtr)(&evt_ViewUnitDeleting)));
					return;
				}
				}
				break;
				IL_0056:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Add((1186998844), (-720299449))));
			goto IL_001c;
		}

		public unsafe static void EmitViewRekey(this Unit unit, int oldLogicId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(unit)).DomainScene();
				Evt_ViewUnitRekey evt_ViewUnitRekey = new Evt_ViewUnitRekey
				{
					OldLogicId = oldLogicId,
					NewLogicId = ((Unit)(unit)).LogicId
				};
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitRekey*)((UIntPtr)(&evt_ViewUnitRekey)));
				return;
			}
			}
			TraceRt.E1((136511320), (oldLogicId));
			goto IL_0041;
		}

		internal unsafe static void EmitViewShowState(this Unit unit, bool ignoreTimeScale, bool ignoreEffects)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				EventSystem eventSystem = Singleton<EventSystem>.Instance;
				Scene scene = ((Entity)(unit)).DomainScene();
				Evt_SetGoShowState_View evt_SetGoShowState_View = new Evt_SetGoShowState_View
				{
					OwnerId = ((Unit)(unit)).LogicId,
					OwnerTeamId = ((Unit)(unit)).Group,
					bShow = ((Unit)(unit)).bLogicActive,
					IgnoreTS = ignoreTimeScale,
					bIgnoreEff = ignoreEffects
				};
				((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_SetGoShowState_View*)((UIntPtr)(&evt_SetGoShowState_View)));
				return;
			}
			}
			TraceRt.E2((ExprUtility.Multiply((1588962523), (-910439389))), (ignoreTimeScale ? 1 : 0), (ignoreEffects ? 1 : 0));
			goto IL_0020;
		}

		public unsafe static void EmitViewHide(this Unit unit, bool hide)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Unit)(unit)).LogicId != 0)
					{
						goto IL_003c;
					}
					return;
				case 1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_ViewUnitHide evt_ViewUnitHide = new Evt_ViewUnitHide
					{
						LogicId = ((Unit)(unit)).LogicId,
						Hide = hide
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitHide*)((UIntPtr)(&evt_ViewUnitHide)));
					return;
				}
				}
				break;
				IL_003c:
				num = 1;
			}
			TraceRt.E1((187421118), (hide ? 1 : 0));
			goto IL_002c;
		}

		public unsafe static void EmitViewTeleport(this Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Unit)(unit)).LogicId != 0)
					{
						goto IL_002c;
					}
					return;
				case 0:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(unit)).DomainScene();
					Evt_ViewUnitTeleport evt_ViewUnitTeleport = new Evt_ViewUnitTeleport
					{
						LogicId = ((Unit)(unit)).LogicId
					};
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_ViewUnitTeleport*)((UIntPtr)(&evt_ViewUnitTeleport)));
					return;
				}
				}
				break;
				IL_002c:
				num = 0;
			}
			TraceRt.E0((110941702));
			goto IL_003d;
		}
	}
}

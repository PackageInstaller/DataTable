namespace VGame.Battle.Function
{
	[FriendOf(typeof(TeamInputComponent))]
	public static class TeamInputComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_TeamInputComponent_AwakeSystem : AwakeSystem<TeamInputComponent>
		{
			protected override void Awake(TeamInputComponent self)
			{
				TeamInputComponentSystem.Awake((TeamInputComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_TeamInputComponent_DestroySystem : DestroySystem<TeamInputComponent>
		{
			protected override void Destroy(TeamInputComponent self)
			{
				TeamInputComponentSystem.Destroy((TeamInputComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this TeamInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 3;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					TeamInputComponentSystem.PublishInputListen((TeamInputComponent)(self), (((TeamEntity)(teamEntity)).TeamId), (((byte)(1))) != 0, (((byte)(1))) != 0);
					goto IL_007e;
				case 3:
					teamEntity = ((Entity)(self)).GetParent<TeamEntity>();
					if (((TeamEntity)(teamEntity)).IsManualInputTeam())
					{
						num = 2;
						continue;
					}
					goto IL_007e;
				case 1:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<TeamEntity>())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamChangeMainMember)), (((byte)(0))) != 0);
						return;
					}
					IL_007e:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((258572058));
			goto IL_0029;
		}

		[EntitySystem]
		private static void Destroy(this TeamInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00c8;
			IL_00c8:
			num = 0;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					teamEntity = ((Entity)(self)).GetParent<TeamEntity>();
					if (teamEntity != null)
					{
						num = 1;
						continue;
					}
					goto IL_00d3;
				case 1:
					TeamInputComponentSystem.PublishInputListen((TeamInputComponent)(self), (((TeamEntity)(teamEntity)).TeamId), (((byte)(0))) != 0, (((byte)(1))) != 0);
					TeamInputComponentSystem.PublishInputListen((TeamInputComponent)(self), (((TeamEntity)(teamEntity)).TeamId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					goto IL_00d3;
				case 2:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<TeamEntity>())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_ChangeTeamMainMember>)(new Action<Evt_ChangeTeamMainMember>(self.OnTeamChangeMainMember)));
						return;
					}
					IL_00d3:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((372251909));
			goto IL_00c8;
		}

		[LogTrackIgnore]
		private unsafe static void PublishInputListen(this TeamInputComponent self, int teamId, bool enabled, bool isPlayer)
		{
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).DomainScene();
			Evt_SwitchManualInput evt_SwitchManualInput = new Evt_SwitchManualInput
			{
				TeamId = teamId,
				Enabled = enabled,
				IsPlayer = isPlayer,
				InputOnly = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_SwitchManualInput*)((UIntPtr)(&evt_SwitchManualInput)));
		}

		public static void SetInputValue(this TeamInputComponent self, EInputKey key, TSVector v)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((VirtualInputComponent)(((Entity)(((TeamEntity)(((Entity)(self)).GetParent<TeamEntity>())).GetCurMainMember())).GetComponent<VirtualInputComponent>())).SetInputValue((EInputKey)((int)key), (v));
				return;
			}
			TraceRt.E0((54457960));
			goto IL_003a;
		}

		public static void SetInputValue(this TeamInputComponent self, EInputKey key, bool b, bool tap = false, bool bForceToMain = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_017f;
			IL_017f:
			num = 4;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			TeamEntity teamEntity = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num3 += 1;
					goto IL_0174;
				case 4:
					teamEntity = ((Entity)(self)).GetParent<TeamEntity>();
					num = ((!((((TeamEntity)(teamEntity)).state == (ETeamState)(1)) | bForceToMain)) ? 1 : 2);
					continue;
				case 8:
					if (num2 >= 0)
					{
						goto IL_012f;
					}
					goto IL_0169;
				case 0:
					if (num3 < ((TeamEntity)(teamEntity)).TeamMember.Count)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					((VirtualInputComponent)(((Entity)(((TeamEntity)(teamEntity)).GetCurMainMember())).GetComponent<VirtualInputComponent>())).SetInputValue((EInputKey)((int)key), ((b ? ((byte)1) : ((byte)0))) != 0, ((tap ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 6:
					if (num3 != num2)
					{
						num = 8;
						continue;
					}
					goto IL_0169;
				case 3:
					((VirtualInputComponent)(((Entity)(((TeamEntity)(teamEntity)).TeamMember[num3])).GetComponent<VirtualInputComponent>())).SetInputValue((EInputKey)((int)key), ((b ? ((byte)1) : ((byte)0))) != 0, ((tap ? ((byte)1) : ((byte)0))) != 0);
					goto IL_012f;
				case 1:
					{
						num2 = ((TeamEntity)(teamEntity)).GetViewForceIdx();
						num3 = 0;
						goto IL_0174;
					}
					IL_0174:
					num = 0;
					continue;
					IL_0169:
					num = 3;
					continue;
					IL_012f:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E3((506416936), (b ? 1 : 0), (tap ? 1 : 0), (bForceToMain ? 1 : 0));
			goto IL_017f;
		}

		private unsafe static void OnTeamChangeMainMember(this TeamInputComponent self, Evt_ChangeTeamMainMember argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0034;
			IL_0034:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				VirtualInputComponent virtualInputComponent = ((Entity)(argv.oldUnit)).GetComponent<VirtualInputComponent>();
				VirtualInputComponent virtualInputComponent2 = ((Entity)(argv.newUnit)).GetComponent<VirtualInputComponent>();
				List<KeyValuePair<int, SInputValue>> list = default;
				PooledObject<List<KeyValuePair<int, SInputValue>>> pooledObject = ListPool<KeyValuePair<int, SInputValue>>.Get(out *(List<KeyValuePair<int, SInputValue>>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					}
					((VirtualInputComponent)(virtualInputComponent)).DrainInputValues((List<KeyValuePair<int, SInputValue>>)(list));
					((VirtualInputComponent)(virtualInputComponent2)).ReplaceInputValues((List<KeyValuePair<int, SInputValue>>)(list));
					return;
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((119603868));
			goto IL_0034;
		}

		public unsafe static bool TryGetInputValue(this TeamInputComponent self, EInputKey key, out SInputValue value)
		{
			int num = 1;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((VirtualInputComponent)(((Entity)(((TeamEntity)(teamEntity)).GetCurMainMember())).GetComponent<VirtualInputComponent>())).TryGetInputValue((EInputKey)((int)key), out *(SInputValue*)((UIntPtr)Unsafe.AsPointer(ref value)));
				default:
					teamEntity = ((Entity)(self)).GetParent<TeamEntity>();
					num = ((((TeamEntity)(teamEntity)).TeamMember.Count <= 0) ? 2 : 0);
					break;
				case 2:
					value = new SInputValue
					{
						BoolValue = ((byte)(0) != 0)
					};
					return (byte)(0) != 0;
				}
			}
		}
	}
}

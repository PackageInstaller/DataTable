namespace VGame.Function
{
	[FriendOf(typeof(SystemDomainComponent))]
	public static class SystemDomainRegistrationComponentSystem
	{
		public static void RegisterSystemDomain(this SystemDomainComponent self)
		{
			SystemDomainRegistrationComponentSystem.RegisterSystemDomainComponents((SystemDomainComponent)(self));
			SystemDomainRegistrationComponentSystem.RegisterResidentDomainComponents((SystemDomainComponent)(self));
			SystemDomainRegistrationComponentSystem.RegisterSystemDomainHandlers((SystemDomainComponent)(self));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystems();
		}

		public static void ResetPersistentDomainComponents(this SystemDomainComponent self)
		{
			ResidentDomainComponent residentDomainComponent = default;
						goto __obf_state_181_default;
			__obf_state_181_14:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(ExprUtility.Xor((2145438344), (2145438343)))))
				{
					goto __obf_state_181_0;
				}
				goto IL_0568;
			__obf_state_181_24:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(5)))
				{
					goto __obf_state_181_11;
				}
				goto IL_0190;
			__obf_state_181_17:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<MailComponent>()));
				goto IL_0484;
			__obf_state_181_25:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<BackpackComponent>()));
				goto IL_00fb;
			__obf_state_181_16:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<ActivityCenterComponent>()));
				goto IL_02b0;
			__obf_state_181_0:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<MyIdolComponent>()));
				goto IL_0568;
			__obf_state_181_20:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(13)))
				{
					goto __obf_state_181_17;
				}
				goto IL_0484;
			__obf_state_181_21:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<MemoryCardComponent>()));
				goto IL_0509;
			__obf_state_181_15:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<CoachComponent>()));
				goto IL_055d;
			__obf_state_181_22:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<LobbyComponent>()));
				goto IL_0573;
			__obf_state_181_7:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<GloryMemoryComponent>()));
				goto IL_024a;
			__obf_state_181_29:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<ScenarioComponent>()));
				goto IL_01bd;
			__obf_state_181_12:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(14)))
				{
					goto __obf_state_181_15;
				}
				goto IL_055d;
			__obf_state_181_5:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(11)))
				{
					goto __obf_state_181_25;
				}
				goto IL_00fb;
			__obf_state_181_3:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<CharacterComponent>()));
				goto IL_019b;
			__obf_state_181_8:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(6)))
				{
					goto __obf_state_181_29;
				}
				goto IL_01bd;
			__obf_state_181_23:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(3)))
				{
					goto __obf_state_181_3;
				}
				goto IL_019b;
			__obf_state_181_1:
				residentDomainComponent = ((Entity)(self)).GetComponent<ResidentDomainComponent>();
				if (residentDomainComponent != null)
				{
					goto __obf_state_181_18;
				}
				return;
			__obf_state_181_2:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<SettingsComponent>()));
				goto IL_057e;
			__obf_state_181_default:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(17)))
				{
					goto __obf_state_181_16;
				}
				goto IL_02b0;
			__obf_state_181_18:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(residentDomainComponent));
				return;
			__obf_state_181_28:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(4)))
				{
					goto __obf_state_181_10;
				}
				goto IL_0185;
			__obf_state_181_4:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<CultivationComponent>()));
				goto IL_0374;
			__obf_state_181_26:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(16)))
				{
					goto __obf_state_181_7;
				}
				goto IL_024a;
			__obf_state_181_6:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(18)))
				{
					goto __obf_state_181_2;
				}
				goto IL_057e;
			__obf_state_181_10:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<DormitoryComponent>()));
				goto IL_0185;
			__obf_state_181_27:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(7)))
				{
					goto __obf_state_181_21;
				}
				goto IL_0509;
			__obf_state_181_19:
				if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(ExprUtility.Xor((-2097817526), (-2097817525)))))
				{
					goto __obf_state_181_22;
				}
				goto IL_0573;
			__obf_state_181_11:
				((EventSystem)(Singleton<EventSystem>.Instance)).Reset((Entity)(((Entity)(self)).GetComponent<PVPArenaComponent>()));
				goto IL_0190;
			__obf_state_181_9:
				{
					if (!((SystemDomainComponent)(self)).IsDomainEntered((ESystemDomainType)(2)))
					{
						goto __obf_state_181_4;
					}
					goto IL_0374;
				}
			IL_02b0:
				goto __obf_state_181_5;
			IL_0374:
				goto __obf_state_181_28;
			IL_0185:
				goto __obf_state_181_26;
			IL_00fb:
				goto __obf_state_181_23;
			IL_057e:
				goto __obf_state_181_1;
			IL_0484:
				goto __obf_state_181_27;
			IL_019b:
				goto __obf_state_181_12;
			IL_0568:
				goto __obf_state_181_24;
			IL_0190:
				goto __obf_state_181_8;
			IL_01bd:
				goto __obf_state_181_6;
			IL_024a:
				goto __obf_state_181_19;
			IL_0573:
				goto __obf_state_181_20;
			IL_055d:
				goto __obf_state_181_9;
			IL_0509:
				goto __obf_state_181_14;


		}

		private static void RegisterSystemDomainComponents(this SystemDomainComponent self)
		{
			((Entity)(self)).AddComponent<CrossDomainComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<CrossDomainStagingComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<ActivityCenterComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<BackpackComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<CharacterComponent>((((byte)(0))) != 0);
			((Entity)(((Entity)(self)).AddComponent<CoachComponent>((((byte)(0))) != 0))).AddComponent<CoachNetworkComponent>((((byte)(0))) != 0);
			((Entity)(((Entity)(self)).AddComponent<CultivationComponent>((((byte)(0))) != 0))).AddComponent<CultivationNetworkComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(self)).AddComponent<DormitoryComponent>((((byte)(0))) != 0);
			((Entity)(((Entity)(self)).AddComponent<GloryMemoryComponent>((((byte)(0))) != 0))).AddComponent<GloryMemoryNetworkComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<LobbyComponent>((((byte)(0))) != 0);
			((Entity)(((Entity)(self)).AddComponent<MailComponent>((((byte)(0))) != 0))).AddComponent<MailNetworkComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(self)).AddComponent<MemoryCardComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(((Entity)(self)).AddComponent<MyIdolComponent>((((byte)(0))) != 0))).AddComponent<MyIdolNetworkComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(self)).AddComponent<PVPArenaComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<ScenarioComponent>((((byte)(0))) != 0);
			((Entity)(self)).AddComponent<SettingsComponent>((((byte)(0))) != 0);
		}

		private static void RegisterResidentDomainComponents(this SystemDomainComponent self)
		{
			ResidentDomainComponent residentDomainComponent = ((Entity)(self)).AddComponent<ResidentDomainComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<DataAnalysisComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<DelayedNotificationComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<FacePopupComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<FunctionUnlockComponent>((((byte)(0))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<LocalStorageComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<RedPointComponent>((((byte)(0))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<SystemEntryComponent>((((byte)(0))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<SystemStoryComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((Entity)(residentDomainComponent)).AddComponent<TaskComponent>((((byte)(0))) != 0);
		}

		private static void RegisterSystemDomainHandlers(this SystemDomainComponent self)
		{
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers = self.SwitchableHandlers;
			int key = 17;
			ActivityCenterDomainHandler activityCenterDomainHandler = new ActivityCenterDomainHandler();
			((SwitchableSystemDomainHandler)(activityCenterDomainHandler)).DomainCategory = (ESystemDomainCategory)(1);
			((SwitchableSystemDomainHandler)(activityCenterDomainHandler)).DomainType = (ESystemDomainType)(17);
			((SwitchableSystemDomainHandler)(activityCenterDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<ActivityCenterComponent>)(activityCenterDomainHandler)).Owner = (ActivityCenterComponent)(((Entity)(self)).ActivityCenterComp());
			switchableHandlers[key] = activityCenterDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers2 = self.SwitchableHandlers;
			int key2 = 201;
			BattleDomainHandler battleDomainHandler = new BattleDomainHandler();
			((SwitchableSystemDomainHandler)(battleDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(battleDomainHandler)).DomainType = (ESystemDomainType)(201);
			((SwitchableSystemDomainHandler)(battleDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			switchableHandlers2[key2] = battleDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers3 = self.SwitchableHandlers;
			int key3 = ExprUtility.Add((1343776737), (-1343776723));
			CoachDomainHandler coachDomainHandler = new CoachDomainHandler();
			((SwitchableSystemDomainHandler)(coachDomainHandler)).DomainCategory = (ESystemDomainCategory)(1);
			((SwitchableSystemDomainHandler)(coachDomainHandler)).DomainType = (ESystemDomainType)(ExprUtility.Add((1343776737), (-1343776723)));
			((SwitchableSystemDomainHandler)(coachDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<CoachComponent>)(coachDomainHandler)).Owner = (CoachComponent)(((Entity)(self)).CoachComp());
			switchableHandlers3[key3] = coachDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers4 = self.SwitchableHandlers;
			int key4 = 2;
			CultivationDomainHandler cultivationDomainHandler = new CultivationDomainHandler();
			((SwitchableSystemDomainHandler)(cultivationDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(cultivationDomainHandler)).DomainType = (ESystemDomainType)(2);
			((SwitchableSystemDomainHandler)(cultivationDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<CultivationComponent>)(cultivationDomainHandler)).Owner = (CultivationComponent)(((Entity)(self)).CultivationComp());
			switchableHandlers4[key4] = cultivationDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers5 = self.SwitchableHandlers;
			int key5 = 4;
			DormitoryDomainHandler dormitoryDomainHandler = new DormitoryDomainHandler();
			((SwitchableSystemDomainHandler)(dormitoryDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(dormitoryDomainHandler)).DomainType = (ESystemDomainType)(ExprUtility.Add((2018297415), (-2018297411)));
			((SwitchableSystemDomainHandler)(dormitoryDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<DormitoryComponent>)(dormitoryDomainHandler)).Owner = (DormitoryComponent)(((Entity)(self)).DormitoryComp());
			switchableHandlers5[key5] = dormitoryDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers6 = self.SwitchableHandlers;
			int key6 = 991;
			EffectDebugDomainHandler effectDebugDomainHandler = new EffectDebugDomainHandler();
			((SwitchableSystemDomainHandler)(effectDebugDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(effectDebugDomainHandler)).DomainType = (ESystemDomainType)(991);
			((SwitchableSystemDomainHandler)(effectDebugDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			switchableHandlers6[key6] = effectDebugDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers7 = self.SwitchableHandlers;
			int key7 = 5;
			FairPVPDomainHandler fairPVPDomainHandler = new FairPVPDomainHandler();
			((SwitchableSystemDomainHandler)(fairPVPDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(fairPVPDomainHandler)).DomainType = (ESystemDomainType)(5);
			((SwitchableSystemDomainHandler)(fairPVPDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<PVPArenaComponent>)(fairPVPDomainHandler)).Owner = (PVPArenaComponent)(((Entity)(self)).PVPArenaComp());
			switchableHandlers7[key7] = fairPVPDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers8 = self.SwitchableHandlers;
			int key8 = ExprUtility.Xor((-2097817526), (-2097817525));
			LobbyDomainHandler lobbyDomainHandler = new LobbyDomainHandler();
			((SwitchableSystemDomainHandler)(lobbyDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(lobbyDomainHandler)).DomainType = (ESystemDomainType)(1);
			((SwitchableSystemDomainHandler)(lobbyDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner = (LobbyComponent)(((Entity)(self)).LobbyComp());
			switchableHandlers8[key8] = lobbyDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers9 = self.SwitchableHandlers;
			int key9 = 101;
			LoginDomainHandler loginDomainHandler = new LoginDomainHandler();
			((SwitchableSystemDomainHandler)(loginDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(loginDomainHandler)).DomainType = (ESystemDomainType)(ExprUtility.Multiply((-1393431985), (-46309109)));
			((SwitchableSystemDomainHandler)(loginDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			switchableHandlers9[key9] = loginDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers10 = self.SwitchableHandlers;
			int key10 = 13;
			MailDomainHandler mailDomainHandler = new MailDomainHandler();
			((SwitchableSystemDomainHandler)(mailDomainHandler)).DomainCategory = (ESystemDomainCategory)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((SwitchableSystemDomainHandler)(mailDomainHandler)).DomainType = (ESystemDomainType)(13);
			((SwitchableSystemDomainHandler)(mailDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<MailComponent>)(mailDomainHandler)).Owner = (MailComponent)(((Entity)(self)).MailComp());
			switchableHandlers10[key10] = mailDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers11 = self.SwitchableHandlers;
			int key11 = ExprUtility.Xor((2145438344), (2145438343));
			MyIdolDomainHandler myIdolDomainHandler = new MyIdolDomainHandler();
			((SwitchableSystemDomainHandler)(myIdolDomainHandler)).DomainCategory = (ESystemDomainCategory)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((SwitchableSystemDomainHandler)(myIdolDomainHandler)).DomainType = (ESystemDomainType)(0x7FE0CA88 ^ 2145438343);
			((SwitchableSystemDomainHandler)(myIdolDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<MyIdolComponent>)(myIdolDomainHandler)).Owner = (MyIdolComponent)(((Entity)(self)).MyIdolComp());
			switchableHandlers11[key11] = myIdolDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers12 = self.SwitchableHandlers;
			int key12 = 301;
			NewbieDomainHandler newbieDomainHandler = new NewbieDomainHandler();
			((SwitchableSystemDomainHandler)(newbieDomainHandler)).DomainCategory = (ESystemDomainCategory)(0);
			((SwitchableSystemDomainHandler)(newbieDomainHandler)).DomainType = (ESystemDomainType)(301);
			((SwitchableSystemDomainHandler)(newbieDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			switchableHandlers12[key12] = newbieDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers13 = self.SwitchableHandlers;
			int key13 = 6;
			ScenarioDomainHandler scenarioDomainHandler = new ScenarioDomainHandler();
			((SwitchableSystemDomainHandler)(scenarioDomainHandler)).DomainCategory = (ESystemDomainCategory)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((SwitchableSystemDomainHandler)(scenarioDomainHandler)).DomainType = (ESystemDomainType)(6);
			((SwitchableSystemDomainHandler)(scenarioDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			((SwitchableSystemDomainHandler<ScenarioComponent>)(scenarioDomainHandler)).Owner = (ScenarioComponent)(((Entity)(self)).ScenarioComp());
			switchableHandlers13[key13] = scenarioDomainHandler;
			Dictionary<int, ISwitchableSystemDomainHandler> switchableHandlers14 = self.SwitchableHandlers;
			int key14 = 990;
			StoryDebugDomainHandler storyDebugDomainHandler = new StoryDebugDomainHandler();
			((SwitchableSystemDomainHandler)(storyDebugDomainHandler)).DomainCategory = (ESystemDomainCategory)(ExprUtility.Multiply((-1691519837), (0)));
			((SwitchableSystemDomainHandler)(storyDebugDomainHandler)).DomainType = (ESystemDomainType)(990);
			((SwitchableSystemDomainHandler)(storyDebugDomainHandler)).DomainComp = (SystemDomainComponent)(self);
			switchableHandlers14[key14] = storyDebugDomainHandler;
		}

		private static void VerifySystemDomainComponentSystems()
		{
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(ActivityCenterComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(BackpackComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CharacterComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CoachComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CoachNetworkComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CultivationComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CultivationNetworkComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(DataAnalysisComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(DelayedNotificationComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(DormitoryComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(FacePopupComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(FunctionUnlockComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(GloryMemoryNetworkComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(GloryMemoryComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(LobbyComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(LocalStorageComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(MailComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(MailNetworkComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(MemoryCardComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(MyIdolComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(MyIdolNetworkComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(PVPArenaComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(RedPointComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(ScenarioComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(SettingsComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(SystemEntryComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(SystemStoryComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(TaskComponent)), (System.Type)(typeof(IResetSystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(CultivationStoryComponent)), (System.Type)(typeof(IDestroySystem)));
			SystemDomainRegistrationComponentSystem.VerifySystemDomainComponentSystem((System.Type)(typeof(LocalStorageComponent)), (System.Type)(typeof(IDestroySystem)));
		}

		private static void VerifySystemDomainComponentSystem(System.Type componentType, System.Type systemType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((EventSystem)(Singleton<EventSystem>.Instance)).GetSystems((System.Type)(componentType), (System.Type)(systemType)) == null)
					{
						break;
					}
					return;
				case 1:
					Log.LogError((string)("系统域组件 {0} 缺少 {1}，请在其 System 中声明对应的 [EntitySystem] 方法"), (string)(componentType.FullName), (string)(systemType.Name));
					return;
				}
				num = 1;
			}
		}
	}
}

namespace VGame.Function
{
	[FriendOf(typeof(PlayerComponent))]
	public static class PlayerComponentSystem
	{
		public static void Clear(this PlayerComponent self)
		{
			self.AccountLevel = 0;
			self.AccountOwner = (cfg.ip_character.IPCharacterEnum)(0);
			self.CurLevelExp = ExprUtility.Multiply((-1691519837), (0));
			self.CurLevelMaxExp = 0;
			self.LoginType = (EnumZoneLoginType)(0);
			((PlayerComponent)(self)).bFromLogin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((PlayerComponent)(self)).MyId = (ExprUtility.Multiply((-1691519837), (0)));
			((PlayerComponent)(self)).Name = (string)(string.Empty);
			((PlayerComponent)(self)).OpenID = (string)(string.Empty);
			((PlayerComponent)(self)).QQPayToken = (string)(string.Empty);
			((PlayerComponent)(self)).Gender = (EnumGenderType)(ExprUtility.Multiply((-1691519837), (0)));
			((PlayerComponent)(self)).GID = ((ulong)ExprUtility.Multiply((-1691519837), (0)));
			((PlayerComponent)(self)).PlayerPhysicalInfo = (VGame.Model.PlayerPhysicalInfo)(null);
			((PlayerComponent)(self)).RegistDatetime = (0);
			((PlayerComponent)(self)).HasDailyClearCfg = (((byte)(0))) != 0;
			((PlayerComponent)(self)).DailyClearHour = (ExprUtility.Multiply((-1691519837), (0)));
			((PlayerComponent)(self)).DailyClearMin = (0);
			self.VtuberChallengeBatchList.Clear();
		}

		public static void SyncPlayerInfoFromLogin(this PlayerComponent self, RoleLoginInfoMsg info, int loginType)
		{
			int num = ((info != null) ? 5 : 9);
			PlayerComponent playerComponent10 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo21 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo23 = default;
			Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo28 = default;
			PlayerComponent playerComponent5 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo10 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo12 = default;
			Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo13 = default;
			PlayerComponent playerComponent3 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo8 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo7 = default;
			Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo6 = default;
			PlayerComponent playerComponent12 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo25 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo26 = default;
			long num7 = default;
			PlayerComponent playerComponent8 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo17 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo18 = default;
			long num5 = default;
			PlayerComponent playerComponent2 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo2 = default;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo3 = default;
			int num2 = default;
			while (true)
			{
				PlayerComponent playerComponent9;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo20;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo22;
				long num6;
				PlayerComponent playerComponent4;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo9;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo11;
				int num3;
				PlayerComponent playerComponent6;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo14;
				VGame.Model.PlayerPhysicalInfo playerPhysicalInfo15;
				long num4;
				switch (num)
				{
				case 4:
					playerComponent9 = playerComponent10;
					playerPhysicalInfo20 = playerPhysicalInfo21;
					playerPhysicalInfo22 = playerPhysicalInfo23;
					num6 = ((Vcm.Protocol.PlayerPhysicalInfo)(playerPhysicalInfo28)).LastPhysicalTime;
					goto IL_023b;
				default:
					Log.LogError((string)("[Login][Network] 协议 {0}({1}) 返回的玩家数据为空"), (string)("ZoneCsLogin"), ((uint)(51384321)));
					return;
				case 6:
					playerComponent9 = playerComponent10;
					playerPhysicalInfo20 = playerPhysicalInfo21;
					playerPhysicalInfo22 = playerPhysicalInfo23;
					num6 = 0;
					goto IL_023b;
				case 8:
					playerComponent4 = playerComponent5;
					playerPhysicalInfo9 = playerPhysicalInfo10;
					playerPhysicalInfo11 = playerPhysicalInfo12;
					num3 = ((Vcm.Protocol.PlayerPhysicalInfo)(playerPhysicalInfo13)).MaxPhysical;
					goto IL_0274;
				case 7:
					playerComponent4 = playerComponent5;
					playerPhysicalInfo9 = playerPhysicalInfo10;
					playerPhysicalInfo11 = playerPhysicalInfo12;
					num3 = 0;
					goto IL_0274;
				case 2:
					playerComponent6 = playerComponent3;
					playerPhysicalInfo14 = playerPhysicalInfo8;
					playerPhysicalInfo15 = playerPhysicalInfo7;
					num4 = ((Vcm.Protocol.PlayerPhysicalInfo)(playerPhysicalInfo6)).Physical;
					goto IL_0202;
				case 0:
				{
					PlayerComponent playerComponent11 = playerComponent12;
					VGame.Model.PlayerPhysicalInfo playerPhysicalInfo24 = playerPhysicalInfo25;
					((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo26)).Physical = (num7);
					Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo27 = ((RoleLoginInfoMsg)(info)).PlayerPhysicalInfo;
					if (playerPhysicalInfo27 == null)
					{
						playerPhysicalInfo28 = playerPhysicalInfo27;
						playerPhysicalInfo23 = playerPhysicalInfo24;
						playerPhysicalInfo21 = playerPhysicalInfo24;
						playerComponent10 = playerComponent11;
						num = 6;
					}
					else
					{
						playerPhysicalInfo28 = playerPhysicalInfo27;
						playerPhysicalInfo23 = playerPhysicalInfo24;
						playerPhysicalInfo21 = playerPhysicalInfo24;
						playerComponent10 = playerComponent11;
						num = 4;
					}
					break;
				}
				case 3:
				{
					PlayerComponent playerComponent7 = playerComponent8;
					VGame.Model.PlayerPhysicalInfo playerPhysicalInfo16 = playerPhysicalInfo17;
					((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo18)).LastPhysicalTime = (num5);
					Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo19 = ((RoleLoginInfoMsg)(info)).PlayerPhysicalInfo;
					if (playerPhysicalInfo19 == null)
					{
						playerPhysicalInfo13 = playerPhysicalInfo19;
						playerPhysicalInfo12 = playerPhysicalInfo16;
						playerPhysicalInfo10 = playerPhysicalInfo16;
						playerComponent5 = playerComponent7;
						num = 7;
					}
					else
					{
						playerPhysicalInfo13 = playerPhysicalInfo19;
						playerPhysicalInfo12 = playerPhysicalInfo16;
						playerPhysicalInfo10 = playerPhysicalInfo16;
						playerComponent5 = playerComponent7;
						num = 8;
					}
					break;
				}
				case 10:
					playerComponent6 = playerComponent3;
					playerPhysicalInfo14 = playerPhysicalInfo8;
					playerPhysicalInfo15 = playerPhysicalInfo7;
					num4 = 0;
					goto IL_0202;
				case 5:
				{
					((PlayerComponent)(self)).RegistDatetime = ((int)((RoleLoginInfoMsg)(info)).RegistDate);
					((PlayerComponent)(self)).GID = (((RoleLoginInfoMsg)(info)).Gid);
					((PlayerComponent)(self)).Name = (string)(((RoleLoginInfoMsg)(info)).Name);
					((PlayerComponent)(self)).Gender = (EnumGenderType)(((RoleLoginInfoMsg)(info)).Gender);
					self.LoginType = (EnumZoneLoginType)loginType;
					((PlayerComponent)(self)).bFromLogin = (((byte)(1))) != 0;
					VGame.Model.PlayerPhysicalInfo playerPhysicalInfo4 = new VGame.Model.PlayerPhysicalInfo();
					Vcm.Protocol.PlayerPhysicalInfo playerPhysicalInfo5 = ((RoleLoginInfoMsg)(info)).PlayerPhysicalInfo;
					if (playerPhysicalInfo5 == null)
					{
						playerPhysicalInfo6 = playerPhysicalInfo5;
						playerPhysicalInfo7 = playerPhysicalInfo4;
						playerPhysicalInfo8 = playerPhysicalInfo4;
						playerComponent3 = self;
						num = 10;
					}
					else
					{
						playerPhysicalInfo6 = playerPhysicalInfo5;
						playerPhysicalInfo7 = playerPhysicalInfo4;
						playerPhysicalInfo8 = playerPhysicalInfo4;
						playerComponent3 = self;
						num = 2;
					}
					break;
				}
				case 1:
					{
						PlayerComponent playerComponent = playerComponent2;
						VGame.Model.PlayerPhysicalInfo playerPhysicalInfo = playerPhysicalInfo2;
						((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo3)).MaxPhysical = (num2);
						((PlayerComponent)(playerComponent)).PlayerPhysicalInfo = (VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo);
						((NewbieGuideComponent)(((Entity)(self)).NewbieGuideComp())).SyncGuideInfoFromLogin((RoleLoginInfoMsg)(info));
						return;
					}
					IL_0274:
					num2 = num3;
					playerPhysicalInfo3 = playerPhysicalInfo11;
					playerPhysicalInfo2 = playerPhysicalInfo9;
					playerComponent2 = playerComponent4;
					num = 1;
					break;
					IL_023b:
					num5 = num6;
					playerPhysicalInfo18 = playerPhysicalInfo22;
					playerPhysicalInfo17 = playerPhysicalInfo20;
					playerComponent8 = playerComponent9;
					num = 3;
					break;
					IL_0202:
					num7 = num4;
					playerPhysicalInfo26 = playerPhysicalInfo15;
					playerPhysicalInfo25 = playerPhysicalInfo14;
					playerComponent12 = playerComponent6;
					num = 0;
					break;
				}
			}
		}

		public static void SyncDailyClearCfg(this PlayerComponent self, DayAndWeekClearCfg info)
		{
			if (info != null)
			{
				switch (0)
				{
				}
				((PlayerComponent)(self)).HasDailyClearCfg = (((byte)(1))) != 0;
				((PlayerComponent)(self)).DailyClearHour = (((DayAndWeekClearCfg)(info)).DailyClearHour);
				((PlayerComponent)(self)).DailyClearMin = (((DayAndWeekClearCfg)(info)).DailyClearMin);
			}
		}

		public static void SyncVtuberChallengeBatchesFromLogin(this PlayerComponent self, RoleLoginActInfoMsg info)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					self.VtuberChallengeBatchList.Clear();
					if (info == null)
					{
						obj2 = null;
						goto IL_005c;
					}
					num = 0;
					break;
				case 0:
					obj2 = ((RoleLoginActInfoMsg)(info)).VtuberChallengeBatchList;
					goto IL_005c;
				case 3:
					if (obj == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					{
						self.VtuberChallengeBatchList.AddRange(((RoleLoginActInfoMsg)(info)).VtuberChallengeBatchList);
						return;
					}
					IL_005c:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public static void SyncMyIdolInfoFromLogin(this PlayerComponent self, RoleLoginMyidolInfoMsg info)
		{
			int num = 5;
			PlayerComponent playerComponent3 = default;
			int curLevelExp = default;
			PlayerMyidolInfo playerMyidolInfo4 = default;
			PlayerComponent playerComponent4 = default;
			PlayerComponent playerComponent9 = default;
			int accountLevel = default;
			PlayerMyidolInfo playerMyidolInfo5 = default;
			PlayerComponent playerComponent7 = default;
			PlayerComponent playerComponent2 = default;
			PlayerMyidolInfo playerMyidolInfo2 = default;
			PlayerComponent playerComponent = default;
			int curLevelMaxExp = default;
			while (true)
			{
				PlayerComponent playerComponent5;
				int num2;
				PlayerComponent playerComponent8;
				int num4;
				PlayerComponent playerComponent6;
				int num3;
				switch (num)
				{
				case 3:
				{
					playerComponent3.CurLevelExp = curLevelExp;
					PlayerMyidolInfo playerMyidolInfo3 = ((RoleLoginMyidolInfoMsg)(info)).MyidolInfo;
					if (playerMyidolInfo3 == null)
					{
						playerMyidolInfo4 = playerMyidolInfo3;
						playerComponent4 = self;
						num = 2;
					}
					else
					{
						playerMyidolInfo4 = playerMyidolInfo3;
						playerComponent4 = self;
						num = 6;
					}
					break;
				}
				case 6:
					playerComponent5 = playerComponent4;
					num2 = ((PlayerMyidolInfo)(playerMyidolInfo4)).CurLevelMaxExp;
					goto IL_0198;
				case 7:
				{
					playerComponent9.AccountLevel = accountLevel;
					self.AccountOwner = (cfg.ip_character.IPCharacterEnum)((RoleLoginMyidolInfoMsg)(info)).IpId;
					PlayerMyidolInfo playerMyidolInfo6 = ((RoleLoginMyidolInfoMsg)(info)).MyidolInfo;
					if (playerMyidolInfo6 == null)
					{
						playerMyidolInfo5 = playerMyidolInfo6;
						playerComponent7 = self;
						num = 9;
					}
					else
					{
						playerMyidolInfo5 = playerMyidolInfo6;
						playerComponent7 = self;
						num = 4;
					}
					break;
				}
				case 0:
					playerComponent8 = playerComponent2;
					num4 = ((PlayerMyidolInfo)(playerMyidolInfo2)).Level;
					goto IL_013f;
				case 4:
					playerComponent6 = playerComponent7;
					num3 = ((PlayerMyidolInfo)(playerMyidolInfo5)).CurLevelExp;
					goto IL_016b;
				case 1:
					playerComponent8 = playerComponent2;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_013f;
				case 2:
					playerComponent5 = playerComponent4;
					num2 = 0;
					goto IL_0198;
				case 9:
					playerComponent6 = playerComponent7;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016b;
				default:
				{
					PlayerMyidolInfo playerMyidolInfo = ((RoleLoginMyidolInfoMsg)(info)).MyidolInfo;
					if (playerMyidolInfo == null)
					{
						playerMyidolInfo2 = playerMyidolInfo;
						playerComponent2 = self;
						num = 1;
					}
					else
					{
						playerMyidolInfo2 = playerMyidolInfo;
						playerComponent2 = self;
						num = 0;
					}
					break;
				}
				case 8:
					{
						playerComponent.CurLevelMaxExp = curLevelMaxExp;
						return;
					}
					IL_016b:
					curLevelExp = num3;
					playerComponent3 = playerComponent6;
					num = 3;
					break;
					IL_013f:
					accountLevel = num4;
					playerComponent9 = playerComponent8;
					num = 7;
					break;
					IL_0198:
					curLevelMaxExp = num2;
					playerComponent = playerComponent5;
					num = 8;
					break;
				}
			}
		}

		public static void SyncMyIdolInfoFromMyIdolMainInfo(this PlayerComponent self, ZoneMyidolMainInfo info)
		{
			int num = 1;
			PlayerComponent playerComponent3 = default;
			ZoneMyidolPlayerInfo zoneMyidolPlayerInfo = default;
			PlayerComponent playerComponent = default;
			int accountLevel = default;
			while (true)
			{
				PlayerComponent playerComponent2;
				int num2;
				switch (num)
				{
				case 2:
					playerComponent2 = playerComponent3;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0072;
				case 0:
					playerComponent2 = playerComponent3;
					num2 = ((ZoneMyidolPlayerInfo)(zoneMyidolPlayerInfo)).Level;
					goto IL_0072;
				case 3:
					{
						playerComponent.AccountLevel = accountLevel;
						self.AccountOwner = (cfg.ip_character.IPCharacterEnum)((ZoneMyidolMainInfo)(info)).IpId;
						return;
					}
					IL_0072:
					accountLevel = num2;
					playerComponent = playerComponent2;
					num = 3;
					continue;
				}
				ZoneMyidolPlayerInfo zoneMyidolPlayerInfo2 = ((ZoneMyidolMainInfo)(info)).PlayerInfo;
				if (zoneMyidolPlayerInfo2 == null)
				{
					zoneMyidolPlayerInfo = zoneMyidolPlayerInfo2;
					playerComponent3 = self;
					num = 2;
				}
				else
				{
					zoneMyidolPlayerInfo = zoneMyidolPlayerInfo2;
					playerComponent3 = self;
					num = 0;
				}
			}
		}

		public static void SyncMyIdolInfoFromMyIdolSendLetter(this PlayerComponent self, ZoneMyidolSendLetterResp info)
		{
			self.AccountLevel = ((ZoneMyidolSendLetterResp)(info)).NewLevel;
			self.CurLevelExp = ((ZoneMyidolSendLetterResp)(info)).CurLevelExp;
			self.CurLevelMaxExp = ((ZoneMyidolSendLetterResp)(info)).CurLevelMaxExp;
		}

		public static ulong GetUserID(this PlayerComponent self)
		{
			return ((PlayerComponent)(self)).GID;
		}

		public static int GetAccountLevel(this PlayerComponent self)
		{
			return self.AccountLevel;
		}

		public static (int NowExp, int MaxExp) GetAccountExp(this PlayerComponent self)
		{
			int curLevelExp = self.CurLevelExp;
			int curLevelMaxExp = self.CurLevelMaxExp;
			return (NowExp: curLevelExp, MaxExp: curLevelMaxExp);
		}

		public static bool IsStreamerAccount(this PlayerComponent self)
		{
			return (uint)self.AccountOwner > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static cfg.ip_character.IPCharacterEnum GetStreamerOwnerIP(this PlayerComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.ip_character.IPCharacterEnum)(0);
				case 0:
					return self.AccountOwner;
				}
				num = ((!((PlayerComponent)(self)).IsStreamerAccount()) ? 1 : 0);
			}
		}

		public static EnumZoneLoginType GetLoginType(this PlayerComponent self)
		{
			return self.LoginType;
		}

		public static long GetCurrentEnergyCount(this PlayerComponent self)
		{
			int num = 1;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).Physical;
				}
				playerPhysicalInfo = ((PlayerComponent)(self)).PlayerPhysicalInfo;
				num = ((playerPhysicalInfo != null) ? 2 : 0);
			}
		}

		public static long GetMaxEnergyCount(this PlayerComponent self)
		{
			int num = 0;
			VGame.Model.PlayerPhysicalInfo playerPhysicalInfo = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((TbEnergyConst)(((Tables)(CfgManager.tables)).TbEnergyConst)).UpperLimit;
				case 1:
					return ((VGame.Model.PlayerPhysicalInfo)(playerPhysicalInfo)).MaxPhysical;
				}
				playerPhysicalInfo = ((PlayerComponent)(self)).PlayerPhysicalInfo;
				num = ((playerPhysicalInfo == null) ? 2 : 1);
			}
		}

		public static bool IsNewPlayer(this PlayerComponent self)
		{
			return ((NewbieGuideComponent)(((Entity)(self)).NewbieGuideComp())).IsNewPlayer();
		}
	}
}

namespace Vcm.Protocol
{
	public sealed class ZoneLoginRoleInfo : IMessage<ZoneLoginRoleInfo>, IMessage, IEquatable<ZoneLoginRoleInfo>, IDeepCloneable<ZoneLoginRoleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneLoginRoleInfo> _parser = new MessageParser<ZoneLoginRoleInfo>(() => new ZoneLoginRoleInfo());

		private UnknownFieldSet _unknownFields;

		public const int PlayerInfoFieldNumber = 1;

		private RoleLoginInfoMsg playerInfo_;

		public const int ItemInfoFieldNumber = 2;

		private RoleLoginItemInfoMsg itemInfo_;

		public const int CultivateInfoFieldNumber = 3;

		private RoleLoginCultivateInfoMsg cultivateInfo_;

		public const int VtuberInfoFieldNumber = 4;

		private RoleLoginVtuberInfoMsg vtuberInfo_;

		public const int SystemInfoFieldNumber = 5;

		private RoleLoginSystemInfoMsg systemInfo_;

		public const int ResumeInfoFieldNumber = 6;

		private RoleLoginResumeInfoMsg resumeInfo_;

		public const int MyidolInfoFieldNumber = 7;

		private RoleLoginMyidolInfoMsg myidolInfo_;

		public const int CoachTowerInfoFieldNumber = 8;

		private RoleLoginCoachTowerInfoMsg coachTowerInfo_;

		public const int TaskDataInfoFieldNumber = 9;

		private RoleLoginTaskDataInfoMsg taskDataInfo_;

		public const int GloryMemoryInfoFieldNumber = 10;

		private RoleLoginGloryMemoryInfoMsg gloryMemoryInfo_;

		public const int AssistCardInfoFieldNumber = 11;

		private RoleLoginAssistCardInfoMsg assistCardInfo_;

		public const int ActInfoFieldNumber = 12;

		private RoleLoginActInfoMsg actInfo_;

		public const int PkgCacheSettingFieldNumber = 29;

		private PkgCacheSetting pkgCacheSetting_;

		public const int DayAndWeekClearCfgFieldNumber = 30;

		private DayAndWeekClearCfg dayAndWeekClearCfg_;

		public const int VideoDefaultSecretKeyFieldNumber = 31;

		private string videoDefaultSecretKey_;

		public const int LadderOpenTimeCfgFieldNumber = 32;

		private LadderOpenTimeCfg ladderOpenTimeCfg_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneLoginRoleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[ExprUtility.Add((2018297415), (-2018297411))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneLoginRoleInfo.Descriptor;

		[DebuggerNonUserCode]
		public RoleLoginInfoMsg PlayerInfo
		{
			get
			{
				return playerInfo_;
			}
			set
			{
				playerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginItemInfoMsg ItemInfo
		{
			get
			{
				return itemInfo_;
			}
			set
			{
				itemInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginCultivateInfoMsg CultivateInfo
		{
			get
			{
				return cultivateInfo_;
			}
			set
			{
				cultivateInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginVtuberInfoMsg VtuberInfo
		{
			get
			{
				return vtuberInfo_;
			}
			set
			{
				vtuberInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginSystemInfoMsg SystemInfo
		{
			get
			{
				return systemInfo_;
			}
			set
			{
				systemInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginResumeInfoMsg ResumeInfo
		{
			get
			{
				return resumeInfo_;
			}
			set
			{
				resumeInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginMyidolInfoMsg MyidolInfo
		{
			get
			{
				return myidolInfo_;
			}
			set
			{
				myidolInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginCoachTowerInfoMsg CoachTowerInfo
		{
			get
			{
				return coachTowerInfo_;
			}
			set
			{
				coachTowerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginTaskDataInfoMsg TaskDataInfo
		{
			get
			{
				return taskDataInfo_;
			}
			set
			{
				taskDataInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginGloryMemoryInfoMsg GloryMemoryInfo
		{
			get
			{
				return gloryMemoryInfo_;
			}
			set
			{
				gloryMemoryInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginAssistCardInfoMsg AssistCardInfo
		{
			get
			{
				return assistCardInfo_;
			}
			set
			{
				assistCardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RoleLoginActInfoMsg ActInfo
		{
			get
			{
				return actInfo_;
			}
			set
			{
				actInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PkgCacheSetting PkgCacheSetting
		{
			get
			{
				return pkgCacheSetting_;
			}
			set
			{
				pkgCacheSetting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DayAndWeekClearCfg DayAndWeekClearCfg
		{
			get
			{
				return dayAndWeekClearCfg_;
			}
			set
			{
				dayAndWeekClearCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string VideoDefaultSecretKey
		{
			get
			{
				return videoDefaultSecretKey_;
			}
			set
			{
				videoDefaultSecretKey_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public LadderOpenTimeCfg LadderOpenTimeCfg
		{
			get
			{
				return ladderOpenTimeCfg_;
			}
			set
			{
				ladderOpenTimeCfg_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginRoleInfo()
		{
			videoDefaultSecretKey_ = "";
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneLoginRoleInfo(ZoneLoginRoleInfo other)
		{
			int num = 1;
			ZoneLoginRoleInfo zoneLoginRoleInfo18 = default;
			object obj10 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo27 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo39 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo42 = default;
			object obj27 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo15 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo11 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo13 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo29 = default;
			object obj17 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo30 = default;
			object obj18 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo9 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo36 = default;
			object obj22 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo17 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo32 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo23 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo33 = default;
			object obj20 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo20 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo5 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo25 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo35 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo37 = default;
			object obj23 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo44 = default;
			object obj29 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo43 = default;
			object obj28 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo41 = default;
			object obj26 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo7 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo34 = default;
			object obj21 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo28 = default;
			object obj16 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo3 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo24 = default;
			object obj14 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo21 = default;
			object obj12 = default;
			ZoneLoginRoleInfo zoneLoginRoleInfo = default;
			object obj = default;
			while (true)
			{
				ZoneLoginRoleInfo zoneLoginRoleInfo38;
				object obj24;
				ZoneLoginRoleInfo zoneLoginRoleInfo10;
				object obj6;
				ZoneLoginRoleInfo zoneLoginRoleInfo14;
				object obj8;
				ZoneLoginRoleInfo zoneLoginRoleInfo12;
				object obj7;
				ZoneLoginRoleInfo zoneLoginRoleInfo31;
				object obj19;
				ZoneLoginRoleInfo zoneLoginRoleInfo26;
				object obj15;
				ZoneLoginRoleInfo zoneLoginRoleInfo22;
				object obj13;
				ZoneLoginRoleInfo zoneLoginRoleInfo4;
				object obj3;
				ZoneLoginRoleInfo zoneLoginRoleInfo40;
				object obj25;
				ZoneLoginRoleInfo zoneLoginRoleInfo45;
				object obj30;
				ZoneLoginRoleInfo zoneLoginRoleInfo19;
				object obj11;
				ZoneLoginRoleInfo zoneLoginRoleInfo2;
				object obj2;
				ZoneLoginRoleInfo zoneLoginRoleInfo6;
				object obj4;
				ZoneLoginRoleInfo zoneLoginRoleInfo16;
				object obj9;
				ZoneLoginRoleInfo zoneLoginRoleInfo8;
				object obj5;
				switch (num)
				{
				case 22:
					zoneLoginRoleInfo18.taskDataInfo_ = (RoleLoginTaskDataInfoMsg)obj10;
					if (other.gloryMemoryInfo_ == null)
					{
						zoneLoginRoleInfo27 = this;
						num = 5;
					}
					else
					{
						zoneLoginRoleInfo27 = this;
						num = 26;
					}
					break;
				case 4:
					zoneLoginRoleInfo38 = zoneLoginRoleInfo39;
					obj24 = ((RoleLoginMyidolInfoMsg)(other.myidolInfo_)).Clone();
					goto IL_053c;
				case 31:
					zoneLoginRoleInfo42.itemInfo_ = (RoleLoginItemInfoMsg)obj27;
					if (other.cultivateInfo_ == null)
					{
						zoneLoginRoleInfo15 = this;
						num = 30;
					}
					else
					{
						zoneLoginRoleInfo15 = this;
						num = 39;
					}
					break;
				case 3:
					zoneLoginRoleInfo38 = zoneLoginRoleInfo39;
					obj24 = null;
					goto IL_053c;
				case 8:
					zoneLoginRoleInfo10 = zoneLoginRoleInfo11;
					obj6 = null;
					goto IL_04c1;
				case 30:
					zoneLoginRoleInfo14 = zoneLoginRoleInfo15;
					obj8 = null;
					goto IL_0498;
				case 19:
					zoneLoginRoleInfo12 = zoneLoginRoleInfo13;
					obj7 = ((RoleLoginSystemInfoMsg)(other.systemInfo_)).Clone();
					goto IL_04ea;
				case 42:
					zoneLoginRoleInfo29.resumeInfo_ = (RoleLoginResumeInfoMsg)obj17;
					if (other.myidolInfo_ == null)
					{
						zoneLoginRoleInfo39 = this;
						num = 3;
					}
					else
					{
						zoneLoginRoleInfo39 = this;
						num = 4;
					}
					break;
				case 11:
					zoneLoginRoleInfo30.coachTowerInfo_ = (RoleLoginCoachTowerInfoMsg)obj18;
					if (other.taskDataInfo_ == null)
					{
						zoneLoginRoleInfo9 = this;
						num = 2;
					}
					else
					{
						zoneLoginRoleInfo9 = this;
						num = 43;
					}
					break;
				case 40:
					zoneLoginRoleInfo36.systemInfo_ = (RoleLoginSystemInfoMsg)obj22;
					if (other.resumeInfo_ == null)
					{
						zoneLoginRoleInfo17 = this;
						num = 38;
					}
					else
					{
						zoneLoginRoleInfo17 = this;
						num = 18;
					}
					break;
				case 25:
					zoneLoginRoleInfo31 = zoneLoginRoleInfo32;
					obj19 = null;
					goto IL_0448;
				case 5:
					zoneLoginRoleInfo26 = zoneLoginRoleInfo27;
					obj15 = null;
					goto IL_05b7;
				case 13:
					zoneLoginRoleInfo22 = zoneLoginRoleInfo23;
					obj13 = ((RoleLoginAssistCardInfoMsg)(other.assistCardInfo_)).Clone();
					goto IL_05e0;
				case 34:
					zoneLoginRoleInfo31 = zoneLoginRoleInfo32;
					obj19 = ((RoleLoginInfoMsg)(other.playerInfo_)).Clone();
					goto IL_0448;
				case 16:
					zoneLoginRoleInfo33.playerInfo_ = (RoleLoginInfoMsg)obj20;
					if (other.itemInfo_ == null)
					{
						zoneLoginRoleInfo20 = this;
						num = 23;
					}
					else
					{
						zoneLoginRoleInfo20 = this;
						num = 37;
					}
					break;
				case 45:
					zoneLoginRoleInfo4 = zoneLoginRoleInfo5;
					obj3 = ((DayAndWeekClearCfg)(other.dayAndWeekClearCfg_)).Clone();
					goto IL_065b;
				case 12:
					zoneLoginRoleInfo40 = zoneLoginRoleInfo25;
					obj25 = ((RoleLoginActInfoMsg)(other.actInfo_)).Clone();
					goto IL_0609;
				case 24:
					zoneLoginRoleInfo45 = zoneLoginRoleInfo35;
					obj30 = ((PkgCacheSetting)(other.pkgCacheSetting_)).Clone();
					goto IL_0632;
				case 29:
					zoneLoginRoleInfo45 = zoneLoginRoleInfo35;
					obj30 = null;
					goto IL_0632;
				case 35:
					zoneLoginRoleInfo37.vtuberInfo_ = (RoleLoginVtuberInfoMsg)obj23;
					if (other.systemInfo_ == null)
					{
						zoneLoginRoleInfo13 = this;
						num = 21;
					}
					else
					{
						zoneLoginRoleInfo13 = this;
						num = 19;
					}
					break;
				case 17:
					zoneLoginRoleInfo44.pkgCacheSetting_ = (PkgCacheSetting)obj29;
					if (other.dayAndWeekClearCfg_ == null)
					{
						zoneLoginRoleInfo5 = this;
						num = 32;
					}
					else
					{
						zoneLoginRoleInfo5 = this;
						num = 45;
					}
					break;
				case 23:
					zoneLoginRoleInfo19 = zoneLoginRoleInfo20;
					obj11 = null;
					goto IL_046f;
				case 36:
					zoneLoginRoleInfo43.cultivateInfo_ = (RoleLoginCultivateInfoMsg)obj28;
					if (other.vtuberInfo_ == null)
					{
						zoneLoginRoleInfo11 = this;
						num = 8;
					}
					else
					{
						zoneLoginRoleInfo11 = this;
						num = 28;
					}
					break;
				case 10:
					zoneLoginRoleInfo41.dayAndWeekClearCfg_ = (DayAndWeekClearCfg)obj26;
					videoDefaultSecretKey_ = other.videoDefaultSecretKey_;
					if (other.ladderOpenTimeCfg_ == null)
					{
						zoneLoginRoleInfo7 = this;
						num = 9;
					}
					else
					{
						zoneLoginRoleInfo7 = this;
						num = 41;
					}
					break;
				case 33:
					zoneLoginRoleInfo40 = zoneLoginRoleInfo25;
					obj25 = null;
					goto IL_0609;
				case 26:
					zoneLoginRoleInfo26 = zoneLoginRoleInfo27;
					obj15 = ((RoleLoginGloryMemoryInfoMsg)(other.gloryMemoryInfo_)).Clone();
					goto IL_05b7;
				default:
					this..ctor();
					if (other.playerInfo_ == null)
					{
						zoneLoginRoleInfo32 = this;
						num = 25;
					}
					else
					{
						zoneLoginRoleInfo32 = this;
						num = 34;
					}
					break;
				case 6:
					zoneLoginRoleInfo34.actInfo_ = (RoleLoginActInfoMsg)obj21;
					if (other.pkgCacheSetting_ == null)
					{
						zoneLoginRoleInfo35 = this;
						num = 29;
					}
					else
					{
						zoneLoginRoleInfo35 = this;
						num = 24;
					}
					break;
				case 7:
					zoneLoginRoleInfo28.gloryMemoryInfo_ = (RoleLoginGloryMemoryInfoMsg)obj16;
					if (other.assistCardInfo_ == null)
					{
						zoneLoginRoleInfo23 = this;
						num = 27;
					}
					else
					{
						zoneLoginRoleInfo23 = this;
						num = 13;
					}
					break;
				case 27:
					zoneLoginRoleInfo22 = zoneLoginRoleInfo23;
					obj13 = null;
					goto IL_05e0;
				case 14:
					zoneLoginRoleInfo2 = zoneLoginRoleInfo3;
					obj2 = ((RoleLoginCoachTowerInfoMsg)(other.coachTowerInfo_)).Clone();
					goto IL_0565;
				case 9:
					zoneLoginRoleInfo6 = zoneLoginRoleInfo7;
					obj4 = null;
					goto IL_0684;
				case 18:
					zoneLoginRoleInfo16 = zoneLoginRoleInfo17;
					obj9 = ((RoleLoginResumeInfoMsg)(other.resumeInfo_)).Clone();
					goto IL_0513;
				case 0:
					zoneLoginRoleInfo24.assistCardInfo_ = (RoleLoginAssistCardInfoMsg)obj14;
					if (other.actInfo_ == null)
					{
						zoneLoginRoleInfo25 = this;
						num = 33;
					}
					else
					{
						zoneLoginRoleInfo25 = this;
						num = 12;
					}
					break;
				case 44:
					zoneLoginRoleInfo21.myidolInfo_ = (RoleLoginMyidolInfoMsg)obj12;
					if (other.coachTowerInfo_ == null)
					{
						zoneLoginRoleInfo3 = this;
						num = 20;
					}
					else
					{
						zoneLoginRoleInfo3 = this;
						num = 14;
					}
					break;
				case 37:
					zoneLoginRoleInfo19 = zoneLoginRoleInfo20;
					obj11 = ((RoleLoginItemInfoMsg)(other.itemInfo_)).Clone();
					goto IL_046f;
				case 2:
					zoneLoginRoleInfo8 = zoneLoginRoleInfo9;
					obj5 = null;
					goto IL_058e;
				case 38:
					zoneLoginRoleInfo16 = zoneLoginRoleInfo17;
					obj9 = null;
					goto IL_0513;
				case 39:
					zoneLoginRoleInfo14 = zoneLoginRoleInfo15;
					obj8 = ((RoleLoginCultivateInfoMsg)(other.cultivateInfo_)).Clone();
					goto IL_0498;
				case 21:
					zoneLoginRoleInfo12 = zoneLoginRoleInfo13;
					obj7 = null;
					goto IL_04ea;
				case 28:
					zoneLoginRoleInfo10 = zoneLoginRoleInfo11;
					obj6 = ((RoleLoginVtuberInfoMsg)(other.vtuberInfo_)).Clone();
					goto IL_04c1;
				case 43:
					zoneLoginRoleInfo8 = zoneLoginRoleInfo9;
					obj5 = ((RoleLoginTaskDataInfoMsg)(other.taskDataInfo_)).Clone();
					goto IL_058e;
				case 41:
					zoneLoginRoleInfo6 = zoneLoginRoleInfo7;
					obj4 = ((LadderOpenTimeCfg)(other.ladderOpenTimeCfg_)).Clone();
					goto IL_0684;
				case 32:
					zoneLoginRoleInfo4 = zoneLoginRoleInfo5;
					obj3 = null;
					goto IL_065b;
				case 20:
					zoneLoginRoleInfo2 = zoneLoginRoleInfo3;
					obj2 = null;
					goto IL_0565;
				case 15:
					{
						zoneLoginRoleInfo.ladderOpenTimeCfg_ = (LadderOpenTimeCfg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_058e:
					obj10 = obj5;
					zoneLoginRoleInfo18 = zoneLoginRoleInfo8;
					num = 22;
					break;
					IL_05e0:
					obj14 = obj13;
					zoneLoginRoleInfo24 = zoneLoginRoleInfo22;
					num = 0;
					break;
					IL_05b7:
					obj16 = obj15;
					zoneLoginRoleInfo28 = zoneLoginRoleInfo26;
					num = 7;
					break;
					IL_0513:
					obj17 = obj9;
					zoneLoginRoleInfo29 = zoneLoginRoleInfo16;
					num = 42;
					break;
					IL_0684:
					obj = obj4;
					zoneLoginRoleInfo = zoneLoginRoleInfo6;
					num = 15;
					break;
					IL_0565:
					obj18 = obj2;
					zoneLoginRoleInfo30 = zoneLoginRoleInfo2;
					num = 11;
					break;
					IL_0448:
					obj20 = obj19;
					zoneLoginRoleInfo33 = zoneLoginRoleInfo31;
					num = 16;
					break;
					IL_04c1:
					obj23 = obj6;
					zoneLoginRoleInfo37 = zoneLoginRoleInfo10;
					num = 35;
					break;
					IL_053c:
					obj12 = obj24;
					zoneLoginRoleInfo21 = zoneLoginRoleInfo38;
					num = 44;
					break;
					IL_046f:
					obj27 = obj11;
					zoneLoginRoleInfo42 = zoneLoginRoleInfo19;
					num = 31;
					break;
					IL_04ea:
					obj22 = obj7;
					zoneLoginRoleInfo36 = zoneLoginRoleInfo12;
					num = 40;
					break;
					IL_0632:
					obj29 = obj30;
					zoneLoginRoleInfo44 = zoneLoginRoleInfo45;
					num = 17;
					break;
					IL_0609:
					obj21 = obj25;
					zoneLoginRoleInfo34 = zoneLoginRoleInfo40;
					num = 6;
					break;
					IL_065b:
					obj26 = obj3;
					zoneLoginRoleInfo41 = zoneLoginRoleInfo4;
					num = 10;
					break;
					IL_0498:
					obj28 = obj8;
					zoneLoginRoleInfo43 = zoneLoginRoleInfo14;
					num = 36;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneLoginRoleInfo Clone()
		{
			return new ZoneLoginRoleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneLoginRoleInfo)(this)).Equals((ZoneLoginRoleInfo)(other as ZoneLoginRoleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneLoginRoleInfo other)
		{
			int num = ((other != null) ? 35 : 9);
			while (true)
			{
				switch (num)
				{
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 6:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).CultivateInfo, ((ZoneLoginRoleInfo)(other)).CultivateInfo) ? 3 : 23);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((!object.Equals(((ZoneLoginRoleInfo)(this)).TaskDataInfo, ((ZoneLoginRoleInfo)(other)).TaskDataInfo)) ? 27 : 0);
					break;
				case 15:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).ItemInfo, ((ZoneLoginRoleInfo)(other)).ItemInfo) ? 6 : 13);
					break;
				case 26:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneLoginRoleInfo)(this)).PlayerInfo, ((ZoneLoginRoleInfo)(other)).PlayerInfo)) ? 19 : 15);
					break;
				case 0:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).GloryMemoryInfo, ((ZoneLoginRoleInfo)(other)).GloryMemoryInfo) ? 32 : 34);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 3:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).VtuberInfo, ((ZoneLoginRoleInfo)(other)).VtuberInfo) ? 33 : 31);
					break;
				case 33:
					num = ((!object.Equals(((ZoneLoginRoleInfo)(this)).SystemInfo, ((ZoneLoginRoleInfo)(other)).SystemInfo)) ? 10 : 28);
					break;
				case 28:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).ResumeInfo, ((ZoneLoginRoleInfo)(other)).ResumeInfo) ? 22 : 5);
					break;
				case 4:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).CoachTowerInfo, ((ZoneLoginRoleInfo)(other)).CoachTowerInfo) ? 11 : 20);
					break;
				case 35:
					num = ((other == this) ? 1 : 7);
					break;
				case 8:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg, ((ZoneLoginRoleInfo)(other)).LadderOpenTimeCfg) ? 24 : 18);
					break;
				case 21:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).PkgCacheSetting, ((ZoneLoginRoleInfo)(other)).PkgCacheSetting) ? 25 : 17);
					break;
				case 14:
					num = ((!(((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey != ((ZoneLoginRoleInfo)(other)).VideoDefaultSecretKey)) ? 8 : 26);
					break;
				case 29:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).ActInfo, ((ZoneLoginRoleInfo)(other)).ActInfo) ? 21 : 12);
					break;
				case 18:
					return (byte)(0) != 0;
				case 32:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).AssistCardInfo, ((ZoneLoginRoleInfo)(other)).AssistCardInfo) ? 16 : 29);
					break;
				case 31:
					return (byte)(0) != 0;
				case 22:
					num = ((!object.Equals(((ZoneLoginRoleInfo)(this)).MyidolInfo, ((ZoneLoginRoleInfo)(other)).MyidolInfo)) ? 30 : 4);
					break;
				case 25:
					num = (object.Equals(((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg, ((ZoneLoginRoleInfo)(other)).DayAndWeekClearCfg) ? 14 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 24:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 ^= ((ZoneLoginRoleInfo)(this)).CoachTowerInfo.GetHashCode();
					goto IL_029e;
				case 18:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginRoleInfo)(this)).SystemInfo.GetHashCode()));
					goto IL_044d;
				case 7:
					if (taskDataInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_01f4;
				case 23:
					num2 ^= ((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg.GetHashCode();
					goto IL_0214;
				case 15:
					if (dayAndWeekClearCfg_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_018a;
				case 6:
					if (systemInfo_ != null)
					{
						num = 18;
						continue;
					}
					goto IL_044d;
				case 13:
					if (cultivateInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_027d;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 14:
					if (resumeInfo_ != null)
					{
						num = 20;
						continue;
					}
					goto IL_038c;
				case 19:
					num2 ^= ((ZoneLoginRoleInfo)(this)).ActInfo.GetHashCode();
					goto IL_0458;
				case 29:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginRoleInfo)(this)).MyidolInfo.GetHashCode()));
					goto IL_04b6;
				case 0:
					num2 ^= ((ZoneLoginRoleInfo)(this)).CultivateInfo.GetHashCode();
					goto IL_027d;
				case 26:
					if (myidolInfo_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_04b6;
				case 31:
					if (pkgCacheSetting_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0293;
				case 2:
					num2 ^= ((ZoneLoginRoleInfo)(this)).PlayerInfo.GetHashCode();
					goto IL_03e5;
				case 9:
					if (assistCardInfo_ != null)
					{
						num = 30;
						continue;
					}
					goto IL_04c1;
				case 4:
					num2 ^= ((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg.GetHashCode();
					goto IL_018a;
				case 27:
					if (((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey.Length != 0)
					{
						num = 28;
						continue;
					}
					goto IL_030a;
				case 24:
					if (actInfo_ != null)
					{
						num = 19;
						continue;
					}
					goto IL_0458;
				case 20:
					num2 ^= ((ZoneLoginRoleInfo)(this)).ResumeInfo.GetHashCode();
					goto IL_038c;
				case 33:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginRoleInfo)(this)).ItemInfo.GetHashCode()));
					goto IL_04ab;
				case 5:
					num2 ^= ((ZoneLoginRoleInfo)(this)).GloryMemoryInfo.GetHashCode();
					goto IL_0341;
				case 21:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 22:
					if (ladderOpenTimeCfg_ != null)
					{
						num = 23;
						continue;
					}
					goto IL_0214;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneLoginRoleInfo)(this)).PkgCacheSetting.GetHashCode()));
					goto IL_0293;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (playerInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_03e5;
				case 32:
					if (gloryMemoryInfo_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_0341;
				case 30:
					num2 ^= ((ZoneLoginRoleInfo)(this)).AssistCardInfo.GetHashCode();
					goto IL_04c1;
				case 3:
					if (itemInfo_ != null)
					{
						num = 33;
						continue;
					}
					goto IL_04ab;
				case 25:
					if (coachTowerInfo_ != null)
					{
						num = 16;
						continue;
					}
					goto IL_029e;
				case 11:
					num2 ^= ((ZoneLoginRoleInfo)(this)).VtuberInfo.GetHashCode();
					goto IL_0488;
				case 8:
					if (vtuberInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0488;
				case 10:
					num2 ^= ((ZoneLoginRoleInfo)(this)).TaskDataInfo.GetHashCode();
					goto IL_01f4;
				case 28:
					{
						num2 ^= ((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey.GetHashCode();
						goto IL_030a;
					}
					IL_0488:
					num = 6;
					continue;
					IL_027d:
					num = 8;
					continue;
					IL_044d:
					num = 14;
					continue;
					IL_0341:
					num = 9;
					continue;
					IL_04ab:
					num = 13;
					continue;
					IL_018a:
					num = 27;
					continue;
					IL_030a:
					num = 22;
					continue;
					IL_0214:
					num = 21;
					continue;
					IL_04c1:
					num = 24;
					continue;
					IL_03e5:
					num = 3;
					continue;
					IL_0293:
					num = 15;
					continue;
					IL_029e:
					num = 7;
					continue;
					IL_04b6:
					num = 25;
					continue;
					IL_0458:
					num = 31;
					continue;
					IL_01f4:
					num = 32;
					continue;
					IL_038c:
					num = 26;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_489_default;
			__obf_state_489_default:
				if (playerInfo_ != null)
				{
					goto __obf_state_489_27;
				}
				goto IL_0412;
			__obf_state_489_16:
				if (itemInfo_ != null)
				{
					goto __obf_state_489_28;
				}
				goto IL_00b1;
			__obf_state_489_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-846042475), (-2037088262)))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg));
				goto IL_01e8;
			__obf_state_489_24:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_489_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(242))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg));
				goto IL_02d9;
			__obf_state_489_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ItemInfo));
				goto IL_00b1;
			__obf_state_489_13:
				if (_unknownFields != null)
				{
					goto __obf_state_489_24;
				}
				return;
			__obf_state_489_6:
				if (taskDataInfo_ != null)
				{
					goto __obf_state_489_33;
				}
				goto IL_03b7;
			__obf_state_489_2:
				if (ladderOpenTimeCfg_ != null)
				{
					goto __obf_state_489_26;
				}
				goto IL_01e8;
			__obf_state_489_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ResumeInfo));
				goto IL_0350;
			__obf_state_489_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).PlayerInfo));
				goto IL_0412;
			__obf_state_489_23:
				if (actInfo_ != null)
				{
					goto __obf_state_489_15;
				}
				goto IL_056b;
			__obf_state_489_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ActInfo));
				goto IL_056b;
			__obf_state_489_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)234)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).PkgCacheSetting));
				goto IL_0624;
			__obf_state_489_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)82)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).GloryMemoryInfo));
				goto IL_01bc;
			__obf_state_489_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).CultivateInfo));
				goto IL_0210;
			__obf_state_489_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).CoachTowerInfo));
				goto IL_030f;
			__obf_state_489_31:
				if (systemInfo_ != null)
				{
					goto __obf_state_489_9;
				}
				goto IL_02ce;
			__obf_state_489_22:
				if (myidolInfo_ != null)
				{
					goto __obf_state_489_8;
				}
				goto IL_048c;
			__obf_state_489_7:
				if (pkgCacheSetting_ != null)
				{
					goto __obf_state_489_30;
				}
				goto IL_0624;
			__obf_state_489_20:
				if (((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey.Length != 0)
				{
					goto __obf_state_489_5;
				}
				goto IL_0096;
			__obf_state_489_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).TaskDataInfo));
				goto IL_03b7;
			__obf_state_489_4:
				if (assistCardInfo_ != null)
				{
					goto __obf_state_489_29;
				}
				goto IL_0596;
			__obf_state_489_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)250)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey));
				goto IL_0096;
			__obf_state_489_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).SystemInfo));
				goto IL_02ce;
			__obf_state_489_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).MyidolInfo));
				goto IL_048c;
			__obf_state_489_25:
				if (dayAndWeekClearCfg_ != null)
				{
					goto __obf_state_489_1;
				}
				goto IL_02d9;
			__obf_state_489_10:
				if (coachTowerInfo_ != null)
				{
					goto __obf_state_489_11;
				}
				goto IL_030f;
			__obf_state_489_19:
				if (resumeInfo_ != null)
				{
					goto __obf_state_489_0;
				}
				goto IL_0350;
			__obf_state_489_21:
				if (cultivateInfo_ != null)
				{
					goto __obf_state_489_14;
				}
				goto IL_0210;
			__obf_state_489_3:
				if (vtuberInfo_ != null)
				{
					goto __obf_state_489_12;
				}
				goto IL_01b1;
			__obf_state_489_17:
				if (gloryMemoryInfo_ != null)
				{
					goto __obf_state_489_32;
				}
				goto IL_01bc;
			__obf_state_489_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).AssistCardInfo));
				goto IL_0596;
			__obf_state_489_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneLoginRoleInfo)(this)).VtuberInfo));
					goto IL_01b1;
				}
			IL_00b1:
				goto __obf_state_489_21;
			IL_01b1:
				goto __obf_state_489_31;
			IL_03b7:
				goto __obf_state_489_17;
			IL_0596:
				goto __obf_state_489_23;
			IL_02d9:
				goto __obf_state_489_20;
			IL_0096:
				goto __obf_state_489_2;
			IL_048c:
				goto __obf_state_489_10;
			IL_01e8:
				goto __obf_state_489_13;
			IL_02ce:
				goto __obf_state_489_19;
			IL_030f:
				goto __obf_state_489_6;
			IL_0210:
				goto __obf_state_489_3;
			IL_01bc:
				goto __obf_state_489_4;
			IL_0624:
				goto __obf_state_489_25;
			IL_056b:
				goto __obf_state_489_7;
			IL_0350:
				goto __obf_state_489_22;
			IL_0412:
				goto __obf_state_489_16;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 26;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					if (vtuberInfo_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_03db;
				case 24:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).SystemInfo));
					goto IL_033f;
				case 23:
					if (resumeInfo_ != null)
					{
						num = 29;
						continue;
					}
					goto IL_0391;
				case 25:
					if (((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0439;
				case 16:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg))));
					goto IL_0181;
				default:
					num2 = 0;
					if (playerInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_05f8;
				case 18:
					if (taskDataInfo_ != null)
					{
						num = 27;
						continue;
					}
					goto IL_00b4;
				case 21:
					if (systemInfo_ != null)
					{
						num = 24;
						continue;
					}
					goto IL_033f;
				case 33:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).VtuberInfo));
					goto IL_03db;
				case 30:
					if (actInfo_ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00a9;
				case 17:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).GloryMemoryInfo));
					goto IL_0562;
				case 15:
					if (dayAndWeekClearCfg_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_04f3;
				case 5:
					if (pkgCacheSetting_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_056d;
				case 10:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).AssistCardInfo))));
					goto IL_0423;
				case 11:
					if (_unknownFields != null)
					{
						num = 33;
						continue;
					}
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg))))));
					goto IL_04f3;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).ItemInfo));
					goto IL_052d;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).CultivateInfo));
					goto IL_04a2;
				case 14:
					if (ladderOpenTimeCfg_ != null)
					{
						num = 16;
						continue;
					}
					goto IL_0181;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).CoachTowerInfo))));
					goto IL_0497;
				case 7:
					if (coachTowerInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_0497;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).PlayerInfo));
					goto IL_05f8;
				case 29:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).ResumeInfo));
					goto IL_0391;
				case 9:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).PkgCacheSetting));
					goto IL_056d;
				case 20:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey));
					goto IL_0439;
				case 32:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).MyidolInfo))));
					goto IL_0578;
				case 13:
					if (myidolInfo_ != null)
					{
						num = 32;
						continue;
					}
					goto IL_0578;
				case 3:
					if (itemInfo_ != null)
					{
						num = 0;
						continue;
					}
					goto IL_052d;
				case 22:
					if (cultivateInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_04a2;
				case 27:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).TaskDataInfo));
					goto IL_00b4;
				case 28:
					if (gloryMemoryInfo_ != null)
					{
						num = 17;
						continue;
					}
					goto IL_0562;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneLoginRoleInfo)(this)).ActInfo));
					goto IL_00a9;
				case 31:
					{
						if (assistCardInfo_ != null)
						{
							num = 10;
							continue;
						}
						goto IL_0423;
					}
					IL_00b4:
					num = 28;
					continue;
					IL_033f:
					num = 23;
					continue;
					IL_05f8:
					num = 3;
					continue;
					IL_0578:
					num = 7;
					continue;
					IL_0181:
					num = 11;
					continue;
					IL_0497:
					num = 18;
					continue;
					IL_04a2:
					num = 19;
					continue;
					IL_052d:
					num = 22;
					continue;
					IL_0423:
					num = 30;
					continue;
					IL_0439:
					num = 14;
					continue;
					IL_056d:
					num = 15;
					continue;
					IL_04f3:
					num = 25;
					continue;
					IL_0562:
					num = 31;
					continue;
					IL_03db:
					num = 21;
					continue;
					IL_00a9:
					num = 5;
					continue;
					IL_0391:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneLoginRoleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_490_default;
			__obf_state_490_42:
				if (other.cultivateInfo_ != null)
				{
					goto __obf_state_490_30;
				}
				goto IL_0487;
			__obf_state_490_11:
				if (other.systemInfo_ != null)
				{
					goto __obf_state_490_27;
				}
				goto IL_06d2;
			__obf_state_490_61:
				((RoleLoginInfoMsg)(((ZoneLoginRoleInfo)(this)).PlayerInfo)).MergeFrom((RoleLoginInfoMsg)(((ZoneLoginRoleInfo)(other)).PlayerInfo));
				goto IL_049d;
			__obf_state_490_0:
				((LadderOpenTimeCfg)(((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg)).MergeFrom((LadderOpenTimeCfg)(((ZoneLoginRoleInfo)(other)).LadderOpenTimeCfg));
				goto IL_08f7;
			__obf_state_490_62:
				if (itemInfo_ == null)
				{
					goto __obf_state_490_18;
				}
				goto IL_04c9;
			__obf_state_490_25:
				if (coachTowerInfo_ == null)
				{
					goto __obf_state_490_54;
				}
				goto IL_0492;
			__obf_state_490_33:
				if (playerInfo_ == null)
				{
					goto __obf_state_490_35;
				}
				goto IL_07c7;
			__obf_state_490_6:
				((DayAndWeekClearCfg)(((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg)).MergeFrom((DayAndWeekClearCfg)(((ZoneLoginRoleInfo)(other)).DayAndWeekClearCfg));
				goto IL_0771;
			__obf_state_490_46:
				((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey = (string)(((ZoneLoginRoleInfo)(other)).VideoDefaultSecretKey);
				goto IL_02c4;
			__obf_state_490_30:
				if (cultivateInfo_ == null)
				{
					goto __obf_state_490_31;
				}
				goto IL_0564;
			__obf_state_490_51:
				if (vtuberInfo_ == null)
				{
					goto __obf_state_490_53;
				}
				goto IL_0894;
			__obf_state_490_59:
				((RoleLoginResumeInfoMsg)(((ZoneLoginRoleInfo)(this)).ResumeInfo)).MergeFrom((RoleLoginResumeInfoMsg)(((ZoneLoginRoleInfo)(other)).ResumeInfo));
				goto IL_06a7;
			__obf_state_490_2:
				((ZoneLoginRoleInfo)(this)).ActInfo = (RoleLoginActInfoMsg)(new RoleLoginActInfoMsg());
				goto IL_038f;
			__obf_state_490_19:
				if (other.assistCardInfo_ != null)
				{
					goto __obf_state_490_13;
				}
				goto IL_0138;
			__obf_state_490_41:
				if (gloryMemoryInfo_ == null)
				{
					goto __obf_state_490_24;
				}
				goto IL_018e;
			__obf_state_490_48:
				if (other.dayAndWeekClearCfg_ != null)
				{
					goto __obf_state_490_45;
				}
				goto IL_0771;
			__obf_state_490_31:
				((ZoneLoginRoleInfo)(this)).CultivateInfo = (RoleLoginCultivateInfoMsg)(new RoleLoginCultivateInfoMsg());
				goto IL_0564;
			__obf_state_490_10:
				((ZoneLoginRoleInfo)(this)).SystemInfo = (RoleLoginSystemInfoMsg)(new RoleLoginSystemInfoMsg());
				goto IL_01be;
			__obf_state_490_4:
				if (ladderOpenTimeCfg_ == null)
				{
					goto __obf_state_490_60;
				}
				goto IL_07bc;
			__obf_state_490_12:
				((RoleLoginActInfoMsg)(((ZoneLoginRoleInfo)(this)).ActInfo)).MergeFrom((RoleLoginActInfoMsg)(((ZoneLoginRoleInfo)(other)).ActInfo));
				goto IL_03af;
			__obf_state_490_53:
				((ZoneLoginRoleInfo)(this)).VtuberInfo = (RoleLoginVtuberInfoMsg)(new RoleLoginVtuberInfoMsg());
				goto IL_0894;
			__obf_state_490_35:
				((ZoneLoginRoleInfo)(this)).PlayerInfo = (RoleLoginInfoMsg)(new RoleLoginInfoMsg());
				goto IL_07c7;
			__obf_state_490_18:
				((ZoneLoginRoleInfo)(this)).ItemInfo = (RoleLoginItemInfoMsg)(new RoleLoginItemInfoMsg());
				goto IL_04c9;
			__obf_state_490_1:
				if (other.resumeInfo_ != null)
				{
					goto __obf_state_490_47;
				}
				goto IL_06a7;
			__obf_state_490_27:
				if (systemInfo_ == null)
				{
					goto __obf_state_490_10;
				}
				goto IL_01be;
			__obf_state_490_49:
				((RoleLoginVtuberInfoMsg)(((ZoneLoginRoleInfo)(this)).VtuberInfo)).MergeFrom((RoleLoginVtuberInfoMsg)(((ZoneLoginRoleInfo)(other)).VtuberInfo));
				goto IL_07d2;
			__obf_state_490_8:
				((RoleLoginMyidolInfoMsg)(((ZoneLoginRoleInfo)(this)).MyidolInfo)).MergeFrom((RoleLoginMyidolInfoMsg)(((ZoneLoginRoleInfo)(other)).MyidolInfo));
				goto IL_0626;
			__obf_state_490_13:
				if (assistCardInfo_ == null)
				{
					goto __obf_state_490_23;
				}
				goto IL_012d;
			__obf_state_490_24:
				((ZoneLoginRoleInfo)(this)).GloryMemoryInfo = (RoleLoginGloryMemoryInfoMsg)(new RoleLoginGloryMemoryInfoMsg());
				goto IL_018e;
			__obf_state_490_21:
				((RoleLoginTaskDataInfoMsg)(((ZoneLoginRoleInfo)(this)).TaskDataInfo)).MergeFrom((RoleLoginTaskDataInfoMsg)(((ZoneLoginRoleInfo)(other)).TaskDataInfo));
				goto IL_05ee;
			__obf_state_490_default:
				if (other.playerInfo_ != null)
				{
					goto __obf_state_490_33;
				}
				goto IL_049d;
			__obf_state_490_54:
				((ZoneLoginRoleInfo)(this)).CoachTowerInfo = (RoleLoginCoachTowerInfoMsg)(new RoleLoginCoachTowerInfoMsg());
				goto IL_0492;
			__obf_state_490_45:
				if (dayAndWeekClearCfg_ == null)
				{
					goto __obf_state_490_15;
				}
				goto IL_0411;
			__obf_state_490_60:
				((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg = (LadderOpenTimeCfg)(new LadderOpenTimeCfg());
				goto IL_07bc;
			__obf_state_490_44:
				if (other.actInfo_ != null)
				{
					goto __obf_state_490_57;
				}
				goto IL_03af;
			__obf_state_490_56:
				if (other.gloryMemoryInfo_ != null)
				{
					goto __obf_state_490_41;
				}
				goto IL_0837;
			__obf_state_490_37:
				if (other.myidolInfo_ != null)
				{
					goto __obf_state_490_34;
				}
				goto IL_0626;
			__obf_state_490_26:
				((RoleLoginCoachTowerInfoMsg)(((ZoneLoginRoleInfo)(this)).CoachTowerInfo)).MergeFrom((RoleLoginCoachTowerInfoMsg)(((ZoneLoginRoleInfo)(other)).CoachTowerInfo));
				goto IL_0647;
			__obf_state_490_9:
				((RoleLoginGloryMemoryInfoMsg)(((ZoneLoginRoleInfo)(this)).GloryMemoryInfo)).MergeFrom((RoleLoginGloryMemoryInfoMsg)(((ZoneLoginRoleInfo)(other)).GloryMemoryInfo));
				goto IL_0837;
			__obf_state_490_47:
				if (resumeInfo_ == null)
				{
					goto __obf_state_490_28;
				}
				goto IL_056f;
			__obf_state_490_52:
				((ZoneLoginRoleInfo)(this)).MyidolInfo = (RoleLoginMyidolInfoMsg)(new RoleLoginMyidolInfoMsg());
				goto IL_0183;
			__obf_state_490_55:
				((ZoneLoginRoleInfo)(this)).TaskDataInfo = (RoleLoginTaskDataInfoMsg)(new RoleLoginTaskDataInfoMsg());
				goto IL_0327;
			__obf_state_490_23:
				((ZoneLoginRoleInfo)(this)).AssistCardInfo = (RoleLoginAssistCardInfoMsg)(new RoleLoginAssistCardInfoMsg());
				goto IL_012d;
			__obf_state_490_38:
				if (((ZoneLoginRoleInfo)(other)).VideoDefaultSecretKey.Length != 0)
				{
					goto __obf_state_490_46;
				}
				goto IL_02c4;
			__obf_state_490_57:
				if (actInfo_ == null)
				{
					goto __obf_state_490_2;
				}
				goto IL_038f;
			__obf_state_490_43:
				((PkgCacheSetting)(((ZoneLoginRoleInfo)(this)).PkgCacheSetting)).MergeFrom((PkgCacheSetting)(((ZoneLoginRoleInfo)(other)).PkgCacheSetting));
				goto IL_03f1;
			__obf_state_490_15:
				((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg = (DayAndWeekClearCfg)(new DayAndWeekClearCfg());
				goto IL_0411;
			__obf_state_490_32:
				if (pkgCacheSetting_ == null)
				{
					goto __obf_state_490_7;
				}
				goto IL_0504;
			__obf_state_490_3:
				if (taskDataInfo_ == null)
				{
					goto __obf_state_490_55;
				}
				goto IL_0327;
			__obf_state_490_17:
				((RoleLoginAssistCardInfoMsg)(((ZoneLoginRoleInfo)(this)).AssistCardInfo)).MergeFrom((RoleLoginAssistCardInfoMsg)(((ZoneLoginRoleInfo)(other)).AssistCardInfo));
				goto IL_0138;
			__obf_state_490_39:
				if (other.coachTowerInfo_ != null)
				{
					goto __obf_state_490_25;
				}
				goto IL_0647;
			__obf_state_490_20:
				if (other.pkgCacheSetting_ != null)
				{
					goto __obf_state_490_32;
				}
				goto IL_03f1;
			__obf_state_490_40:
				if (other.vtuberInfo_ != null)
				{
					goto __obf_state_490_51;
				}
				goto IL_07d2;
			__obf_state_490_36:
				((RoleLoginItemInfoMsg)(((ZoneLoginRoleInfo)(this)).ItemInfo)).MergeFrom((RoleLoginItemInfoMsg)(((ZoneLoginRoleInfo)(other)).ItemInfo));
				goto IL_0874;
			__obf_state_490_16:
				if (other.itemInfo_ != null)
				{
					goto __obf_state_490_62;
				}
				goto IL_0874;
			__obf_state_490_34:
				if (myidolInfo_ == null)
				{
					goto __obf_state_490_52;
				}
				goto IL_0183;
			__obf_state_490_7:
				((ZoneLoginRoleInfo)(this)).PkgCacheSetting = (PkgCacheSetting)(new PkgCacheSetting());
				goto IL_0504;
			__obf_state_490_28:
				((ZoneLoginRoleInfo)(this)).ResumeInfo = (RoleLoginResumeInfoMsg)(new RoleLoginResumeInfoMsg());
				goto IL_056f;
			__obf_state_490_58:
				if (other.taskDataInfo_ != null)
				{
					goto __obf_state_490_3;
				}
				goto IL_05ee;
			__obf_state_490_29:
				((RoleLoginSystemInfoMsg)(((ZoneLoginRoleInfo)(this)).SystemInfo)).MergeFrom((RoleLoginSystemInfoMsg)(((ZoneLoginRoleInfo)(other)).SystemInfo));
				goto IL_06d2;
			__obf_state_490_5:
				if (other.ladderOpenTimeCfg_ != null)
				{
					goto __obf_state_490_4;
				}
				goto IL_08f7;
			__obf_state_490_50:
				((RoleLoginCultivateInfoMsg)(((ZoneLoginRoleInfo)(this)).CultivateInfo)).MergeFrom((RoleLoginCultivateInfoMsg)(((ZoneLoginRoleInfo)(other)).CultivateInfo));
				goto IL_0487;
			__obf_state_490_14:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_06a7:
				goto __obf_state_490_37;
			IL_049d:
				goto __obf_state_490_16;
			IL_0874:
				goto __obf_state_490_42;
			IL_0894:
				goto __obf_state_490_49;
			IL_0564:
				goto __obf_state_490_50;
			IL_0504:
				goto __obf_state_490_43;
			IL_03f1:
				goto __obf_state_490_48;
			IL_02c4:
				goto __obf_state_490_5;
			IL_0327:
				goto __obf_state_490_21;
			IL_0183:
				goto __obf_state_490_8;
			IL_0771:
				goto __obf_state_490_38;
			IL_056f:
				goto __obf_state_490_59;
			IL_0647:
				goto __obf_state_490_58;
			IL_0487:
				goto __obf_state_490_40;
			IL_0837:
				goto __obf_state_490_19;
			IL_07c7:
				goto __obf_state_490_61;
			IL_0411:
				goto __obf_state_490_6;
			IL_06d2:
				goto __obf_state_490_1;
			IL_05ee:
				goto __obf_state_490_56;
			IL_0492:
				goto __obf_state_490_26;
			IL_012d:
				goto __obf_state_490_17;
			IL_0626:
				goto __obf_state_490_39;
			IL_07d2:
				goto __obf_state_490_11;
			IL_03af:
				goto __obf_state_490_20;
			IL_04c9:
				goto __obf_state_490_36;
			IL_07bc:
				goto __obf_state_490_0;
			IL_01be:
				goto __obf_state_490_29;
			IL_08f7:
				goto __obf_state_490_14;
			IL_018e:
				goto __obf_state_490_9;
			IL_0138:
				goto __obf_state_490_44;
			IL_038f:
				goto __obf_state_490_12;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 2:
						((ZoneLoginRoleInfo)(this)).CultivateInfo = (RoleLoginCultivateInfoMsg)(new RoleLoginCultivateInfoMsg());
						goto IL_08b3;
					case 7:
						num = ((num2 == (uint)(42)) ? 1 : 21);
						continue;
					case 54:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ItemInfo));
						break;
					case 25:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 32:
						((ZoneLoginRoleInfo)(this)).ItemInfo = (RoleLoginItemInfoMsg)(new RoleLoginItemInfoMsg());
						goto IL_087c;
					case 64:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg));
						break;
					case 29:
						((ZoneLoginRoleInfo)(this)).AssistCardInfo = (RoleLoginAssistCardInfoMsg)(new RoleLoginAssistCardInfoMsg());
						goto IL_0249;
					case 15:
						num = ((num2 > (uint)34) ? 27 : 34);
						continue;
					case 53:
						num = ((num2 != (uint)(58)) ? 36 : 51);
						continue;
					case 31:
						num = ((num2 <= (uint)98) ? 70 : 8);
						continue;
					case 63:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ResumeInfo));
						break;
					default:
						num = ((num2 <= (uint)66) ? 15 : 31);
						continue;
					case 44:
						((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg = (DayAndWeekClearCfg)(new DayAndWeekClearCfg());
						goto IL_020d;
					case 26:
						((ZoneLoginRoleInfo)(this)).CoachTowerInfo = (RoleLoginCoachTowerInfoMsg)(new RoleLoginCoachTowerInfoMsg());
						goto IL_0612;
					case 14:
						((ZoneLoginRoleInfo)(this)).MyidolInfo = (RoleLoginMyidolInfoMsg)(new RoleLoginMyidolInfoMsg());
						goto IL_05d1;
					case 6:
						num = ((num2 != (uint)250) ? 49 : 52);
						continue;
					case 19:
						((ZoneLoginRoleInfo)(this)).ResumeInfo = (RoleLoginResumeInfoMsg)(new RoleLoginResumeInfoMsg());
						goto IL_023e;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).PkgCacheSetting));
						break;
					case 46:
						if (num2 != (uint)82)
						{
							goto IL_013d;
						}
						num = 4;
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 68;
							continue;
						}
						return;
					case 38:
						if (num2 != (uint)(242))
						{
							goto IL_013d;
						}
						num = 39;
						continue;
					case 49:
						if (num2 != (uint)(258))
						{
							goto IL_013d;
						}
						num = 18;
						continue;
					case 45:
						((ZoneLoginRoleInfo)(this)).LadderOpenTimeCfg = (LadderOpenTimeCfg)(new LadderOpenTimeCfg());
						goto IL_0254;
					case 28:
						((ZoneLoginRoleInfo)(this)).GloryMemoryInfo = (RoleLoginGloryMemoryInfoMsg)(new RoleLoginGloryMemoryInfoMsg());
						goto IL_083b;
					case 58:
						num = ((num2 != (uint)ExprUtility.Xor((568831901), (568831959))) ? 46 : 60);
						continue;
					case 35:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).GloryMemoryInfo));
						break;
					case 8:
						num = ((num2 > (uint)ExprUtility.Xor((-420831899), (-420831849))) ? 6 : 9);
						continue;
					case 17:
						if (num2 != (uint)18)
						{
							goto IL_013d;
						}
						num = 57;
						continue;
					case 50:
						((ZoneLoginRoleInfo)(this)).PlayerInfo = (RoleLoginInfoMsg)(new RoleLoginInfoMsg());
						goto IL_06d8;
					case 62:
						if (num2 != (uint)34)
						{
							goto IL_013d;
						}
						num = 24;
						continue;
					case 33:
						if (num2 == (uint)98)
						{
							num = 43;
							continue;
						}
						goto IL_013d;
					case 60:
						if (taskDataInfo_ == null)
						{
							num = 37;
							continue;
						}
						goto IL_0805;
					case 40:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).AssistCardInfo));
						break;
					case 57:
						if (itemInfo_ == null)
						{
							num = 32;
							continue;
						}
						goto IL_087c;
					case 56:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).DayAndWeekClearCfg));
						break;
					case 24:
						if (vtuberInfo_ == null)
						{
							num = 41;
							continue;
						}
						goto IL_0413;
					case 37:
						((ZoneLoginRoleInfo)(this)).TaskDataInfo = (RoleLoginTaskDataInfoMsg)(new RoleLoginTaskDataInfoMsg());
						goto IL_0805;
					case 22:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).PlayerInfo));
						break;
					case 10:
						if (resumeInfo_ == null)
						{
							num = 19;
							continue;
						}
						goto IL_023e;
					case 66:
						if (playerInfo_ == null)
						{
							num = 50;
							continue;
						}
						goto IL_06d8;
					case 13:
						((ZoneLoginRoleInfo)(this)).PkgCacheSetting = (PkgCacheSetting)(new PkgCacheSetting());
						goto IL_07c9;
					case 4:
						if (gloryMemoryInfo_ == null)
						{
							num = 28;
							continue;
						}
						goto IL_083b;
					case 65:
						if (assistCardInfo_ == null)
						{
							num = 29;
							continue;
						}
						goto IL_0249;
					case 51:
						if (myidolInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_05d1;
					case 3:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).MyidolInfo));
						break;
					case 39:
						if (dayAndWeekClearCfg_ == null)
						{
							num = 44;
							continue;
						}
						goto IL_020d;
					case 48:
						num = ((num2 != (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 62 : 23);
						continue;
					case 18:
						if (ladderOpenTimeCfg_ == null)
						{
							num = 45;
							continue;
						}
						goto IL_0254;
					case 67:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).CoachTowerInfo));
						break;
					case 11:
						((ZoneLoginRoleInfo)(this)).SystemInfo = (RoleLoginSystemInfoMsg)(new RoleLoginSystemInfoMsg());
						goto IL_0233;
					case 30:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).ActInfo));
						break;
					case 47:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).TaskDataInfo));
						break;
					case 1:
						if (systemInfo_ == null)
						{
							num = 11;
							continue;
						}
						goto IL_0233;
					case 12:
						if (coachTowerInfo_ == null)
						{
							num = 26;
							continue;
						}
						goto IL_0612;
					case 21:
						if (num2 == (uint)(50))
						{
							num = 10;
							continue;
						}
						goto IL_013d;
					case 9:
						num = ((num2 != (uint)234) ? 38 : 61);
						continue;
					case 59:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).VtuberInfo));
						break;
					case 34:
						num = ((num2 > (uint)18) ? 48 : 55);
						continue;
					case 61:
						if (pkgCacheSetting_ == null)
						{
							num = 13;
							continue;
						}
						goto IL_07c9;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).CultivateInfo));
						break;
					case 69:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneLoginRoleInfo)(this)).SystemInfo));
						break;
					case 41:
						((ZoneLoginRoleInfo)(this)).VtuberInfo = (RoleLoginVtuberInfoMsg)(new RoleLoginVtuberInfoMsg());
						goto IL_0413;
					case 0:
						((ZoneLoginRoleInfo)(this)).ActInfo = (RoleLoginActInfoMsg)(new RoleLoginActInfoMsg());
						goto IL_05b0;
					case 36:
						if (num2 != (uint)66)
						{
							goto IL_013d;
						}
						num = 12;
						continue;
					case 52:
						((ZoneLoginRoleInfo)(this)).VideoDefaultSecretKey = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 20:
						num = ((num2 == (uint)90) ? 65 : 33);
						continue;
					case 55:
						num = ((num2 != (uint)(10)) ? 17 : 66);
						continue;
					case 27:
						num = ((num2 <= (uint)(50)) ? 7 : 53);
						continue;
					case 43:
						if (actInfo_ == null)
						{
							num = 0;
							continue;
						}
						goto IL_05b0;
					case 70:
						num = ((num2 > (uint)82) ? 20 : 58);
						continue;
					case 23:
						{
							if (cultivateInfo_ == null)
							{
								num = 2;
								continue;
							}
							goto IL_08b3;
						}
						IL_083b:
						num = 35;
						continue;
						IL_0254:
						num = 64;
						continue;
						IL_05b0:
						num = 30;
						continue;
						IL_013d:
						num = 25;
						continue;
						IL_08b3:
						num = 16;
						continue;
						IL_0233:
						num = 69;
						continue;
						IL_023e:
						num = 63;
						continue;
						IL_0249:
						num = 40;
						continue;
						IL_05d1:
						num = 3;
						continue;
						IL_07c9:
						num = 42;
						continue;
						IL_0612:
						num = 67;
						continue;
						IL_020d:
						num = 56;
						continue;
						IL_0413:
						num = 59;
						continue;
						IL_0805:
						num = 47;
						continue;
						IL_06d8:
						num = 22;
						continue;
						IL_087c:
						num = 54;
						continue;
					}
					break;
				}
			}
		}
	}
}

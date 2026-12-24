namespace VGame.YIUI.GloryMemory
{
	[FriendOf(typeof(YIUI_GloryMemoryComponent))]
	public static class YIUI_GloryMemoryComponentSystem
	{
		public static void Initialize(YIUI_GloryMemoryComponent component)
		{
			component.CurrentSlotId = -1;
			component.CurrentTeamId = -1;
			component.OpenMode = (EOpenGloryMode)(0);
			component.OpenCallback = null;
			((YIUI_GloryMemoryComponent)(component)).ClearSlotLayoutCache();
		}

		public static void CacheSlotLayout(this YIUI_GloryMemoryComponent self, int teamId, int[] layout)
		{
						goto __obf_state_618_default;
			__obf_state_618_default:
				if (self.CachedSlotLayout != null)
				{
					goto __obf_state_618_1;
				}
				goto IL_005f;
			__obf_state_618_3:
				self.CachedSlotLayout = new int[layout.Length];
				goto IL_0048;
			__obf_state_618_1:
				if (self.CachedSlotLayout.Length == layout.Length)
				{
					goto IL_0048;
				}
				goto IL_005f;
			__obf_state_618_0:
				{
					layout.CopyTo(self.CachedSlotLayout, 0);
					self.CachedSlotLayoutTeamId = teamId;
					return;
				}
			IL_0048:
				goto __obf_state_618_0;
			IL_005f:
				goto __obf_state_618_3;


		}

		public static bool RestoreCachedSlotLayout(this YIUI_GloryMemoryComponent self, int teamId, int[] target)
		{
						goto __obf_state_619_default;
			__obf_state_619_4:
				if (self.CachedSlotLayoutTeamId == teamId)
				{
					goto __obf_state_619_3;
				}
				goto IL_0035;
			__obf_state_619_default:
				if (self.CachedSlotLayout != null)
				{
					goto __obf_state_619_4;
				}
				goto IL_0035;
			__obf_state_619_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_619_3:
				if (self.CachedSlotLayout.Length == target.Length)
				{
					goto __obf_state_619_1;
				}
				goto IL_0035;
			__obf_state_619_1:
				{
					self.CachedSlotLayout.CopyTo(target, 0);
					return (byte)(1) != 0;
				}
			IL_0035:
				goto __obf_state_619_0;


		}

		public static void ClearSlotLayoutCache(this YIUI_GloryMemoryComponent self)
		{
			self.CachedSlotLayoutTeamId = -1;
			self.CachedSlotLayout = null;
		}

		public static void SwitchTeam(this YIUI_GloryMemoryComponent self, int teamId)
		{
			int num = 4;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.OpenMode != (EOpenGloryMode)(1)) ? 3 : 5);
					break;
				case 5:
					Log.LogWarning((string)("[GloryMemory][UI] Settle 模式禁止切换队伍: currentTeamId={0}, targetTeamId={1}"), (self.CurrentTeamId), (teamId));
					return;
				case 1:
				{
					((YIUI_GloryMemoryComponent)(self)).ClearSlotLayoutCache();
					self.CurrentTeamId = teamId;
					Log.LogInfo((string)("SwitchTeam teamId = {0} TeamName = {1}"), (teamId), (string)(((GloryMemoryComponent)(((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp())).GetTeamBriefDataById((teamId)).TeamName));
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 3:
					if (self.CurrentTeamId != teamId)
					{
						num = 1;
						break;
					}
					return;
				case 0:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_GloryMemoryTeamChanged
					{
						TeamId = teamId
					}));
					return;
				}
			}
		}
	}
}

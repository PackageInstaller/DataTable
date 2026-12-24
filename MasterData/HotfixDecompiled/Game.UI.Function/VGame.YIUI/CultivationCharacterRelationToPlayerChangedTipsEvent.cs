namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationCharacterRelationToPlayerChangedTipsEvent : AEvent<Evt_CultivationCharacterRelationToPlayerChanged>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public cfg.ip_character.CIPCharacter characterCfg;
		}

		protected unsafe override void Run(Scene scene, Evt_CultivationCharacterRelationToPlayerChanged evt)
		{
			switch (0)
			{
			default:
			{
				List<CultivationCharacterRelationToPlayerChangeInfo>.Enumerator enumerator = ((Evt_CultivationCharacterRelationToPlayerChanged*)((nint)(&evt)))->ChangeInfos.GetEnumerator();
				try
				{
					<>c__DisplayClass0_0 CS$<>8__locals5 = default;
					CultivationCharacterRelationToPlayerChangeInfo current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								TipsAction();
								break;
							case 1:
								if (!CultivationTipsHelper.TryStashStageTips((Scene)(scene), (System.Action)(new System.Action(TipsAction)), (((Evt_CultivationCharacterRelationToPlayerChanged*)((nint)(&evt)))->CmdID)))
								{
									num = 5;
									continue;
								}
								break;
							case 3:
								if (!string.IsNullOrEmpty(((cfg.ip_character.CIPCharacter)(CS$<>8__locals5.characterCfg)).Name))
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							case 0:
								CS$<>8__locals5.characterCfg = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterRelationToPlayerChangeInfo*)((nint)(&current)))->CharacterIP));
								if (CS$<>8__locals5.characterCfg != null)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								CS$<>8__locals5 = new <>c__DisplayClass0_0();
								if (!((CultivationCharacterRelationToPlayerChangedTipsEvent)(this)).ShouldIgnoreTips((Scene)(scene), (((Evt_CultivationCharacterRelationToPlayerChanged*)((nint)(&evt)))->CmdID), (cfg.ip_character.IPCharacterEnum)((int)((CultivationCharacterRelationToPlayerChangeInfo*)((nint)(&current)))->CharacterIP)))
								{
									num = 0;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe bool ShouldIgnoreTips(Scene scene, int cmdID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			HashSet<IStoryTipsData> hashSet = default;
			FavoChangeTips favoChangeTips = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cmdID == 51388513)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					hashSet = ((CultivationCacheComponent)(((CultivationComponent)(((Entity)(scene)).CultivationComp())).CacheComp())).GetNotifiedStoryTips();
					if (hashSet != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
				{
					HashSet<IStoryTipsData>.Enumerator enumerator = hashSet.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0114:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (favoChangeTips.CharacterIP2 == -2)
									{
										num = 1;
										continue;
									}
									break;
								default:
									favoChangeTips = ((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->Current as FavoChangeTips;
									if (favoChangeTips != null)
									{
										num = 4;
										continue;
									}
									break;
								case 4:
									if (favoChangeTips.CharacterIP1 == characterIP)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									Log.LogInfo((string)("[Cultivation] 剧情已弹过角色 {0} 对领队的好感度提示，不再重复弹出"), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
									return (byte)(1) != 0;
								case 2:
									if (((HashSet<IStoryTipsData>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0082;
								}
								goto IL_0114;
								continue;
								end_IL_0082:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
			}
			return 0 switch
			{
				_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			};
		}
	}
}

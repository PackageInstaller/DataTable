namespace VGame.Function
{
	[CultivationCharacterCheckerBinding(ECultivationCharacterPropertyType.Form)]
	public class CultivationCharacterFormChecker : CultivationCharacterPropertyChecker<CultivationCharacterFormChangeInfo, Evt_CultivationCharacterFormChanged>, ICultivationEffectInspectorBinder
	{
		public ICultivationEffectInspector EffectInspector { get; set; }

		public unsafe override void CheckAndApply(CultivationCharacterData prevCharacter, ZoneCultivateNotifyCharacterInfoDetailInfo nextCharacter)
		{
			int num = 1;
			cfg.Cultivation.EFormInTeam eFormInTeam = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((CultivationCharacterFormChecker)(this)).ShouldValidateScheduleBonusStatus((cfg.Cultivation.EFormInTeam)((int)prevCharacter.FormInTeam), (cfg.Cultivation.EFormInTeam)((int)eFormInTeam)))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
				{
					eFormInTeam = (cfg.Cultivation.EFormInTeam)((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).FormInTeam;
					List<CultivationCharacterFormChangeInfo> changeInfos = ChangeInfos;
					CultivationCharacterFormChangeInfo item = default;
					((CultivationCharacterFormChangeInfo*)((nint)(&item)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP);
					((CultivationCharacterFormChangeInfo*)((nint)(&item)))->StoryCharacterID = (prevCharacter.StoryCharacterID);
					((CultivationCharacterFormChangeInfo*)((nint)(&item)))->Position = (prevCharacter.Position);
					item.PrevForm = prevCharacter.FormInTeam;
					item.NextForm = eFormInTeam;
					changeInfos.Add(item);
					if (((CultivationCharacterFormChecker)(this)).EffectInspector != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				default:
					if (!((ZoneCultivateNotifyCharacterInfoDetailInfo)(nextCharacter)).HasFormInTeam)
					{
						return;
					}
					num = 2;
					continue;
				case 0:
				{
					List<CultivationCharacterStatusData>.Enumerator enumerator = prevCharacter.Statuses.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0166:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_010b;
								}
								CultivationCharacterStatusData current = enumerator.Current;
								((ICultivationEffectInspector)(((CultivationCharacterFormChecker)(this)).EffectInspector)).Validate((CultivationEffectSourceType)(ExprUtility.Xor((-2097817526), (-2097817525))), (cfg.ip_character.IPCharacterEnum)((int)prevCharacter.IP), (IEnumerable<CultivationEffectData>)(current.EffectList));
								goto IL_0166;
								continue;
								end_IL_010b:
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
			switch (0)
			{
			}
			prevCharacter.FormInTeam = eFormInTeam;
		}

		private bool ShouldValidateScheduleBonusStatus(cfg.Cultivation.EFormInTeam prevForm, cfg.Cultivation.EFormInTeam nextForm)
		{
			int num;
			if (prevForm == cfg.Cultivation.EFormInTeam.Normal)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					return nextForm == (cfg.Cultivation.EFormInTeam)(0);
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = ((prevForm != (cfg.Cultivation.EFormInTeam)2) ? 1 : 4);
					continue;
				case 2:
					return (byte)(1) != 0;
				}
				if (nextForm == (cfg.Cultivation.EFormInTeam)2)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0057;
		}

		public override void Dispose()
		{
			((CultivationCharacterPropertyChecker<CultivationCharacterFormChangeInfo, Evt_CultivationCharacterFormChanged>)(this)).Dispose();
			((CultivationCharacterFormChecker)(this)).EffectInspector = (ICultivationEffectInspector)(null);
		}
	}
}

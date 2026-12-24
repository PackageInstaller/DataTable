namespace VGame.YIUI
{
	[Event(SceneType.Client)]
	public class CultivationRPCompleteEvent : AEvent<Evt_CultivationRPStroyEnd>
	{
		protected override void Run(Scene scene, Evt_CultivationRPStroyEnd evt)
		{
			switch (0)
			{
			default:
			{
				List<int>.Enumerator enumerator = evt.IPIDs.GetEnumerator();
				try
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					int current = default;
					cfg.ip_character.CIPCharacter cIPCharacter = default;
					while (true)
					{
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)current;
								if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(ZString.Format((string)(Lang.GetText((300650), (((byte)(0))) != 0)), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name), (string)(Lang.GetText((((cfg.ip_character.CIPCharacter)(cIPCharacter)).RPTextID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))), (ELeftTopTips)2, (ELeftTopTipsIcon)(10), null, (ELeftTopTipsStatus)(1), 3000, 0, 0, 0, 1000, (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)(0) != 0)));
								break;
							default:
								current = enumerator.Current;
								if (Enum.IsDefined(typeof(cfg.ip_character.IPCharacterEnum), current))
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
								if (cIPCharacter != null)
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
	}
}

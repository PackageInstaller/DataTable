namespace VGame.Model.Biz.Character
{
	public static class BattleCharacterDataExtends
	{
		public static bool IsStyleUnlockInBattleCharacter(this BattleCharacterData self, int styleID)
		{
			int num = 2;
			BattleCharacterStyleData current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((self.Styles != null) ? 1 : 0);
					break;
				case 1:
				{
					List<BattleCharacterStyleData>.Enumerator enumerator = self.Styles.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b6:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 3:
									return (byte)(1) != 0;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0065;
									}
									num = 2;
									continue;
								case 0:
									if (current.StyleID == styleID)
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00b6;
								continue;
								end_IL_0065:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}
	}
}

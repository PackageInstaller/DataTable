namespace VGame.Model
{
	public class AssistCardEffectData
	{
		public int EffectID;

		public List<CultivationEffectData> Effects;

		public void UpdateEffectList(IReadOnlyList<CultivationEffectBase> originEffects, IReadOnlyList<CultivationEffectData> additionalEffects)
		{
			int num = 1;
			CultivationEffectBase current = default;
			while (true)
			{
				switch (num)
				{
				default:
					Effects = new List<CultivationEffectData>();
					if (originEffects != null)
					{
						goto IL_002b;
					}
					break;
				case 0:
				{
					using (IEnumerator<CultivationEffectBase> enumerator = originEffects.GetEnumerator())
					{
						while (true)
						{
							IL_0062:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((CultivationEffectBase)(current)).AddStatusEffetInfo == null)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_004d;
									}
									num = 2;
									continue;
								case 1:
									Effects.Add(new CultivationEffectData
									{
										ID = -1,
										Effect = current,
										Probability = 10000
									});
									break;
								}
								goto IL_0062;
								continue;
								end_IL_004d:
								break;
							}
							break;
						}
					}
					break;
				}
				}
				break;
				IL_002b:
				num = 0;
			}
			if (additionalEffects == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationEffectData> enumerator2 = additionalEffects.GetEnumerator();
				while (true)
				{
					num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator2.MoveNext())
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					}
					CultivationEffectData current2 = enumerator2.Current;
					Effects.Add(current2);
				}
			}
			}
		}
	}
}

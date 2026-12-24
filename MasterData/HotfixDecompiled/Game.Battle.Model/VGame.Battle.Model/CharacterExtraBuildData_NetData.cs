namespace VGame.Battle.Model
{
	public class CharacterExtraBuildData_NetData
	{
		[fsSerializeAs("ipid")]
		public int ipid;

		[fsSerializeAs("data")]
		public List<CharacterAttrData> data;

		[fsSerializeAs("OnStageState")]
		public EOnStageState OnStageState;

		[fsSerializeAs("ExtraPSkill")]
		public List<PSkillInfo> ExtraPSkill;

		[fsSerializeAs("ExtraNumeric")]
		public List<NumericData> ExtraNumeric;

		[fsSerializeAs("StarLevel")]
		public int StarLevel;

		[fsSerializeAs("UnlockSkillList")]
		public List<CharacterStyleInfo> StyleList;

		public CharacterExtraBuildData_NetData(CharacterExtraBuildData _data)
		{
			switch (0)
			{
			default:
			{
				data = new List<CharacterAttrData>();
				ExtraPSkill = new List<PSkillInfo>();
				ExtraNumeric = new List<NumericData>();
				StyleList = new List<CharacterStyleInfo>();
				base..ctor();
				ipid = _data.ipid;
				OnStageState = _data.OnStageState;
				StarLevel = _data.StarLevel;
				Dictionary<int, CharacterStyleInfo>.Enumerator enumerator = _data.StyleList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00dc:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0088;
								}
								num = 1;
								continue;
							}
							CharacterStyleInfo value = enumerator.Current.Value;
							CharacterStyleInfo characterStyleInfo = new CharacterStyleInfo();
							characterStyleInfo.vtypeID = value.vtypeID;
							characterStyleInfo.styleID.AddRange(value.styleID);
							StyleList.Add(characterStyleInfo);
							goto IL_00dc;
							continue;
							end_IL_0088:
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
				switch (0)
				{
				default:
				{
					Dictionary<int, int>.Enumerator enumerator2 = _data.Attributes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_017e:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_0159;
									}
									num = 1;
									continue;
								}
								KeyValuePair<int, int> current = enumerator2.Current;
								data.Add(new CharacterAttrData
								{
									attr = current.Key,
									value = current.Value
								});
								goto IL_017e;
								continue;
								end_IL_0159:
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
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					default:
					{
						List<Vector2_Int>.Enumerator enumerator3 = _data.ExtraPSkill.GetEnumerator();
						int num;
						try
						{
							while (true)
							{
								IL_027a:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator3.MoveNext())
										{
											goto end_IL_021e;
										}
										num = 1;
										continue;
									}
									Vector2_Int current2 = enumerator3.Current;
									ExtraPSkill.Add(new PSkillInfo
									{
										id = current2.x,
										lv = current2.y
									});
									goto IL_027a;
									continue;
									end_IL_021e:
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
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								ExtraNumeric.AddRange(_data.ExtraNumeric);
								return;
							}
							if (_data.ExtraNumeric != null)
							{
								num = 1;
								continue;
							}
							return;
						}
					}
					}
				}
				}
			}
			}
		}
	}
}

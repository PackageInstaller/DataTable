namespace VGame.Function.Battle
{
	public static class FightConfigPatch
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public FightPatchConfigInfoMsg msg;

			internal bool <Prepare>b__0()
			{
				return FightConfigPatch.Apply((FightPatchConfigInfoMsg)(msg));
			}
		}

		public static void Prepare(FightPatchConfigInfoMsg msg)
		{
			int num = 1;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass0_0();
					obj.msg = msg;
					if (((RepeatedField<FightPatchConfigInfoItem>)(((FightPatchConfigInfoMsg)(obj.msg)).Items)).Count == 0)
					{
						return;
					}
					break;
				case 0:
					CfgManager.ReloadBeforeBattle((((IMessage)(obj.msg)).ToByteArray()), (Func<bool>)(new Func<bool>(obj.<Prepare>b__0)));
					return;
				}
				num = 0;
			}
		}

		private unsafe static bool Apply(FightPatchConfigInfoMsg msg)
		{
			switch (0)
			{
			default:
			{
				Tables tables = CfgManager.tables;
				HashSet<Tables.TableResolver> hashSet = default;
				PooledObject<HashSet<Tables.TableResolver>> pooledObject = HashSetPool<Tables.TableResolver>.Get(out *(HashSet<Tables.TableResolver>*)((UIntPtr)(&hashSet)));
				try
				{
					switch (0)
					{
					default:
					{
						using (IEnumerator<FightPatchConfigInfoItem> enumerator = ((FightPatchConfigInfoMsg)(msg)).Items.GetEnumerator())
						{
							ByteBuf byteBuf = default;
							while (true)
							{
								IL_02e7:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									case 3:
										((TbToken)(((Tables)(tables)).TbToken)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TbToken.Resolve)));
										break;
									case 7:
										((TbDamageDefine)(((Tables)(tables)).TbDamageDefine)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TbDamageDefine.Resolve)));
										break;
									case 2:
										((TBFeature)(((Tables)(tables)).TBFeature)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TBFeature.Resolve)));
										break;
									case 5:
										((cfg.Board.TbChess)(((Tables)(tables)).TbChess)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TbChess.Resolve)));
										break;
									case 1:
										((cfg.numeric.TbCharacterNumeric)(((Tables)(tables)).TbCharacterNumeric)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TbCharacterNumeric.Resolve)));
										break;
									case 6:
										((TBNumericSkill)(((Tables)(tables)).TBNumericSkill)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TBNumericSkill.Resolve)));
										break;
									default:
									{
										FightPatchConfigInfoItem current = enumerator.Current;
										byteBuf = new ByteBuf(((ByteString)(((FightPatchConfigInfoItem)(current)).Patch)).ToByteArray());
										PatchConfigTypeEnum patchConfigTypeEnum = ((FightPatchConfigInfoItem)(current)).Type;
										switch (ExprUtility.Subtract(((int)patchConfigTypeEnum), (2)))
										{
										case 6:
											num = 2;
											continue;
										case 0:
											num = 1;
											continue;
										case 4:
											num = 7;
											continue;
										case 2:
											num = 6;
											continue;
										case 7:
											num = 3;
											continue;
										case 5:
											num = 5;
											continue;
										case 3:
											num = 4;
											continue;
										}
										break;
									}
									case 0:
										if (enumerator.MoveNext())
										{
											num = 8;
											continue;
										}
										goto end_IL_006f;
									case 4:
										((TBPassiveSkill)(((Tables)(tables)).TBPassiveSkill)).ReloadData((ByteBuf)(byteBuf));
										((HashSet<Tables.TableResolver>)(hashSet)).Add((Tables.TableResolver)(new Tables.TableResolver(((Tables)(tables)).TBPassiveSkill.Resolve)));
										break;
									}
									goto IL_02e7;
									continue;
									end_IL_006f:
									break;
								}
								break;
							}
						}
						switch (0)
						{
						default:
							((Tables)(tables)).ResolveTables((HashSet<Tables.TableResolver>)(hashSet));
							return ((HashSet<Tables.TableResolver>)(hashSet)).Count > 0;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}

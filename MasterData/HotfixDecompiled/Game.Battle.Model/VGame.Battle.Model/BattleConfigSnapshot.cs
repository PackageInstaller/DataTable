namespace VGame.Battle.Model
{
	public sealed class BattleConfigSnapshot
	{
		private object tables;

		public object Tables => tables;

		public bool Frozen
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				int num2 = default;
				BattleConfigSnapshot battleConfigSnapshot = default;
				while (true)
				{
					BattleConfigSnapshot battleConfigSnapshot2;
					int num3;
					switch (num)
					{
					default:
						battleConfigSnapshot2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleConfigSnapshot = battleConfigSnapshot2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 2:
						battleConfigSnapshot2 = battleConfigSnapshot;
						num3 = TraceRt.WI((num2), (257265324));
						goto IL_0050;
					case 0:
						{
							battleConfigSnapshot.<Frozen>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						battleConfigSnapshot = battleConfigSnapshot2;
						num = 0;
						break;
					}
				}
			}
		}

		public void Capture(object tables)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 6;
			goto IL_0008;
			IL_0008:
			BattleConfigSnapshot battleConfigSnapshot2 = default;
			object obj2 = default;
			object obj = default;
			BattleConfigSnapshot battleConfigSnapshot = default;
			while (true)
			{
				BattleConfigSnapshot battleConfigSnapshot3;
				object obj3;
				switch (num)
				{
				case 1:
					throw new InvalidOperationException("Battle config snapshot is already frozen.");
				case 4:
					throw new System.ArgumentNullException("tables");
				case 0:
					battleConfigSnapshot3 = battleConfigSnapshot2;
					obj3 = obj2;
					if (TraceRt.On)
					{
						obj = obj3;
						battleConfigSnapshot = battleConfigSnapshot3;
						num = 5;
						continue;
					}
					goto IL_00f4;
				case 6:
					num = (((BattleConfigSnapshot)(this)).Frozen ? 1 : 3);
					continue;
				case 5:
					battleConfigSnapshot3 = battleConfigSnapshot;
					obj3 = obj;
					TraceRt.WO((obj3), (232227301));
					goto IL_00f4;
				case 3:
					if (tables == null)
					{
						obj2 = tables;
						battleConfigSnapshot2 = this;
						num = 4;
					}
					else
					{
						obj2 = tables;
						battleConfigSnapshot2 = this;
						num = 0;
					}
					continue;
				case 2:
					{
						battleConfigSnapshot.tables = obj;
						return;
					}
					IL_00f4:
					obj = obj3;
					battleConfigSnapshot = battleConfigSnapshot3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1829126691), (2037158051))));
			goto IL_0041;
		}

		public void Retarget(object tables)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0062;
			IL_0062:
			num = 5;
			goto IL_0008;
			IL_0008:
			BattleConfigSnapshot battleConfigSnapshot = default;
			object obj = default;
			object obj3 = default;
			BattleConfigSnapshot battleConfigSnapshot3 = default;
			while (true)
			{
				BattleConfigSnapshot battleConfigSnapshot2;
				object obj2;
				switch (num)
				{
				case 2:
					battleConfigSnapshot2 = battleConfigSnapshot;
					obj2 = obj;
					TraceRt.WO((obj2), (322755591));
					goto IL_00bc;
				case 5:
					if (tables == null)
					{
						obj3 = tables;
						battleConfigSnapshot3 = this;
						num = 1;
					}
					else
					{
						obj3 = tables;
						battleConfigSnapshot3 = this;
						num = 0;
					}
					continue;
				case 1:
					throw new System.ArgumentNullException("tables");
				case 0:
					battleConfigSnapshot2 = battleConfigSnapshot3;
					obj2 = obj3;
					if (TraceRt.On)
					{
						obj = obj2;
						battleConfigSnapshot = battleConfigSnapshot2;
						num = 2;
						continue;
					}
					goto IL_00bc;
				case 3:
					{
						battleConfigSnapshot.tables = obj;
						return;
					}
					IL_00bc:
					obj = obj2;
					battleConfigSnapshot = battleConfigSnapshot2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((374341208));
			goto IL_0062;
		}

		public void Freeze()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 3;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((BattleConfigSnapshot)(this)).Tables == null) ? 0 : 1);
					continue;
				case 0:
					throw new InvalidOperationException("Battle config tables were not captured.");
				case 1:
					((BattleConfigSnapshot)(this)).Frozen = (((byte)(1))) != 0;
					return;
				}
				break;
			}
			TraceRt.E0((374463223));
			goto IL_0038;
		}
	}
}

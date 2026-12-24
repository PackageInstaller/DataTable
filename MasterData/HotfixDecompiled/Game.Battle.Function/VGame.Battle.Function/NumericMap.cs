namespace VGame.Battle.Function
{
	public struct NumericMap
	{
		public NumericComponent self;

		public NumericComponent other;

		public NumericComponent selfTeam;

		public NumericComponent otherTeam;

		public NumericComponent selfTeamCurMain;

		public NumericComponent otherTeamCurMain;

		public NumericMap(Unit owner)
		{
			object obj;
			if (owner == null)
			{
				obj = null;
				goto IL_039c;
			}
			int num = 6;
			goto IL_000c;
			IL_000c:
			ref NumericMap reference15 = default;
			object obj13 = default;
			TeamEntity teamEntity2 = default;
			ref NumericMap reference11 = default;
			object obj19 = default;
			ref NumericMap reference6 = default;
			ref NumericMap reference2 = default;
			TeamEntity teamEntity = default;
			Unit unit2 = default;
			ref NumericMap reference16 = default;
			ref NumericMap reference8 = default;
			object obj8 = default;
			ref NumericMap reference4 = default;
			Unit unit = default;
			ref NumericMap reference17 = default;
			object obj14 = default;
			ref NumericMap reference18 = default;
			object obj15 = default;
			TeamComponent teamComponent = default;
			Entity entity2 = default;
			object obj20 = default;
			ref NumericMap reference14 = default;
			ref NumericMap reference12 = default;
			Unit unit4 = default;
			object obj18 = default;
			ref NumericMap reference20 = default;
			ref NumericMap reference7 = default;
			object obj7 = default;
			Entity entity3 = default;
			ref NumericMap reference9 = default;
			object obj9 = default;
			object obj6 = default;
			while (true)
			{
				ref NumericMap reference3;
				object obj3;
				object obj17;
				object obj10;
				ref NumericMap reference;
				object obj2;
				ref NumericMap reference10;
				object obj11;
				ref NumericMap reference19;
				object obj16;
				object obj5;
				ref NumericMap reference13;
				object obj12;
				ref NumericMap reference5;
				object obj4;
				switch (num)
				{
				case 2:
					reference15.selfTeam = (NumericComponent)obj13;
					if (teamEntity2 == null)
					{
						reference11 = ref this;
						num = 22;
					}
					else
					{
						reference11 = ref this;
						num = 8;
					}
					continue;
				case 15:
					teamEntity2 = (TeamEntity)obj19;
					if (teamEntity2 == null)
					{
						reference6 = ref this;
						num = 17;
					}
					else
					{
						reference6 = ref this;
						num = 34;
					}
					continue;
				case 23:
				{
					ref NumericMap reference22 = ref reference2;
					Unit unit5 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					if (unit5 == null)
					{
						unit2 = unit5;
						reference16 = ref reference22;
						num = 12;
					}
					else
					{
						unit2 = unit5;
						reference16 = ref reference22;
						num = 25;
					}
					continue;
				}
				case 33:
					obj = null;
					break;
				case 18:
					reference8.otherTeam = (NumericComponent)obj8;
					if (teamEntity == null)
					{
						reference2 = ref this;
						num = 7;
					}
					else
					{
						reference2 = ref this;
						num = 23;
					}
					continue;
				case 9:
					reference3 = ref reference4;
					obj3 = ((Entity)(unit)).GetComponent<NumericComponent>();
					goto IL_04a2;
				case 4:
					reference17.otherTeamCurMain = (NumericComponent)obj14;
					return;
				case 30:
					reference18.self = (NumericComponent)obj15;
					if (owner != null)
					{
						if (teamComponent != null)
						{
							num = 26;
							continue;
						}
						obj17 = null;
					}
					else
					{
						obj17 = null;
					}
					goto IL_03d6;
				case 3:
					obj10 = ((Entity)(entity2)).GetComponent<BattleScriptComponent>();
					goto IL_0478;
				case 25:
					reference = ref reference16;
					obj2 = ((Entity)(unit2)).GetComponent<NumericComponent>();
					goto IL_0528;
				case 22:
					reference10 = ref reference11;
					obj11 = null;
					goto IL_044c;
				case 20:
					unit = ((Entity)(owner)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) as Unit;
					if (unit == null)
					{
						reference4 = ref this;
						num = 10;
					}
					else
					{
						reference4 = ref this;
						num = 9;
					}
					continue;
				case 29:
					teamComponent = (TeamComponent)obj20;
					if (owner == null)
					{
						reference14 = ref this;
						num = 31;
					}
					else
					{
						reference14 = ref this;
						num = 1;
					}
					continue;
				case 16:
					reference10 = ref reference12;
					obj11 = ((Entity)(unit4)).GetComponent<NumericComponent>();
					goto IL_044c;
				case 10:
					reference3 = ref reference4;
					obj3 = null;
					goto IL_04a2;
				case 8:
				{
					ref NumericMap reference21 = ref reference11;
					Unit unit3 = ((TeamEntity)(teamEntity2)).GetCurMainMember();
					if (unit3 == null)
					{
						unit4 = unit3;
						reference12 = ref reference21;
						num = 14;
					}
					else
					{
						unit4 = unit3;
						reference12 = ref reference21;
						num = 16;
					}
					continue;
				}
				case 5:
					teamEntity = (TeamEntity)obj18;
					if (teamEntity == null)
					{
						reference20 = ref this;
						num = 0;
					}
					else
					{
						reference20 = ref this;
						num = 35;
					}
					continue;
				case 0:
					reference19 = ref reference20;
					obj16 = null;
					goto IL_04dc;
				case 21:
					reference7.other = (NumericComponent)obj7;
					if (unit != null)
					{
						if (teamComponent != null)
						{
							num = 28;
							continue;
						}
						obj5 = null;
					}
					else
					{
						obj5 = null;
					}
					goto IL_04b2;
				case 12:
					reference = ref reference16;
					obj2 = null;
					goto IL_0528;
				case 26:
					obj17 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(owner));
					goto IL_03d6;
				case 35:
					reference19 = ref reference20;
					obj16 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					goto IL_04dc;
				case 31:
					reference13 = ref reference14;
					obj12 = null;
					goto IL_03c6;
				default:
				{
					Entity entity4 = ((Entity)(owner)).Domain;
					if (entity4 == null)
					{
						entity3 = entity4;
						num = 33;
					}
					else
					{
						entity3 = entity4;
						num = 19;
					}
					continue;
				}
				case 34:
					reference5 = ref reference6;
					obj4 = ((Entity)(teamEntity2)).GetComponent<NumericComponent>();
					goto IL_0400;
				case 19:
					obj = ((Entity)(entity3)).GetComponent<TeamComponent>();
					break;
				case 13:
					obj10 = null;
					goto IL_0478;
				case 1:
					reference13 = ref reference14;
					obj12 = ((Entity)(owner)).GetComponent<NumericComponent>();
					goto IL_03c6;
				case 14:
					reference10 = ref reference12;
					obj11 = null;
					goto IL_044c;
				case 32:
					reference9.selfTeamCurMain = (NumericComponent)obj9;
					if (owner != null)
					{
						num = 24;
						continue;
					}
					obj10 = null;
					goto IL_0478;
				case 11:
					num = ((obj6 != null) ? 20 : 27);
					continue;
				case 28:
					obj5 = ((TeamComponent)(teamComponent)).GetTeamByUnit((Unit)(unit));
					goto IL_04b2;
				case 17:
					reference5 = ref reference6;
					obj4 = null;
					goto IL_0400;
				case 24:
				{
					Entity entity = ((Entity)(owner)).Domain;
					if (entity == null)
					{
						entity2 = entity;
						num = 13;
					}
					else
					{
						entity2 = entity;
						num = 3;
					}
					continue;
				}
				case 7:
					reference = ref reference2;
					obj2 = null;
					goto IL_0528;
				case 27:
					{
						other = null;
						otherTeam = null;
						otherTeamCurMain = null;
						return;
					}
					IL_04a2:
					obj7 = obj3;
					reference7 = ref reference3;
					num = 21;
					continue;
					IL_044c:
					obj9 = obj11;
					reference9 = ref reference10;
					num = 32;
					continue;
					IL_0400:
					obj13 = obj4;
					reference15 = ref reference5;
					num = 2;
					continue;
					IL_0528:
					obj14 = obj2;
					reference17 = ref reference;
					num = 4;
					continue;
					IL_03c6:
					obj15 = obj12;
					reference18 = ref reference13;
					num = 30;
					continue;
					IL_0478:
					obj6 = obj10;
					num = 11;
					continue;
					IL_04b2:
					obj18 = obj5;
					num = 5;
					continue;
					IL_04dc:
					obj8 = obj16;
					reference8 = ref reference19;
					num = 18;
					continue;
					IL_03d6:
					obj19 = obj17;
					num = 15;
					continue;
				}
				break;
			}
			goto IL_039c;
			IL_039c:
			obj20 = obj;
			num = 29;
			goto IL_000c;
		}
	}
}

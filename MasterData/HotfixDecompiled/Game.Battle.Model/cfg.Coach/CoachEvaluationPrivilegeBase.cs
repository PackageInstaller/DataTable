namespace cfg.Coach
{
	[Serializable]
	public abstract class CoachEvaluationPrivilegeBase : BeanBase
	{
		public CoachEvaluationPrivilegeBase(ByteBuf _buf)
		{
		}

		public void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CoachEvaluationPrivilegeBase DeserializeCoachEvaluationPrivilegeBase(ByteBuf _buf)
		{
			int num = 13;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return new InsightCardPrivilegeBagUnlocked(_buf);
				case 3:
					num = ((num2 == ExprUtility.Xor((1270230177), (-1172056977))) ? 6 : 8);
					continue;
				case 1:
					return new AffectionGainBoost(_buf);
				case 16:
					num = ((num2 != ExprUtility.Xor((-1293275811), (-1229640617))) ? 9 : 26);
					continue;
				case 8:
					if (num2 != 36696842)
					{
						break;
					}
					num = 11;
					continue;
				case 6:
					return new PhysicalRecoverSpeed(_buf);
				case 19:
					if (num2 != 2001697350)
					{
						break;
					}
					num = 14;
					continue;
				case 10:
					num = ((num2 != -770594500) ? 3 : 22);
					continue;
				case 11:
					return new FanBadgeExpBoost(_buf);
				case 7:
					num = ((num2 <= -781285138) ? 4 : 10);
					continue;
				case 12:
					if (num2 != -781285138)
					{
						break;
					}
					num = 5;
					continue;
				case 14:
					return new SupplyDeliveryLimitIncrease(_buf);
				case 22:
					return new QuickChallengeTimeReduction(_buf);
				case 20:
					if (num2 != (0x5877CFD5 ^ 1940882967))
					{
						break;
					}
					num = 18;
					continue;
				case 9:
					num = ((num2 != ExprUtility.Xor((-700645113), (-634686525))) ? 20 : 0);
					continue;
				case 25:
					return new SupplyDeliveryItemReplacement(_buf);
				case 18:
					return new PhysicalMaxLimit(_buf);
				case 26:
					return new ProtocolCardSkillExclusiveEnergyLimit(_buf);
				case 23:
					num = ((num2 != 1838936552) ? 24 : 25);
					continue;
				case 15:
					return new ProtocolCardExpGainBoost(_buf);
				case 4:
					num = ((num2 == -1920202626) ? 17 : 2);
					continue;
				case 21:
					num = ((num2 > (0x5877CFD5 ^ 1940882967)) ? 23 : 16);
					continue;
				case 0:
					return new GloryMemoryTeamSlotLimitIncrease(_buf);
				case 24:
					num = ((num2 == 1853919717) ? 1 : 19);
					continue;
				case 17:
					return new InstantModeChallengeCountIncrease(_buf);
				default:
					num2 = ((ByteBuf)(_buf)).ReadInt();
					num = ((num2 <= 36696842) ? 7 : 21);
					continue;
				case 2:
					num = ((num2 != -1863171389) ? 12 : 15);
					continue;
				}
				break;
			}
			throw new Bright.Serialization.SerializationException();
		}

		public virtual void Resolve(Dictionary<string, object> _tables)
		{
		}

		public virtual void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			return "{ }";
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}

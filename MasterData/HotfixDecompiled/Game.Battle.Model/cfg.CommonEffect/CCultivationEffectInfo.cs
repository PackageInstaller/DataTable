namespace cfg.CommonEffect
{
	[Serializable]
	public sealed class CCultivationEffectInfo : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("EffectType")]
		[LubanName("EffectType")]
		private EEffectType __EffectType;

		[fsSerializeAs("StageParam")]
		[LubanName("StageParam")]
		private cfg.Cultivation.EScheduleStageType __StageParam;

		[fsSerializeAs("StageType")]
		[LubanName("StageType")]
		private int __StageType;

		[fsSerializeAs("ConditionList_Src")]
		[LubanName("ConditionList_Src")]
		private List<cfg.CommonCondition.CultivationStatusConditionBase> __ConditionList_Src;

		[fsSerializeAs("ConditionList_Self")]
		[LubanName("ConditionList_Self")]
		private List<cfg.CommonCondition.CultivationStatusConditionBase> __ConditionList_Self;

		[fsSerializeAs("Probability")]
		[LubanName("Probability")]
		private int __Probability;

		[fsSerializeAs("ObjectType")]
		[LubanName("ObjectType")]
		private cfg.Cultivation.EObjectType __ObjectType;

		[fsSerializeAs("TargetIPId")]
		[LubanName("TargetIPId")]
		private cfg.ip_character.IPCharacterEnum __TargetIPId;

		[fsSerializeAs("ModificationType")]
		[LubanName("ModificationType")]
		private cfg.Cultivation.EValueModifierType __ModificationType;

		[fsSerializeAs("ModificationValue")]
		[LubanName("ModificationValue")]
		private int __ModificationValue;

		[fsSerializeAs("Effect")]
		[LubanName("Effect")]
		private CultivationEffectBase __Effect;

		public const int __ID__ = 1271937500;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public EEffectType EffectType
		{
			get
			{
				return __EffectType;
			}
			set
			{
				__EffectType = value;
			}
		}

		public cfg.Cultivation.EScheduleStageType StageParam
		{
			get
			{
				return __StageParam;
			}
			set
			{
				__StageParam = value;
			}
		}

		public int StageType
		{
			get
			{
				return __StageType;
			}
			set
			{
				__StageType = value;
			}
		}

		public List<cfg.CommonCondition.CultivationStatusConditionBase> ConditionListSrc
		{
			get
			{
				return __ConditionList_Src;
			}
			set
			{
				__ConditionList_Src = value;
			}
		}

		public List<cfg.CommonCondition.CultivationStatusConditionBase> ConditionListSelf
		{
			get
			{
				return __ConditionList_Self;
			}
			set
			{
				__ConditionList_Self = value;
			}
		}

		public int Probability
		{
			get
			{
				return __Probability;
			}
			set
			{
				__Probability = value;
			}
		}

		public cfg.Cultivation.EObjectType ObjectType
		{
			get
			{
				return __ObjectType;
			}
			set
			{
				__ObjectType = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum TargetIPId
		{
			get
			{
				return __TargetIPId;
			}
			set
			{
				__TargetIPId = value;
			}
		}

		public cfg.Cultivation.EValueModifierType ModificationType
		{
			get
			{
				return __ModificationType;
			}
			set
			{
				__ModificationType = value;
			}
		}

		public int ModificationValue
		{
			get
			{
				return __ModificationValue;
			}
			set
			{
				__ModificationValue = value;
			}
		}

		public CultivationEffectBase Effect
		{
			get
			{
				return __Effect;
			}
			set
			{
				__Effect = value;
			}
		}

		public CCultivationEffectInfo(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item2 = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc.Add(item2);
					num3 += 1;
					goto IL_009c;
				}
				case 3:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf.Add(item);
					num5 += 1;
					goto IL_01c0;
				}
				case 4:
					num = ((num5 < num4) ? 3 : 5);
					break;
				case 1:
					num = ((num3 < num2) ? 6 : 0);
					break;
				case 0:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num4));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c0;
				default:
					base..ctor();
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).EffectType = (cfg.CommonEffect.EEffectType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageParam = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageType = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num2));
					num3 = 0;
					goto IL_009c;
				case 5:
					{
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ObjectType = (cfg.Cultivation.EObjectType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).TargetIPId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).Effect = (cfg.CommonEffect.CultivationEffectBase)(cfg.CommonEffect.CultivationEffectBase.DeserializeCultivationEffectBase((ByteBuf)(_buf)));
						return;
					}
					IL_01c0:
					num = 4;
					break;
					IL_009c:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num4 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc.Add(item);
					num4 += 1;
					goto IL_01b7;
				}
				case 1:
					num = ((num4 >= num5) ? 4 : 6);
					break;
				case 0:
				{
					cfg.CommonCondition.CultivationStatusConditionBase item2 = cfg.CommonCondition.CultivationStatusConditionBase.DeserializeCultivationStatusConditionBase((ByteBuf)(_buf));
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf.Add(item2);
					num2 += 1;
					goto IL_005f;
				}
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num3));
					num2 = 0;
					goto IL_005f;
				default:
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).EffectType = (cfg.CommonEffect.EEffectType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageParam = (cfg.Cultivation.EScheduleStageType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageType = (((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc = (List<cfg.CommonCondition.CultivationStatusConditionBase>)(new List<cfg.CommonCondition.CultivationStatusConditionBase>(num5));
					num4 = 0;
					goto IL_01b7;
				case 5:
					num = ((num2 < num3) ? 0 : 3);
					break;
				case 3:
					{
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ObjectType = (cfg.Cultivation.EObjectType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).TargetIPId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
						((cfg.CommonEffect.CCultivationEffectInfo)(this)).Effect = (cfg.CommonEffect.CultivationEffectBase)(cfg.CommonEffect.CultivationEffectBase.DeserializeCultivationEffectBase((ByteBuf)(_buf)));
						return;
					}
					IL_01b7:
					num = 1;
					break;
					IL_005f:
					num = 5;
					break;
				}
			}
		}

		public static CCultivationEffectInfo DeserializeCCultivationEffectInfo(ByteBuf _buf)
		{
			return new CCultivationEffectInfo(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1221342975), (1742045732));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationStatusConditionBase>.Enumerator enumerator = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase = default;
					while (true)
					{
						IL_004b:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 0;
								continue;
							case 3:
								((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								cfg.CommonCondition.CultivationStatusConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationStatusConditionBase = current;
									num = 2;
								}
								else
								{
									cultivationStatusConditionBase = current;
									num = 3;
								}
								continue;
							}
							}
							goto IL_004b;
							continue;
							end_IL_0033:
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
					enumerator = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf.GetEnumerator();
					int num;
					try
					{
						cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase2 = default;
						while (true)
						{
							IL_012b:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
								{
									cfg.CommonCondition.CultivationStatusConditionBase current2 = enumerator.Current;
									if (current2 == null)
									{
										cultivationStatusConditionBase2 = current2;
										num = 2;
									}
									else
									{
										cultivationStatusConditionBase2 = current2;
										num = 3;
									}
									continue;
								}
								case 3:
									((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase2)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 2:
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00f5;
									}
									num = 0;
									continue;
								}
								goto IL_012b;
								continue;
								end_IL_00f5:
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
					num = 1;
					CultivationEffectBase cultivationEffectBase = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							return;
						case 0:
							((cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase)).Resolve((Dictionary<string, object>)(_tables));
							return;
						}
						CultivationEffectBase cultivationEffectBase2 = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).Effect;
						if (cultivationEffectBase2 == null)
						{
							cultivationEffectBase = cultivationEffectBase2;
							num = 2;
						}
						else
						{
							cultivationEffectBase = cultivationEffectBase2;
							num = 0;
						}
					}
				}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationStatusConditionBase>.Enumerator enumerator = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase = default;
					while (true)
					{
						IL_0061:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.CommonCondition.CultivationStatusConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationStatusConditionBase = current;
									num = 2;
								}
								else
								{
									cultivationStatusConditionBase = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_0061;
							continue;
							end_IL_0033:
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
					enumerator = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf.GetEnumerator();
					int num;
					try
					{
						cfg.CommonCondition.CultivationStatusConditionBase cultivationStatusConditionBase2 = default;
						while (true)
						{
							IL_0140:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
								{
									cfg.CommonCondition.CultivationStatusConditionBase current2 = enumerator.Current;
									if (current2 == null)
									{
										cultivationStatusConditionBase2 = current2;
										num = 2;
									}
									else
									{
										cultivationStatusConditionBase2 = current2;
										num = 3;
									}
									continue;
								}
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_00f5;
								case 3:
									((cfg.CommonCondition.CultivationStatusConditionBase)(cultivationStatusConditionBase2)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 2:
									break;
								}
								goto IL_0140;
								continue;
								end_IL_00f5:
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
					num = 1;
					CultivationEffectBase cultivationEffectBase = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							return;
						case 2:
							((cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase)).TranslateText((Func<string, string, string>)(translator));
							return;
						}
						CultivationEffectBase cultivationEffectBase2 = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).Effect;
						if (cultivationEffectBase2 == null)
						{
							cultivationEffectBase = cultivationEffectBase2;
							num = 0;
						}
						else
						{
							cultivationEffectBase = cultivationEffectBase2;
							num = 2;
						}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CultivationEffectBase cultivationEffectBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_02cd;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cultivationEffectBase.ToString();
					goto IL_02cd;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",}";
						return string.Concat(array);
					}
					IL_02cd:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[25];
				array8[0] = "{ Id:";
				array8[1] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).Id.ToString();
				array8[2] = ",EffectType:";
				array8[3] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).EffectType.ToString();
				array8[4] = ",StageParam:";
				array8[5] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageParam.ToString();
				array8[6] = ",StageType:";
				array8[7] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).StageType.ToString();
				array8[8] = ",ConditionListSrc:";
				array8[9] = StringUtil.CollectionToString((IEnumerable<cfg.CommonCondition.CultivationStatusConditionBase>)(((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSrc));
				array8[10] = ",ConditionListSelf:";
				array8[11] = StringUtil.CollectionToString((IEnumerable<cfg.CommonCondition.CultivationStatusConditionBase>)(((cfg.CommonEffect.CCultivationEffectInfo)(this)).ConditionListSelf));
				array8[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Probability:";
				array8[13] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).Probability.ToString();
				array8[14] = ",ObjectType:";
				array8[0x7FE0CA88 ^ 2145438343] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ObjectType.ToString();
				array8[16] = ",TargetIPId:";
				array8[17] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).TargetIPId.ToString();
				array8[18] = ",ModificationType:";
				array8[19] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationType.ToString();
				array8[20] = ",ModificationValue:";
				array8[ExprUtility.Add((-225272162), (225272183))] = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).ModificationValue.ToString();
				array8[ExprUtility.Multiply((-1705688535), (-2088206810))] = ",Effect:";
				int num5 = 23;
				CultivationEffectBase cultivationEffectBase2 = ((cfg.CommonEffect.CCultivationEffectInfo)(this)).Effect;
				if (cultivationEffectBase2 == null)
				{
					cultivationEffectBase = cultivationEffectBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					cultivationEffectBase = cultivationEffectBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 2;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}

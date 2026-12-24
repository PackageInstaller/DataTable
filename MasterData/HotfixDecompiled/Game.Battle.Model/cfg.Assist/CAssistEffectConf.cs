namespace cfg.Assist
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAssistEffectConf : BeanBase
	{
		[fsSerializeAs("AssistEffectId")]
		[LubanName("AssistEffectId")]
		private int __AssistEffectId;

		[fsSerializeAs("AssistEffectLv")]
		[LubanName("AssistEffectLv")]
		private int __AssistEffectLv;

		[fsSerializeAs("AssistEffectIcon")]
		[LubanName("AssistEffectIcon")]
		private string __AssistEffectIcon;

		[fsSerializeAs("AssistEffectTrigger")]
		[LubanName("AssistEffectTrigger")]
		private CAssistEffectTriggerCfg __AssistEffectTrigger;

		[fsSerializeAs("AssistStarEffectList")]
		[LubanName("AssistStarEffectList")]
		private List<cfg.CommonEffect.CultivationEffectBase> __AssistStarEffectList;

		public const int __ID__ = 1317476828;

		public int AssistEffectId
		{
			get
			{
				return __AssistEffectId;
			}
			set
			{
				__AssistEffectId = value;
			}
		}

		public int AssistEffectLv
		{
			get
			{
				return __AssistEffectLv;
			}
			set
			{
				__AssistEffectLv = value;
			}
		}

		public string AssistEffectIcon
		{
			get
			{
				return __AssistEffectIcon;
			}
			set
			{
				__AssistEffectIcon = value;
			}
		}

		public CAssistEffectTriggerCfg AssistEffectTrigger
		{
			get
			{
				return __AssistEffectTrigger;
			}
			set
			{
				__AssistEffectTrigger = value;
			}
		}

		public List<cfg.CommonEffect.CultivationEffectBase> AssistStarEffectList
		{
			get
			{
				return __AssistStarEffectList;
			}
			set
			{
				__AssistStarEffectList = value;
			}
		}

		public CAssistEffectConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1736_default;
			__obf_state_1736_default:
				base..ctor();
				((cfg.Assist.CAssistEffectConf)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv = (((ByteBuf)(_buf)).ReadInt());
				((cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon = (string)(((ByteBuf)(_buf)).ReadString());
				((cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger = (cfg.Assist.CAssistEffectTriggerCfg)(cfg.Assist.CAssistEffectTriggerCfg.DeserializeCAssistEffectTriggerCfg((ByteBuf)(_buf)));
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList = (List<cfg.CommonEffect.CultivationEffectBase>)(new List<cfg.CommonEffect.CultivationEffectBase>(num3));
				num2 = 0;
				goto IL_001a;
			__obf_state_1736_0:
				if (num2 >= num3)
				{
					return;
				}
				goto __obf_state_1736_1;
			__obf_state_1736_1:
				{
					cfg.CommonEffect.CultivationEffectBase item = cfg.CommonEffect.CultivationEffectBase.DeserializeCultivationEffectBase((ByteBuf)(_buf));
					((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1736_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					cfg.CommonEffect.CultivationEffectBase item = cfg.CommonEffect.CultivationEffectBase.DeserializeCultivationEffectBase((ByteBuf)(_buf));
					((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList.Add(item);
					num3 += 1;
					break;
				}
				default:
					((cfg.Assist.CAssistEffectConf)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger = (cfg.Assist.CAssistEffectTriggerCfg)(cfg.Assist.CAssistEffectTriggerCfg.DeserializeCAssistEffectTriggerCfg((ByteBuf)(_buf)));
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList = (List<cfg.CommonEffect.CultivationEffectBase>)(new List<cfg.CommonEffect.CultivationEffectBase>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public static CAssistEffectConf DeserializeCAssistEffectConf(ByteBuf _buf)
		{
			return new CAssistEffectConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-879356161), (-811458012));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			CAssistEffectTriggerCfg cAssistEffectTriggerCfg2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((cfg.Assist.CAssistEffectTriggerCfg)(cAssistEffectTriggerCfg2)).Resolve((Dictionary<string, object>)(_tables));
					goto case 0;
				default:
				{
					CAssistEffectTriggerCfg cAssistEffectTriggerCfg = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger;
					if (cAssistEffectTriggerCfg == null)
					{
						cAssistEffectTriggerCfg2 = cAssistEffectTriggerCfg;
						num = 0;
					}
					else
					{
						cAssistEffectTriggerCfg2 = cAssistEffectTriggerCfg;
						num = 3;
					}
					break;
				}
				case 0:
					num = 1;
					break;
				case 1:
				{
					List<cfg.CommonEffect.CultivationEffectBase>.Enumerator enumerator = ((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
								{
									cfg.CommonEffect.CultivationEffectBase current = enumerator.Current;
									if (current == null)
									{
										cultivationEffectBase = current;
										num = 2;
									}
									else
									{
										cultivationEffectBase = current;
										num = 3;
									}
									continue;
								}
								case 3:
									((cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase)).Resolve((Dictionary<string, object>)(_tables));
									break;
								case 2:
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 1;
			CAssistEffectTriggerCfg cAssistEffectTriggerCfg2 = default;
			cfg.CommonEffect.CultivationEffectBase cultivationEffectBase = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((cfg.Assist.CAssistEffectTriggerCfg)(cAssistEffectTriggerCfg2)).TranslateText((Func<string, string, string>)(translator));
					goto case 2;
				case 2:
					num = 0;
					break;
				default:
				{
					CAssistEffectTriggerCfg cAssistEffectTriggerCfg = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger;
					if (cAssistEffectTriggerCfg == null)
					{
						cAssistEffectTriggerCfg2 = cAssistEffectTriggerCfg;
						num = 2;
					}
					else
					{
						cAssistEffectTriggerCfg2 = cAssistEffectTriggerCfg;
						num = 3;
					}
					break;
				}
				case 0:
				{
					List<cfg.CommonEffect.CultivationEffectBase>.Enumerator enumerator = ((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 2;
									continue;
								case 0:
									break;
								case 3:
									((cfg.CommonEffect.CultivationEffectBase)(cultivationEffectBase)).TranslateText((Func<string, string, string>)(translator));
									break;
								default:
								{
									cfg.CommonEffect.CultivationEffectBase current = enumerator.Current;
									if (current == null)
									{
										cultivationEffectBase = current;
										num = 0;
									}
									else
									{
										cultivationEffectBase = current;
										num = 3;
									}
									continue;
								}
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

		public override string ToString()
		{
			int num = 1;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			CAssistEffectTriggerCfg cAssistEffectTriggerCfg = default;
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
					goto IL_0125;
				case 2:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = cAssistEffectTriggerCfg.ToString();
					goto IL_0125;
				case 3:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[8] = ",AssistStarEffectList:";
						array[9] = StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.CultivationEffectBase>)(((cfg.Assist.CAssistEffectConf)(this)).AssistStarEffectList));
						array[10] = ",}";
						return string.Concat(array);
					}
					IL_0125:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 3;
					continue;
				}
				string[] array8 = new string[ExprUtility.Multiply((-1698596379), (-1555418321))];
				array8[0] = "{ AssistEffectId:";
				array8[1] = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectId.ToString();
				array8[2] = ",AssistEffectLv:";
				array8[3] = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectLv.ToString();
				array8[ExprUtility.Add((2018297415), (-2018297411))] = ",AssistEffectIcon:";
				array8[5] = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectIcon;
				array8[6] = ",AssistEffectTrigger:";
				int num5 = 7;
				CAssistEffectTriggerCfg cAssistEffectTriggerCfg2 = ((cfg.Assist.CAssistEffectConf)(this)).AssistEffectTrigger;
				if (cAssistEffectTriggerCfg2 == null)
				{
					cAssistEffectTriggerCfg = cAssistEffectTriggerCfg2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
				else
				{
					cAssistEffectTriggerCfg = cAssistEffectTriggerCfg2;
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

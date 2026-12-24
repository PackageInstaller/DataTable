namespace VGame.ModelView.Profile.AdaptiveLod
{
	public class AdaptiveLodConfig
	{
		private AdaptiveLodData lodData;

		public LodFeatureBase currentLodFeature;

		private Dictionary<TriggerConditionType, ConditionLogicBase> conditionLogicList = new Dictionary<TriggerConditionType, ConditionLogicBase>();

		private float upTimer;

		private bool _isDownFlag;

		private bool _isUpTimerOver = (byte)(1) != 0;

		private int score;

		private int addScore;

		private int targetFPS;

		private int maxSupportFPSValue;

		public AdaptiveLodType LodType => lodData.lodType;

		public AdaptiveLodData Data => lodData;

		public VisImpactLv VisImpactLv => lodData.visImpactLv;

		public bool IsDownFlag => _isDownFlag;

		public bool IsUpTimerOver => _isUpTimerOver;

		public void Init(AdaptiveLodData data, TriggerData[] tDatas)
		{
			LodFeatureSettingStepDown lodFeatureSettingStepDown = default;
			TriggerData triggerData = default;
			TriggerData[] array = default;
			int num2 = default;
			ConditionLogicBase conditionLogicBase = default;
			LodFeatureTargetFPS lodFeatureTargetFPS = default;
						goto __obf_state_1188_default;
			__obf_state_1188_4:
				if (lodData.lodType == (AdaptiveLodType)6)
				{
					goto __obf_state_1188_6;
				}
				goto IL_006e;
			__obf_state_1188_6:
				lodFeatureSettingStepDown = currentLodFeature as LodFeatureSettingStepDown;
				if (lodFeatureSettingStepDown != null)
				{
					goto __obf_state_1188_1;
				}
				goto IL_006e;
			__obf_state_1188_1:
				((LodFeatureSettingStepDown)(lodFeatureSettingStepDown)).Setup((lodData.settingTargets), (lodData.settingDownSteps));
				goto IL_006e;
			__obf_state_1188_2:
				triggerData = array[num2];
				if (!conditionLogicList.ContainsKey(triggerData.conditionType))
				{
					goto __obf_state_1188_9;
				}
				goto IL_01a5;
			__obf_state_1188_9:
				conditionLogicBase = AdaptiveLodDefine.GetConditionLogic((TriggerData)(triggerData));
				if (conditionLogicBase != null)
				{
					goto __obf_state_1188_8;
				}
				goto IL_01a5;
			__obf_state_1188_0:
				((LodFeatureTargetFPS)(lodFeatureTargetFPS)).Setup((TargetFPS)((int)lodData.adaptiveDownFPS), (TargetFPS)((int)lodData.battle60DownFPS));
				goto IL_005c;
			__obf_state_1188_default:
				lodData = data;
				currentLodFeature = AdaptiveLodDefine.GetLodFeature((AdaptiveLodType)((int)lodData.lodType));
				currentLodFeature.impactSceneType = lodData.impactSceneType;
				currentLodFeature.platforms = lodData.platforms;
				currentLodFeature.formFactors = lodData.formFactors;
				lodFeatureTargetFPS = currentLodFeature as LodFeatureTargetFPS;
				if (lodFeatureTargetFPS != null)
				{
					goto __obf_state_1188_0;
				}
				goto IL_005c;
			__obf_state_1188_7:
				num2 += 1;
				goto IL_0077;
			__obf_state_1188_5:
				array = tDatas;
				num2 = 0;
				goto IL_0077;
			__obf_state_1188_10:
				if (num2 < array.Length)
				{
					goto __obf_state_1188_2;
				}
				return;
			__obf_state_1188_8:
				{
					conditionLogicList.Add(triggerData.conditionType, conditionLogicBase);
					goto IL_01a5;
				}
			IL_0077:
				goto __obf_state_1188_10;
			IL_005c:
				goto __obf_state_1188_4;
			IL_006e:
				goto __obf_state_1188_5;
			IL_01a5:
				goto __obf_state_1188_7;


		}

		public void Destroy()
		{
		}

		private void ResetTimer()
		{
			_isUpTimerOver = (byte)(1) != 0;
			upTimer = 1913848805;
		}

		public void UpdateUpTimer()
		{
						goto __obf_state_1189_default;
			__obf_state_1189_0:
				if (!_isDownFlag)
				{
					return;
				}
				goto __obf_state_1189_2;
			__obf_state_1189_2:
				upTimer += Time.deltaTime;
				if (upTimer >= lodData.upNeedTime)
				{
					goto __obf_state_1189_3;
				}
				return;
			__obf_state_1189_default:
				if (lodData != null)
				{
					goto __obf_state_1189_0;
				}
				return;
			__obf_state_1189_3:
				((AdaptiveLodConfig)(this)).ResetTimer();
				return;


		}

		public void EnterDownState()
		{
			_isDownFlag = (byte)(1) != 0;
			_isUpTimerOver = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((AdaptiveLodConfig)(this)).ResetHoldTimers();
		}

		public void ExitDownState()
		{
			_isDownFlag = (byte)(0) != 0;
			((AdaptiveLodConfig)(this)).ResetHoldTimers();
		}

		public void ResetHoldTimers()
		{
			switch (0)
			{
			default:
			{
				Dictionary<TriggerConditionType, ConditionLogicBase>.Enumerator enumerator = conditionLogicList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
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
						((ConditionLogicBase)(enumerator.Current.Value)).ResetHoldTimer();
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

		public bool CheckCanDown()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((lodData == null) ? 0 : 1);
					break;
				case 1:
				{
					bool flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					Dictionary<TriggerConditionType, ConditionLogicBase>.Enumerator enumerator = conditionLogicList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_009f:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0071;
								}
								flag &= ((ConditionLogicBase)(enumerator.Current.Value)).IsAttachDown();
								goto IL_009f;
								continue;
								end_IL_0071:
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
					if (flag)
					{
						switch (0)
						{
						}
						Log.LogInfo((string)("[AdaptiveLodMgr] [Down] -------------- <<Color=green>{0}</Color>"), (AdaptiveLodType)((int)lodData.lodType));
					}
					return flag;
				}
				}
			}
		}

		public bool CheckCanUp()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((lodData == null) ? 1 : 2);
					break;
				case 2:
				{
					bool flag = (byte)(1) != 0;
					Dictionary<TriggerConditionType, ConditionLogicBase>.Enumerator enumerator = conditionLogicList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b4:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0071;
								}
								flag &= ((ConditionLogicBase)(enumerator.Current.Value)).IsAttachUp();
								goto IL_00b4;
								continue;
								end_IL_0071:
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
					if (flag)
					{
						switch (0)
						{
						}
						Log.LogInfo((string)("[AdaptiveLodMgr] [Up] --------------  <Color=red>{0}</Color>"), (AdaptiveLodType)((int)lodData.lodType));
					}
					return flag;
				}
				}
			}
		}

		protected bool CheckLodAllowReduce()
		{
			return (byte)(1) != 0;
		}

		public virtual void AutoReduceLod()
		{
			int num = 2;
			LodFeatureBase lodFeatureBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 3:
					((LodFeatureBase)(lodFeatureBase)).AutoDown();
					goto case 0;
				case 1:
					((AdaptiveLodConfig)(this)).EnterDownState();
					return;
				}
				LodFeatureBase lodFeatureBase2 = currentLodFeature;
				if (lodFeatureBase2 == null)
				{
					lodFeatureBase = lodFeatureBase2;
					num = 0;
				}
				else
				{
					lodFeatureBase = lodFeatureBase2;
					num = 3;
				}
			}
		}

		public virtual void AutoRevertLod()
		{
			int num = 1;
			LodFeatureBase lodFeatureBase = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 3:
					((LodFeatureBase)(lodFeatureBase)).AutoUp();
					goto case 2;
				case 0:
					((AdaptiveLodConfig)(this)).ExitDownState();
					return;
				}
				LodFeatureBase lodFeatureBase2 = currentLodFeature;
				if (lodFeatureBase2 == null)
				{
					lodFeatureBase = lodFeatureBase2;
					num = 2;
				}
				else
				{
					lodFeatureBase = lodFeatureBase2;
					num = 3;
				}
			}
		}

		public int GetTriggerDownValue(TriggerConditionType conditionType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!conditionLogicList.ContainsKey(conditionType))
					{
						return -1;
					}
					break;
				case 1:
					return ((ConditionLogicBase)(conditionLogicList[conditionType])).GetTriggerDownValue();
				}
				num = 1;
			}
		}

		public int GetTriggerUpValue(TriggerConditionType conditionType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!conditionLogicList.ContainsKey(conditionType))
					{
						return -1;
					}
					break;
				case 0:
					return ((ConditionLogicBase)(conditionLogicList[conditionType])).GetTriggerUpValue();
				}
				num = 0;
			}
		}

		public int GetConditionScore(TriggerConditionType conditionType)
		{
						goto __obf_state_1190_default;
			__obf_state_1190_2:
				{
					int num2 = ((ConditionLogicBase)(conditionLogicList[conditionType])).GetCustomScore();
					if (num2 > 0)
					{
						return num2;
					}
					goto IL_0024;
				}
			__obf_state_1190_default:
				if (conditionLogicList.ContainsKey(conditionType))
				{
					goto __obf_state_1190_2;
				}
				goto IL_0024;
			__obf_state_1190_0:
				{
					return ((AdaptiveLodScoreMgr)(SingletonMono<AdaptiveLodScoreMgr>.Instance)).GetScoreDefault((TriggerConditionType)((int)conditionType));
				}
			IL_0024:
				goto __obf_state_1190_0;


		}
	}
}

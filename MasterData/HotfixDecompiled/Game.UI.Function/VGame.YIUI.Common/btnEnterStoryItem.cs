namespace VGame.YIUI.Common
{
	public sealed class btnEnterStoryItem : btnEnterStoryItemBase
	{
		private static readonly Dictionary<cfg.numeric.ENumericId, string> NumericNameMap = new Dictionary<cfg.numeric.ENumericId, string>
		{
			{
				(cfg.numeric.ENumericId)ExprUtility.Multiply((-1691519837), (0)),
				""
			},
			{
				(cfg.numeric.ENumericId)109,
				"会心"
			},
			{
				(cfg.numeric.ENumericId)111,
				"闪避"
			},
			{
				(cfg.numeric.ENumericId)ExprUtility.Add((1531728474), (-1531728361)),
				"格挡"
			},
			{
				(cfg.numeric.ENumericId)(115),
				"破招"
			}
		};

		protected override void OnEnable()
		{
			((ETTask)(((Animator)(((btnEnterStoryItemBase)(this)).u_ComBtnEnterStoryItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
		}

		protected override void OnDisable()
		{
			((ETTask)(((Animator)(((btnEnterStoryItemBase)(this)).u_ComBtnEnterStoryItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
		}

		public void UpDataShow(bool Character, bool VType, BattleCharacterConf config, TeamAttrBuildReult tempAttr)
		{
			int num;
			if (Character)
			{
				num = ((config == null) ? 6 : 2);
			}
			else
			{
				num = 4;
			}
			CCharacterStyle cCharacterStyle = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComStoryPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 4:
					((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComHeadMarkImage)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComHeadMark_UnkownRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					goto IL_003f;
				case 2:
				{
					CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((config.Info.VTypeID));
					((ETTask)(((Image)(((btnEnterStoryItemBase)(this)).u_ComHeadMarkImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_003f;
				}
				case 5:
					cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((config.Info.VTypeID), (config.Info.StyleID));
					num = ((cCharacterStyle != null) ? 1 : 3);
					break;
				case 1:
					((ETTask)(((Image)(((btnEnterStoryItemBase)(this)).u_ComDeco_styleImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((btnEnterStoryItemBase)(this)).u_ComTxt_styleTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cCharacterStyle)).Name);
					((btnEnterStoryItem)(this)).MainAttrBuildReult((btnEnterStoryItemData)(new btnEnterStoryItemData
					{
						VType = config.Info.VTypeID,
						StyleId = config.Info.StyleID
					}), (tempAttr));
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComLeftDecoRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComTapRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComLeftDecoRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComLeft_questionRectTransform)).gameObject)).Active((((byte)(1))) != 0);
						((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComTapRectTransform)).gameObject)).Active((((byte)(0))) != 0);
						return;
					}
					IL_003f:
					num = (VType ? 5 : 0);
					break;
				}
			}
		}

		public cfg.numeric.ENumericId UpdateShow(btnEnterStoryItemData data, TeamAttrBuildReult tempAttr)
		{
			switch ((data != null) ? 0 : 1)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((btnEnterStoryItemBase)(this)).u_ComStoryPanelRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				return (cfg.numeric.ENumericId)(0);
			case 0:
			{
				CCharacterStyle cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((data.VType), (data.StyleId));
				((ETTask)(((Image)(((btnEnterStoryItemBase)(this)).u_ComDeco_styleImage)).SetImageSpriteByIconStr((string)(((CCharacterStyle)(cCharacterStyle)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				((TMP_Text)(((btnEnterStoryItemBase)(this)).u_ComTxt_styleTextMeshProUGUI)).text = (string)(((CCharacterStyle)(cCharacterStyle)).Name);
				CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((data.VType));
				((ETTask)(((Image)(((btnEnterStoryItemBase)(this)).u_ComHeadMarkImage)).SetImageSpriteByIconStr((string)(((CCharacter)(cCharacter)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				return ((btnEnterStoryItem)(this)).MainAttrBuildReult((btnEnterStoryItemData)(data), (tempAttr));
			}
			}
		}

		private cfg.numeric.ENumericId MainAttrBuildReult(btnEnterStoryItemData data, TeamAttrBuildReult tempAttr)
		{
			switch (0)
			{
			default:
			{
				FP fP = (FP)(0);
				cfg.numeric.ENumericId eNumericId = (cfg.numeric.ENumericId)(0);
				List<cfg.numeric.ENumericId>.Enumerator enumerator = data.NumericIdList.GetEnumerator();
				try
				{
					cfg.numeric.ENumericId current = default;
					while (true)
					{
						IL_00d2:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if ((fP) < (tempAttr.result[data.VType][current]))
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0054;
							case 1:
								fP = tempAttr.result[data.VType][current];
								eNumericId = current;
								break;
							}
							goto IL_00d2;
							continue;
							end_IL_0054:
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
					_ => ((btnEnterStoryItem)(this)).MainAttrStr((cfg.numeric.ENumericId)((int)eNumericId)), 
				};
			}
			}
		}

		private cfg.numeric.ENumericId MainAttrStr(cfg.numeric.ENumericId numericId)
		{
			((TMP_Text)(((btnEnterStoryItemBase)(this)).u_ComTxt_1TextMeshProUGUI)).text = (string)(NumericNameMap.GetValueOrDefault(numericId, ""));
			return numericId;
		}
	}
}

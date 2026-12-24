namespace VGame.YIUI.CultivationSurvey
{
	public sealed class CultivationSurveyItem : CultivationSurveyItemBase, ICultivationSurveyItem
	{
		private CultivationSurveyItemData _data;

		private readonly int ShowAnimHash = Animator.StringToHash((string)("Show"));

		private readonly int HideAnimHash = Animator.StringToHash((string)("Hide"));

		private readonly int UnlockAnimHash = Animator.StringToHash((string)("Unlock"));

		private readonly int PreCompleteTextID = 300567;

		private readonly int PreStoryTextID = ExprUtility.Xor((838501019), (838734979));

		private readonly int ToInquiryTextID = 300569;

		private readonly int DaysRunTextID = 300570;

		private readonly int DaysExpiredTextID = 300571;

		private readonly int InquiryIngTextID = 300572;

		private readonly int ExpiredTextID = ExprUtility.Add((1282357816), (-1282057241));

		private readonly int CompletedTextID = ExprUtility.Xor((-1109593146), (-1109891621));

		private readonly int ClaimedTextID = 300574;

		private readonly int InvestiagteableTextID = ExprUtility.Xor((-219311476), (-219609857));

		private readonly int DisInvestiagteableTextID = 300660;

		public void UpdateData(CultivationSurveyItemData data, CultivationCycleScriptDetailData detailData, System.Action receiveRewardCallback = null)
		{
			((CultivationSurveyItem)(this)).ResetDisplayState();
			_data = data;
			((CultivationSurveyItem)(this)).SwitchStatus((EnumCultivateInquiryStoryStatus)((int)data.Status));
		}

		private void ResetDisplayState()
		{
			switch (0)
			{
			default:
			{
				((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(string.Empty);
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				List<SectionItem>.Enumerator enumerator = ((CultivationSurveyItemBase)(this)).SectionItemList.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((UIBase)(enumerator.Current)).SetActive((((byte)(0))) != 0);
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

		private void SwitchStatus(EnumCultivateInquiryStoryStatus status)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					((CultivationSurveyItem)(this)).SetUnlock();
					return;
				case 0:
					((CultivationSurveyItem)(this)).SetLocked();
					return;
				case 2:
					((CultivationSurveyItem)(this)).SetComplete();
					return;
				}
				((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(_data.Name);
				((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Concat((string)("0"), (_data.ID)));
				switch (status)
				{
				default:
					return;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusComplete:
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusReceive:
					num = 2;
					break;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusLocked:
					num = 0;
					break;
				case EnumCultivateInquiryStoryStatus.ECultivateInquiryStoryStatusUnlock:
					num = 3;
					break;
				}
			}
		}

		private void SetLocked()
		{
			((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((0));
			((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(_data.Condition);
		}

		private void SetUnlock()
		{
			int num = 4;
			SectionItemData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CultivationSurveyItem)(this)).SetSections((((byte)(0))) != 0);
					num = ((_data.PreSurveyComplete == 0) ? 1 : 3);
					break;
				case 1:
					((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((1));
					((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((PreCompleteTextID)));
					return;
				case 2:
					((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((1));
					((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((PreStoryTextID)));
					return;
				case 3:
					num = ((_data.CompletePrepositionStory != 0) ? 0 : 2);
					break;
				case 0:
				{
					List<SectionItemData>.Enumerator enumerator = _data.Sections.GetEnumerator();
					try
					{
						while (true)
						{
							IL_024d:
							num = 10;
							while (true)
							{
								switch (num)
								{
								case 11:
									((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((1));
									((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ExpiredTextID)));
									return;
								case 1:
									((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((2));
									((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((InquiryIngTextID)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
									return;
								case 4:
									num = ((current.Status != 0) ? 5 : 2);
									continue;
								case 3:
									if (current.Status == 2)
									{
										num = 11;
										continue;
									}
									break;
								case 5:
									num = ((current.Status == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
									continue;
								case 7:
									((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((2));
									((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((DaysExpiredTextID))), (current.Days)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
									return;
								case 10:
									if (!enumerator.MoveNext())
									{
										goto end_IL_012f;
									}
									num = 6;
									continue;
								default:
									current = enumerator.Current;
									if (!current.Finished)
									{
										num = 9;
										continue;
									}
									break;
								case 9:
									num = ((current.TimeLimit == ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 8);
									continue;
								case 0:
									num = ((current.Days != -1) ? 7 : 1);
									continue;
								case 2:
									((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((1));
									((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(ZString.Format((string)(YIUIL10N.GetText((DaysRunTextID))), (current.Days)));
									return;
								case 8:
									((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((2));
									((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((InquiryIngTextID)));
									((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
									return;
								}
								goto IL_024d;
								continue;
								end_IL_012f:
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
					}
					((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((1));
					((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((ToInquiryTextID)));
					return;
				}
				}
			}
		}

		private void SetComplete()
		{
			((UIStateBinder)(((CultivationSurveyItemBase)(this)).u_ComTaskState)).ApplyState((3));
			((CultivationSurveyItem)(this)).SetSections((((byte)(1))) != 0);
			((TMP_Text)(((CultivationSurveyItemBase)(this)).u_ComStatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((CompletedTextID)));
		}

		private void SetSections(bool complete)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)("VGameUI/CultivationSurvey/Prefabs/DependentRes/SectionItem.prefab"));
					SectionItem sectionItem = YIUIFactory.CreateCommon<SectionItem>((GameObject)(gameObject));
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((CultivationSurveyItemBase)(this)).u_ComSectionsRectTransform));
					((Transform)(((GameObject)(gameObject)).transform)).localScale = (Vector3.one);
					((SectionItem)(sectionItem)).UpdateData((SectionItemData)(_data.Sections[num2]), ((complete ? ((byte)1) : ((byte)0))) != 0);
					((CultivationSurveyItemBase)(this)).SectionItemList.Add(sectionItem);
					goto IL_00ee;
				}
				case 6:
					if (num2 >= _data.Sections.Count)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num2 += 1;
					goto IL_01bf;
				default:
					if (_data.Sections.Count > 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bf;
				case 4:
					((UIBase)(((CultivationSurveyItemBase)(this)).SectionItemList[num2])).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((SectionItem)(((CultivationSurveyItemBase)(this)).SectionItemList[num2])).UpdateData((SectionItemData)(_data.Sections[num2]), ((complete ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ee;
				case 5:
					{
						num = ((num2 < ((CultivationSurveyItemBase)(this)).SectionItemList.Count) ? 4 : 0);
						break;
					}
					IL_00ee:
					num = 1;
					break;
					IL_01bf:
					num = 6;
					break;
				}
			}
		}

		protected override void Initialize()
		{
			((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_ExpiredRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationSurveyItemBase)(this)).u_ComIcon_InvestigateRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnEventClickAction()
		{
			(int, bool) tuple = default;
						goto __obf_state_715_default;
			__obf_state_715_2:
				{
					string text2 = YIUIL10N.GetText((InvestiagteableTextID));
					int num4 = 0;
					int num5 = 0;
					TraceRt.ViewEnter((120525704));
					UIHelper.ShowTips((string)(text2), (TipsMode)(num4), (num5));
					TraceRt.ViewExit();
					return;
				}
			__obf_state_715_default:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				tuple = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetInvestigateRedDotCount();
				if (tuple.Item1 > 0)
				{
					goto __obf_state_715_0;
				}
				goto IL_0118;
			__obf_state_715_0:
				if (!tuple.Item2)
				{
					goto __obf_state_715_2;
				}
				goto IL_0118;
			__obf_state_715_3:
				{
					string text = YIUIL10N.GetText((DisInvestiagteableTextID));
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((ExprUtility.Multiply((1431004197), (-869620049))));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
			IL_0118:
				goto __obf_state_715_3;


		}
	}
}

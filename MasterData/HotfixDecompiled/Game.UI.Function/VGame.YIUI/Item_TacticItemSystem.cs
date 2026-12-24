namespace VGame.YIUI
{
	public static class Item_TacticItemSystem
	{
		public class Item_TacticItemAwakeSystem : AwakeSystem<Item_TacticItem>
		{
			protected override void Awake(Item_TacticItem self)
			{
				int num = 0;
				TraceRt.ViewEnter((45969538));
				((Entity)(self)).AddComponent<Item_TacticItemViewComponent>((((byte)num)) != 0);
				TraceRt.ViewExit();
			}
		}

		public class Item_TacticItemUpdateSystem : UpdateSystem<Item_TacticItem>
		{
			protected override void Update(Item_TacticItem self)
			{
								goto __obf_state_87_default;
				__obf_state_87_2:
					if (self.bPointDown)
					{
						goto __obf_state_87_1;
					}
					return;
				__obf_state_87_1:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComRT_SimpleCardRootRectTransform));
					return;
				__obf_state_87_default:
					if (((Item_TacticItem)(self)).GetView() != null)
					{
						goto __obf_state_87_0;
					}
					return;
				__obf_state_87_0:
					if ((UnityEngine.Object)(((Item_TacticItem)(self)).GetView().OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_87_2;
					}
					return;


			}
		}

		public static TacticItemView GetView(this Item_TacticItem self)
		{
			return UIViewContainer<Item_TacticItem, TacticItemView>.GetView((Item_TacticItem)(self));
		}

		public static void SetData(this Item_TacticItem self, EAgainstTag type, bool bOnStage)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((Transform)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTacticItemViewRectTransform)).localScale = (Vector3.one);
					self.curPSkill = type;
					self.item = ((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTacticItemViewDragItem;
					self.TagsImage.Clear();
					self.TagsImage.Add(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTag1Image);
					self.TagsImage.Add(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTag2Image);
					self.TagsImage.Add(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTag3Image);
					((Item_TacticItem)(self)).FreshAllData();
					self.bPointDown = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComRT_DetailRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((UnityEventBase)(((DragItem)(self.item)).OnPointDown)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(self.item)).OnPointDown)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnPointDown)));
					self.item.extraObj = type;
					if (bOnStage)
					{
						break;
					}
					return;
				case 0:
					((UnityEventBase)(((DragItem)(self.item)).OnPointUp)).RemoveAllListeners();
					((UnityEvent<DragItem>)(((DragItem)(self.item)).OnPointUp)).AddListener((UnityAction<DragItem>)(new UnityAction<DragItem>(self.OnPointUp)));
					return;
				}
				num = 0;
			}
		}

		public static void HideDetail(this Item_TacticItem self)
		{
			self.bPointDown = (byte)(0) != 0;
			((ETTask)(((Animator)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComDetailRootAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_TacticItemView_DetailRoot_Hide"))), (1913848805), (1908845755), (0)))).Coroutine();
		}

		public static void OnPointUp(this Item_TacticItem self, DragItem item)
		{
			int num = 2;
			YIUI_TeamEditorComponent yIUI_TeamEditorComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					yIUI_TeamEditorComponent = ((Entity)(((Entity)(self)).Parent)).Parent as YIUI_TeamEditorComponent;
					break;
				default:
					((UIDOTweenEx)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTacticItemViewUIDOTweenEx)).PlayAnime((string)("Release"), (943836882), (1913848805));
					((Item_TacticItem)(self)).HideDetail();
					yIUI_TeamEditorComponent = ((Entity)(self)).Parent as YIUI_TeamEditorComponent;
					if (yIUI_TeamEditorComponent == null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					((YIUI_TeamEditorComponent)(yIUI_TeamEditorComponent)).OnPSkillPointUpAtRoundPause();
					return;
				}
				if (yIUI_TeamEditorComponent != null)
				{
					num = 0;
					continue;
				}
				break;
			}
		}

		public static void OnPointDown(this Item_TacticItem self, DragItem item)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30077), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
			((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComRT_SimpleCardRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComRT_OnStageRootRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			self.bPointDown = (byte)(1) != 0;
			((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComRT_DetailRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((ETTask)(((Animator)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComDetailRootAnimator)).PlayAndWaitAnimationEnd((Animator.StringToHash((string)("UI_TacticItemView_DetailRoot_Show"))), (1913848805), (1908845755), (0)))).Coroutine();
		}

		public static void FreshAllData(this Item_TacticItem self)
		{
			CTactic cTactic = default;
			int num2 = default;
			UIDOTweenEx uIDOTweenEx = default;
						goto __obf_state_88_default;
			__obf_state_88_0:
				((TMP_Text)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComW_TitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)(1))) != 0);
				((TMP_Text)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComW_HoldOnTitleTextMeshProUGUI)).SetText((string)(((CTactic)(cTactic)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((GameObject)(((UnityEngine.Component)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComW_BlackCoverImage)).gameObject)).SetActive((((byte)(0))) != 0);
				((TMP_Text)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComDescTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Add((2018297415), (-2018297411))), (string)(((CTactic)(cTactic)).Desc), (((byte)(1))) != 0);
				((Image)(((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComW_IconImage)).SetImageSpriteByIconStr((string)(((CTactic)(cTactic)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0236;
			__obf_state_88_4:
				if (num2 >= self.TagsImage.Count)
				{
					goto IL_0025;
				}
				goto __obf_state_88_1;
			__obf_state_88_default:
				uIDOTweenEx = ((TacticItemViewBase)(((Item_TacticItem)(self)).GetView())).u_ComTacticItemViewUIDOTweenEx;
				cTactic = ((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)self.curPSkill));
				if (cTactic != null)
				{
					goto __obf_state_88_0;
				}
				goto IL_0025;
			__obf_state_88_1:
				((GameObject)(((UnityEngine.Component)(self.TagsImage[num2])).gameObject)).SetActive((((byte)(0))) != 0);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0236;
			__obf_state_88_3:
				{
					((UIDOTweenEx)(uIDOTweenEx)).SetState((string)("Init"));
					return;
				}
			IL_0025:
				goto __obf_state_88_3;
			IL_0236:
				goto __obf_state_88_4;


		}
	}
}

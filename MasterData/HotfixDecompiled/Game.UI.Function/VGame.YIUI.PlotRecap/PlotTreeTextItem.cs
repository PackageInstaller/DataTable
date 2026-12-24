namespace VGame.YIUI.PlotRecap
{
	public sealed class PlotTreeTextItem : PlotTreeTextItemBase
	{
		private PlotTreeNodeData _data;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventOnclickStoryAction()
		{
			int num = 0;
			Action<PlotTreeNodeData> action = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					return;
				case 2:
				{
					Action<PlotTreeNodeData> clickAction = _data.ClickAction;
					if (clickAction == null)
					{
						action = clickAction;
						num = 1;
					}
					else
					{
						action = clickAction;
						num = 3;
					}
					break;
				}
				case 3:
					action(_data);
					return;
				}
			}
		}

		public void SampleShowInitHide()
		{
			int num = 2;
			UIAnimationAdapter uIAnimationAdapter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
					return;
				}
				UIAnimationAdapter uIAnimationAdapter2 = base.uIAnimationAdapter;
				if ((object)uIAnimationAdapter2 == null)
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 0;
				}
				else
				{
					uIAnimationAdapter = uIAnimationAdapter2;
					num = 1;
				}
			}
		}

		public void SampleShowFinal()
		{
			int num = 12;
			UIAnimationAdapter uIAnimationAdapter = default;
			GameObject gameObject4 = default;
			GameObject gameObject = default;
			GameObject gameObject3 = default;
			UnityEngine.Animation animation = default;
			object obj3 = default;
			string text = default;
			object obj = default;
			GameObject gameObject2 = default;
			AnimationClip animationClip = default;
			object obj5 = default;
			UnityEngine.AnimationState animationState = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 16:
					if ((UnityEngine.Object)(uIAnimationAdapter.animSetting) == (UnityEngine.Object)(null))
					{
						goto IL_018b;
					}
					num = 23;
					break;
				case 10:
					((GameObject)(gameObject4)).SetActive((((byte)(1))) != 0);
					return;
				case 7:
					((GameObject)(gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					obj2 = ((GameObject)(OwnerGameObject)).GetComponent<UnityEngine.Animation>();
					goto IL_037d;
				case 22:
					((GameObject)(gameObject3)).SetActive((((byte)(1))) != 0);
					return;
				case 18:
					if (!(UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_037d;
					}
					num = 0;
					break;
				case 11:
					animation = (UnityEngine.Animation)obj3;
					if ((object)animation == null)
					{
						obj4 = null;
						goto IL_038b;
					}
					num = 19;
					break;
				default:
					uIAnimationAdapter = base.uIAnimationAdapter;
					if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_018b;
				case 13:
					return;
				case 19:
					obj4 = ((UnityEngine.Animation)(animation)).GetClip((string)(text));
					goto IL_038b;
				case 9:
					text = (string)obj;
					num = (string.IsNullOrEmpty(text) ? 14 : 18);
					break;
				case 3:
					((GameObject)(gameObject2)).SetActive((((byte)(1))) != 0);
					return;
				case 8:
					animationClip = (AnimationClip)obj5;
					if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0118;
				case 14:
				{
					GameObject ownerGameObject4 = OwnerGameObject;
					if ((object)ownerGameObject4 == null)
					{
						gameObject4 = ownerGameObject4;
						num = 4;
					}
					else
					{
						gameObject4 = ownerGameObject4;
						num = 10;
					}
					break;
				}
				case 5:
				{
					GameObject ownerGameObject3 = OwnerGameObject;
					if ((object)ownerGameObject3 == null)
					{
						gameObject3 = ownerGameObject3;
						num = 13;
					}
					else
					{
						gameObject3 = ownerGameObject3;
						num = 22;
					}
					break;
				}
				case 6:
				{
					GameObject ownerGameObject2 = OwnerGameObject;
					if ((object)ownerGameObject2 == null)
					{
						gameObject2 = ownerGameObject2;
						num = 20;
					}
					else
					{
						gameObject2 = ownerGameObject2;
						num = 3;
					}
					break;
				}
				case 23:
				{
					if (uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out var value))
					{
						obj = value?.ClipName;
						num = 9;
					}
					else
					{
						num = 15;
					}
					break;
				}
				case 15:
				{
					GameObject ownerGameObject = OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject = ownerGameObject;
						num = 17;
					}
					else
					{
						gameObject = ownerGameObject;
						num = 7;
					}
					break;
				}
				case 2:
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					animationState = ((UnityEngine.Animation)(animation))[(string)(text)];
					if ((TrackedReference)(animationState) == (TrackedReference)(null))
					{
						return;
					}
					num = 21;
					break;
				case 1:
					if (!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0118;
				case 20:
					return;
				case 17:
					return;
				case 4:
					return;
				case 21:
					{
						((UnityEngine.AnimationState)(animationState)).enabled = (((byte)(1))) != 0;
						((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
						((UnityEngine.AnimationState)(animationState)).speed = (1913848805);
						((UnityEngine.AnimationState)(animationState)).normalizedTime = (1908845755);
						((UnityEngine.Animation)(animation)).Sample();
						((UnityEngine.AnimationState)(animationState)).speed = (1908845755);
						return;
					}
					IL_018b:
					num = 6;
					break;
					IL_0118:
					num = 5;
					break;
					IL_037d:
					obj3 = obj2;
					num = 11;
					break;
					IL_038b:
					obj5 = obj4;
					num = 8;
					break;
				}
			}
		}

		public void StopShowAnim()
		{
			UIAnimationAdapter uIAnimationAdapter = default;
			object obj2 = default;
			string text = default;
			object obj = default;
						goto __obf_state_387_default;
			__obf_state_387_default:
				uIAnimationAdapter = base.uIAnimationAdapter;
				obj2 = uIAnimationAdapter?.animSetting;
				goto __obf_state_387_2;
			__obf_state_387_2:
				if ((UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_387_1;
			__obf_state_387_0:
				text = (string)obj;
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				goto __obf_state_387_4;
			__obf_state_387_1:
				{
					if (!uIAnimationAdapter.animSetting.animationEventMappings.TryGetValue((UIAnimationAdapter.UIAnimEvent)(0), out var value))
					{
						return;
					}
					obj = value?.ClipName;
					goto __obf_state_387_0;
				}
			__obf_state_387_4:
				((UIAnimationAdapter)(uIAnimationAdapter)).Stop((string)(text));
				return;


		}

		public void UpdateData(PlotTreeNodeData data)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI2 = default;
			PlotTreeTextItem plotTreeTextItem3 = default;
			bool flag = default;
			bool flag2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj = default;
			PlotTreeTextItem plotTreeTextItem = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI3;
				string text;
				PlotTreeTextItem plotTreeTextItem2;
				int num3;
				switch (num)
				{
				case 6:
					textMeshProUGUI3 = textMeshProUGUI2;
					text = Lang.GetText((data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_029b;
				case 14:
					plotTreeTextItem2 = plotTreeTextItem3;
					num3 = 1;
					goto IL_02c4;
				case 8:
					num = ((UnityEngine.Object)(((PlotTreeTextItemBase)(this)).u_ComSubTitleRect) != (UnityEngine.Object)(null) ? 15 : 10);
					break;
				case 15:
					((GameObject)(((UnityEngine.Component)(((PlotTreeTextItemBase)(this)).u_ComSubTitleRect)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ef;
				case 9:
					if (!flag2)
					{
						plotTreeTextItem3 = this;
						num = 14;
					}
					else
					{
						plotTreeTextItem3 = this;
						num = 13;
					}
					break;
				case 11:
					flag = data.SubscriptText > 0;
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_0144;
				case 0:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj);
					goto IL_00e4;
				case 5:
					flag2 = data.State == (EPlotNodeState)(1);
					if ((UnityEngine.Object)(((PlotTreeTextItemBase)(this)).u_ComStoryName) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00e4;
				case 12:
					((TMP_Text)(((PlotTreeTextItemBase)(this)).u_ComSubTitle)).text = (string)(Lang.GetText((data.SubscriptText), (((byte)(0))) != 0));
					goto IL_0144;
				case 1:
					textMeshProUGUI3 = textMeshProUGUI2;
					text = $"ID:{data.StoryId}";
					goto IL_029b;
				case 2:
					if ((UnityEngine.Object)(((PlotTreeTextItemBase)(this)).u_ComSubTitle) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00ef;
				default:
					_data = data;
					if (data == null)
					{
						return;
					}
					num = 5;
					break;
				case 10:
					((GameObject)(((UnityEngine.Component)(((PlotTreeTextItemBase)(this)).u_ComSubTitle)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00ef;
				case 13:
					plotTreeTextItem2 = plotTreeTextItem3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02c4;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI = ((PlotTreeTextItemBase)(this)).u_ComStoryName;
					if (data.StoryTitle <= 0)
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 1;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI;
						num = 6;
					}
					break;
				}
				case 7:
					{
						((PlotTreeTextItemBase)(plotTreeTextItem)).ApplyStateStatue((PlotTreeTextItemBase.EStatue)(num2));
						return;
					}
					IL_02c4:
					num2 = num3;
					plotTreeTextItem = plotTreeTextItem2;
					num = 7;
					break;
					IL_00ef:
					num = 9;
					break;
					IL_00e4:
					num = 2;
					break;
					IL_029b:
					obj = text;
					textMeshProUGUI4 = textMeshProUGUI3;
					num = 0;
					break;
					IL_0144:
					num = 8;
					break;
				}
			}
		}
	}
}

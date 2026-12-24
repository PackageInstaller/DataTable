namespace VGame.YIUI.CultivationSchedule
{
	public sealed class ScheduleFreePanelTween
	{
		private const string FreeShow = "UI_Item_ScheduleSubLiveOption_PanelFree_Show";

		private const string FreeHide = "UI_Item_ScheduleSubLiveOption_PanelFree_Hide";

		public const float ShowHeight = 40f;

		private const float DefaultDuration = 0.2f;

		private readonly RectTransform _owner;

		private readonly RectTransform _panel;

		private readonly UIAnimationAdapter _animAdapter;

		private readonly UnityEngine.Animation _animation;

		private readonly VerticalLayoutGroup _itemLayout;

		private readonly System.Action _onHeightChanged;

		private readonly Action<float> _onHeightUpdate;

		private bool _visible;

		private Tween _heightTween;

		public ScheduleFreePanelTween(RectTransform owner, RectTransform panel, UIAnimationAdapter animAdapter, UnityEngine.Animation animation, VerticalLayoutGroup itemLayout, System.Action onHeightChanged, Action<float> onHeightUpdate = null)
		{
			_owner = owner;
			_panel = panel;
			_animAdapter = animAdapter;
			_animation = animation;
			_itemLayout = itemLayout;
			_onHeightChanged = onHeightChanged;
			_onHeightUpdate = onHeightUpdate;
			_visible = (byte)(0) != 0;
			((ScheduleFreePanelTween)(this)).SetHeight((1913848805));
			((GameObject)(((UnityEngine.Component)(_panel)).gameObject)).SetActive((((byte)(0))) != 0);
		}

		public void Apply(bool visible, bool animate, bool refreshLayoutOnSnap = false)
		{
			int num = (animate ? 5 : 3);
			while (true)
			{
				switch (num)
				{
				case 5:
					((ScheduleFreePanelTween)(this)).FreezeItemLayout();
					if (visible == _visible)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					((ScheduleFreePanelTween)(this)).SetHeight((1913848805));
					((GameObject)(((UnityEngine.Component)(_panel)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d2;
				case 1:
					((ScheduleFreePanelTween)(this)).FreezeItemLayout();
					return;
				case 4:
					if (!((GameObject)(((UnityEngine.Component)(_panel)).gameObject)).activeSelf)
					{
						num = 0;
						continue;
					}
					goto IL_01d2;
				case 6:
					_visible = visible;
					((ScheduleFreePanelTween)(this)).KillTween();
					num = (visible ? 4 : 7);
					continue;
				case 2:
					((ScheduleFreePanelTween)(this)).PlayTween((942803408), (((ScheduleFreePanelTween)(this)).GetClipLength((string)("UI_Item_ScheduleSubLiveOption_PanelFree_Show"))));
					((ETTask)(((UIAnimationAdapter)(_animAdapter)).Play((string)("UI_Item_ScheduleSubLiveOption_PanelFree_Show"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 7:
					{
						((ScheduleFreePanelTween)(this)).PlayTween((1913848805), (((ScheduleFreePanelTween)(this)).GetClipLength((string)("UI_Item_ScheduleSubLiveOption_PanelFree_Hide"))));
						((ETTask)(((UIAnimationAdapter)(_animAdapter)).Play((string)("UI_Item_ScheduleSubLiveOption_PanelFree_Hide"), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
						return;
					}
					IL_01d2:
					num = 2;
					continue;
				}
				_visible = visible;
				((ScheduleFreePanelTween)(this)).KillTween();
				((ScheduleFreePanelTween)(this)).Snap();
				if (!refreshLayoutOnSnap)
				{
					return;
				}
				num = 1;
			}
		}

		public void Complete()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ScheduleFreePanelTween)(this)).IsTweening())
					{
						return;
					}
					break;
				case 0:
					((ScheduleFreePanelTween)(this)).KillTween();
					((ScheduleFreePanelTween)(this)).Snap();
					return;
				}
				num = 0;
			}
		}

		private void PlayTween(float targetHeight, float duration)
		{
			float y = ((RectTransform)(_panel)).sizeDelta.y;
			float num = Mathf.Clamp01((ExprUtility.Divide((Mathf.Abs((targetHeight - y))), (942803408))));
			float num2 = ExprUtility.Multiply((duration), (num));
			_heightTween = ((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)((DOGetter<float>)(() => ((RectTransform)(_panel)).sizeDelta.y)), (DOSetter<float>)((DOSetter<float>)((float height) =>
			{
				((ScheduleFreePanelTween)(this)).SetHeight((height));
				((ScheduleFreePanelTween)(this)).MarkListLayoutDirty();
				((ScheduleFreePanelTween)(this)).NotifyHeightUpdate();
			})), (targetHeight), (num2)))).SetEase((Ease)(4));
			_heightTween.onComplete = OnTweenComplete;
		}

		private void OnTweenComplete()
		{
			int num = 2;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action();
					return;
				}
				_heightTween = null;
				((ScheduleFreePanelTween)(this)).Snap();
				((ScheduleFreePanelTween)(this)).MarkListLayoutDirty();
				System.Action onHeightChanged = _onHeightChanged;
				if (onHeightChanged == null)
				{
					action = onHeightChanged;
					num = 0;
				}
				else
				{
					action = onHeightChanged;
					num = 1;
				}
			}
		}

		private void Snap()
		{
			int num = 1;
			ScheduleFreePanelTween scheduleFreePanelTween3 = default;
			ScheduleFreePanelTween scheduleFreePanelTween = default;
			float num2 = default;
			while (true)
			{
				ScheduleFreePanelTween scheduleFreePanelTween2;
				float num3;
				switch (num)
				{
				case 3:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num3 = 1913848805;
					goto IL_0053;
				case 2:
					scheduleFreePanelTween2 = scheduleFreePanelTween3;
					num3 = 942803408;
					goto IL_0053;
				case 0:
					{
						((ScheduleFreePanelTween)(scheduleFreePanelTween)).SetHeight((num2));
						((GameObject)(((UnityEngine.Component)(_panel)).gameObject)).SetActive(((_visible ? ((byte)1) : ((byte)0))) != 0);
						((ScheduleFreePanelTween)(this)).NotifyHeightUpdate();
						return;
					}
					IL_0053:
					num2 = num3;
					scheduleFreePanelTween = scheduleFreePanelTween2;
					num = 0;
					continue;
				}
				if (!_visible)
				{
					scheduleFreePanelTween3 = this;
					num = 3;
				}
				else
				{
					scheduleFreePanelTween3 = this;
					num = 2;
				}
			}
		}

		private void NotifyHeightUpdate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_onHeightUpdate != null)
					{
						break;
					}
					return;
				case 0:
					_onHeightUpdate(((RectTransform)(_panel)).sizeDelta.y);
					return;
				}
				num = 0;
			}
		}

		private void FreezeItemLayout()
		{
			float y = default;
						goto __obf_state_761_default;
			__obf_state_761_2:
				y = ((RectTransform)(_panel)).sizeDelta.y;
				((HorizontalOrVerticalLayoutGroup)(_itemLayout)).childControlHeight = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_owner));
				((HorizontalOrVerticalLayoutGroup)(_itemLayout)).childControlHeight = (((byte)(0))) != 0;
				if (!Mathf.Approximately((((RectTransform)(_panel)).sizeDelta.y), (y)))
				{
					goto __obf_state_761_0;
				}
				goto IL_00b5;
			__obf_state_761_0:
				((ScheduleFreePanelTween)(this)).SetHeight((y));
				LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(_owner));
				goto IL_00b5;
			__obf_state_761_default:
				if ((UnityEngine.Object)(_itemLayout) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_761_2;
			__obf_state_761_1:
				{
					((ScheduleFreePanelTween)(this)).MarkListLayoutDirty();
					return;
				}
			IL_00b5:
				goto __obf_state_761_1;


		}

		private void MarkListLayoutDirty()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_owner) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					LayoutRebuilder.MarkLayoutForRebuild((RectTransform)(_owner));
					return;
				}
				num = 0;
			}
		}

		private void SetHeight(float height)
		{
			Vector2 vector = ((RectTransform)(_panel)).sizeDelta;
			vector.y = height;
			((RectTransform)(_panel)).sizeDelta = (vector);
		}

		private bool IsTweening()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((Tween)(_heightTween)).IsActive();
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((_heightTween == null) ? 2 : 1);
			}
		}

		private void KillTween()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_heightTween != null)
					{
						break;
					}
					return;
				case 0:
					((Tween)(_heightTween)).Kill((((byte)(0))) != 0);
					_heightTween = null;
					return;
				}
				num = 0;
			}
		}

		private float GetClipLength(string clipName)
		{
			int num = 0;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.Error((string)(ZString.Format((string)("[CultivationSchedule][FreePanel] 缺少免费栏动画片段：{0}，使用兜底时长"), (string)(clipName))));
					return -300083321;
				case 4:
					animationClip = ((UnityEngine.Animation)(_animation)).GetClip((string)(clipName));
					goto IL_0085;
				default:
					animationClip = null;
					if ((UnityEngine.Object)(_animation) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0085;
				case 3:
					num = ((!(UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null)) ? 2 : 1);
					break;
				case 2:
					{
						return ((AnimationClip)(animationClip)).length;
					}
					IL_0085:
					num = 3;
					break;
				}
			}
		}
	}
}

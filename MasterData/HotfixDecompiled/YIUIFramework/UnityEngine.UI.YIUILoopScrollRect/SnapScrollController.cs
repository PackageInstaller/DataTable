namespace UnityEngine.UI.YIUILoopScrollRect
{
	public class SnapScrollController
	{
		private readonly ISnapScrollRect m_Rect;

		private Tweener m_SnapTween;

		private bool m_IsSnapping;

		private bool m_SuppressAutoSnap;

		private int m_LastFocusDataIndex = int.MinValue;

		private float[] m_OffsetBuf = new float[8];

		private int m_ConfirmedFocusData = int.MinValue;

		private int m_PendingFocusData = int.MinValue;

		private float m_PendingTimer;

		private int m_CandidateFocusData = int.MinValue;

		private float m_LastContentMainPos;

		private bool m_HasLastContentPos;

		private const float ContentMoveEpsilon = 0.5f;

		private bool m_IsDriving;

		private int m_DriveTargetData;

		private float m_DriveElapsed;

		private float m_DriveDuration;

		private float m_DriveEasedPrev;

		private Action m_DriveOnDone;

		private bool m_DriveSettling;

		private float m_DriveSettleTimer;

		private const float DriveSettleStableTime = 0.12f;

		private const float DriveSettleMaxTime = 0.6f;

		private Action<int, float, bool> m_OnItemState;

		private Action<int> m_OnFocusChanged;

		private Action m_OnSnapBegin;

		private Action m_OnSnapEnd;

		public bool IsSnapping
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(809))
				{
					return WrappersManagerImpl.GetPatch(809).__Gen_Wrap_21(this);
				}
				return m_IsSnapping;
			}
		}

		public bool IsDriving
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(802))
				{
					return WrappersManagerImpl.GetPatch(802).__Gen_Wrap_21(this);
				}
				return m_IsDriving;
			}
		}

		public bool SuppressAutoSnap
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(848))
				{
					return WrappersManagerImpl.GetPatch(848).__Gen_Wrap_21(this);
				}
				return m_SuppressAutoSnap;
			}
		}

		public int FocusDataIndex { get; private set; } = -1;

		public SnapScrollController(ISnapScrollRect rect)
		{
			m_Rect = rect;
		}

		public void RegisterCallbacks(Action<int, float, bool> onItemState, Action<int> onFocusChanged)
		{
			if (WrappersManagerImpl.IsPatched(849))
			{
				WrappersManagerImpl.GetPatch(849).__Gen_Wrap_0(this, onItemState, onFocusChanged);
				return;
			}
			m_OnItemState = onItemState;
			m_OnFocusChanged = onFocusChanged;
		}

		public void SetSnapBeginEnd(Action onBegin, Action onEnd)
		{
			if (WrappersManagerImpl.IsPatched(850))
			{
				WrappersManagerImpl.GetPatch(850).__Gen_Wrap_0(this, onBegin, onEnd);
				return;
			}
			m_OnSnapBegin = onBegin;
			m_OnSnapEnd = onEnd;
		}

		public void PostLateUpdate()
		{
			if (WrappersManagerImpl.IsPatched(811))
			{
				WrappersManagerImpl.GetPatch(811).__Gen_Wrap_11(this);
				return;
			}
			SnapScrollSettings snapSettings = m_Rect.SnapSettings;
			if (snapSettings == null || !snapSettings.Enable)
			{
				return;
			}
			RaiseStates();
			if (m_SuppressAutoSnap || m_Rect.SnapDragging || m_IsSnapping || m_Rect.SnapChildCount <= 0 || (m_Rect.SnapTotalCount > 0 && TryBoundarySnap()) || m_Rect.CurrentVelocityAlongAxis > snapSettings.SnapVelocityThreshold)
			{
				return;
			}
			int num = ((m_CandidateFocusData != int.MinValue) ? (m_CandidateFocusData - m_Rect.SnapItemStart) : (-1));
			int num2;
			float bestOffset;
			if (num >= 0 && num < m_Rect.SnapChildCount)
			{
				num2 = num;
				bestOffset = m_Rect.ComputeCenterOffset(num);
			}
			else
			{
				num2 = FindFocusChild(out bestOffset);
			}
			if (num2 >= 0)
			{
				if (Mathf.Abs(bestOffset) <= snapSettings.DeadZone)
				{
					m_Rect.StopInertia();
				}
				else
				{
					StartSnap(bestOffset);
				}
			}
		}

		public void TickWhileSnapping()
		{
			if (WrappersManagerImpl.IsPatched(810))
			{
				WrappersManagerImpl.GetPatch(810).__Gen_Wrap_11(this);
			}
			else
			{
				RaiseStates();
			}
		}

		public void OnBeginDrag()
		{
			if (WrappersManagerImpl.IsPatched(821))
			{
				WrappersManagerImpl.GetPatch(821).__Gen_Wrap_11(this);
				return;
			}
			m_SuppressAutoSnap = false;
			KillSnap();
		}

		public void OnEndDrag()
		{
			if (WrappersManagerImpl.IsPatched(823))
			{
				WrappersManagerImpl.GetPatch(823).__Gen_Wrap_11(this);
			}
		}

		public void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(825))
			{
				WrappersManagerImpl.GetPatch(825).__Gen_Wrap_11(this);
				return;
			}
			m_SuppressAutoSnap = false;
			KillSnap();
			CancelDrive();
			ResetFocusState();
		}

		public void ResetFocusState()
		{
			if (WrappersManagerImpl.IsPatched(827))
			{
				WrappersManagerImpl.GetPatch(827).__Gen_Wrap_11(this);
				return;
			}
			FocusDataIndex = -1;
			m_ConfirmedFocusData = int.MinValue;
			m_PendingFocusData = int.MinValue;
			m_PendingTimer = 0f;
			m_LastFocusDataIndex = int.MinValue;
			m_CandidateFocusData = int.MinValue;
			m_HasLastContentPos = false;
		}

		public void CancelSnap()
		{
			if (WrappersManagerImpl.IsPatched(851))
			{
				WrappersManagerImpl.GetPatch(851).__Gen_Wrap_11(this);
				return;
			}
			KillSnap();
			CancelDrive();
		}

		public void CancelDrive()
		{
			if (WrappersManagerImpl.IsPatched(826))
			{
				WrappersManagerImpl.GetPatch(826).__Gen_Wrap_11(this);
				return;
			}
			m_IsDriving = false;
			m_DriveSettling = false;
			m_DriveSettleTimer = 0f;
			m_DriveOnDone = null;
		}

		public void StartDriveToDataIndex(int targetDataIndex, float duration, Action onDone)
		{
			if (WrappersManagerImpl.IsPatched(852))
			{
				WrappersManagerImpl.GetPatch(852).__Gen_Wrap_222(this, targetDataIndex, duration, onDone);
				return;
			}
			KillSnap();
			m_IsDriving = true;
			m_DriveTargetData = targetDataIndex;
			m_DriveElapsed = 0f;
			m_DriveEasedPrev = 0f;
			m_DriveDuration = Mathf.Max(0.05f, duration);
			m_DriveOnDone = onDone;
			m_DriveSettling = false;
			m_DriveSettleTimer = 0f;
			m_Rect.StopInertia();
		}

		private static float EaseOut(float t)
		{
			if (WrappersManagerImpl.IsPatched(808))
			{
				return WrappersManagerImpl.GetPatch(808).__Gen_Wrap_27(t);
			}
			return 1f - (1f - t) * (1f - t);
		}

		public void TickDrive()
		{
			if (WrappersManagerImpl.IsPatched(803))
			{
				WrappersManagerImpl.GetPatch(803).__Gen_Wrap_11(this);
			}
			else
			{
				if (!m_IsDriving)
				{
					return;
				}
				int snapChildCount = m_Rect.SnapChildCount;
				if (snapChildCount <= 0)
				{
					FinishDrive();
					return;
				}
				float unscaledDeltaTime = Time.unscaledDeltaTime;
				m_DriveElapsed += unscaledDeltaTime;
				int num = m_DriveTargetData - m_Rect.SnapItemStart;
				bool flag = num >= 0 && num < snapChildCount;
				SnapScrollSettings snapSettings = m_Rect.SnapSettings;
				float num2 = ((snapSettings != null) ? Mathf.Max(0.5f, snapSettings.DeadZone) : 2f);
				if (m_DriveSettling)
				{
					if (flag)
					{
						float num3 = m_Rect.ComputeCenterOffset(num);
						m_Rect.MoveContentScalar(num3);
						if (Mathf.Abs(num3) <= num2)
						{
							m_DriveSettleTimer += unscaledDeltaTime;
						}
						else
						{
							m_DriveSettleTimer = 0f;
						}
					}
					RaiseStates();
					bool flag2 = m_DriveSettleTimer >= 0.12f;
					bool flag3 = m_DriveElapsed - m_DriveDuration >= 0.6f;
					if (flag2 | flag3)
					{
						if (flag)
						{
							m_Rect.MoveContentScalar(m_Rect.ComputeCenterOffset(num));
						}
						RaiseStates(forceConfirmNearest: true);
						FinishDrive();
					}
				}
				else if (m_DriveElapsed > m_DriveDuration * 3f + 1f)
				{
					if (flag)
					{
						m_Rect.MoveContentScalar(m_Rect.ComputeCenterOffset(num));
					}
					RaiseStates(forceConfirmNearest: true);
					FinishDrive();
				}
				else if (flag)
				{
					float num4 = m_Rect.ComputeCenterOffset(num);
					float num5 = Mathf.Clamp01(m_DriveElapsed / m_DriveDuration);
					if (num5 >= 1f)
					{
						m_Rect.MoveContentScalar(num4);
						m_DriveSettling = true;
						m_DriveSettleTimer = 0f;
						RaiseStates();
					}
					else
					{
						float num6 = EaseOut(num5);
						float num7 = Mathf.Max(0.0001f, 1f - m_DriveEasedPrev);
						float num8 = Mathf.Clamp01((num6 - m_DriveEasedPrev) / num7);
						m_DriveEasedPrev = num6;
						m_Rect.MoveContentScalar(num4 * num8);
						RaiseStates();
					}
				}
				else
				{
					bool flag4 = m_DriveTargetData >= m_Rect.SnapItemStart + snapChildCount;
					int childIndex = (flag4 ? (snapChildCount - 1) : 0);
					float num9 = m_Rect.ComputeCenterOffset(childIndex);
					float num10;
					if (num9 != 0f)
					{
						num10 = Mathf.Sign(num9);
					}
					else
					{
						num10 = (flag4 ? (-1f) : 1f);
					}
					float num11 = Mathf.Max(1f, m_Rect.GetItemMainSize(childIndex));
					m_Rect.MoveContentScalar(num10 * num11 * 0.5f);
					RaiseStates();
				}
			}
		}

		private void FinishDrive()
		{
			if (WrappersManagerImpl.IsPatched(804))
			{
				WrappersManagerImpl.GetPatch(804).__Gen_Wrap_11(this);
				return;
			}
			m_IsDriving = false;
			m_DriveSettling = false;
			m_DriveSettleTimer = 0f;
			m_Rect.StopInertia();
			Action driveOnDone = m_DriveOnDone;
			m_DriveOnDone = null;
			driveOnDone?.Invoke();
		}

		public void SetSuppressAutoSnap(bool suppress)
		{
			if (WrappersManagerImpl.IsPatched(853))
			{
				WrappersManagerImpl.GetPatch(853).__Gen_Wrap_22(this, suppress);
			}
			else
			{
				m_SuppressAutoSnap = suppress;
			}
		}

		public bool SnapToVisibleIndex(int dataIndex)
		{
			if (WrappersManagerImpl.IsPatched(854))
			{
				return WrappersManagerImpl.GetPatch(854).__Gen_Wrap_223(this, dataIndex);
			}
			int num = dataIndex - m_Rect.SnapItemStart;
			if (num < 0 || num >= m_Rect.SnapChildCount)
			{
				return false;
			}
			StartSnap(m_Rect.ComputeCenterOffset(num));
			return true;
		}

		public bool JumpToVisibleIndex(int dataIndex)
		{
			if (WrappersManagerImpl.IsPatched(855))
			{
				return WrappersManagerImpl.GetPatch(855).__Gen_Wrap_223(this, dataIndex);
			}
			int num = dataIndex - m_Rect.SnapItemStart;
			if (num < 0 || num >= m_Rect.SnapChildCount)
			{
				return false;
			}
			KillSnap();
			m_Rect.StopInertia();
			m_Rect.MoveContentScalar(m_Rect.ComputeCenterOffset(num));
			RaiseStates();
			return true;
		}

		private bool TryBoundarySnap()
		{
			if (WrappersManagerImpl.IsPatched(812))
			{
				return WrappersManagerImpl.GetPatch(812).__Gen_Wrap_21(this);
			}
			SnapScrollSettings snapSettings = m_Rect.SnapSettings;
			int snapTotalCount = m_Rect.SnapTotalCount;
			int snapItemStart = m_Rect.SnapItemStart;
			int snapChildCount = m_Rect.SnapChildCount;
			int num = -snapItemStart;
			if (num >= 0 && num < snapChildCount)
			{
				float num2 = m_Rect.ComputeCenterOffset(num);
				if (num2 > snapSettings.DeadZone)
				{
					StartSnap(num2);
					return true;
				}
			}
			int num3 = snapTotalCount - 1 - snapItemStart;
			if (num3 >= 0 && num3 < snapChildCount)
			{
				float num4 = m_Rect.ComputeCenterOffset(num3);
				if (num4 < 0f - snapSettings.DeadZone)
				{
					StartSnap(num4);
					return true;
				}
			}
			return false;
		}

		private int FindFocusChild(out float bestOffset)
		{
			if (WrappersManagerImpl.IsPatched(819))
			{
				return WrappersManagerImpl.GetPatch(819).__Gen_Wrap_205(this, out bestOffset);
			}
			bestOffset = 0f;
			int snapChildCount = m_Rect.SnapChildCount;
			int result = -1;
			float num = float.MaxValue;
			for (int i = 0; i < snapChildCount; i++)
			{
				float num2 = m_Rect.ComputeCenterOffset(i);
				float num3 = Mathf.Abs(num2);
				if (num3 < num)
				{
					num = num3;
					result = i;
					bestOffset = num2;
				}
			}
			return result;
		}

		[IDTag(1)]
		private void RaiseStates()
		{
			if (WrappersManagerImpl.IsPatched(805))
			{
				WrappersManagerImpl.GetPatch(805).__Gen_Wrap_11(this);
			}
			else
			{
				RaiseStates(forceConfirmNearest: false);
			}
		}

		[IDTag(0)]
		private void RaiseStates(bool forceConfirmNearest)
		{
			if (WrappersManagerImpl.IsPatched(806))
			{
				WrappersManagerImpl.GetPatch(806).__Gen_Wrap_22(this, forceConfirmNearest);
				return;
			}
			int snapChildCount = m_Rect.SnapChildCount;
			if (snapChildCount <= 0)
			{
				FocusDataIndex = -1;
				return;
			}
			SnapScrollSettings snapSettings = m_Rect.SnapSettings;
			float viewMainSize = m_Rect.GetViewMainSize();
			float num = ((snapSettings.CenterFalloff > 0f) ? snapSettings.CenterFalloff : Mathf.Max(1f, viewMainSize * 0.5f));
			if (m_OffsetBuf.Length < snapChildCount)
			{
				m_OffsetBuf = new float[Mathf.NextPowerOfTwo(snapChildCount)];
			}
			int num2 = -1;
			float num3 = float.MaxValue;
			for (int i = 0; i < snapChildCount; i++)
			{
				float num4 = m_Rect.ComputeCenterOffset(i);
				m_OffsetBuf[i] = num4;
				float num5 = Mathf.Abs(num4);
				if (num5 < num3)
				{
					num3 = num5;
					num2 = i;
				}
			}
			int num6 = ((num2 >= 0) ? (m_Rect.SnapItemStart + num2) : int.MinValue);
			float contentMainPos = m_Rect.ContentMainPos;
			bool flag = !m_HasLastContentPos || Mathf.Abs(contentMainPos - m_LastContentMainPos) > 0.5f;
			m_LastContentMainPos = contentMainPos;
			m_HasLastContentPos = true;
			int num7;
			if (forceConfirmNearest || m_CandidateFocusData == int.MinValue)
			{
				num7 = num6;
			}
			else if (!flag)
			{
				num7 = m_CandidateFocusData;
			}
			else if (num6 != m_CandidateFocusData && num6 != int.MinValue)
			{
				int num8 = m_CandidateFocusData - m_Rect.SnapItemStart;
				float num9 = ((num8 >= 0 && num8 < snapChildCount) ? Mathf.Abs(m_OffsetBuf[num8]) : float.MaxValue);
				float num10 = ((snapSettings.FocusSwitchHysteresis > 0f) ? snapSettings.FocusSwitchHysteresis : Mathf.Max(2f, snapSettings.DeadZone));
				num7 = ((num9 - num3 > num10) ? num6 : m_CandidateFocusData);
			}
			else
			{
				num7 = m_CandidateFocusData;
			}
			m_CandidateFocusData = num7;
			if (num7 != m_PendingFocusData)
			{
				m_PendingFocusData = num7;
				m_PendingTimer = 0f;
			}
			else if (m_PendingFocusData != int.MinValue)
			{
				m_PendingTimer += Time.unscaledDeltaTime;
			}
			bool flag2 = m_PendingTimer >= snapSettings.FocusConfirmDelay;
			int num11 = ((num7 != int.MinValue) ? (num7 - m_Rect.SnapItemStart) : (-1));
			float num12 = ((num11 >= 0 && num11 < snapChildCount) ? Mathf.Abs(m_OffsetBuf[num11]) : num3);
			float num13 = ((snapSettings.ExpandTriggerDeadZone > 0f) ? snapSettings.ExpandTriggerDeadZone : num);
			bool flag3 = num7 != int.MinValue && num12 <= num13;
			bool flag4 = m_ConfirmedFocusData == int.MinValue && num7 != int.MinValue;
			if (forceConfirmNearest && num7 != int.MinValue)
			{
				m_ConfirmedFocusData = num7;
				m_PendingTimer = float.MaxValue;
			}
			else if ((flag4 | flag2 | flag3) && num7 != m_ConfirmedFocusData)
			{
				m_ConfirmedFocusData = num7;
			}
			for (int j = 0; j < snapChildCount; j++)
			{
				float arg = Mathf.Clamp01(1f - Mathf.Abs(m_OffsetBuf[j]) / num);
				int num14 = m_Rect.SnapItemStart + j;
				m_OnItemState?.Invoke(num14, arg, num14 == m_ConfirmedFocusData);
			}
			if (num7 != int.MinValue)
			{
				FocusDataIndex = num7;
				if (num7 != m_LastFocusDataIndex)
				{
					m_LastFocusDataIndex = num7;
					m_OnFocusChanged?.Invoke(num7);
				}
			}
		}

		private void StartSnap(float offset)
		{
			if (WrappersManagerImpl.IsPatched(813))
			{
				WrappersManagerImpl.GetPatch(813).__Gen_Wrap_16(this, offset);
				return;
			}
			KillSnap();
			SnapScrollSettings snapSettings = m_Rect.SnapSettings;
			float applied = 0f;
			m_IsSnapping = true;
			m_Rect.StopInertia();
			m_OnSnapBegin?.Invoke();
			m_SnapTween = DOTween.To(() => applied, (float v) =>
			{
				float scalar = v - applied;
				applied = v;
				m_Rect.MoveContentScalar(scalar);
				RaiseStates();
			}, offset, Mathf.Max(0.01f, snapSettings.SnapDuration)).SetEase(Ease.OutQuad).SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					m_IsSnapping = false;
					m_SnapTween = null;
					m_SuppressAutoSnap = false;
					m_Rect.StopInertia();
					RaiseStates(forceConfirmNearest: true);
					m_OnSnapEnd?.Invoke();
				});
		}

		private void KillSnap()
		{
			if (WrappersManagerImpl.IsPatched(818))
			{
				WrappersManagerImpl.GetPatch(818).__Gen_Wrap_11(this);
				return;
			}
			if (m_SnapTween != null)
			{
				m_SnapTween.Kill();
				m_SnapTween = null;
			}
			m_IsSnapping = false;
		}
	}
}

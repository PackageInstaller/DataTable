namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(Scrollbar))]
	[AddComponentMenu("YIUIBind/Data/滚动条 【Scrollbar】 UIDataBindScrollbar")]
	public class UIDataBindScrollbar : UIDataBindSelectBase
	{
		[SerializeField]
		private Scrollbar m_Scrollbar;

		[SerializeField]
		private float m_TweenSpeed;

		[SerializeField]
		private ETweenType m_TweenType = ETweenType.DoubleWay;

		private float m_TargetValue;

		private bool m_PlayingTween;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1232))
			{
				return WrappersManagerImpl.GetPatch(1232).__Gen_Wrap_88(this);
			}
			return 8;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1233))
			{
				return WrappersManagerImpl.GetPatch(1233).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1234))
			{
				WrappersManagerImpl.GetPatch(1234).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Scrollbar == null)
			{
				m_Scrollbar = GetComponent<Scrollbar>();
			}
			if (!(m_Scrollbar == null))
			{
				float value = (m_TargetValue = GetFirstValue(0f));
				m_Scrollbar.value = value;
				m_PlayingTween = false;
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1235))
			{
				WrappersManagerImpl.GetPatch(1235).__Gen_Wrap_11(this);
			}
			else if (!(m_Scrollbar == null))
			{
				float firstValue = GetFirstValue(0f);
				if (m_TweenSpeed > 0f && Application.isPlaying)
				{
					m_TargetValue = firstValue;
					m_PlayingTween = true;
				}
				else
				{
					m_TargetValue = firstValue;
					m_Scrollbar.value = firstValue;
					m_PlayingTween = false;
				}
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1236))
			{
				WrappersManagerImpl.GetPatch(1236).__Gen_Wrap_11(this);
			}
			else if (m_PlayingTween && m_TweenSpeed > 0f && !Mathf.Approximately(m_Scrollbar.value, m_TargetValue))
			{
				switch (m_TweenType)
				{
				case ETweenType.IncreaseOnly:
					UpdateIncreaseOnly();
					break;
				case ETweenType.DecreaseOnly:
					UpdateDecreaseOnly();
					break;
				case ETweenType.DoubleWay:
					UpdateDoubleWay();
					break;
				}
			}
		}

		private void UpdateIncreaseOnly()
		{
			if (WrappersManagerImpl.IsPatched(1237))
			{
				WrappersManagerImpl.GetPatch(1237).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue > m_Scrollbar.value)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Scrollbar.value + num;
			if (num2 >= 1f)
			{
				m_Scrollbar.value = 0f;
			}
			else
			{
				m_Scrollbar.value = num2;
			}
		}

		private void UpdateDecreaseOnly()
		{
			if (WrappersManagerImpl.IsPatched(1239))
			{
				WrappersManagerImpl.GetPatch(1239).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue < m_Scrollbar.value)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Scrollbar.value - num;
			if (num2 <= 0f)
			{
				m_Scrollbar.value = 1f;
			}
			else
			{
				m_Scrollbar.value = num2;
			}
		}

		private void UpdateDoubleWay()
		{
			if (WrappersManagerImpl.IsPatched(1238))
			{
				WrappersManagerImpl.GetPatch(1238).__Gen_Wrap_11(this);
				return;
			}
			float num = m_TargetValue - m_Scrollbar.value;
			float num2 = m_TweenSpeed * Time.deltaTime;
			if (num2 > Mathf.Abs(num))
			{
				m_Scrollbar.value = m_TargetValue;
				m_PlayingTween = false;
			}
			else if (num > 0f)
			{
				m_Scrollbar.value += num2;
			}
			else
			{
				m_Scrollbar.value -= num2;
			}
		}

		public int <>iFixBaseProxy_SelectMax()
		{
			return base.SelectMax();
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}

namespace YIUIBind
{
	[Serializable]
	[RequireComponent(typeof(Slider))]
	[AddComponentMenu("YIUIBind/Data/滑块 【Slider】 UIDataBindSlider")]
	public class UIDataBindSlider : UIDataBindSelectBase
	{
		[SerializeField]
		private Slider m_Slider;

		[SerializeField]
		private float m_TweenSpeed;

		[SerializeField]
		private ETweenType m_TweenType = ETweenType.DoubleWay;

		private float m_TargetValue;

		private bool m_PlayingTween;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1242))
			{
				return WrappersManagerImpl.GetPatch(1242).__Gen_Wrap_88(this);
			}
			return 8;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1243))
			{
				return WrappersManagerImpl.GetPatch(1243).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1244))
			{
				WrappersManagerImpl.GetPatch(1244).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Slider == null)
			{
				m_Slider = GetComponent<Slider>();
			}
			if (!(m_Slider == null))
			{
				float value = (m_TargetValue = GetFirstValue(0f));
				m_Slider.value = value;
				m_PlayingTween = false;
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1245))
			{
				WrappersManagerImpl.GetPatch(1245).__Gen_Wrap_11(this);
			}
			else if (!(m_Slider == null))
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
					m_Slider.value = firstValue;
					m_PlayingTween = false;
				}
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1246))
			{
				WrappersManagerImpl.GetPatch(1246).__Gen_Wrap_11(this);
			}
			else if (m_PlayingTween && m_TweenSpeed > 0f && !Mathf.Approximately(m_Slider.value, m_TargetValue))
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
			if (WrappersManagerImpl.IsPatched(1247))
			{
				WrappersManagerImpl.GetPatch(1247).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue > m_Slider.value)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Slider.value + num;
			if (num2 >= m_Slider.maxValue)
			{
				m_Slider.value = m_Slider.minValue;
			}
			else
			{
				m_Slider.value = num2;
			}
		}

		private void UpdateDecreaseOnly()
		{
			if (WrappersManagerImpl.IsPatched(1249))
			{
				WrappersManagerImpl.GetPatch(1249).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue < m_Slider.value)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Slider.value - num;
			if (num2 <= m_Slider.minValue)
			{
				m_Slider.value = m_Slider.maxValue;
			}
			else
			{
				m_Slider.value = num2;
			}
		}

		private void UpdateDoubleWay()
		{
			if (WrappersManagerImpl.IsPatched(1248))
			{
				WrappersManagerImpl.GetPatch(1248).__Gen_Wrap_11(this);
				return;
			}
			float num = m_TargetValue - m_Slider.value;
			float num2 = m_TweenSpeed * Time.deltaTime;
			if (num2 > Mathf.Abs(num))
			{
				m_Slider.value = m_TargetValue;
				m_PlayingTween = false;
			}
			else if (num > 0f)
			{
				m_Slider.value += num2;
			}
			else
			{
				m_Slider.value -= num2;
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

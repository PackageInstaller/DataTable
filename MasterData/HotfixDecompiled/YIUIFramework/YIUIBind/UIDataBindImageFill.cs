namespace YIUIBind
{
	[RequireComponent(typeof(Image))]
	[AddComponentMenu("YIUIBind/Data/图片填充 【ImageFill】 UIDataBindImageFill")]
	public sealed class UIDataBindImageFill : UIDataBindSelectBase
	{
		[SerializeField]
		private Image m_Image;

		[SerializeField]
		private float m_TweenSpeed;

		[SerializeField]
		private ETweenType m_TweenType = ETweenType.DoubleWay;

		private float m_TargetValue;

		private bool m_PlayingTween;

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1219))
			{
				return WrappersManagerImpl.GetPatch(1219).__Gen_Wrap_88(this);
			}
			return 8;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1220))
			{
				return WrappersManagerImpl.GetPatch(1220).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1221))
			{
				WrappersManagerImpl.GetPatch(1221).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Image == null)
			{
				m_Image = GetComponent<Image>();
			}
			if (!(m_Image == null))
			{
				float fillAmount = (m_TargetValue = GetFirstValue(0f));
				m_Image.fillAmount = fillAmount;
				m_PlayingTween = false;
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1222))
			{
				WrappersManagerImpl.GetPatch(1222).__Gen_Wrap_11(this);
			}
			else if (!(m_Image == null))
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
					m_Image.fillAmount = firstValue;
					m_PlayingTween = false;
				}
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1223))
			{
				WrappersManagerImpl.GetPatch(1223).__Gen_Wrap_11(this);
			}
			else if (m_PlayingTween && m_TweenSpeed > 0f && !Mathf.Approximately(m_Image.fillAmount, m_TargetValue))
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
			if (WrappersManagerImpl.IsPatched(1224))
			{
				WrappersManagerImpl.GetPatch(1224).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue > m_Image.fillAmount)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Image.fillAmount + num;
			if (num2 >= 1f)
			{
				m_Image.fillAmount = 0f;
			}
			else
			{
				m_Image.fillAmount = num2;
			}
		}

		private void UpdateDecreaseOnly()
		{
			if (WrappersManagerImpl.IsPatched(1226))
			{
				WrappersManagerImpl.GetPatch(1226).__Gen_Wrap_11(this);
				return;
			}
			if (m_TargetValue < m_Image.fillAmount)
			{
				UpdateDoubleWay();
				return;
			}
			float num = m_TweenSpeed * Time.deltaTime;
			float num2 = m_Image.fillAmount - num;
			if (num2 <= 0f)
			{
				m_Image.fillAmount = 1f;
			}
			else
			{
				m_Image.fillAmount = num2;
			}
		}

		private void UpdateDoubleWay()
		{
			if (WrappersManagerImpl.IsPatched(1225))
			{
				WrappersManagerImpl.GetPatch(1225).__Gen_Wrap_11(this);
				return;
			}
			float num = m_TargetValue - m_Image.fillAmount;
			float num2 = m_TweenSpeed * Time.deltaTime;
			if (num2 > Mathf.Abs(num))
			{
				m_Image.fillAmount = m_TargetValue;
				m_PlayingTween = false;
			}
			else if (num > 0f)
			{
				m_Image.fillAmount += num2;
			}
			else
			{
				m_Image.fillAmount -= num2;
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

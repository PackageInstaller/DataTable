namespace YIUIBind
{
	[RequireComponent(typeof(Animation))]
	[AddComponentMenu("YIUIBind/Data/动画 【AnimationByName】 UIDataBindAnimationByName")]
	public sealed class UIDataBindAnimationByName : UIDataBindSelectBase
	{
		[SerializeField]
		private Animation m_Animation;

		[SerializeField]
		private List<string> m_AllClipName = new List<string>();

		protected override int Mask()
		{
			if (WrappersManagerImpl.IsPatched(1181))
			{
				return WrappersManagerImpl.GetPatch(1181).__Gen_Wrap_88(this);
			}
			return 2;
		}

		protected override int SelectMax()
		{
			if (WrappersManagerImpl.IsPatched(1182))
			{
				return WrappersManagerImpl.GetPatch(1182).__Gen_Wrap_88(this);
			}
			return 1;
		}

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1183))
			{
				WrappersManagerImpl.GetPatch(1183).__Gen_Wrap_11(this);
				return;
			}
			base.OnRefreshData();
			if ((object)m_Animation == null)
			{
				m_Animation = GetComponent<Animation>();
			}
			if (m_Animation != null)
			{
				m_Animation.playAutomatically = false;
			}
		}

		protected override void OnValueChanged()
		{
			if (WrappersManagerImpl.IsPatched(1184))
			{
				WrappersManagerImpl.GetPatch(1184).__Gen_Wrap_11(this);
			}
			else
			{
				if (m_Animation == null)
				{
					return;
				}
				string firstValue = GetFirstValue<string>();
				if (!string.IsNullOrEmpty(firstValue))
				{
					if (!m_AllClipName.Contains(firstValue))
					{
						YIUIFramework.Logger.LogErrorContext(this, name + " 播放失败 请检查动画名称是否存在 " + firstValue);
					}
					else
					{
						m_Animation.Play(firstValue);
					}
				}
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

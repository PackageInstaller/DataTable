namespace YIUIBind
{
	[RequireComponent(typeof(Animation))]
	[AddComponentMenu("YIUIBind/Data/动画 【Animation】 UIDataBindAnimation")]
	public sealed class UIDataBindAnimation : UIDataBindBool
	{
		[SerializeField]
		private Animation m_Animation;

		protected override void OnRefreshData()
		{
			if (WrappersManagerImpl.IsPatched(1179))
			{
				WrappersManagerImpl.GetPatch(1179).__Gen_Wrap_11(this);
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
			if (WrappersManagerImpl.IsPatched(1180))
			{
				WrappersManagerImpl.GetPatch(1180).__Gen_Wrap_11(this);
			}
			else if (!(m_Animation == null) && !(m_Animation.clip == null))
			{
				if (GetResult())
				{
					m_Animation.Play(m_Animation.clip.name);
				}
				else
				{
					m_Animation.Stop(m_Animation.clip.name);
				}
			}
		}

		public void <>iFixBaseProxy_OnRefreshData()
		{
			base.OnRefreshData();
		}
	}
}

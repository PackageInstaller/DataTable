namespace YIUIBind
{
	[RequireComponent(typeof(Text))]
	[AddComponentMenu("YIUIBind/Data/文本 【Text】 UIDataBindText")]
	public sealed class UIDataBindText : UIDataBindTextBase
	{
		[SerializeField]
		private Text m_Text;

		protected override void OnInit()
		{
			if (WrappersManagerImpl.IsPatched(1280))
			{
				WrappersManagerImpl.GetPatch(1280).__Gen_Wrap_11(this);
				return;
			}
			if ((object)m_Text == null)
			{
				m_Text = GetComponent<Text>();
			}
			if (m_Text == null)
			{
				YIUIFramework.Logger.LogError(name + " 错误没有 Text 组件");
			}
			else if (!m_ChangeEnabled && !m_Text.enabled)
			{
				YIUIFramework.Logger.LogError(name + " 当前文本禁止修改Enabled 且当前处于隐藏状态 可能会出现问题 请检查");
			}
		}

		protected override void SetEnabled(bool value)
		{
			if (WrappersManagerImpl.IsPatched(1281))
			{
				WrappersManagerImpl.GetPatch(1281).__Gen_Wrap_22(this, value);
			}
			else if (!(m_Text == null))
			{
				m_Text.enabled = value;
			}
		}

		protected override void SetText(string value)
		{
			if (WrappersManagerImpl.IsPatched(1282))
			{
				WrappersManagerImpl.GetPatch(1282).__Gen_Wrap_12(this, value);
			}
			else
			{
				m_Text.text = value;
			}
		}

		protected override bool ExistText()
		{
			if (WrappersManagerImpl.IsPatched(1283))
			{
				return WrappersManagerImpl.GetPatch(1283).__Gen_Wrap_21(this);
			}
			if (m_Text == null)
			{
				m_Text = GetComponent<Text>();
			}
			return m_Text != null;
		}
	}
}

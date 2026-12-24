namespace VGame.YIUI
{
	public class RedDotTag : RedDotBase
	{
		private UIAnimationAdapter m_Adapter;

		private bool m_Visible;

		private void Awake()
		{
			m_Adapter = ((UnityEngine.Component)(this)).GetComponent<UIAnimationAdapter>();
		}

		private void OnDisable()
		{
			m_Visible = (byte)(0) != 0;
		}

		public override void SetCount(int count)
		{
		}

		public override void SetActive(bool active)
		{
						goto __obf_state_18_default;
			__obf_state_18_default:
				if (m_Visible == active)
				{
					goto __obf_state_18_2;
				}
				goto IL_0059;
			__obf_state_18_2:
				if (((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeSelf == active)
				{
					return;
				}
				goto IL_0059;
			__obf_state_18_1:
				if (!(UnityEngine.Object)(m_Adapter) == (UnityEngine.Object)(null))
				{
					goto __obf_state_18_3;
				}
				return;
			__obf_state_18_4:
				m_Visible = active;
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				if (!active)
				{
					return;
				}
				goto __obf_state_18_1;
			__obf_state_18_3:
				{
					((ETTask)(((UIAnimationAdapter)(m_Adapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			IL_0059:
				goto __obf_state_18_4;


		}
	}
}

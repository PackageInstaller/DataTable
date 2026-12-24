namespace VGame.YIUI
{
	public class VGameRedDotBindSingle : MonoBehaviour
	{
		[SerializeField]
		private ERedDot m_Key;

		[SerializeField]
		private ERedDotStyle m_Style;

		[SerializeField]
		private RedDotBase m_StyleInstance;

		public ERedDot Key => m_Key;

		public void SetExtra(string extra)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_StyleInstance) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((RedDotBase)(m_StyleInstance)).SetExtra((string)(extra));
					return;
				}
				num = 1;
			}
		}

		private void Awake()
		{
						goto __obf_state_22_default;
			__obf_state_22_3:
				((VGameRedDotBindSingle)(this)).SetKey((ERedDot)((int)m_Key));
				return;
			__obf_state_22_default:
				if ((UnityEngine.Object)(m_StyleInstance) == (UnityEngine.Object)(null))
				{
					goto __obf_state_22_1;
				}
				goto IL_004e;
			__obf_state_22_1:
				m_StyleInstance = ((UnityEngine.Component)(this)).GetComponentInChildren<RedDotBase>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_004e;
			__obf_state_22_2:
				{
					if (m_Key != ERedDot.None)
					{
						goto __obf_state_22_3;
					}
					return;
				}
			IL_004e:
				goto __obf_state_22_2;


		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameRedDotBindSingle)(this)).SetKey((ERedDot)((int)m_Key));
					return;
				}
				if (m_Key != ERedDot.None)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetKey(ERedDot key)
		{
			int num = 5;
			RedDotMgr redDotMgr3 = default;
			RedDotMgr redDotMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					redDotMgr3.RemoveChanged((int)m_Key, OnRedDotChangeHandler);
					goto case 2;
				case 3:
					return;
				case 4:
				{
					m_Key = key;
					RedDotMgr redDotMgr4 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr4 == null)
					{
						redDotMgr = redDotMgr4;
						num = 3;
					}
					else
					{
						redDotMgr = redDotMgr4;
						num = 1;
					}
					break;
				}
				default:
				{
					RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr2 == null)
					{
						redDotMgr3 = redDotMgr2;
						num = 2;
					}
					else
					{
						redDotMgr3 = redDotMgr2;
						num = 0;
					}
					break;
				}
				case 2:
					num = 4;
					break;
				case 1:
					redDotMgr.AddChanged((int)m_Key, OnRedDotChangeHandler);
					return;
				}
			}
		}

		private void OnDestroy()
		{
			int num = 0;
			RedDotMgr redDotMgr = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				default:
					if (!SingletonMgr.Disposing)
					{
						num = 3;
						break;
					}
					return;
				case 3:
				{
					RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr2 == null)
					{
						redDotMgr = redDotMgr2;
						num = 1;
					}
					else
					{
						redDotMgr = redDotMgr2;
						num = 2;
					}
					break;
				}
				case 2:
					redDotMgr.RemoveChanged((int)m_Key, OnRedDotChangeHandler);
					return;
				}
			}
		}

		private void OnRedDotChangeHandler(int key, int count)
		{
			((VGameRedDotBindSingle)(this)).ApplyCount((count));
		}

		public void ApplyCount(int count)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					UnityEngine.Debug.LogWarning(("[RedDot] 样式实例未配置，红点不会显示：" + ((UnityEngine.Object)(this)).name));
					return;
				case 0:
					num = ((!(UnityEngine.Object)(m_StyleInstance) == (UnityEngine.Object)(null)) ? 2 : 1);
					continue;
				case 2:
					((RedDotBase)(m_StyleInstance)).SetCount((count));
					((RedDotBase)(m_StyleInstance)).SetActive((((count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (!(UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}

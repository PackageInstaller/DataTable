namespace VGame.YIUI
{
	public class RedDotBind : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_Text;

		[SerializeField]
		private ERedDotKeyType m_Key;

		public ERedDotKeyType Key => m_Key;

		public bool Show { get; private set; }

		public int Count { get; private set; }

		private void Awake()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((RedDotBind)(this)).Key != ERedDotKeyType.None)
					{
						break;
					}
					return;
				case 0:
					((RedDotBind)(this)).SetKey((VGame.YIUI.ERedDotKeyType)((int)m_Key));
					return;
				}
				num = 0;
			}
		}

		public void SetKey(ERedDotKeyType key)
		{
			int num = 1;
			RedDotMgr redDotMgr3 = default;
			RedDotMgr redDotMgr = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					redDotMgr3.RemoveChanged((int)m_Key, OnRedDotChangeHandler);
					goto case 4;
				case 2:
					return;
				case 4:
					num = 3;
					break;
				case 3:
				{
					m_Key = key;
					RedDotMgr redDotMgr4 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr4 == null)
					{
						redDotMgr = redDotMgr4;
						num = 2;
					}
					else
					{
						redDotMgr = redDotMgr4;
						num = 0;
					}
					break;
				}
				default:
				{
					RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr2 == null)
					{
						redDotMgr3 = redDotMgr2;
						num = 4;
					}
					else
					{
						redDotMgr3 = redDotMgr2;
						num = 5;
					}
					break;
				}
				case 0:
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
				case 2:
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
						num = 3;
					}
					break;
				}
				default:
					if (!SingletonMgr.Disposing)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				case 3:
					redDotMgr.RemoveChanged((int)((RedDotBind)(this)).Key, OnRedDotChangeHandler);
					return;
				}
			}
		}

		private void OnRedDotChangeHandler(int key, int count)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((RedDotBind)(this)).Show = (((((count < (1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					((RedDotBind)(this)).Count = (count);
					((RedDotBind)(this)).Refresh();
					return;
				}
				num = 0;
			}
		}

		private void Refresh()
		{
						goto __obf_state_14_default;
			__obf_state_14_2:
				((TMP_Text)(m_Text)).text = (string)(((RedDotBind)(this)).Count.ToString());
				return;
			__obf_state_14_1:
				((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((((RedDotBind)(this)).Show ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(m_Text) != (UnityEngine.Object)(null))
				{
					goto __obf_state_14_2;
				}
				return;
			__obf_state_14_default:
				if (!(UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					goto __obf_state_14_1;
				}
				return;


		}
	}
}

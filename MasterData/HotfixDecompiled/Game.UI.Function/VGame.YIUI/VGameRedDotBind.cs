namespace VGame.YIUI
{
	public class VGameRedDotBind : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_Text;

		[SerializeField]
		private ERedDot m_Key;

		private RedDotBase m_Style;

		public ERedDot Key => m_Key;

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
					if (((VGameRedDotBind)(this)).Key != ERedDot.None)
					{
						break;
					}
					return;
				case 0:
					((VGameRedDotBind)(this)).SetKey((ERedDot)((int)m_Key));
					return;
				}
				num = 0;
			}
		}

		private void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VGameRedDotBind)(this)).Key != ERedDot.None)
					{
						break;
					}
					return;
				case 1:
					((VGameRedDotBind)(this)).SetKey((ERedDot)((int)m_Key));
					return;
				}
				num = 1;
			}
		}

		public void SetKey(ERedDot key)
		{
			int num = 1;
			RedDotMgr redDotMgr2 = default;
			RedDotMgr redDotMgr = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Log.LogInfo((string)("[RedDotDebug][Bind] SetKey: path={0} oldKey={1} newKey={2}"), (string)(((VGameRedDotBind)(this)).GetDebugPath()), (ERedDot)((int)m_Key), (ERedDot)((int)key));
					RedDotMgr redDotMgr4 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr4 == null)
					{
						redDotMgr2 = redDotMgr4;
						num = 3;
					}
					else
					{
						redDotMgr2 = redDotMgr4;
						num = 5;
					}
					break;
				}
				case 4:
					return;
				case 3:
					num = 2;
					break;
				case 2:
				{
					m_Key = key;
					RedDotMgr redDotMgr3 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr3 == null)
					{
						redDotMgr = redDotMgr3;
						num = 4;
					}
					else
					{
						redDotMgr = redDotMgr3;
						num = 0;
					}
					break;
				}
				case 5:
					redDotMgr2.RemoveChanged((int)m_Key, OnRedDotChangeHandler);
					goto case 3;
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
					return;
				case 1:
				{
					RedDotMgr redDotMgr2 = YIUIFramework.Singleton<RedDotMgr>.Inst;
					if (redDotMgr2 == null)
					{
						redDotMgr = redDotMgr2;
						num = 2;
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
						num = 1;
						break;
					}
					return;
				case 3:
					redDotMgr.RemoveChanged((int)((VGameRedDotBind)(this)).Key, OnRedDotChangeHandler);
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
					Log.LogInfo((string)("[RedDotDebug][Bind] 收到通知: path={0} key={1} count={2}"), (string)(((VGameRedDotBind)(this)).GetDebugPath()), (key), (count));
					((VGameRedDotBind)(this)).Show = (((((count < (1)) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					((VGameRedDotBind)(this)).Count = (count);
					((VGameRedDotBind)(this)).Refresh();
					return;
				}
				num = 0;
			}
		}

		private string GetDebugPath()
		{
			Transform transform = default;
			string text = default;
						goto __obf_state_19_default;
			__obf_state_19_0:
				if ((UnityEngine.Object)(((Transform)(transform)).parent) != (UnityEngine.Object)(null))
				{
					goto __obf_state_19_2;
				}
				return text;
			__obf_state_19_default:
				if (!(UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					goto __obf_state_19_1;
				}
				return "<destroyed>";
			__obf_state_19_1:
				transform = ((UnityEngine.Component)(this)).transform;
				text = ((UnityEngine.Object)(transform)).name;
				goto IL_0040;
			__obf_state_19_2:
				{
					transform = ((Transform)(transform)).parent;
					text = ZString.Concat((string)(((UnityEngine.Object)(transform)).name), (string)("/"), (string)(text));
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_19_0;


		}

		private void Refresh()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!(UnityEngine.Object)(m_Style) != (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 0:
					m_Style = ((UnityEngine.Component)(this)).GetComponent<RedDotBase>();
					goto IL_0065;
				case 5:
					((RedDotBase)(m_Style)).SetCount((((VGameRedDotBind)(this)).Count));
					((RedDotBase)(m_Style)).SetActive(((((VGameRedDotBind)(this)).Show ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006d;
				case 6:
					if ((UnityEngine.Object)(m_Text) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(this)).gameObject)).SetActive(((((VGameRedDotBind)(this)).Show ? ((byte)1) : ((byte)0))) != 0);
					goto IL_006d;
				default:
					if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 7:
					((TMP_Text)(m_Text)).text = (string)(((VGameRedDotBind)(this)).Count.ToString());
					return;
				case 4:
					{
						if ((UnityEngine.Object)(m_Style) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0065;
					}
					IL_0065:
					num = 2;
					break;
					IL_006d:
					num = 6;
					break;
				}
			}
		}
	}
}

namespace VGame.YIUI.BattleGM
{
	public sealed class BattleGMBuffItem : BattleGMBuffItemBase
	{
		private int m_ConfigId;

		private Action<int> m_OnRemove;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetData(int configId, string name, Action<int> onRemove)
		{
			int num = 0;
			object obj2 = default;
			object obj = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				int num3;
				object obj3;
				string text;
				switch (num)
				{
				default:
					m_ConfigId = configId;
					m_OnRemove = onRemove;
					textMeshProUGUI2 = ((BattleGMBuffItemBase)(this)).u_ComBuffNameTMPTextMeshProUGUI;
					num3 = configId;
					obj3 = "-";
					text = name;
					if (text == null)
					{
						obj2 = text;
						obj = obj3;
						num2 = num3;
						textMeshProUGUI = textMeshProUGUI2;
						num = 2;
						break;
					}
					goto IL_0061;
				case 2:
					textMeshProUGUI2 = textMeshProUGUI;
					num3 = num2;
					obj3 = obj;
					text = "";
					goto IL_0061;
				case 1:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(ZString.Concat((num2), (string)(obj), (string)(obj2)));
						((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffItemBase)(this)).u_ComCloseButtonUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickRemove)));
						return;
					}
					IL_0061:
					obj2 = text;
					obj = obj3;
					num2 = num3;
					textMeshProUGUI = textMeshProUGUI2;
					num = 1;
					break;
				}
			}
		}

		public void ClearData()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((BattleGMBuffItemBase)(this)).u_ComCloseButtonUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickRemove)));
			m_ConfigId = 0;
			m_OnRemove = null;
		}

		private void OnClickRemove()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_OnRemove(m_ConfigId);
					return;
				}
				if (m_OnRemove != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}

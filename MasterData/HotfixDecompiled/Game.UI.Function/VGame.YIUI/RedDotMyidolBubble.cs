namespace VGame.YIUI
{
	public class RedDotMyidolBubble : RedDotBase
	{
		[SerializeField]
		private TextMeshProUGUI m_Text;

		private void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					m_Text = ((UnityEngine.Component)(this)).GetComponentInChildren<TextMeshProUGUI>();
					return;
				}
				if ((UnityEngine.Object)(m_Text) == (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public override void SetActive(bool active)
		{
			int num = 1;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				GameObject gameObject2 = ((UnityEngine.Component)(this)).gameObject;
				if ((object)gameObject2 == null)
				{
					gameObject = gameObject2;
					num = 2;
				}
				else
				{
					gameObject = gameObject2;
					num = 0;
				}
			}
		}

		public override void SetCount(int count)
		{
		}

		public override void SetExtra(string extra)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(m_Text) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(m_Text)).text = (string)(extra);
					return;
				}
				num = 0;
			}
		}
	}
}
